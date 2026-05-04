# ATDD State

## Current Journey

**Journey 1: Hotel Manager crea un hotel**

- Dado que no existe ningún hotel con ID "H1"
- Cuando el Hotel Manager crea el hotel "H1" con nombre "Hotel One"
- Entonces el sistema confirma la creación

## Journey Status

- [x] Journey 1: Hotel Manager crea un hotel ✅ COMPLETED

## Double Loop

- **Outer loop (Acceptance):** GREEN — all 3 tests passing
- **Inner loop (Unit):** GREEN — ciclo cerrado

## Refactors del ciclo

- **HotelId value object** (DD-001) — reemplazo de `Guid` primitivo por value object
- **Controller tests via HTTP** (DD-002) — `WebApplicationFactory` en lugar de invocación directa
- **Un único proyecto ejecutable** (DD-003) — sin separar en class libraries por capas
- **Estructura de solución `src/` + `tests/` + solution items** (DD-004) — `docs/` expuesto como solution folder en `.slnx`

## Next

Journey 1 completado. Siguiente paso: elegir Journey 2 con `/atdd-next`.
