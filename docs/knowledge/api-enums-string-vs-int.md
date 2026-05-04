# Enums en DTOs del API: string, no int (y no enum tipado)

> Documento vivo. Marco de pensamiento para decidir cómo representar un
> campo enumerable en un DTO del API.

---

## Introducción

Cuando un campo de un DTO puede tomar uno de un conjunto cerrado de
valores conocidos — por ejemplo, `roomType` con valores *Standard*,
*JuniorSuite*, *MasterSuite* — aparece la pregunta de cómo tiparlo en
el contrato.

Este documento asume ya establecidas las dos reglas del documento
`api-dtos-and-validation.md`:

1. Los DTOs del API contienen solo **primitivas**.
2. La validación **sintáctica** es la única responsabilidad del binder;
   la validación **semántica** (reglas de negocio) la hace nuestro
   código explícitamente.

Con esas reglas como punto de partida, las opciones se reducen a dos:
`string` o `int`. Este documento explica por qué `string` gana casi
siempre — y, de paso, por qué descartamos la opción *dominante* en la
comunidad ASP.NET Core (enum tipado + `JsonStringEnumConverter`), aunque
técnicamente produce un JSON con strings también.

---

## 1. Por qué NO un enum tipado del lenguaje

La tentación en C# es usar directamente un `enum` en el DTO:

```csharp
public record SetRoomRequest(int Number, RoomType RoomType);
```

Con `JsonStringEnumConverter` registrado globalmente, el JSON sigue
siendo legible (`"roomType": "Standard"`) y el binder rechaza valores
desconocidos automáticamente. Es, de hecho, el patrón **dominante** en
la comunidad ASP.NET Core. En esta sección primero se muestra *por qué*
es dominante (para no caricaturizarlo) y después *por qué no lo
seguimos* en este proyecto.

### 1.1 Por qué es el patrón dominante

La recomendación de usar `JsonStringEnumConverter` para serializar
enums como strings aparece, casi idéntica, en las fuentes más leídas
del ecosistema .NET:

- **Documentación oficial de Microsoft.** [`JsonStringEnumConverter` — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.serialization.jsonstringenumconverter) y
  [How to customize property names and values with System.Text.Json](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/customize-properties)
  presentan el converter como la forma canónica de conseguir que los
  enums viajen como strings en JSON. El propio `JsonStringEnumConverter<TEnum>`
  es una clase genérica añadida específicamente para escenarios AOT,
  señal de que Microsoft considera este patrón de primer nivel.
- **Guías prácticas y blogs referencia.** Jason Watmore, Code Maze,
  Thomas Levesque, Mykola Aleksandrov y ELL Blog describen, todos con
  variantes mínimas, el mismo snippet: registrar el converter en
  `AddJsonOptions` o `ConfigureHttpJsonOptions` y listo.
- **Plantillas de proyecto y ejemplos de la comunidad.** Prácticamente
  cualquier ejemplo de Minimal API que maneje enums en internet usa
  este patrón.

El patrón es dominante **porque resuelve elegantemente el problema de
serialización**: sin el converter, un enum se serializa como el entero
subyacente (`3`), que es ilegible e inestable. Con el converter, el
enum viaja como string (`"JuniorSuite"`), se documenta en OpenAPI como
un string enum, y los clientes generados del API reciben un enum
tipado. Para el problema de *"quiero que mis enums internos viajen
como strings legibles"*, es la respuesta correcta y simple.

### 1.2 El malentendido: serialización vs. validación de contrato

La sutileza — y el motivo por el que este documento descarta el
patrón — es que `JsonStringEnumConverter` **fue diseñado para
serialización**, no como mecanismo de validación de contrato. Pero
cuando se usa en el tipo de un DTO de request, asume implícitamente
una segunda responsabilidad: *"y además, rechaza cualquier valor
desconocido antes de que el handler vea el request"*. Esa segunda
responsabilidad es validación semántica, y cae dentro del binder de
forma automática.

En la práctica, esa segunda responsabilidad se usa como si fuera
gratis — pero trae una lista de problemas conocidos que la propia
comunidad ha documentado:

- **[`aspnetcore#61303` — "Enum type is missing when using JsonStringEnumConverter"](https://github.com/dotnet/aspnetcore/issues/61303)**:
  cuando usas `JsonStringEnumConverter` con el nuevo generador OpenAPI
  de `Microsoft.AspNetCore.OpenApi`, el schema generado *no* refleja
  que el campo es un enum — aparece como un string sin la lista de
  valores válidos. La documentación del API se rompe silenciosamente.
- **[`Swashbuckle.AspNetCore#2293`](https://github.com/domaindrivendev/Swashbuckle.AspNetCore/issues/2293)**:
  con .NET 6 Minimal APIs, el converter registrado globalmente *no* es
  respetado por Swashbuckle por defecto, y hay que configurarlo dos
  veces (una para el pipeline y otra para la generación de OpenAPI).
- **[`aspnetcore#45590` — "Case insensitivity in enum route binding"](https://github.com/dotnet/aspnetcore/issues/45590)** y
  **[`aspnetcore#62338` — "JsonStringEnumMemberName doesn't work while deserializing query params & headers"](https://github.com/dotnet/aspnetcore/issues/62338)**:
  el binding de enums como strings tiene comportamientos distintos
  entre body, query parameters, route parameters y headers. El
  `JsonStringEnumConverter` solo afecta al body; el resto de orígenes
  de binding usan su propia maquinaria. Un cliente que mande
  `?roomType=standard` en lugar de `?roomType=Standard` recibe errores
  poco intuitivos, y el comportamiento cambia dependiendo de dónde
  venga el parámetro.

Todos estos problemas tienen una raíz común: el patrón es simple para
serialización (una sola dirección, un solo origen) pero se vuelve
complicado cuando se usa para validación de contrato, porque la
validación tiene que ser consistente a través de múltiples orígenes
de binding, con mensajes controlados, y con documentación OpenAPI
coherente. Ninguna de esas garantías las da el converter por sí solo.

### 1.3 La razón de fondo: el patrón **cruza la línea** sintáctica / semántica

Independientemente de los problemas prácticos, hay una razón más
profunda alineada con el documento `api-dtos-and-validation.md`: el
patrón **hace validación semántica en el binder**, devolviendo un 400
antes de que nuestro código corra. Eso significa:

- **No controlamos el mensaje del error.** El cliente recibe un
  `ValidationProblemDetails` con el texto que el framework decida.
- **La regla "el set válido es {Standard, JuniorSuite, MasterSuite}"
  vive a medias en el enum del DTO.** La misma regla acaba repetida
  en el dominio si ahí también hay un enum, y divergir entre ambos es
  silencioso.
- **Cambiar el set implica tocar el contrato del API**, no solo el
  dominio. El enum del DTO y el enum del dominio son dos cosas
  distintas con dos ciclos de vida distintos, pero el patrón las une
  por accidente.
- **Si mañana otro transporte** (mensaje en cola, CLI, test directo
  del use case) invoca el mismo use case, la validación del enum del
  DTO desaparece. La regla vivía en el transporte.

Por eso **descartamos el enum tipado en el DTO**, pese a ser el
patrón más común. El criterio no es estético, es consistencia con la
regla de validación sintáctica / semántica: si el binder solo hace
sintaxis, el DTO no puede contener un tipo cuya validación es
semántica.

### 1.4 Una forma de pensarlo

Una forma honesta de ver la diferencia: `JsonStringEnumConverter` es
el patrón correcto cuando el objetivo es *"mis enums internos deberían
viajar como strings para que el JSON sea legible"*. En ese caso, un
servicio interno que confía en sus propios clientes y que no necesita
controlar los mensajes de error puede usarlo sin problema, y de hecho
es la forma más simple.

El patrón **no es** el correcto cuando el objetivo es *"quiero definir
un contrato de API robusto donde la validación de qué valores son
aceptables sea explícita, controlable y desacoplada del transporte"*.
Para eso, `string` en el DTO + parseo explícito es la opción alineada
con esos requisitos.

Este kata está firmemente en el segundo escenario, así que el patrón
no encaja.

Quedan entonces `string` e `int` como candidatos primitivos.

## 2. String vs int: criterios

| Criterio | `string` | `int` |
|---|---|---|
| Legibilidad del payload | `"Standard"` | `3` |
| Debugging (logs, traces, soporte) | directo | requiere tabla de mapeo |
| Estabilidad ante cambios del dominio | el nombre es estable | reordenar el enum interno rompe el contrato |
| Añadir un valor nuevo | compatible | compatible |
| Renombrar un valor | rompe el contrato (bien — es visible) | invisible y peligroso: mismo número, significado distinto |
| Self-documenting en OpenAPI | sí, vía schema `enum: [...]` | solo como número opaco |
| Compatibilidad con clientes no tipados | directa | requiere compartir el enum fuera del API |
| Tamaño del payload | algunos bytes más | algunos bytes menos |
| Dejar que nuestro código valide | sí | sí |

El único criterio donde `int` gana es tamaño del payload, y la
diferencia es completamente despreciable para campos que aparecen una
o unas pocas veces por request. Para todo lo demás, `string` gana o
empata.

### 2.1 Legibilidad y debugging

Un equipo que investiga un incidente viendo logs, trazas, un payload
capturado o un dump de base de datos entiende `"Standard"` de inmediato.
`3` requiere abrir el código y buscar qué significa ese valor, y en qué
versión del enum. Este coste se paga cada vez, y se paga no solo dentro
del equipo del API sino también en cualquier cliente que esté
integrándose.

### 2.2 Estabilidad ante refactors del dominio

Si el enum del dominio se reordena — por ejemplo, al añadir un valor
intermedio, o al ordenar alfabéticamente, lo que en C# cualquier IDE
propone como refactor "inocuo" — los valores numéricos cambian. Un
cliente que había guardado un `3` en su base de datos ahora está
refiriéndose a otra cosa. El cambio es **silencioso**: el contrato no
ha cambiado desde el punto de vista del tipo, pero la semántica sí.
Con strings, reordenar el enum interno del dominio no afecta al
contrato en absoluto — el string es estable por construcción.

### 2.3 Renombrar: visibilidad del cambio

Relacionado con lo anterior pero distinto: si queremos renombrar un
valor enumerable (por ejemplo, *"JuniorSuite"* → *"Suite"*), con
`string` el cambio es **obvio** — el contrato cambia, los clientes
viejos ven un valor nuevo, y alguien tiene que decidir si se mantiene
el alias viejo por compatibilidad. Con `int`, el renombrado es
invisible en la práctica — el número no cambia, pero el significado
sí. Un cliente que entendía "3 = JuniorSuite" sigue viendo "3" aunque
ahora signifique "Suite". Los errores de este tipo son muy difíciles
de detectar después.

## 3. Cómo documentar los valores válidos al cliente

Una consecuencia legítima de elegir `string` sobre `enum` es que el
tipo del DTO ya no le dice al cliente *qué strings son válidos*. Hay
que taparlo explícitamente, y hay dos vías complementarias:

### 3.1 Schema de OpenAPI con metadata `enum`

En la especificación OpenAPI, un campo puede ser declarado como
`type: string, enum: ["Standard", "JuniorSuite", "MasterSuite"]`.

- Esa metadata **no fuerza** al binder a validar nada: el tipo del DTO
  en C# sigue siendo `string`, y cualquier valor string llegará a
  nuestro código.
- **Sí** documenta el contrato para clientes, herramientas, generadores
  de código, y usuarios del API que leen la especificación.
- Los generadores de clientes (NSwag, OpenAPI Generator, Swagger
  Codegen) producen enums tipados del lado del cliente a partir de esa
  metadata, por lo que el cliente tipado recibe el mismo beneficio que
  tendría con un enum de C# en el DTO — sin que nosotros perdamos el
  control de la validación.

En ASP.NET Core Minimal APIs esto se consigue añadiendo metadata al
endpoint — vía el generador de OpenAPI, atributos de schema, o filtros
del generador de documentación — para ese campo específico. El
mecanismo concreto depende del generador de OpenAPI que se esté usando,
y se puede dejar para cuando haga falta exponer documentación al
exterior.

**Esta es la forma correcta de obtener lo mejor de ambos mundos**: el
contrato del transporte sigue siendo un `string` (validación explícita
por nuestro código), y los clientes siguen viendo la lista de valores
válidos en la documentación del API.

### 3.2 El propio mensaje de error 400 como documentación

Una segunda vía, complementaria: **cuando el parseo explícito falla,
el 400 que devolvemos incluye el set de valores aceptados** en el
mensaje.

```json
{
  "error": "Unknown room type 'Penthouse'. Accepted values: Standard, JuniorSuite, MasterSuite."
}
```

Esto convierte el propio error en documentación, elimina la ambigüedad
para quien esté integrando, y no depende de que el cliente esté
leyendo la especificación OpenAPI. Es una práctica barata de implementar
que mejora mucho la experiencia de integración.

Las dos vías no son excluyentes: el schema OpenAPI documenta *a priori*
(antes de hacer la petición), y el mensaje de error documenta *a
posteriori* (cuando algo falla). Idealmente se usan ambas.

## 4. Cuándo NO usar enum en absoluto

Antes de elegir cómo tipar un campo enumerable conviene preguntarse si
el campo **debe ser enumerable**. Algunas señales de que no debería
serlo:

- **El set lo define el usuario** (p.ej. etiquetas libres de un
  hotel): es un string libre, sin set cerrado. No es un enum.
- **El set lo define configuración externa o datos** (p.ej. tipos de
  habitación por hotel, que cada hotel configura): no es una constante
  del API, es un dato gestionado. Mejor string libre más un endpoint
  que liste los valores válidos en el momento para ese contexto.
- **El set crece con frecuencia**: cada valor nuevo es un cambio del
  API. Si eso pasa más de una vez cada pocos meses, el "enum"
  probablemente no lo es en el sentido útil de la palabra.

En este kata los room types (*Standard*, *JuniorSuite*, *MasterSuite*)
son un set cerrado, estable y controlado por el sistema — encajan en
el perfil de enum legítimo. Por eso aplicamos el patrón de `string` +
parseo explícito.

## 5. Aplicado a este kata

- En los DTOs de request y response, los campos enumerables se tipan
  como `string`.
- El endpoint parsea el string contra el conjunto conocido y devuelve
  un 400 controlado si no coincide, incluyendo la lista de valores
  válidos en el mensaje.
- El tipo rico del dominio (enum o value object `RoomType` con
  comportamiento) vive exclusivamente en el dominio y no cruza la
  frontera del API.
- Cuando se genere OpenAPI para el API, los campos de este tipo se
  anotarán con `enum: [...]` a nivel de schema para que los clientes
  vean la lista de valores válidos — se dejará para el momento en el
  que haya un consumidor que lo necesite.

---

## Resumen

- **Enum tipado en el DTO**: descartado, porque hace validación
  semántica en el binder — fuera de nuestro control, contra la regla
  sintáctica / semántica del documento de validación.
- **`int` en el DTO**: descartado salvo que el tamaño del payload sea
  crítico (no lo es aquí). Perdemos legibilidad, estabilidad y
  visibilidad de cambios, todo por unos pocos bytes.
- **`string` en el DTO**: elegido. Legible, estable, parseable
  explícitamente por nosotros, documentable vía OpenAPI schema.
- **Documentar valores válidos**: por schema de OpenAPI (a priori) y
  por el mensaje del 400 en caso de error (a posteriori).

---

## Referencias

### Sobre diseño de APIs y enums (string vs int)

- [Should your API use enums? — Ted Spence (Medium/CodeX)](https://medium.com/codex/should-your-api-use-enums-340a6b51d6c3)
- [Enums in OpenAPI best practices — Speakeasy](https://www.speakeasy.com/openapi/schemas/enums)
- [Enums in API design — Tyk](https://tyk.io/blog/api-design-guidance-enums/)
- [Effective use of enums in API design — Appwrite](https://appwrite.io/blog/post/enums-api-design)
- [Enums & APIs — Timothy McGrath (DEV)](https://dev.to/timothymcgrath/enums-apis-15n4)

### Sobre DTOs en Minimal APIs

- [Enterprise Patterns for ASP.NET Core Minimal API: DTO Pattern — Chris Woodruff](https://www.woodruff.dev/enterprise-patterns-for-asp-net-core-minimal-api-data-transfer-object-pattern/)

### Sobre `JsonStringEnumConverter` (por qué es el patrón dominante)

- [`JsonStringEnumConverter` Class — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.serialization.jsonstringenumconverter)
- [`JsonStringEnumConverter<TEnum>` Class — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.text.json.serialization.jsonstringenumconverter-1)
- [How to customize property names and values with System.Text.Json — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/customize-properties)
- [Parameter binding in Minimal API applications — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding)
- [C# + .NET 7.0 — Serialize (Convert) Enum to String in API Response — Jason Watmore](https://jasonwatmore.com/c-net-7-serialize-convert-enum-to-string-in-api-response)
- [How to Serialize Enum to a String in C# — Code Maze](https://code-maze.com/csharp-serialize-enum-to-string/)
- [Using multiple JSON serialization settings in ASP.NET Core — Thomas Levesque](https://thomaslevesque.com/2022/09/19/using-multiple-json-serialization-settings-in-aspnet-core/)
- [ASP.NET Core 10 JSON Serialization & Model Binding Tuning Guide — Mykola Aleksandrov](https://www.mykolaaleksandrov.dev/posts/2025/12/aspnet-json-serialization-tuning/)
- [ASP.NET Core Serialize Enum as String — ELL Blog](https://blog.elijahlopez.ca/posts/aspnet-serialize-enum-as-string/)

### Sobre los límites del patrón (GitHub issues)

- [`aspnetcore#61303` — Enum type is missing when using JsonStringEnumConverter (OpenAPI)](https://github.com/dotnet/aspnetcore/issues/61303)
- [`aspnetcore#45590` — Case insensitivity in enum route binding](https://github.com/dotnet/aspnetcore/issues/45590)
- [`aspnetcore#62338` — JsonStringEnumMemberName doesn't work while deserializing query params & headers](https://github.com/dotnet/aspnetcore/issues/62338)
- [`Swashbuckle.AspNetCore#2293` — Enum string converter is not respected using .NET 6 minimal API](https://github.com/domaindrivendev/Swashbuckle.AspNetCore/issues/2293)
