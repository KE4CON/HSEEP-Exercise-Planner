# HSEEP Exercise Planner — Project Context

## Project Identity
Name: HSEEP Exercise Planner (working title — may be renamed)
Author: Jim, KE4CON
Language: C# (.NET, current LTS)
UI Framework: Avalonia (cross-platform — Windows, macOS, Linux)
Purpose: A desktop tool that makes FEMA **HSEEP** exercise planning fast and consistent. The operator
enters the exercise information **once**, and the app **generates every required HSEEP document** from
that single source — instead of re-typing and re-syncing the same facts across five or more Word files.

**Product thesis — "enter once, generate all."** The exercise name, dates, scope, objectives, core
capabilities, participating organizations, scenario, and injects all repeat across the SitMan, ExPlan,
C/E Handbook, MSEL, and AAR/IP. We store them in one data model and project them into every document.
One edit repopulates every document.

## KE4CON Engineering Standard (applies to this project)
This project follows the **KE4CON Engineering Standard** — the copy in `standards/` (version in
`standards/VERSION`; source: github.com/KE4CON/Engineering-Standards). It is part of these
instructions; the rules in it apply to every change here. Do not edit files in `standards/` — update the
standard upstream and re-sync with its `scripts/sync_standard.py`.

@standards/ESSENTIALS.md

The full documents are in the same folder — read the relevant one when the task calls for it (they are
deliberately NOT imported, to keep every session's context small): `standards/PRINCIPLES.md` (the why
behind each rule), `standards/QA.md` (gates and the M0–M12 audit methods — read before any audit),
`standards/AUDIT-TRAIL.md` (record formats), `standards/WORKFLOW.md`, `standards/DOCUMENTATION.md`
(read before writing any guide), `standards/DISTRIBUTION.md` (signing and releases),
`standards/STACK-DOTNET.md` (.NET projects only).

Where this project's CLAUDE.md is stricter than the standard, this file wins. Where it is looser, the
standard wins. Project-specific records live below: scope decision, layers, phases, Verified/Unverified
lists, decision records, packages.

Audit trail for this project: `docs/CHANGELOG.md` (changes) and `docs/internal/audit/FINDINGS.md`
(audits, test sessions, and their findings).

## Related Programs — Do Not Merge
- **FieldCommand IMS** — separate incident-management platform (ICS/NIMS, Raspberry Pi). Natural
  adjacency (exercises are run using ICS structures), but this is its own product. No shared code.
- **Activation Planner / IcomRigControl / APRS Command** — Jim's other C#/Avalonia projects. Shared tech
  stack and architecture *pattern* only; no shared code.
- Scope here is **HSEEP exercise design/authoring, evaluation, and improvement planning** — not running
  the exercise (no conduct-phase simulation/inject delivery in v1) and not incident management.

## Architecture Layers (separate `.csproj`; boundaries compiler-enforced by `ProjectReference`)
Never mix concerns across layers.

- **L1 Domain** (`ExercisePlanner.Domain`) — pure model types (records) + validation. No I/O, no UI.
- **L2 DocGen** (`ExercisePlanner.DocGen`) — takes a domain `Exercise` + an official HSEEP template and
  produces a `.docx` (and PDF). Knows Open XML; nothing about the UI. All template/file access behind an
  interface so it can be tested with fixtures.
- **L3 Services** (`ExercisePlanner.Services`) — peer services over the domain: `ExerciseStore`
  (persist/load), `CoreCapabilityCatalog` (the seeded 32 capabilities/targets/critical tasks),
  `DocumentService` (orchestrates generation), `ValidationService` (SMART + coverage checks),
  `ImprovementService` (corrective-action tracking). Consume Domain (+ DocGen) only.
- **L4 UI** (`ExercisePlanner.UI`) — Avalonia views/viewmodels. Consume Services + Domain only.

## Solution Structure
Separate `.csproj` per layer, each with a `.Tests` project except the UI:
- `ExercisePlanner.Domain` (+ `.Tests`)
- `ExercisePlanner.DocGen` (+ `.Tests`)
- `ExercisePlanner.Services` (+ `.Tests`)
- `ExercisePlanner.UI`

## Coding Standards
- C# 12 features; target the current .NET LTS.
- Nullable reference types enabled everywhere.
- `async/await` for all I/O (file, document generation); `CancellationToken` through async paths.
- **Records** for immutable domain data (`Exercise`, `Objective`, `CoreCapability`, `Inject`, `Finding`, …).
- MVVM via **CommunityToolkit.Mvvm** (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) — not ReactiveUI.
- No magic numbers — HSEEP field names, template placeholder keys, and core-capability IDs live in
  dedicated constants/catalog files, not scattered string literals.
- Do not swallow exceptions silently.

## Approved NuGet Packages (list here before adding)
- **Avalonia 12.1.4** (UI) + `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter` — moved from 11.3.7
  on 2026-12-13 (owner's decision), the same version as SDS Studio. Avalonia 12 rules apply (standards/STACK-DOTNET.md):
  no `CheckBox` — a `ToggleButton` with the three style selectors and its own text converter. `Avalonia.Diagnostics`
  was dropped (no 12.x release; it was not used in code).
- **CommunityToolkit.Mvvm** (UI MVVM)
- **DocumentFormat.OpenXml** (DocGen — `.docx` generation by filling official HSEEP templates)
- **xUnit** + `xunit.runner.visualstudio` + `Microsoft.NET.Test.Sdk` (test projects only)
- Persistence uses framework **`System.Text.Json`** — no package needed.
- PDF export approach is TBD (candidates: convert generated `.docx`, or a separate renderer) — decide before adding a PDF package.

## Key Domain Rules (HSEEP)
- **Single source of truth.** No field is stored twice; every document is a *view* of the shared model.
  Changing a shared field must update all generated documents.
- **Template-fill, not recreate.** Generate documents by filling FEMA's official `.docx` templates
  (placeholder/content-control replacement), so output stays doctrine-faithful and tracking a FEMA
  template revision is cheap. Do NOT hand-recreate FEMA document layouts.
- **Mapping chain.** Program Priorities → Objectives → Core Capabilities → Capability Targets →
  Critical Tasks. Critical tasks drive the EEGs and the MSEL.
- **SMART objectives** (Specific, Measurable, Achievable, Relevant, Time-bound); each objective maps to
  one or more of the 32 Core Capabilities. Surface coverage warnings (objective with no capability;
  capability never exercised by any inject).
- **Document set depends on exercise type** (discussion-based vs operations-based) — generate only the
  documents that type requires (see the research PDF's matrix).
- **Sensitivity-aware.** Support FOUO/handling markings on scenario, MSEL, and AAR/IP outputs; never
  auto-publish or transmit anything.
- **AAR → Improvement Plan.** Findings become corrective actions with owner + due date, and those
  **persist across exercises** so they can be tracked to closure.

## Feature Priorities (build in this order)
- **P0 – Skeleton:** solution scaffold, Domain model, `System.Text.Json` persistence, core-capability catalog seed, unit tests.
- **P1 – DocGen spike:** prove template-fill for ONE document end-to-end (**SitMan**) from a sample exercise. Validate the whole thesis before building UI.
- **P2 – Full document set:** ExPlan, C/E Handbook, MSEL, AAR/IP.
- **P3 – Authoring UI:** metadata/objectives/orgs/scenario forms; objective→capability picker; "Generate" screen.
- **P4 – Validation:** SMART + coverage warnings.
- **P5 – Fast follow:** MSEL timeline builder; AAR→IP corrective-action tracker; roster/feedback capture.

## Security & Privacy Posture (by design)
- **Offline-first, local files.** An exercise is a file the planner owns; no account, no backend, no telemetry.
- Network access only if a future feature explicitly needs it and the user turns it on.
- See `SECURITY.md` and `PRIVACY.md`.

## Testing (required)
- Document-generation field mapping (template placeholder → model value), per document type.
- SMART + coverage validation logic.
- Persistence round-trip (save → load → equal).
- The AAR → corrective-action tracker (lifecycle/status transitions).

## What NOT to Do
- Do not store any field in more than one place.
- Do not hand-recreate FEMA document layouts — fill their official templates.
- Do not build conduct-phase simulation or live inject delivery in v1 (incumbents already do this).
- Do not require an account or network for core authoring.
- Do not add a NuGet package without listing it above first.
- Do not put DocGen (Open XML) logic in ViewModels/Services; do not put UI code in Domain/DocGen.

## Version Scope
**v1.0** = the "enter once, generate all" core: shared data model + generation of SitMan, ExPlan, C/E
Handbook, MSEL, AAR/IP; objective→core-capability mapping with SMART/coverage checks.
**Fast follow:** MSEL timeline builder; AAR→IP corrective-action tracker; roster/feedback.
**Deferred:** conduct-phase inject delivery/simulation; AI drafting; multi-user/cloud; program analytics.

## License status
**Undecided — currently "all rights reserved"** (see `LICENSE`). The repo is private and nothing has been
distributed, so all options remain open (open-source, commercial, or dual-license). Do not add an
open-source license or invite outside contributions until Jim decides. See Decisions Log entry F1.

## Working process — ideas vs. decisions
- **Brainstorming/back-and-forth ideas** go in `docs/brainstorming/` (`ideas.md` or a dated topic file) —
  informal, not commitments.
- **When a decision is made**, record it in `HSEEP-Exercise-Planner_Decisions_Log.md` as a numbered entry
  (what + why), and mark the idea **Decided → F#/D#** in brainstorming. Keep brainstorming about *open*
  thinking; the Decisions Log is the formal record.

## Reference
- Plan/architecture: `docs/planning/PLAN.md`
- Brainstorming (open ideas): `docs/brainstorming/`
- Research this is based on: `docs/reference/HSEEP_Research_and_Requirements.pdf`
- Decisions Log: `HSEEP-Exercise-Planner_Decisions_Log.md`
- Doctrine: FEMA HSEEP 2020 (fema.gov) + FEMA PrepToolkit template library (preptoolkit.fema.gov/web/hseep-resources).
  Not affiliated with or endorsed by FEMA.

---

## Documentation & Installer Standards

These apply to **every** user-facing document (installation guide, user manual, programming guide, README) and **every** installer / setup script in this repo. Locked house standards.

### Audience & voice
- Assume a **lazy, non-technical reader**: does the least effort, won't read ahead, copy-pastes literally.
- **Plain, simple, layman's language**; short sentences. Detailed but easy to follow.
- **Spell out every step and click**; name the exact button/menu/field label. Say **what the reader will see** after each action.
- **Front-load a short "In a nutshell" / "Quick version" summary** at the top of each document and each chapter, so a skimmer still succeeds.
- **Define every acronym in full on first use** — e.g. "Application Programming Interface (API)" — then use the short form.
- **Never use a placeholder a reader might type literally** (e.g. `SERVER-IP`). Tell them to substitute their real value and give a concrete example.
- **Anticipate common errors** and say exactly what to do about each.
- **Length is not a concern — thoroughness is.** Never trade completeness for brevity.
- **American English spelling** (color, center, meters).

### User manuals — depth standard (the APRS-Command User Manual is the benchmark)
- Roughly **1,500–1,800 words and ~33 content blocks per chapter**.
- **Name every UI element exactly**; **tabulate every field / column / option** with a plain-language "what it means".
- Use sub-sections for variations/edge cases; **end every feature chapter with a Troubleshooting section** (symptom → fix).
- Include dedicated **reference chapters**: Troubleshooting & FAQ, Glossary, Keyboard Shortcuts, Menu/Navigation Reference (and Licenses & Credits where relevant).
- **Ground every step in the real application UI / source** — read the actual screens; never guess a label.

### Installation guides — standard (the OpenTrack Installation Guide is the model)
- Lead with a short **"In a nutshell"** summary of the whole install (download → run → answer prompts → done).
- **Spell out every click**, name exact buttons/menus, and say **what the reader will see** after each step.
- **Automate first:** the primary path is a **one-command setup script** with **interactive prompts** (Enter accepts each default); keep by-hand steps only as a clearly-marked fallback.
- Never use a literal placeholder (e.g. `SERVER-IP`) in a step — tell the reader to use their real value with a concrete example (`http://192.168.1.50:5035`).
- Remove tricks that cause failures (e.g. "drag the folder into the window" instead of typing a path); use the real folder/file names.
- Cover **every operating system** the product supports (e.g. Windows and macOS), each spelled out.
- End with a **Troubleshooting** section (symptom → fix) and a backups / keeping-it-running note where relevant.

### Programming guides — standard (the APRS-Command / OpenTrack Programming Guide is the model)
- A developer / maintainer book that explains **how AND why** the code works — plain enough for a curious non-programmer to follow, deep enough for a maintainer.
- Every section answers **What it does → Why it was built this way → How it works**.
- **Define jargon inline** with a "Jargon, in plain words" callout; open each chapter with a "What This Is / What It Is For" and a one-sentence-version callout; close with "Why It Matters / Design Takeaways" and a **maintainer's rule** callout.
- **Ground every claim in the real source** — read the actual files and quote exact code excerpts; never invent class names, methods, or paths.
- Built on the same per-chapter-JSON pipeline (Markdown is the living source of truth). No screenshots — it is a code book.

### Installers / setup
- **Automate as much as possible**: a **one-command setup script** with **interactive prompts** whose defaults are accepted by pressing **Enter**. The fewer chances to fail installing, the better.

### House doc pipeline
- Navy + gold python-docx house style (`style.py`). **Markdown is the living source of truth**; the styled `.docx` / PDF is generated from **per-chapter JSON** (`chapters/*.json` + a `build.py`) — the same pipeline as the APRS-Command manual and the OpenTrack guides.
- Each project ships three core documents: **Installation Guide, User Manual, Programming Guide.**
