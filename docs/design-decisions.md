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
