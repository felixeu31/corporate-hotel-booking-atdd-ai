---
name: atdd-commit
description: Crea un commit atomico con el prefijo correcto segun el paso ATDD (test/feat/refactor)
user-invocable: true
---

# ATDD Commit

Crea un commit atomico con el prefijo correcto.

## Instrucciones

1. Lee `docs/atdd-state.md` para saber el paso actual
2. Determina el prefijo:
   - Test en RED: `test: <que se testea>`
   - Implementacion GREEN: `feat: <que se implementa>`
   - Refactor: `refactor: <que se mejora>`
   - Setup inicial: `chore: <que se configura>`
3. Muestra el diff al usuario con `git diff --stat`
4. Valida que el commit es atomico:
   - Solo ficheros de un nivel (no mezclar test + impl de otro nivel)
   - Si hay mezcla, avisar y proponer dividir
5. Crear el commit con el mensaje propuesto

## Reglas
- NUNCA hacer `git add -A` sin revisar
- Mostrar que ficheros se van a incluir
- El mensaje debe ser conciso y descriptivo
