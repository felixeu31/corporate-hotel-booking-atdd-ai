# Fronteras de proyecto en .NET: ¿cuándo separar csproj?

> Documento vivo. Marco de pensamiento para decidir cuándo un `.csproj` extra aporta
> valor real y cuándo es sobreingeniería.

---

## Introducción

La práctica habitual al arrancar un sistema .NET es separar en varios `.csproj`
desde el principio, normalmente siguiendo una división por responsabilidades:
dominio, aplicación, infraestructura, API. Es una estructura que se ve en
tutoriales, plantillas y repositorios de referencia, y que se asume casi por
defecto.

La duda genuina es si esa separación **es realmente necesaria**, o si buena
parte del tiempo estamos pagando el coste de varios proyectos sin recibir nada
a cambio que una carpeta bien nombrada no nos diera igual.

Algunas preguntas que quedan abiertas y que este documento intentará aclarar:

- ¿Qué obtengo de un `.csproj` extra que no obtengo de una carpeta?
- ¿Cuándo la separación por responsabilidades está aportando algo real, y
  cuándo es solo una forma de dar estructura visual al código?
- ¿Hay un momento en la vida de un proyecto en el que la separación pasa de
  ser prematura a ser necesaria? ¿Cómo lo reconozco?
- ¿Cuánto cuesta realmente mantener varios proyectos, y merece la pena?

El objetivo no es prescribir una plantilla, sino tener criterio propio para
decidir caso por caso.

---

# Parte 1 — Ejecutables y class libraries

Antes de hablar de cuántos proyectos necesita una solución, conviene fijar
qué tipos de proyecto existen en .NET y qué papel juegan, porque la respuesta
empieza ahí.

## 1. Proyectos ejecutables

Un proyecto ejecutable es una unidad que **alguien arranca**. Produce un
artefacto que se lanza: una Web API que escucha peticiones, un Worker Service
que corre en background, una consola, una aplicación de escritorio, un test
runner. Tiene un punto de entrada (`Main`, implícito o explícito), un ciclo de
vida propio, su propia configuración (`appsettings`, args, variables de
entorno), y se despliega o se ejecuta como una cosa independiente.

Lo importante para nuestro tema: **los ejecutables no se pueden referenciar
entre sí**. No puedes añadir una `ProjectReference` desde un WebApi a un
Worker; son artefactos finales, no piezas reutilizables. Cada ejecutable es un
destino, no una dependencia.

De aquí sale una observación que parece trivial pero no lo es: el número de
ejecutables de tu solución **está determinado por lo que el sistema hace**, no
por decisiones de diseño. Si tu sistema es una API, tienes un ejecutable. Si
tu sistema es una API más un Worker que procesa una cola, tienes dos. Ese
número no es negociable y marca la cota inferior de proyectos de producción
de la solución.

## 2. Class libraries

Una class library es un proyecto que **no se arranca**. Produce un `.dll` que
existe solo para ser referenciado por otros proyectos. No tiene punto de
entrada, no tiene ciclo de vida propio, no se despliega por sí mismo: vive
dentro del proceso de quien la referencia.

A diferencia de los ejecutables, las class libraries **son una elección de
diseño**. Nadie te obliga a crearlas: cualquier cosa que esté en una class
library podría estar, en principio, dentro del ejecutable que la usa. Existen
porque resuelven un problema concreto, y ese problema define cuándo deben
aparecer y cómo deben dividirse.

## 3. Cómo se dividen las class libraries: compartir lógica entre ejecutables

La razón más inmediata y menos discutible para crear una class library es que
**dos o más ejecutables necesitan compartir código**. Como los ejecutables no
pueden referenciarse entre sí, la única forma de no duplicar lógica es
extraerla a una class library que ambos referencien.

Ejemplo canónico: una solución con un WebApi y un Worker que procesa mensajes.
Ambos necesitan los mismos DTOs de mensajes, los mismos contratos de dominio,
las mismas reglas de validación. Esa lógica no puede vivir en el WebApi
(porque el Worker no puede referenciarlo) ni en el Worker (simétrico), así
que acaba en una class library — digamos `Acme.Shared` — que ambos importan.

La class library nace aquí con una **frase justificativa concreta** que puedes
escribir en una línea:

> *"`Acme.Shared` existe porque WebApi y Worker necesitan los mismos DTOs y
> reglas de validación."*

Si no sabes escribir esa frase, la librería probablemente no debería existir
todavía.

De este criterio salen varias consecuencias útiles:

- **El número de class libraries lo dicta el patrón de compartición**, no un
  diagrama de capas abstracto. Si solo hay una cosa que compartir, una class
  library basta. Si hay dos grupos de cosas compartidas con audiencias
  distintas (por ejemplo, modelos compartidos con el cliente y lógica de
  servidor compartida entre varios servidores), pueden justificarse dos.
- **Cada class library hereda restricciones de su consumidor más
  restrictivo.** Si `Acme.Shared` lo consume un cliente móvil que no quiere
  saber nada de ASP.NET, la librería no puede depender de ASP.NET. Esas
  restricciones no las impones tú; te las regala la topología de consumidores
  en el momento en que decides qué comparte con qué.
- **La división es observable.** Puedes dibujar un grafo de "qué ejecutables
  consumen qué librerías" y justificar cada nodo. Si un nodo no tiene al menos
  dos consumidores (o una razón específica que veremos en la Parte 2), es
  candidato a fusionarse con quien lo usa.

Un ejemplo más completo, con tres ejecutables (servidor, escritorio, móvil)
que comparten modelos y, además, los dos clientes comparten su propia lógica
de cliente:

```
Acme.Models           ← class library, referenciada por los 3 ejecutables
Acme.Client           ← class library, referenciada por Desktop y Mobile
Acme.WebApi           ← ejecutable
Acme.Desktop          ← ejecutable
Acme.Mobile           ← ejecutable
```

Cada class library tiene su frase:

- `Acme.Models` existe porque los tres ejecutables necesitan los mismos DTOs.
- `Acme.Client` existe porque Desktop y Mobile comparten lógica de cliente
  (llamadas HTTP, cachés, mapeos) que el servidor no necesita.

Quitar cualquiera de esas dos librerías implica duplicar código entre
ejecutables. Ese es el test: **si fusionas la librería con uno de sus
consumidores y el otro consumidor se queda sin algo que necesitaba, la
librería está justificada.**

Hasta aquí, la regla es clara y poco discutible: tantos ejecutables como el
sistema necesita, y class libraries solo donde haya código que compartir entre
ellos. El problema empieza cuando la solución tiene **un único ejecutable**,
que es el caso más común en la práctica, y ahí la respuesta deja de ser
obvia.

---

# Parte 2 — El supuesto del ejecutable único

Muchas soluciones del mundo real tienen un solo ejecutable: una WebApi, una
webapp, una CLI, un worker. Toda la lógica del sistema vive dentro de ese
único punto de entrada, y no hay un segundo consumidor con el que compartir
nada.

En ese escenario, la regla de la Parte 1 — *"crea una class library cuando
necesites compartir entre ejecutables"* — no aplica, porque no hay segundo
ejecutable. Queda entonces abierta la pregunta: **¿tiene sentido separar en
varios proyectos de todas formas, o lo más honesto es quedarse con un único
csproj y usar carpetas?**

Aquí es donde aparecen las decisiones más interesantes y más fáciles de
equivocar.

## 4. Lo que una carpeta ya te da

Antes de justificar un csproj extra, conviene recordar qué cosas **ya
consigues** simplemente organizando el código en carpetas dentro de un único
proyecto:

- Estructura visual y navegación.
- Namespaces diferenciados.
- Separación lógica de responsabilidades para quien lea el código.
- Code review puede señalar si algo "está en el sitio equivocado".

Todo esto no requiere partir el proyecto. Si la única razón que tienes para
crear otro csproj es "para que se vea más ordenado" o "para que se note que
el dominio está separado de la API", una carpeta ya lo hace.

La pregunta útil es entonces: **¿qué cosa no consigo con una carpeta que sí
consigo con un csproj?**

## 5. El csproj como garante de las referencias

La respuesta más sólida es esta: un csproj puede **imponer reglas de
dependencia que el compilador verifica**. Una carpeta no puede.

Dentro de un único proyecto, cualquier clase puede usar cualquier otra. Si
mañana alguien — o tú mismo, distraído — escribe en una clase de `Domain/`:

```csharp
using Microsoft.AspNetCore.Http;
```

...el código compila sin quejarse. La regla "el dominio no debe depender de
ASP.NET" existe solo en tu cabeza, en un documento, o en el ojo del revisor.
No existe en el build.

Si en cambio extraes `Domain/` a su propio csproj que **no referencia**
`Microsoft.AspNetCore.App`, ese mismo `using` no compila. La regla pasa de
vivir en la convención a vivir en el compilador. Y esto cambia cualitativamente
la garantía:

- No depende de que el revisor esté atento.
- No depende de que un autocompletado del IDE no te despiste.
- No depende de que el próximo desarrollador conozca la convención.
- Cualquier violación se detecta en el primer `dotnet build`.

Esta es, en mi experiencia, **la razón más sólida para separar en un escenario
de ejecutable único**: querer que el compilador imponga una dependencia
concreta que hoy depende de disciplina humana.

Cuando piensas en separar, la pregunta útil no es *"¿cómo divido mi
arquitectura?"* sino *"¿qué dependencia concreta quiero que sea imposible de
introducir?"*. La respuesta a esa pregunta te dice **qué csproj crear y cuál
no**.

Algunas observaciones importantes sobre esto:

- **No todas las fronteras merecen verificación.** Puedes querer que el
  dominio no dependa de ASP.NET, pero quizá no te importa que el código de
  repositorios dependa de los use cases o al revés — esa frontera es más
  convencional. Separar *todas* las fronteras potenciales ("Domain,
  Application, Infrastructure, Api") cuando solo una merece verificación real
  es ceremonia: cuatro csproj donde bastan dos.
- **La cantidad mínima de proyectos es la que refleja las reglas que te
  importan.** Si solo te importa aislar el dominio, dos proyectos (`Domain`
  puro + `App` con todo lo demás) cubre la regla. Si además te importa que
  los adaptadores de infraestructura no se filtren al código de aplicación,
  entonces tres. Cada csproj extra debe corresponder a **una regla concreta**
  que quieras que el compilador verifique.
- **Separar no es gratis.** Lo veremos en la sección 7, pero conviene
  anticiparlo: cada csproj añade fricción. La separación tiene que pagarse
  con una garantía que la justifique.

## 6. Razones que NO justifican separar

Si tu única razón para crear un csproj nuevo es una de estas, probablemente
estás pagando un coste sin recibir nada a cambio:

- **"Para que se vea más ordenado."** → Las carpetas ordenan igual de bien.
  Un csproj no es una herramienta de navegación.
- **"Porque Clean Architecture tiene cuatro capas."** → Clean Architecture es
  un conjunto de reglas de dependencia, no un mandato de cuatro csproj. Las
  reglas se pueden expresar con un proyecto y disciplina, o con dos proyectos
  si quieres verificación del compilador.
- **"Para testear mejor."** → El proyecto de tests separado es estándar (y
  obligatorio para xUnit/NUnit), pero no necesitas partir el código de
  producción para testearlo.
- **"Para preparar el futuro."** → Separar "por si acaso" casi nunca acierta
  con la frontera que luego necesitas, y el coste se paga desde el día uno.
  Fusionar y dividir más tarde es barato; arrastrar una separación mal hecha
  es caro.
- **"Para DI más limpia."** → DI funciona idéntico en uno o veinte proyectos.
  Si acaso, separar **empeora** el wiring (más `AddXxx()` extension methods).
- **"Para performance en runtime."** → Cero impacto. El JIT no sabe ni le
  importa de cuántos csproj vino el IL.

El patrón común en estas razones es que no producen ninguna garantía
verificable: son justificaciones estéticas o preventivas. Si no puedes nombrar
una regla concreta que el compilador va a empezar a imponer gracias a la
separación, probablemente no estás separando por una razón suficiente.

## 7. El coste real de separar

Ningún csproj extra es gratis. Antes de separar, asume que pagarás:

- **Fricción al mover código.** Mover una clase entre capas implica editar
  dos csproj, arreglar `using`s, y revisar que la visibilidad siga funcionando.
- **Explosión de `public`.** Lo que era `internal` dentro de una capa debe
  volverse `public` para cruzar la frontera. Pierdes encapsulación *dentro*
  de la capa para ganar una frontera *entre* capas.
- **Riesgo de ciclos.** Imposibles en un solo proyecto, fáciles de introducir
  al separar. Resolverlos obliga a refactorizar, a veces de forma sana, a
  veces dolorosa.
- **Restore y build más lentos.** Más csproj = más evaluación de MSBuild, más
  resolución de paquetes, IDE más pesado.
- **DI wiring repetido.** Típicamente cada proyecto acaba exponiendo un
  `AddXxx()` de extensión, más ceremonia de registro.

Estos costes son pequeños individualmente pero se acumulan. Una solución con
ocho csproj innecesarios es medible peor que una con dos bien pensados.

## 8. Heurística operativa

Combinando todo lo anterior, el flujo que sigo en un escenario de ejecutable
único es:

1. **Empieza con dos proyectos:** el ejecutable (`MyApp`) y sus tests
   (`MyApp.Tests`). Siempre. Sin excepciones.
2. **Usa carpetas para estructura** dentro del ejecutable (`Domain/`,
   `UseCases/`, `Endpoints/`, `Repositories/`…). La disciplina de mantener el
   dominio limpio se aplica por convención y code review.
3. **Separa en más proyectos solo cuando puedas nombrar una regla concreta
   que quieras que el compilador imponga.** Escribe esa regla en una frase.
   Si no sabes escribirla, espera.
4. **Prefiere una separación mínima viable.** Si necesitas aislar el dominio,
   separa `Domain` — no separes además `Application` e `Infrastructure` a
   menos que tengan su propia regla verificable.
5. **Fusionar es barato, dividir mal es caro.** Cuando dudes, posponer la
   separación es la decisión conservadora correcta.

## 9. Aplicado a este kata

`corporate-hotel-booking-atdd-ai` tiene hoy:

```
src/CorporateHotelBooking.Api/        ← un único ejecutable (WebApi)
tests/CorporateHotelBooking.Tests/    ← tests del anterior
```

Pasando por las preguntas de la Parte 2:

- **¿Hay una regla de dependencia que quiero que el compilador imponga?** Hoy
  no. El dominio es pequeño, el equipo es una persona, y la disciplina de no
  meter ASP.NET en `Domain/` es trivial de mantener con revisión. Si el
  dominio crece y empieza a darme la sensación de que "se me podría colar un
  `using Microsoft.AspNetCore`" sin darme cuenta, ese será el momento de
  extraer `Domain` a su propio csproj.
- **¿Hay un segundo ejecutable?** No. Si en algún kata futuro aparece un
  Worker que comparte dominio, aplicaría la regla de la Parte 1 y extraería
  una class library compartida.

**Conclusión:** dos proyectos es lo correcto para el estado actual. Separar
en más sería ceremonia.

---

## Resumen

- **Ejecutables**: determinados por lo que el sistema hace; no son
  negociables.
- **Class libraries entre ejecutables**: nacen cuando hay código que compartir
  entre ejecutables distintos, con una frase justificativa concreta por cada
  librería.
- **Class libraries en solución de un solo ejecutable**: solo si permiten al
  compilador imponer una regla de dependencia que hoy depende de disciplina
  humana, y solo tantas como reglas concretas quieras verificar.
- **Regla por defecto cuando dudes**: un proyecto de producción, uno de tests,
  carpetas para estructura. Separar más tarde cuando aparezca una razón que
  puedas escribir en una línea.
