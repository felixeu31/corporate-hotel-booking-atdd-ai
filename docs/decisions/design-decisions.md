# Design Decisions

Registro de decisiones de diseño, refactoring, buenas prácticas y arquitectura que emergen durante el desarrollo.

---

## DD-001: Value Objects para identidades (HotelId)

**Contexto:** El enunciado usa `<?>` para los tipos de los IDs. La opción más simple es `Guid`, pero todos los IDs serían del mismo tipo.

**Decisión:** Usar value objects (`HotelId`, y en el futuro `EmployeeId`, `CompanyId`, etc.) en lugar de primitivos.

**Razones:**
- Evita primitive obsession — el compilador impide mezclar un `HotelId` con un `EmployeeId`
- La conversión `Guid` ↔ value object ocurre en la frontera del endpoint, no en el dominio
- Facilita cambiar el tipo subyacente en el futuro (de `Guid` a `string`, `int`, etc.)

**Implementación:** `public record HotelId(Guid Value)` — inmutable, con igualdad por valor.

---

## DD-002: Controller tests via HTTP con WebApplicationFactory, no invocación directa

**Contexto:** En Minimal APIs no hay clase Controller. El primer approach fue crear un método estático `Handle` en el endpoint para poder testearlo directamente (`AddHotelEndpoint.Handle(hotelId, name, useCase)`). Esto no verificaba el pipeline HTTP real (routing, deserialización JSON, resolución de DI).

**Decisión:** Los controller tests van por HTTP usando `WebApplicationFactory` con el use case mockeado registrado en DI.

**Razones:**
- Verifica el pipeline real: routing, serialización, DI, status codes
- Es el patrón estándar de testing en ASP.NET Core Minimal APIs
- No requiere métodos artificiales (`Handle`) que no son naturales en Minimal APIs
- El mock del use case se registra en DI con `WithWebHostBuilder` + `ConfigureServices`

**Implementación:**
```csharp
_client = factory.WithWebHostBuilder(builder =>
    builder.ConfigureServices(services =>
        services.AddSingleton(mockUseCase)))
    .CreateClient();
```

---

## DD-003: Un único proyecto ejecutable, sin separar en class libraries

**Contexto:** La práctica habitual en .NET es separar una solución en varios csproj siguiendo capas (Domain, Application, Infrastructure, Api). La alternativa es mantener todo el código de producción en un único ejecutable y usar carpetas para estructura.

**Decisión:** Mantener un único proyecto ejecutable (`CorporateHotelBooking.Api`) más su proyecto de tests. No separar en class libraries por capas.

**Razones:**
- No hay un segundo ejecutable con el que compartir código — la razón más sólida para extraer una class library no aplica
- No hay una regla de dependencia concreta que queramos que el compilador imponga hoy (p.ej. "Domain no depende de ASP.NET"); la disciplina se mantiene por convención y revisión
- Separar introduce fricción real: explosión de `public`, DI wiring repetido, builds más lentos, riesgo de ciclos — costes que solo se pagan si hay una garantía que los justifique
- Es pragmático: nos quita el burden de gestionar proyectos y namespaces, y fusionar es barato mientras que dividir mal es caro
- Esta decisión no es "porque sea una kata" — es la misma heurística que aplicaríamos en un proyecto real con un solo ejecutable

**Cuándo revisitar:** Si aparece un segundo ejecutable (Worker, CLI) que necesite compartir dominio, o si el dominio crece tanto que empieza a ser plausible "colar un `using Microsoft.AspNetCore`" sin darse cuenta.

**Referencia:** Razonamiento completo en `docs/knowledge/dotnet-project-boundaries.md`.

---

## DD-004: Estructura base de solución — `src/`, `tests/` y solution items para docs

**Contexto:** Aunque DD-003 fija que habrá un único proyecto ejecutable, sigue quedando la pregunta de cómo organizar físicamente la solución en disco y qué se ve desde el archivo `.slnx`. Una opción es dejar los csproj en la raíz; otra es agruparlos en carpetas físicas por su rol.

**Decisión:** Estructura base para cualquier solución:

```
src/                  ← proyectos de producción (ejecutables y class libraries)
tests/                ← proyectos de tests
docs/                 ← documentación (no es un csproj)
*.slnx                ← referencia los csproj y expone docs/ como solution folder
```

Las carpetas `docs/` y sus subcarpetas se incluyen en el `.slnx` como `<Folder>` con `<File>` items (solution folders), para que sean navegables desde el IDE sin ser un proyecto.

**Razones:**
- `src/` vs `tests/` es una convención .NET ampliamente reconocida; separa físicamente código de producción y código de test sin necesidad de inspeccionar cada csproj
- Tener `docs/` visible en el solution explorer facilita editar documentación (kata, decisiones, notas ATDD) sin salir del IDE
- Los solution folders del `.slnx` no afectan al build: son pura navegación — coste cero
- Usar el formato `.slnx` (SDK-style) en lugar del `.sln` clásico mantiene el fichero legible y diff-friendly

**Implementación en `.slnx`:**
```xml
<Solution>
  <Folder Name="/docs/">
    <File Path="docs/KATA.md" />
    ...
  </Folder>
  <Project Path="src/.../Foo.csproj" />
  <Project Path="tests/.../Foo.Tests.csproj" />
</Solution>
```

**Alcance:** Esta es la estructura por defecto de arranque. No impide añadir más proyectos dentro de `src/` o `tests/` si en el futuro DD-003 deja de aplicar.
