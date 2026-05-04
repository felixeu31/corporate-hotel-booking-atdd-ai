# DTOs del API y responsabilidades de validación

> Documento vivo. Marco de pensamiento para decidir cómo se tipan los DTOs
> del API y dónde vive la validación de cada cosa.

---

## Introducción

Cuando un API expone endpoints HTTP, las peticiones y respuestas cruzan una
frontera: texto JSON → tipos del lenguaje → lógica del sistema → tipos del
lenguaje → JSON. Los DTOs (Data Transfer Objects) son los tipos que viven
exactamente en esa frontera, tanto en la entrada (el request que el cliente
envía) como en la salida (el response que el sistema devuelve).

La pregunta que este documento intenta aclarar es: **¿qué responsabilidad
tienen los DTOs y qué responsabilidad no?** En concreto, cómo se tipan y
qué papel juegan en la validación de datos. La respuesta que se va a
defender aquí es simple pero tiene consecuencias que conviene dejar
escritas: los DTOs son **objetos de primitivas** y su única validación es
**sintáctica**; las reglas de negocio no viven en ellos.

---

## 1. El DTO como forma del contrato, no como modelo de dominio

La propiedad más importante de un DTO es que **describe la forma del
contrato con el cliente**, no el modelo del dominio. El DTO de request
describe qué puede enviarnos el cliente. El DTO de response describe qué
le devolvemos. Nada más.

Esto tiene dos consecuencias directas:

- **Un DTO no es un tipo del dominio.** Si el dominio tiene un value object
  `RoomType` con comportamiento, ese tipo no aparece en el DTO. El DTO
  lleva un primitivo (`string`) y la conversión ocurre en la capa de API.
- **El DTO puede evolucionar al ritmo del contrato**, no al ritmo del
  dominio. Si el dominio renombra un concepto, el DTO puede seguir
  exponiendo el nombre antiguo hasta que se decida romper el contrato.

Chris Woodruff lo resume así: *"DTOs are not your domain model... They
are the shape you promise to the outside world"* (enlace en referencias).

Esto se aplica simétricamente a **request y response**, aunque cada uno
protege de una cosa distinta:

- **Request DTOs**: el cliente no debe poder forzar al dominio a aceptar
  estructuras específicas. El DTO es la forma en la que *nosotros*
  aceptamos recibir datos.
- **Response DTOs**: el cliente no debe acoplarse a la estructura interna
  del dominio. El DTO es la forma en la que *nosotros* decidimos exponer
  datos.

Tener tipos distintos en el borde y en el núcleo significa **tener que
mapear**, y ese mapeo es el precio del desacoplamiento. Es un coste
conocido y asumido.

## 2. Primitivas: qué puede contener un DTO

La regla práctica es: un DTO contiene **tipos simples del transporte** y
composiciones de esos tipos. En .NET eso significa:

- Tipos básicos: `string`, `int`, `long`, `decimal`, `bool`, `DateTime`,
  `Guid`.
- Colecciones de los anteriores: `List<string>`, `int[]`, etc.
- Records anidados formados por los anteriores (sub-DTOs).

Lo que un DTO **no** contiene:

- Tipos del dominio (value objects, entidades, agregados).
- Enums del dominio (ver el documento separado sobre enums en DTOs).
- Interfaces o clases con comportamiento.
- Referencias a servicios o colaboradores.

La regla no es estética: es la frontera que impide que el cliente se
acople al dominio y viceversa. Y como se verá en la siguiente sección,
también es lo que permite que el binder del framework se limite a hacer
validación sintáctica y no se meta en reglas de negocio sin que nos
enteremos.

## 3. Dos tipos de validación: sintáctica y semántica

Cuando una petición llega al API y los datos empiezan a moverse de JSON
a tipos C#, hay dos preguntas distintas que hacerse:

1. **¿Respetan los datos la forma del contrato?** ¿El campo que prometía
   ser un entero es realmente un entero? ¿El campo que prometía ser una
   string está presente? Esto es **validación sintáctica**.
2. **¿Tienen los datos sentido en nuestro sistema?** ¿Existe un hotel
   con ese ID? ¿Ese room type es uno de los que aceptamos? ¿El número
   de room es positivo? ¿El check-out es posterior al check-in? Esto
   es **validación semántica** — son reglas de negocio.

Estas dos validaciones viven en sitios distintos del sistema, y esa
separación es la idea central del documento.

### Validación sintáctica: trabajo del binder

La validación sintáctica la hace el **model binder** del framework. Si
el cliente envía `{"number": "no soy un número"}` y el DTO dice
`int Number`, el binder falla, ASP.NET devuelve un 400 automático, y
nuestro código ni siquiera llega a ejecutarse. Esto es **aceptable y
deseable**: no queremos escribir código para volver a comprobar que un
entero es un entero. El binder se limita a comprobar que el payload
respeta la forma del contrato.

El límite exacto de lo que el binder valida es: **¿respeta esto el tipo
primitivo del DTO?**. Ni más, ni menos. Por eso nos importa tanto que
los DTOs contengan solo tipos primitivos simples: para que el binder
*no pueda* hacer validación semántica por su cuenta, porque solo conoce
los tipos primitivos. Si pusiéramos un enum o un tipo del dominio en el
DTO, estaríamos delegando en el binder decisiones que pertenecen al
negocio.

### Validación semántica: trabajo de nuestro código

La validación semántica vive en el **código de negocio**: el endpoint,
el use case, el propio dominio. Es explícita, la escribimos nosotros,
y devolvemos el error con la forma y el mensaje que queramos.

Ejemplos concretos de este sistema:

- *"No existe un hotel con este ID"* — el use case lo detecta al buscar
  en el repositorio.
- *"Room type desconocido"* — el endpoint parsea el string contra el
  conjunto de tipos aceptados y devuelve un error controlado si no
  coincide.
- *"El número de room debe ser positivo"* — el value object
  `RoomNumber` lo valida al construirse.

Todas estas reglas son **nuestras**, las controlamos, y tienen mensajes
de error que podemos diseñar.

## 4. Por qué esta división importa

La tentación en ASP.NET Core es usar herramientas como `DataAnnotations`,
`FluentValidation` o un `JsonStringEnumConverter` para que el framework
valide también reglas semánticas antes de que nuestro código corra. Eso
tiene costes reales:

- **Perdemos control sobre los mensajes de error.** El 400 que devuelve
  el framework tiene una forma fija (`ValidationProblemDetails`) que
  puede no encajar con el contrato de errores que el API quiere exponer.
- **Las reglas de negocio se dispersan.** Una parte vive en atributos
  del DTO, otra en el use case, otra en el dominio. Seguir "dónde se
  valida X" se vuelve difícil.
- **Las reglas de negocio dependen del transporte.** Si mañana un
  Worker invoca el mismo use case sin pasar por HTTP, las reglas que
  vivían en atributos del DTO no se aplicarán. Las reglas de negocio
  deben vivir donde vive el negocio, no donde vive el transporte.
- **El testing cambia de nivel.** Probar una regla de negocio que vive
  en un atributo del DTO requiere arrancar el pipeline HTTP. Probarla
  en el dominio es un unit test.

La división sintáctica / semántica, con cada una en su capa, evita
todos estos problemas.

## 5. Flujo completo de un request

Con las reglas anteriores, el recorrido típico de un request en este
sistema es:

1. **Llega el JSON al endpoint.**
2. **El binder convierte JSON a DTO.** Si la forma no cuadra, 400
   automático. No escribimos código.
3. **El endpoint mapea primitivos a tipos del dominio.** Un `string`
   como *"Standard"* se contrasta contra el conjunto conocido y se
   convierte al tipo rico correspondiente; un `Guid` del path se
   envuelve en un value object `HotelId`; etc. Si un valor primitivo
   no se puede mapear, el endpoint devuelve un 400 con un mensaje
   **que nosotros controlamos**.
4. **El endpoint invoca el use case** con los tipos del dominio.
5. **El use case aplica reglas de negocio** y devuelve un resultado
   (éxito o error de dominio).
6. **El endpoint traduce el resultado a HTTP** (200 / 201 / 404 /
   409 / ...) y a un response DTO primitivo.

En este flujo, el único 400 automático del framework es puramente
sintáctico y nunca habla de reglas de negocio. Todo lo demás lo
controlamos nosotros.

## 6. Response DTOs: el mismo principio, la otra dirección

Los response DTOs merecen menos discusión porque la validación no aplica
en la misma dirección (no vamos a "validar" lo que nosotros mismos
producimos), pero la regla de **solo primitivas** aplica idéntica, y por
los mismos motivos:

- Si el response DTO expone un tipo del dominio directamente, cualquier
  cambio en ese tipo se propaga automáticamente al contrato del cliente.
  Renombrar una propiedad del value object rompe la integración aguas
  abajo sin que el compilador te avise de que rompiste un contrato.
- El mapeo explícito dominio → response DTO convierte ese cambio en un
  paso visible: alguien tiene que editar la función de mapeo. Ese paso
  es la oportunidad para preguntarse "¿quiero que esto sea visible
  para el cliente?".
- Campos sensibles del dominio (IDs internos, timestamps de auditoría,
  flags de estado) no se filtran por accidente: el DTO solo contiene
  lo que se decidió exponer.

La regla se mantiene: response DTOs con primitivas, mapeo explícito
desde el dominio.

## 7. El precio del desacoplamiento: mapping

Tener DTOs separados de los tipos del dominio implica escribir código
de mapeo. Algunos lo ven como boilerplate; conviene verlo como la
prueba observable de que la frontera existe. Cada línea de mapeo es una
oportunidad para preguntarse "¿quiero que este campo del dominio viaje
al cliente?" o "¿quiero aceptar este campo del cliente tal cual?".

Para una kata pequeña, el mapeo a mano es suficiente: una función de
conversión por DTO, viva cerca del endpoint o del use case. Herramientas
como AutoMapper o Mapperly tienen sentido cuando el volumen de mapeo es
alto y el coste cognitivo de revisar cada mapeo a mano se vuelve
significativo — ninguna de esas dos cosas ocurre aquí.

## 8. Aplicado a este kata

- `CorporateHotelBooking.Api` expone Minimal APIs con DTOs records que
  contienen solo primitivas.
- El binder de ASP.NET hace la validación sintáctica. Un 400 automático
  en este sistema **siempre** es sintáctico.
- Las reglas de negocio viven en el use case y en el dominio, y
  devuelven respuestas HTTP controladas desde el endpoint.
- Los enums del dominio no aparecen en los DTOs. Cuando un DTO necesita
  representar un tipo enumerable, usa `string` — ver
  `api-enums-string-vs-int.md` para el razonamiento completo.

---

## Resumen

- **DTOs son contratos de forma**, no modelos de dominio. Aplica igual
  a request y response.
- **DTOs contienen solo primitivas** del transporte.
- **Dos validaciones distintas**: sintáctica (binder, automática) y
  semántica (nuestro código, explícita).
- **El único 400 automático aceptable** es el del binder por forma
  incorrecta. Cualquier otro 400 lo devolvemos nosotros.
- **Mapear es el precio del desacoplamiento**, y ese precio se paga a
  propósito.

---

## Referencias

- [Enterprise Patterns for ASP.NET Core Minimal API: DTO Pattern — Chris Woodruff](https://www.woodruff.dev/enterprise-patterns-for-asp-net-core-minimal-api-data-transfer-object-pattern/)
- [Validating Minimal APIs: Best Practices and Approaches — dev.to](https://dev.to/stevsharp/validating-minimal-apis-best-practices-and-approaches-1gal)
- [Combining ASP.NET Core validation attributes with Value Objects — Vladimir Khorikov](https://enterprisecraftsmanship.com/posts/combining-asp-net-core-attributes-with-value-objects/)
- [Minimal APIs quick reference — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0)
