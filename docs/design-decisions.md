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
