# Fronteras de proyecto en .NET: ¿cuándo separar csproj?

> Documento vivo. Marco de pensamiento para decidir cuándo un `.csproj` extra aporta
> valor real y cuándo es sobreingeniería.

---

## 1. La tensión

En .NET, el `.csproj` es la unidad de compilación, referencia y empaquetado. Un
proyecto nuevo parece barato — "es solo un archivo más" — pero **no lo es**:
cada csproj añade fricción (referencias, `public` vs `internal`, wiring de DI,
restore más lento, riesgo de ciclos).

Al mismo tiempo, las carpetas dentro de un único proyecto **no imponen nada al
compilador**: si alguien escribe `using Microsoft.EntityFrameworkCore` en una
clase de dominio, compila. La disciplina es puramente humana.

La duda recurrente es entonces:

> "¿Debería separar esto en otro proyecto, o me basta con una carpeta?"

Y la trampa típica es responder con plantillas importadas ("Clean Architecture
son cuatro proyectos, así que hago cuatro") en vez de con criterio propio.

Este documento construye ese criterio.

---

## 2. El principio rector

> **Un `.csproj` existe solo si resuelve un problema que una carpeta no puede
> resolver.**

Si puedes explicar la estructura del código igual de bien con carpetas, no
necesitas otro proyecto. Si al quitar el csproj algo **se rompe** o **pierde
una garantía verificable**, la separación está justificada.

Este principio es la navaja de Occam aplicada al layout de soluciones .NET.

---

## 3. Marco de decisión

Cuando dudes si separar, recorre estas preguntas en orden. La primera que
conteste "sí" justifica la separación. Si ninguna contesta "sí", **no separes**.

### Pregunta 1 — ¿Hay un segundo ejecutable que necesita compartir código?

Es la razón más común y la más limpia. Si tu sistema tiene dos o más cosas que
se arrancan por separado (WebApi + Worker, WebApi + Console, Desktop + Mobile)
y comparten lógica, **esa lógica compartida tiene que vivir en una class
library**. No hay alternativa: no puedes referenciar un `.exe` desde otro
`.exe`.

La librería compartida nace con una frase justificativa en una línea:

> *"`Acme.Contracts` existe porque el WebApi y el Worker necesitan los mismos
> DTOs de mensajes."*

Si no sabes escribir esa frase, la librería no debería existir todavía.

**Regla del ejecutable:** cuenta los ejecutables. Ese número te da la cota
inferior de proyectos. Todo lo demás (class libraries) debe justificarse contra
esos ejecutables, no contra sí mismo.

### Pregunta 2 — ¿Quieres que el compilador impida una dependencia concreta?

Esta es la razón más infravalorada. Ejemplo canónico:

> *"Quiero que sea **imposible** escribir `using Microsoft.AspNetCore` dentro
> del dominio."*

Dentro de un único proyecto no puedes garantizarlo: dependes de code review,
analyzers, o buena fe. Con un proyecto `Domain` separado que **no referencia**
ASP.NET, el error no compila. La arquitectura deja de depender de la disciplina
del equipo y pasa a depender del compilador.

Esto es valioso cuando:

- La regla es **crítica** (contaminar el dominio con framework te cuesta caro
  más adelante).
- El equipo es **mixto** o **rota** (no puedes confiar en que todo el mundo
  conozca la convención).
- La regla es **fácil de violar sin darte cuenta** (un auto-import de IDE
  basta).

Atención al abuso: la tentación es separar *todas* las fronteras potenciales
("Domain / Application / Infrastructure / Api" = 4 csproj) cuando en realidad
solo hay **una** regla que merece verificación del compilador (normalmente:
"nada de framework en el dominio"). En ese caso bastan **dos** proyectos:
`Domain` puro + `Api` con todo lo demás. Separar las otras tres fronteras es
ceremonia.

### Pregunta 3 — ¿Necesitas una frontera real de visibilidad con `internal`?

Dentro de un proyecto, `internal` equivale a "público para todo el proyecto".
Si tu proyecto tiene 200 clases y quieres que solo 10 sean visibles desde el
exterior, `internal` dentro del mismo csproj no te ayuda — cualquier carpeta
hermana puede usarlas.

Separar en dos proyectos convierte `internal` en una frontera real: lo que no
marques como `public` es invisible desde fuera. Útil cuando estás diseñando
una **API interna estable** dentro de un sistema grande, o cuando quieres
encapsular un módulo con fachada mínima.

En sistemas pequeños (<100 clases, un solo ejecutable) no aplica: la disciplina
de mantener pocas clases `public` es suficiente.

### Pregunta 4 — ¿Los tiempos de compilación incremental duelen de verdad?

MSBuild recompila a nivel de proyecto. Tocar un archivo en un proyecto de 50
clases recompila esas 50 clases en <1s — irrelevante. Tocar un archivo en un
proyecto de 5.000 clases recompila todo — relevante.

Esta razón **solo aplica** cuando ya tienes un proyecto grande y medible que
duele. Nunca es razón para separar *a priori*. Si hoy compila en 2 segundos,
no separes por esto.

---

## 4. Razones que NO justifican separar

Son mitos o errores de categoría. Si tu única razón para crear un csproj nuevo
es una de estas, **no lo crees**.

- **"Para que se vea más ordenado."** → Las carpetas ordenan igual de bien.
  Un csproj no es una herramienta de navegación.
- **"Porque Clean Architecture tiene cuatro capas."** → Clean Architecture es
  un conjunto de reglas de dependencia, no un mandato de cuatro csproj. Las
  reglas se pueden expresar con un proyecto y disciplina, o con dos proyectos
  si quieres verificación del compilador.
- **"Para testear mejor."** → El proyecto de tests separado es estándar (y
  obligatorio para xUnit/NUnit), pero no necesitas partir el código de
  producción para testearlo.
- **"Para preparar el futuro."** → Separar "por si acaso" casi nunca acierta
  con la frontera que luego necesitas, y el coste se paga desde el día uno.
  Fusionar y dividir más tarde es barato; arrastrar una separación mal hecha
  es caro.
- **"Para DI más limpia."** → DI funciona idéntico en uno o veinte proyectos.
  Si acaso, separar **empeora** el wiring (más `AddXxx()` extension methods).
- **"Para performance en runtime."** → Cero impacto. El JIT no sabe ni le
  importa de cuántos csproj vino el IL.

---

## 5. El coste real de separar

Ningún csproj extra es gratis. Antes de separar, asume que pagarás:

- **Fricción al mover código**: mover una clase entre capas implica editar
  dos csproj, arreglar `using`s, revisar que la visibilidad siga funcionando.
- **Explosión de `public`**: lo que era `internal` dentro de una capa debe
  volverse `public` para cruzar la frontera. Pierdes encapsulación *dentro*
  de la capa para ganar una frontera *entre* capas.
- **Riesgo de ciclos**: imposibles en un solo proyecto, fáciles de introducir
  al separar. Resolverlos obliga a refactorizar, a veces de forma sana, a
  veces dolorosa.
- **Restore y build más lentos**: más csproj = más evaluación de MSBuild, más
  resolución de paquetes, IDE más pesado.
- **DI wiring repetido**: típicamente cada proyecto acaba exponiendo un
  `AddXxx()` de extensión, más ceremonia de registro.

Estos costes son pequeños individualmente pero se acumulan. Una solución con
ocho csproj innecesarios es medible peor que una con dos bien pensados.

---

## 6. Heurística operativa

Aplicando todo lo anterior, el flujo que sigo es:

1. **Empieza con dos proyectos:** el ejecutable (`MyApp`) y sus tests
   (`MyApp.Tests`). Siempre. Sin excepciones.
2. **Usa carpetas para estructura** dentro del ejecutable (`Domain/`,
   `UseCases/`, `Endpoints/`, `Repositories/`…). La disciplina de mantener el
   dominio limpio se aplica por convención y code review.
3. **Separa en más proyectos solo cuando alguna de las preguntas del marco
   conteste "sí" con una frase justificativa concreta.** Escribe esa frase en
   un comentario del csproj o en este documento. Si no sabes escribirla,
   espera.
4. **Prefiere una separación mínima viable.** Si necesitas aislar el dominio,
   separa `Domain` — no separes además `Application` e `Infrastructure` a
   menos que tengan su propia justificación.
5. **Fusionar es barato, dividir mal es caro.** Cuando dudes, posponer la
   separación es la decisión conservadora correcta.

---

## 7. Aplicado a este kata

`corporate-hotel-booking-atdd-ai` tiene hoy:

```
src/CorporateHotelBooking.Api/        ← un único ejecutable (WebApi)
tests/CorporateHotelBooking.Tests/    ← tests del anterior
```

Pasando por el marco:

- **Pregunta 1 (segundo ejecutable):** No. Solo hay una Web API.
- **Pregunta 2 (regla del compilador):** No por ahora. El dominio es pequeño,
  el equipo es una persona, la disciplina de no meter ASP.NET en `Domain/` es
  trivial de mantener con revisión.
- **Pregunta 3 (visibilidad `internal`):** No. El proyecto tiene pocas clases
  y no hay módulos internos que encapsular.
- **Pregunta 4 (tiempos de compilación):** No. Compila en <1s.

**Conclusión:** dos proyectos es lo correcto. Separar en más sería ceremonia.

Señales que *cambiarían* esta decisión en el futuro:

- Aparece un Worker Service que consume el mismo dominio → justificaría
  extraer `Domain` (y posiblemente `Application`) a class libraries.
- El dominio crece y empiezo a sentir que "se me podría colar un `using
  Microsoft.AspNetCore`" sin darme cuenta → justificaría extraer `Domain`
  puro aunque siga habiendo un solo ejecutable.
- El proyecto crece lo suficiente como para que los builds incrementales
  molesten → improbable en un kata.

---

## 8. Resumen en una frase

> **Ejecutables primero, class libraries solo por necesidad demostrada.**
> Carpetas para estructura; csproj solo cuando el compilador deba imponer
> algo que una carpeta no puede.
