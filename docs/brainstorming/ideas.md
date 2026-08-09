# Ideas — running scratchpad

Informal back-and-forth. Newest at the top of each section. When something is settled, move it to the
Decisions Log and mark it here as **Decided → F#/D#**.

## Open questions (need a call before/while building)
- **Product name.** "HSEEP Exercise Planner" is a working title; FEMA's own tool is "Exercise Builder"
  (avoid clashing). Ideas: _(add candidates here)_.
- **First document for the P1 generation spike.** Leaning **SitMan** (simplest, discussion-based/TTX) to
  prove "enter once, generate all" end-to-end before building UI.
- **Template sourcing.** Plan is to fill FEMA's official `.docx` templates from PrepToolkit — confirm
  that's the approach, and where we keep a versioned copy of the templates in-repo.
- **PDF export.** How to produce read-only PDFs — convert the generated `.docx`, or render separately?
  (Faithful `.docx`→PDF usually needs Word/LibreOffice; may make PDF a "nice to have.")

## Feature ideas (unsorted, not committed)
- Objective→core-capability picker seeded from the 32 core capabilities, with coverage warnings.
- MSEL timeline builder with drag-to-time injects, each linked to an objective/critical task.
- Reusable libraries: clone a past exercise; objective/inject template library; scenario starter kits.
- Consistency/validation checks (missing FOUO markings, objective with no EEG, inject with no expected action).
- Core-capability coverage dashboard across a program's exercises (which capabilities exercised recently).

## Parked / maybe-later
- AI assist (draft scenario narrative, suggest SMART wording, propose injects) — deferred (F8 keeps v1
  focused; incumbents like Opsbook do this).
- Live inject delivery / conduct-phase simulation — out of scope for v1 (F8).
- Multi-user / cloud collaboration — deferred.

## Decided (graduated to the Decisions Log)
- Standalone project, not part of FieldCommand → **F2**
- Stack C#/.NET + Avalonia + Open XML → **F3**
- "Enter once, generate all," single source of truth → **F4**
- Fill official templates, don't recreate layouts → **F5**
- License undecided / all rights reserved for now → **F1**
