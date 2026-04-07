---
name: atdd-green
description: Implementacion minima para poner el test actual en GREEN. Sin generalizar, sin refactorizar.
user-invocable: true
---

# ATDD Green -- Minimal Implementation

Implementa lo MINIMO para que el test en RED pase.

## Instrucciones

1. Lee `docs/atdd-state.md` para saber que test esta en RED
2. Implementa lo minimo:
   - No generalizar
   - No anadir error handling que no pida un test
   - No refactorizar (eso es el siguiente paso)
   - Si es un controller: implementar solo el mapping HTTP
   - Si es un use case: implementar solo la orquestacion
   - Si es dominio: implementar solo la logica
3. Ejecuta los tests para confirmar GREEN
4. Si otros tests se rompen, investigar sin cambiar el test nuevo
5. Actualiza `docs/atdd-state.md`
6. Proponer commit: `feat: <que se implementa>`

## Reglas
- La implementacion mas simple que pase el test
- NO tocar tests existentes para que pasen
- Si hay decision de diseno no trivial, preguntar al usuario
