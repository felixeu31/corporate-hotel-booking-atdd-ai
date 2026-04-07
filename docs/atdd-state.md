# ATDD State

## Current Journey

**Journey 1: Hotel Manager crea un hotel**

- Dado que no existe ningún hotel con ID "H1"
- Cuando el Hotel Manager crea el hotel "H1" con nombre "Hotel One"
- Entonces el sistema confirma la creación

## Journey Status

- [ ] Journey 1: Hotel Manager crea un hotel

## Double Loop

- **Outer loop (Acceptance):** RED — compiles, fails with 404 (endpoints missing)
- **Inner loop (Unit):** use case test RED — AddHotelUseCase, IHotelRepository, InMemoryHotelRepository, Hotel missing
