---
name: atdd-status
description: Muestra el estado actual del proceso ATDD -- journey, paso del double loop, tests
user-invocable: true
---

# ATDD Status

Presenta el estado actual del proceso.

## Instrucciones

1. Comprueba si existe `docs/atdd-state.md`
   - Si NO existe: informar que no se ha iniciado el proceso. Sugerir `/atdd-next`.
   - Si existe: leerlo y continuar.
2. Ejecuta los tests con el comando de test del stack (si el proyecto existe)
3. Presenta una tabla concisa con:
   - Journey actual (nombre y numero)
   - Paso actual del double loop
   - Tests en RED / GREEN
   - Siguiente accion recomendada
4. Si no hay proyecto creado aun, indicarlo
