---
name: atdd-next
description: Propone y ejecuta el siguiente paso del double loop ATDD. Requiere que el proceso ya este iniciado con /atdd-init.
user-invocable: true
---

# ATDD Next Step

Determina y propone el siguiente paso del double loop.

## Instrucciones

1. Comprueba si existe `docs/atdd-state.md`:
   - Si NO existe: decir "El proceso no esta iniciado. Usa `/atdd-init` para empezar."
   - Si existe: leerlo para saber donde estamos.
2. Lee la skill `atdd-methodology` si necesitas referencia sobre el proceso.

### Si el journey actual esta completado (o no hay acceptance test en RED):
- Preguntar al usuario cual es el siguiente comportamiento que el sistema debe soportar
- Guiar con preguntas:
  - "Que actor tiene la siguiente necesidad?"
  - "Que journey construye sobre lo que ya tenemos?"
  - "Hay algo que revele una parte nueva del dominio?"
- Escribir el acceptance test en RED (solo el test)
- El test debe usar DSL con lenguaje de negocio (Given/When/Then)
- Puede no compilar -- es normal en el primer paso

### Si hay acceptance test en RED y estamos en el inner loop:
- Seguir el orden Outside-In, con RED -> GREEN -> REFACTOR en cada nivel:
  1. Controller test RED -> GREEN -> REFACTOR
  2. Use Case test RED -> GREEN -> REFACTOR
  3. Domain test RED -> GREEN -> REFACTOR (SOLO si hay combinatoria)
  4. Integration test RED -> GREEN -> REFACTOR (SOLO si es necesario)
- Despues de cada GREEN, SIEMPRE pararse a revisar si hay oportunidades de refactoring antes de avanzar al siguiente nivel. Proponer al usuario lo que se ve (puede ser "nada que refactorizar, avanzamos"). El ciclo TDD es RED-GREEN-REFACTOR, no RED-GREEN-siguiente.

### Si el acceptance test acaba de pasar a GREEN:
- Proponer refactoring opportunities (revision global del journey completo)
- NO anadir funcionalidad nueva

## Actualizacion de CLAUDE.md

Actualizar cuando haya informacion estable que una nueva sesion necesitaria:
- Al completar el walking skeleton: arquitectura que emergio
- Decisiones de diseno importantes: la decision y el por que
- Convenciones descubiertas: patrones que se estan siguiendo

NO duplicar lo que ya esta en `docs/atdd-state.md`.

## Reglas
- SIEMPRE preguntar al usuario antes de escribir codigo
- Un solo paso por interaccion
- Actualizar `docs/atdd-state.md` despues de cada paso
- Proponer mensaje de commit con prefijo correcto (test:/feat:/refactor:)
