# HSEEP Exercise Planner — Decisions Log

A running record of significant design and engineering decisions: what was decided, and **why**.
Newest entries at the bottom of each section. Log started 2026-08-08.

---

## Foundational decisions

### F1 — License: UNDECIDED (all rights reserved for now)
The final license is deliberately deferred. The repository is **private** and nothing has been
distributed, so no open-source grant exists yet — every option remains open: open-source (e.g. GPLv3),
commercial/proprietary, or dual-license. **Why:** Jim has not decided whether to charge for the program.
It is easy to *open* a closed project later, but you cannot revoke an open-source license from copies
already released. So we hold at "all rights reserved" until the business model is decided. Practical
notes for later: as the copyright owner Jim is never bound by his own license and can always relicense
future versions or dual-license; GPL permits charging but lets buyers redistribute (dual-licensing is
the usual way to monetize an open core); to preserve relicensing freedom, keep sole authorship or use a
contributor agreement before accepting outside contributions.

### F2 — Standalone project, not part of FieldCommand IMS
Built as its own repo/product. **Why:** it targets a different job (HSEEP exercise authoring) and a
different audience than FieldCommand's ICS/NIMS incident management. Natural adjacency exists (exercises
use ICS structures), so the data model is kept clean enough to integrate later if desired — but the two
stay decoupled.

### F3 — Tech stack: C#/.NET + Avalonia, Open XML for documents
Desktop app in C#/.NET + Avalonia with **DocumentFormat.OpenXml** for `.docx` generation,
`System.Text.Json` for persistence, and **CommunityToolkit.Mvvm** for MVVM. **Why:** matches Jim's
existing wheelhouse (Activation Planner / APRS Command), is cross-platform, and is well-suited to a
document-generation desktop tool. (Note: CommunityToolkit.Mvvm here, unlike APRS Command's hand-rolled
MVVM — chosen for speed since there is no Raspberry-Pi constraint.)

### F4 — Product thesis: "enter once, generate all" with a single source of truth
One shared data model holds the exercise; every HSEEP document is a generated *view* of it. No field is
stored twice. **Why:** the #1 pain point in HSEEP planning is re-typing/re-syncing the same facts across
five+ Word documents; a single source of truth eliminates it.

### F5 — Generate by filling FEMA's official templates (not recreating layouts)
Documents are produced by placeholder/content-control replacement in FEMA's official `.docx` templates,
not by hand-building the layout in code. **Why:** keeps output doctrine-faithful and makes tracking a
FEMA template revision cheap (swap the template, remap placeholders) rather than a rewrite.

### F6 — Layered `.csproj` architecture, compiler-enforced
Separate projects Domain → DocGen → Services → UI, boundaries enforced by `ProjectReference`. **Why:**
model, document generation, business logic, and UI evolve independently; physical separation prevents
coupling and keeps DocGen testable with fixtures.

### F7 — Offline-first, no telemetry
No account, backend, or telemetry; an exercise is a local file the planner owns. **Why:** the target
users (small jurisdictions, hospitals, schools, volunteer orgs) need something that just works on their
own machine, and exercise material can be sensitive (FOUO).

### F8 — v1 scope boundary: authoring/evaluation, not conduct
v1 covers design/authoring, evaluation, and improvement planning. Conduct-phase inject delivery and
simulation are explicitly out of scope. **Why:** incumbents (Avalanche TTX, SimulationDeck,
ResponseReady) already serve conduct well; our differentiator is affordable "author once, generate all,"
not out-featuring them on simulation.

---

## Build decisions
*(none yet — application code not started; project is at the planning stage)*
