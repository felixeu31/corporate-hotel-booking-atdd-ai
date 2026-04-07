---
name: atdd-red
description: Escribe el siguiente test en RED del inner loop (acceptance, controller, use case o domain)
user-invocable: true
---

# ATDD Red -- Write Failing Test

Escribe SOLO el test, no la implementacion.

## Instrucciones

1. Lee `docs/atdd-state.md` para saber que nivel toca (acceptance, controller, use case, domain)
2. Escribe SOLO el test
3. El test debe fallar por la razon correcta:
   - Primer test de un concepto nuevo: puede no compilar
   - Infraestructura ya existe: debe compilar pero fallar en assert
4. Ejecuta los tests para confirmar RED
5. Presenta el test al usuario para validacion
6. Actualiza `docs/atdd-state.md`
7. Proponer commit: `test: <que se testea>`

## Reglas
- NO crear stubs, interfaces o clases vacias para que compile
- NO implementar nada del production code
- Si necesitas un tipo nuevo, declaralo minimo en el test para expresar intencion
