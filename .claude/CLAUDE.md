# Corporate Hotel Booking

Kata siguiendo Outside-In ATDD asistido por IA.

Enunciado: `docs/KATA.md`
Proceso: skill `/atdd-methodology`

Para empezar: `/atdd-init`
Para continuar: `/atdd-next`

## Stack

- .NET 10 / C# — ASP.NET Core Minimal APIs
- Testing: xUnit v3 + FluentAssertions + NSubstitute
- Acceptance: Microsoft.AspNetCore.Mvc.Testing (TestServer in-memory)
- Central Package Management (Directory.Packages.props)
- Directory.Build.props (NoWarn tech debt backlog)
- .editorconfig
- SLNX solution (SDK-style)

## Estructura

```
src/CorporateHotelBooking.Api/        # Minimal API
tests/CorporateHotelBooking.Tests/    # Acceptance + Unit tests
docs/                                  # Kata spec, ATDD state
```

## Comandos

```bash
dotnet build CorporateHotelBooking.slnx
dotnet test CorporateHotelBooking.slnx
```
