---
name: atdd-methodology
description: "ATDD AI-Augmented methodology: Outside-In principles, double loop, test levels, journey discovery, stack selection, and the complete AI-assisted workflow. Load this for reference on how the process works."
user-invocable: true
---

# ATDD AI-Augmented: Metodologia Universal

Referencia para practicar Outside-In ATDD asistido por IA.
Aplicable a cualquier kata, proyecto o dominio.

---

## 1. Que es Outside-In ATDD

### El Double Loop

```
+============================================================+
|  OUTER LOOP (ATDD)                                          |
|                                                              |
|  1. Acceptance Test en RED                                   |
|     +--------------------------------------------------+    |
|     |  INNER LOOP (TDD)                                |    |
|     |                                                  |    |
|     |  2. Controller test (mock use case) -> impl      |    |
|     |  3. Use Case test (fake repos) -> impl           |    |
|     |  4. Domain test (si combinatoria) -> impl        |    |
|     |  5. Integration test (si necesario) -> impl      |    |
|     +--------------------------------------------------+    |
|  6. Acceptance Test pasa (GREEN)                             |
|  7. Refactor                                                 |
|                                                              |
+============================================================+
```

El acceptance test dice **cuando has terminado**.
El inner loop dice **como llegar ahi**.

### Outside-In significa Outside-In

El "outside" es donde el actor externo interactua con el sistema: el endpoint HTTP, el CLI, la UI. No es el Use Case.

El Use Case es el corazon de la logica de negocio, pero no es "outside". Empezar desde el Use Case es **middle-out** -- valido, pero no deberia llamarse outside-in.

En genuine outside-in, el diseno de las interfaces emerge de **como se consumen**, no de como se modelan internamente:

```
  Actor externo
       |
       v
  +---------+     +-----------+     +----------+     +--------+
  |   API   | --> | Use Case  | --> |  Domain  | --> |  Repo  |
  |  (test) |     |  (test)   |     |  (test)  |     | (test) |
  +---------+     +-----------+     +----------+     +--------+
  Empiezas         Descubierto       Emerge del       Implementado
  AQUI             desde el API      use case         al final
                   test
```

### Pensar en comportamientos, no en capas

La pregunta correcta no es "empiezo por la UI, el dominio o la BBDD?" sino **"que deberia poder hacer el usuario?"**

Eso es un comportamiento. Un journey. Un escenario de negocio.

### Walking Skeleton

El primer journey debe ser tan simple que actue como walking skeleton: logica de negocio trivial, pero que fuerza el pipeline completo (DSL, driver, controller, use case, repository).

No es un test desechable. Es negocio real que se queda en la suite.

---

## 2. Niveles de Test

### Que testear en cada nivel

| Nivel | Que verifica | Herramienta | Cuando |
|---|---|---|---|
| Acceptance | Journey completo de negocio | DSL + Driver (HTTP) | Siempre -- es el outer loop |
| Controller | Mapping HTTP <-> UseCase | Mock del use case | Siempre -- verificar delegacion |
| Use Case | Orquestacion de negocio | Fakes (InMemory repos) | Siempre -- happy + sad paths |
| Domain | Logica con combinatoria | Sin dependencias | Solo si hay combinatoria (fechas, reglas multidimensionales, invariantes) |
| Integration | Persistencia real | DB real o TestContainers | Solo si la persistencia tiene logica no trivial |

### Mock vs Fake vs Nada

| Verificas... | Herramienta | Ejemplo |
|---|---|---|
| Que A delego a B correctamente | **Mock** | Controller -> Use Case |
| Estado resultante de una operacion | **Fake** | "Hay 1 booking en el repo" |
| Efecto lateral sin estado observable | **Mock** | "Se envio la notificacion" |
| Logica pura sin dependencias | **Nada** | `DateRange.Overlaps()` |

No elegir mock/fake por capa. Elegir por **lo que se verifica**.

### DSL de 4 capas para Acceptance Tests

```
+----------------------------------------------------------+
|  Capa 1: EL TEST                                         |
|  Lenguaje de negocio puro. Sin detalles tecnicos.        |
|  "Un empleado reserva una Suite disponible"              |
+----------------------------------------------------------+
|  Capa 2: EL DSL                                         |
|  Given / When / Then con API fluida.                     |
|  Given.AHotelWith(rooms)                                 |
|  When.TheEmployeeBooks(suite, dates)                     |
|  Then.TheBookingIsConfirmed()                            |
+----------------------------------------------------------+
|  Capa 3: DRIVER PORT (Interface)                         |
|  Define QUE operaciones se necesitan.                    |
|  IHotelDriver, IBookingDriver                            |
+----------------------------------------------------------+
|  Capa 4: DRIVER ADAPTER (Implementacion)                 |
|  Define COMO se interactua con el sistema.               |
|  HttpDriver (outside-in genuino, primero)                |
|  DirectDriver (para velocidad, despues)                  |
+----------------------------------------------------------+
```

---

## 3. La Decision que Marca el Ritmo: Elegir Journeys

**Elegir el siguiente journey y formular su acceptance test es la decision de diseno mas importante del proceso.** No es un paso previo al "trabajo real" -- ES el trabajo real.

### Por que

1. **El journey define el scope**: que entra en esta iteracion y que no.
2. **El acceptance test define el contrato**: si no sabes escribirlo, no entiendes el problema.
3. **El orden de journeys define la arquitectura**: la secuencia no es neutral -- cada eleccion abre y cierra caminos de diseno.
4. **Es donde el humano aporta mas valor que la IA**: la IA puede escribir un controller test mecanicamente, pero decidir "el siguiente journey deberia ser X porque Y" requiere comprension del dominio.

### Los journeys NO se predefinen

Descubrirlos es parte del ejercicio. Un roadmap predefinido convierte la kata en seguir una receta.

El ritmo natural:

```
[Humano piensa]  ->  Cual es el siguiente comportamiento importante?
[Humano formula] ->  Como seria el acceptance test?
[IA + Humano]    ->  Inner loop TDD (mecanico, outside-in)
[Humano piensa]  ->  Que hemos aprendido? Cual es el siguiente?
```

El inner loop es relativamente mecanico una vez que el acceptance test esta claro. **El momento creativo es la eleccion del journey.**

### Reformular journeys es senal de aprendizaje

Si nunca reformulas un journey, probablemente estas siguiendo una receta. "Este journey es demasiado grande, lo divido" o "necesito uno intermedio que no habia previsto" indica que estas profundizando en el dominio.

---

## 4. Eleccion del Tech Stack

El stack tecnologico tampoco se da por sentado. Tras leer la kata o enunciado, la IA propone 2-3 stacks completos y el humano elige.

Cada propuesta debe incluir el ecosistema completo para ATDD:

| Componente | Que necesitas | Ejemplos |
|---|---|---|
| Lenguaje + framework web | API / delivery layer | .NET + ASP.NET, Spring Boot, Express, FastAPI |
| Testing framework | Ejecutar tests | xUnit, JUnit 5, Jest, pytest |
| Assertions | Verificaciones legibles | FluentAssertions, AssertJ, Jest matchers |
| Mocking | Controller tests | Moq, Mockito, Jest mocks, unittest.mock |
| HTTP testing | Acceptance tests E2E | WebApplicationFactory, MockMvc, Supertest |
| Integracion DB | Repos con DB real | TestContainers (disponible en todos) |

Una vez elegido el stack, la IA:
1. Crea la estructura de proyecto/solucion base
2. Actualiza CLAUDE.md con el stack concreto y la estructura de proyectos
3. Hace commit: `chore: initial project setup with [stack]`

---

## 5. El Rol de la IA en el Proceso

### Principio fundamental: el humano conduce, la IA ejecuta

| Responsabilidad | Quien |
|---|---|
| Elegir el siguiente journey | Humano |
| Formular el acceptance test | Humano (IA ayuda con preguntas) |
| Decidir scope y prioridades | Humano |
| Decisiones de diseno no triviales | Humano (IA propone opciones) |
| Elegir tech stack | Humano (IA propone opciones) |
| Escribir tests del inner loop | IA (humano revisa) |
| Implementar GREEN minimo | IA (humano revisa) |
| Proponer refactorings | IA (humano aprueba) |
| Ejecutar tests y reportar estado | IA |
| Mantener el estado del proceso | IA |
| Guardar disciplina del double loop | IA (guardarrailes) |

### Modos de operacion

**Guiado (principiante):** La IA explica el "por que" de cada paso, hace preguntas socraticas, y referencia la metodologia.

**Productivo (experimentado):** La IA ejecuta directamente, solo se detiene en decisiones no triviales.

**Exploratorio:** Se relajan las reglas del outside-in estricto para explorar dominio desconocido. Middle-out e inside-out son validos. La IA registra cuando se desvia y propone volver cuando el dominio se estabiliza.

---

## 6. Skills Disponibles

Cada skill es un slash command que el usuario invoca para avanzar un paso del proceso.

### `/atdd-status` -- Donde estamos

Lee el estado actual (`atdd-state.md`), ejecuta los tests, y presenta:
- Journey actual y paso del double loop
- Tests en RED / GREEN
- Siguiente accion recomendada

### `/atdd-next` -- Siguiente paso

Determina y propone el siguiente paso. Es la skill principal del flujo:
- Si no hay proyecto: lee la kata, propone stacks, guia descubrimiento de journeys
- Si hay journey pero no acceptance test RED: pide al humano que formule el siguiente journey
- Si hay acceptance test RED: propone el siguiente paso del inner loop
- Si el acceptance test paso a GREEN: propone refactoring
- SIEMPRE pregunta antes de escribir codigo

### `/atdd-red` -- Escribir test en RED

Escribe SOLO el test del paso actual (acceptance, controller, use case, domain). No implementa nada. Confirma que falla por la razon correcta.

### `/atdd-green` -- Implementacion minima

Implementa lo MINIMO para que el test en RED pase. No generaliza, no refactoriza, no anade error handling que no pida un test.

### `/atdd-refactor` -- Refactor con safety net

Analiza el codigo reciente y propone refactorings como lista numerada. Solo ejecuta los que el humano apruebe. Ejecuta tests despues de cada uno.

### `/atdd-commit` -- Commit atomico

Crea un commit con el prefijo correcto (`test:`, `feat:`, `refactor:`). Valida que el commit sea atomico (un solo nivel, no mezclar test + impl de otro nivel).

### `/atdd-review` -- Guardia del proceso

Revisa que el proceso se sigue correctamente: double loop respetado, commits atomicos, niveles correctos, sin codigo sin test. Reporta OK / WARNING / ERROR.

---

## 7. Estado Persistente: `atdd-state.md`

Fichero de "memoria de trabajo" que se actualiza en cada paso. Permite retomar el proceso en cualquier sesion.

**No existe al inicio.** Se crea cuando el humano decide el primer journey.

### Estructura

```markdown
# ATDD State

## Tech Stack
[Stack elegido y estructura de proyecto]

## Journey Roadmap

| # | Journey | Estado |
|---|---------|--------|
| 1 | [descripcion del journey] | DONE / IN PROGRESS / PENDING |
| ? | _(por descubrir)_ | -- |

## Current Journey: N -- [nombre]

### How we got here
[Por que se eligio este journey, que se aprendio de los anteriores]

### Double Loop Status
[Paso actual del outer + inner loop, con commits]

### Decisions Log
[Decisiones de diseno tomadas, con fecha y razon]

### Next Action
[Que toca hacer ahora]
```

---

## 8. Reglas NO Negociables

1. **Double loop siempre**: Acceptance RED -> Inner TDD -> Acceptance GREEN -> Refactor
2. **Un paso a la vez**: No implementar mas de un nivel del inner loop por interaccion
3. **Commits atomicos**: Un commit por paso. Prefijos: `test:`, `feat:`, `refactor:`, `chore:`
4. **No anticipar**: No crear codigo que no necesite el test actual en RED
5. **No mezclar niveles**: Si estamos en controller test, no tocar el use case
6. **Preguntar antes de decidir**: Si hay decision de diseno, presentar opciones al humano
7. **No anadir extras**: No docstrings innecesarios, no error handling especulativo

---

## 9. Cuando NO Seguir Outside-In Estricto

- **Dominio desconocido**: middle-out (empezar desde use case con fakes) da feedback mas rapido sin ruido de infraestructura
- **Dominio muy complejo, delivery trivial**: inside-out (empezar desde dominio) para rule engines, algoritmos, state machines
- **Kata de aprendizaje**: simplificar es valido -- quitar la capa HTTP para enfocarse en TDD puro es una decision pragmatica legitima

Outside-in, middle-out, inside-out son **herramientas, no religiones**. Lo no negociable:

1. Empezar desde el comportamiento
2. El primer journey debe ser tan simple que actue como walking skeleton
3. Testear en el nivel apropiado segun la complejidad
4. Cada paso del double loop es un commit

---

## 10. Metricas

| Metrica | Que mide | Objetivo |
|---|---|---|
| Commits red/green/refactor | Disciplina del ciclo | Ratio ~1:1:1 |
| Lineas por commit | Atomicidad | <50 lineas idealmente |
| Tests por nivel | Equilibrio de piramide | No todo en un nivel |
| Journeys reformulados | Aprendizaje del dominio | Indica profundizacion |

---

## 11. Flujo Tipico

### Primera sesion -- Setup y descubrimiento

```
Usuario: /atdd-next
IA:      [Lee la kata / enunciado del proyecto]
         "He leido la kata. Hay 3 actores y 4 servicios.
          En que stack quieres trabajar?

          1. C# / .NET 8 + xUnit + FluentAssertions + Moq + WebApplicationFactory
          2. Java / Spring Boot + JUnit 5 + AssertJ + Mockito + MockMvc
          3. TypeScript / Node + Express + Jest + Supertest

          O dime otro."

Usuario: .NET

IA:      [Crea estructura de solucion, actualiza CLAUDE.md, commit]
         "Stack listo. Vamos a descubrir el primer journey.
          - Quienes son los actores?
          - Que es lo mas simple que uno de ellos deberia poder hacer?
          - Que journey seria un buen walking skeleton?"

Usuario: [piensa y propone]

IA:      "Como formularias el acceptance test?"

Usuario: [formula]

IA:      [escribe acceptance test, confirma RED, crea atdd-state.md]
```

### Sesion con journey en progreso

```
Usuario: /atdd-status
IA:      "Journey 2, paso 3/7. Toca Use Case test RED."

Usuario: /atdd-next
IA:      "Quieres que escriba el test para [UseCase]?"

Usuario: si
IA:      [escribe, confirma RED, propone commit]
```

### Transicion entre journeys

```
[Journey N completado]

Usuario: /atdd-next
IA:      "Journey N completado. Cual es el siguiente comportamiento
          que el sistema debe soportar?
          - Que actor tiene la siguiente necesidad?
          - Que journey construye sobre lo que ya tenemos?
          - Hay algo que revele una parte nueva del dominio?"

Usuario: [piensa y decide]
```

**La pausa entre journeys es donde ocurre el aprendizaje de diseno mas profundo.**

---

## Referencias

- **Growing Object-Oriented Software, Guided by Tests** (Freeman & Pryce) -- Outside-in TDD con walking skeleton
- **Outside-In TDD** (Sandro Mancuso, Codurance) -- London School
- **Optivem Journal** (Valentina Jemuovic) -- ATDD, Use Case Driven Development, 4 capas
- **Test-Driven Development by Example** (Kent Beck) -- Fundamentos de TDD
- **Hexagonal Architecture** (Alistair Cockburn) -- Ports & Adapters
