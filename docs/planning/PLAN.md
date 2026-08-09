# Exercise Planner — Project Plan & Architecture (draft)

> Working title: **Exercise Planner** (rename freely). New **standalone** project.
> Companion research: [`../reference/HSEEP_Research_and_Requirements.pdf`](../reference/HSEEP_Research_and_Requirements.pdf).
> This is a proposal for your review — the stack is the top open decision (see §9).

## 1. What it is
A desktop authoring tool that makes FEMA **HSEEP** exercise planning fast and consistent by
storing all exercise information **once** and **generating** every required HSEEP document from it.

**Product thesis — "enter once, generate all."** The same facts (name, dates, scope, objectives,
core capabilities, orgs, roster, scenario, injects) appear across the SitMan, ExPlan, C/E Handbook,
MSEL, and AAR/IP. Today planners re-type and re-sync them by hand across five Word files. We store them
in one data model and project them into every document. One edit updates every document.

**Who it's for:** the underserved middle — solo planners and small orgs (jurisdictions, hospitals,
school districts, volunteer/EMCOMM/ARES, private sector) priced out of enterprise suites and frustrated
by FEMA's free-but-gated Exercise Builder.

## 2. Scope

### v1.0 — the core (this is what we build first)
- **One shared exercise data model**, entered once (see §5).
- **Document generation** into the official HSEEP Word formats for: **SitMan, ExPlan, C/E Handbook,
  MSEL, AAR/IP**. One edit repopulates every document.
- **Objective → Core Capability mapping**: picker seeded from the 32 core capabilities; SMART-objective
  structure; coverage warnings (objective with no capability; capability never exercised by any inject).
- Save/open exercise files locally; export generated docs to `.docx` (and PDF for read-only).

### Fast follow (v1.1–v1.2)
- **MSEL timeline builder** — visual inject sequencing, each inject linked to an objective/capability.
- **AAR → Improvement Plan corrective-action tracker** — findings → actions with owner + due date,
  persisted across exercises (the lifecycle piece cheap tools handle worst).
- **Roster + participant-feedback capture** reused for sign-in, C/E assignment, and feedback forms.

### Deferred / out of scope for now
- Live inject delivery during conduct (email/SMS/simulated media) — incumbents already do this well.
- AI drafting of scenarios/objectives/injects.
- Multi-user/cloud collaboration and program-level analytics dashboards.
- Running the exercise (this is a **planning/authoring + evaluation** tool, not a conduct platform).

## 3. Design principles
- **Doctrine-faithful, template-driven.** Generate by **filling FEMA's official `.docx` templates**
  (placeholder/content-control replacement), not by recreating their layout from scratch — this keeps
  output matching FEMA formatting and makes it cheap to track template revisions.
- **Single source of truth.** No field is stored twice; documents are *views* of the model.
- **Offline-first, local files.** An exercise is a file the planner owns; no account required.
- **Sensitivity-aware.** Support FOUO/handling markings on scenario, MSEL, and AAR/IP outputs.
- **Plain-language UI** with inline help (consistent with your other projects' standard).

## 4. Proposed architecture (layered, compiler-enforced)
Mirrors your Activation Planner / FieldCommand layering so concerns don't bleed:

- **L1 Domain** — pure model types (records) + validation. No I/O, no UI. (§5)
- **L2 Templating/DocGen** — takes a domain `Exercise` + an official template, produces a `.docx`
  (and PDF). Knows Open XML, nothing about the UI. All template access behind an interface for testing.
- **L3 Services** — peer services over the domain: `ExerciseStore` (persist/load), `CoreCapabilityCatalog`
  (seeded 32 capabilities/targets/critical tasks), `DocumentService` (orchestrates generation),
  `ValidationService` (SMART + coverage checks), `ImprovementService` (corrective-action tracking).
- **L4 UI** — the authoring app (forms for metadata/objectives/scenario/MSEL; "Generate documents" screen).

## 5. The shared data model (heart of the product)
```
Exercise
  ├─ metadata: name, type(Seminar/Workshop/TTX/Game/Drill/FE/FSE), dates, location,
  │            sponsor, scope, mission areas, sensitivity/handling
  ├─ Objectives[]        (SMART text; each → CoreCapability[])
  ├─ CoreCapabilities[]  → CapabilityTargets[] → CriticalTasks[]
  ├─ Organizations[]     (participating orgs; extent of play)
  ├─ Participants[]      (roster; role: player/controller/evaluator/facilitator/observer/actor/simulator)
  ├─ Scenario           (background narrative; modules[] for discussion-based)
  ├─ Injects[] (MSEL)    (time, sender, recipient/role, message, expected action,
  │                       responsible controller, → Objective/CriticalTask, notes)
  ├─ EEGs[]              (per Objective → Capability → Target → CriticalTask; observation/rating)
  ├─ Findings[]          (from evaluation → strength or area-for-improvement, → Objective/Capability)
  └─ CorrectiveActions[] (from Findings; owner, due date, status)  ← persists across exercises
```
Every generated document is a projection of this graph. Example mappings:
- **SitMan** = metadata + objectives/capabilities + scenario modules + discussion questions (from critical tasks).
- **ExPlan** = metadata + roles + rules/safety/logistics/comms + schedule (scenario detail omitted).
- **C/E Handbook** = assignments + full scenario + safety plan + comms + evaluation instructions.
- **MSEL** = injects[] sorted by time.
- **AAR/IP** = findings[] per capability + corrective actions[].

## 6. Seed data we need to bundle
- The **32 Core Capabilities** across the 5 mission areas (Prevention, Protection, Mitigation, Response,
  Recovery) — a static JSON catalog.
- The **official HSEEP `.docx` templates** as generation templates (from PrepToolkit), with placeholders mapped.
- A starter **inject/objective library** (optional, for reuse) — later.

## 7. Phased build plan
1. **P0 – Skeleton:** project scaffold, domain model, JSON persistence, core-capability catalog seed, unit tests.
2. **P1 – DocGen spike:** prove template-fill for ONE document end-to-end (SitMan) from a sample Exercise.
   *Validate the whole thesis before building UI.*
3. **P2 – Generate the full set:** ExPlan, C/E Handbook, MSEL, AAR/IP.
4. **P3 – Authoring UI:** metadata/objectives/orgs/scenario forms; objective→capability picker; "Generate" screen.
5. **P4 – Validation:** SMART + coverage warnings.
6. **P5 – Fast follow:** MSEL timeline builder; AAR→IP corrective-action tracker; roster/feedback.

## 8. Key risks & mitigations
- **FEMA template drift** — templates get revised. Mitigate with the template-fill approach + a versioned
  template folder; a doc noting which HSEEP template version each generator targets.
- **Sensitivity/FOUO** — bake handling markings into generation and export; never auto-publish anything.
- **Scope creep toward conduct/simulation** — explicitly out of scope; don't chase enterprise suites there.
- **Doctrine accuracy** — validate generated content against the live PrepToolkit templates before release.

## 9. Decisions
1. **Tech stack — DECIDED: C# / .NET + Avalonia desktop.** `.docx` generation via
   **DocumentFormat.OpenXml** (Open XML SDK); persistence via `System.Text.Json`; MVVM via
   **CommunityToolkit.Mvvm** — consistent with Activation Planner / APRS-Command. (Target the current
   .NET LTS + Avalonia at build time.)

### Still open (pick when we start building)
2. **Name.** "Exercise Planner" is a placeholder; FEMA's tool is "Exercise Builder" (avoid clashing).
3. **First document for the P1 spike** — recommend **SitMan** (simplest, discussion-based/TTX).
4. **Template sourcing** — plan is to fill the official `.docx` templates from PrepToolkit; confirm that's fine.

## 9a. Solution structure (when we build — mirrors your layered .NET projects)
Separate `.csproj` per layer, boundaries enforced by `ProjectReference`:
- `ExercisePlanner.Domain` (+ `.Tests`) — model records + validation, no I/O
- `ExercisePlanner.DocGen` (+ `.Tests`) — Open XML template-fill → `.docx`/PDF (behind an interface)
- `ExercisePlanner.Services` (+ `.Tests`) — store, capability catalog, doc orchestration, validation, improvement tracking
- `ExercisePlanner.UI` — Avalonia app (CommunityToolkit.Mvvm)
Unit tests required for: doc-generation field mapping, SMART/coverage validation, persistence round-trip,
and the corrective-action tracker.

## 10. What NOT to do
- Don't recreate FEMA document layouts by hand — fill their templates.
- Don't store any field in more than one place.
- Don't build conduct-phase simulation or inject delivery in v1.
- Don't require an account or network for core authoring.
