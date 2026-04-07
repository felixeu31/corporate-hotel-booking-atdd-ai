---
name: atdd-refactor
description: Propone y ejecuta refactoring con todos los tests en GREEN. El humano aprueba cada refactoring.
user-invocable: true
---

# ATDD Refactor

Propone y ejecuta refactoring con la red de seguridad de tests en GREEN.

## Instrucciones

1. Ejecuta los tests -- TODOS deben estar en GREEN
2. Si algun test falla, NO refactorizar. Resolver primero.
3. Analiza el codigo reciente y propone refactorings como lista numerada:
   - Duplicacion
   - Nombres mejorables
   - Responsabilidades mezcladas
   - Value Objects que faltan
   - Extracciones de metodo/clase
4. Implementa SOLO las que el usuario apruebe
5. Ejecuta tests despues de CADA refactoring
6. Proponer commit: `refactor: <que se mejora>`

## Reglas
- NO cambiar comportamiento (los tests no deben cambiar)
- Un commit por refactoring logico
- Si el refactoring es grande, dividir en pasos
