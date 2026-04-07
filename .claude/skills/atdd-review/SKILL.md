---
name: atdd-review
description: Revisa que el proceso ATDD se sigue correctamente. Reporta OK/WARNING/ERROR sobre disciplina del double loop.
user-invocable: true
---

# ATDD Review -- Process Guardian

Revisa que el proceso ATDD se sigue correctamente.

## Instrucciones

1. Lee `docs/atdd-state.md` y el historial de git reciente (`git log --oneline -20`)
2. Verifica:
   - Hay un acceptance test en RED guiando el trabajo?
   - Los commits siguen red-green-refactor?
   - Se salto algun nivel del inner loop?
   - Hay codigo sin test que lo justifique?
   - Los tests estan en el nivel correcto?
   - Se mezclaron pasos en un solo commit?
3. Presenta reporte:
   - **OK**: lo que se hace bien
   - **WARNING**: lo que se podria mejorar
   - **ERROR**: violaciones del proceso
4. Proponer acciones correctivas si hay ERRORs
