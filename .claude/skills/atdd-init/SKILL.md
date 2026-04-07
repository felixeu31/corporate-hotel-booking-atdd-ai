---
name: atdd-init
description: Inicializa el proceso ATDD AI-Augmented. Pregunta el contexto (kata, feature, bug...), elige stack si hace falta, y guia el descubrimiento del primer journey.
user-invocable: true
---

# ATDD Init -- Arranque del proceso

Inicializa el proceso ATDD adaptandose al contexto del usuario.

## Instrucciones

### Paso 1 -- Entender el contexto

Preguntar al usuario que va a hacer. Ejemplos:

- **Kata desde cero**: no hay codigo, no hay stack, no hay journeys
- **Feature nueva en proyecto existente**: ya hay stack, ya hay codigo, hay que entender el estado actual
- **Bug en proyecto existente**: hay que entender el bug, reproducirlo, y tratarlo como un journey
- **Refactor de legacy**: hay codigo, hay tests (o no), hay que entender que se quiere mejorar

Adaptar el flujo segun la respuesta:

### Si es una kata desde cero:

**1. Leer el enunciado:**
- Leer `docs/KATA.md` o lo que el usuario proporcione
- Resumir brevemente actores, servicios, reglas
- Preguntar si hay dudas

**2. Elegir tech stack:**
- Proponer 2-3 stacks completos:
  - Lenguaje + framework web
  - Testing + assertions + mocking
  - HTTP testing (acceptance)
  - Integracion DB (TestContainers o equivalente)
- El usuario elige o propone otro
- Crear estructura de proyecto base
- Actualizar CLAUDE.md con stack y estructura
- Commit: `chore: initial project setup with [stack]`

**3. Descubrir el primer journey:**
- Guiar con preguntas socraticas (ver mas abajo)
- Crear `docs/atdd-state.md` con el primer journey

### Si es un proyecto existente (feature / bug / refactor):

**1. Explorar el proyecto:**
- Leer CLAUDE.md, estructura de carpetas, tests existentes
- Identificar stack, arquitectura, convenciones
- Actualizar CLAUDE.md si falta informacion relevante

**2. Entender el objetivo:**
- Que feature / bug / refactor se quiere abordar?
- Hay tests existentes? De que tipo?
- Hay acceptance tests o hay que crearlos?

**3. Descubrir el primer journey:**
- Formular el comportamiento como journey
- Crear `docs/atdd-state.md` (o actualizarlo si ya existe)

## Preguntas socraticas para descubrir journeys

- "Quienes son los actores del sistema?"
- "Cual es la accion mas simple que un actor deberia poder hacer?"
- "Que journey seria un buen walking skeleton?" (solo si es desde cero)
- "Que comportamiento nuevo quieres que tenga el sistema?" (si es feature)
- "Cual es el escenario que reproduce el bug?" (si es bug)
- "Que deberia seguir funcionando igual despues del refactor?" (si es refactor)

NO proponer un roadmap completo. Dejar que el usuario lo descubra.

## Actualizacion de CLAUDE.md

Al terminar el init, CLAUDE.md deberia reflejar:
- De que va el proyecto (una linea)
- Stack y estructura de proyectos (si aplica)
- Como ejecutar los tests
- Referencia a la kata/spec/ticket si existe

## Validaciones

- Si `docs/atdd-state.md` ya existe, avisar: "Ya hay un proceso en marcha. Quieres reiniciar o continuar con `/atdd-next`?"
- Si ya hay stack/proyecto, NO proponer elegir stack
