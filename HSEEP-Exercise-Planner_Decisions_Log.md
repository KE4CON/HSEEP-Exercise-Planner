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

### F9 — Primary user: small volunteer/agency planner
v1 is built for Jim's ESV RACES/ARES group and served agency (McHenry County EMA), designed to
generalize to other small orgs (jurisdictions, hospitals, schools, volunteer groups). **Why:** that's the
underserved middle market and Jim's real need; it keeps scope grounded in a concrete first user.

### F10 — North star: simplicity / never-overwhelmed (beats feature count)
The overriding design goal is that the tool never makes the user feel lost or overwhelmed. When
simplicity conflicts with adding a feature, **simplicity wins**. **Why:** Jim's own HSEEP form-filling
experience became overwhelming; removing that feeling is the product's reason to exist. The three pains —
repetition, not knowing what each field wants, and blank-page paralysis — were all felt, and each maps to
a pillar (enter-once / teach-as-you-go / guided-flow-with-examples).

### F11 — Teaches HSEEP as you go; no prior training required (core differentiator)
The app must be usable by people who have taken no HSEEP classes and are brand new to exercise planning;
it teaches the process inline so a novice can produce a doctrine-correct exercise without a class. **Why:**
FEMA's Exercise Builder and enterprise tools assume you already know HSEEP; teaching-as-you-go is a real
differentiator and directly serves F10. Implies inline plain-language definitions, "why it matters,"
worked examples, a glossary, and doctrine guardrails (guide, don't gatekeep).

### F12 — All exercise types, built progressively
Support all seven exercise types (seminar → workshop → TTX → game → drill → FE → FSE), but build
progressively: prove one document/type end-to-end first, then expand. The tool's complexity **scales to
the chosen exercise type** (a seminar shows far fewer steps/documents than an FSE). **Why:** covering all
types serves the mission while progressive delivery + complexity-scaling keeps simple exercises simple
(serves F10).

### F13 — Exercise type is changeable at any time, without starting over
The user can change the exercise type after starting; the app keeps all compatible data and only
adds/hides the type-specific parts. Never force a restart because of an initial wrong choice. **Why:**
Jim explicitly does not want to redo everything over an error; it also lowers the stakes of the very
first decision (supports F10). Implication for the data model: type is a mutable attribute, and
type-specific data (e.g., MSEL/injects) is stored so it survives switching away and back where possible.

### F14 — Two guidance routes chosen on the first screen: Guided vs Express (switchable)
The very first screen lets the user pick a **route**, with a full plain-language description of each:
- **Guided** (default; for people new to exercise planning) — step-by-step, explains every part in plain
  language with examples, includes the "help me choose" type helper, hides HSEEP acronyms/jargon until
  later, extra reassurance.
- **Express** (for experienced planners) — compact screens, less explanation, HSEEP terms used directly,
  skips tutorials/the helper.

Both routes are the **same data model and produce the same documents** — the route only changes how much
guidance/explanation and how many small steps are shown (a presentation/verbosity layer, one code path).
The route is **switchable anytime** and work carries over (consistent with F13). **Why:** serves both the
brand-new volunteer (F10/F11) and the trained planner without building two apps; keeps the newcomer from
seeing intimidating jargon while letting experts move fast. Related: on the Guided route, introduce HSEEP
acronyms (SitMan, MSEL, EEG, etc.) only after the concept is understood — first screens use plain terms
("discussion guide," "event timeline," "evaluation sheets").

### F15 — Remember the route choice; ask newcomers once
The app remembers the chosen route and, on repeat launches, skips the route screen and uses the remembered
route. A newcomer is asked once; an experienced user who picked Express (and/or ticked "remember my
choice") never sees the screen again. The choice is always changeable in Settings, and a "start a new
exercise" action can still offer to switch. **No login or account is involved** — the preference is saved
in the local settings file on that computer (consistent with F7, offline-first). It is therefore
per-machine. **Why:** don't make repeat users re-answer a first-run question every time (F10), while still
guiding first-timers — and never introduce an account just to remember a preference.

### F16 — Third start path: "Start from an example or a past exercise" (clone/template)
Besides Guided and Express, offer starting from **a ready-made example or a copy of a past exercise** —
the fastest way to beat the blank page (copy one and change what's different). This is a *content*
starting point and is independent of the guidance route (it pre-fills the exercise, then you continue in
your Guided/Express preference). Ship a small library of ready-made examples so it's useful on a brand-new
install before the user has any past exercises. **Why:** blank-page paralysis was one of the three named
pains (F10); starting from a known-good example removes it entirely and teaches by example.

### F17 — Objectives via a fill-in-the-blank SMART builder (+ start-from-example)
Newcomers can't face a blank objective box. Guided path offers a **fill-in-the-blank builder** —
"By the end of the exercise, [who] will be able to [do what]. We'll know it worked because [measure]." —
which produces a well-formed SMART objective, plus a **"start from an example"** library of common
objectives to adapt. A **live SMART check** shows what's satisfied and nudges gently (guide, not gate).
Recommend **2–4 objectives**. **Why:** removes the blank-page pain (F10) and teaches good objective
writing by doing (F11). Express path can offer a plain text box with the SMART check as optional.

### F18 — The app SUGGESTS the core capability; user confirms (never hunt the 32)
After an objective is written, the app **suggests the matching core capability** (keyword/intent mapping)
in **plain language first**, with the formal HSEEP name secondary, and a "why this one?" explanation. The
user confirms or opens a **friendly picker grouped by mission area with plain descriptions** to change it.
Never present the cold list of 32 formal capability names as the primary interaction. **Why:** mapping
objectives→core-capabilities is the step newcomers find most intimidating; suggesting-then-confirming
makes it a one-click decision while still teaching what a core capability is (F10/F11). The underlying
32-capability catalog is seed data (see CLAUDE.md).

### F19 — Exercise "purpose" one-liner lives at the top of the Goals step
A single plain-language sentence ("what is this exercise about?") sits at the top of Step 3 (Goals), not in
Step 2 (Basics). It's optional, frames the objectives that follow, and seeds the intro/summary text on the
generated documents. **Why:** it belongs with the "what are we trying to do" thinking (objectives), keeps
Basics purely logistical (name/date/place/host), and gives the Goals page a gentle on-ramp before the
objective builder. Decided with Jim on 2026-08-09.

---

## Build decisions

### D1 — Target .NET 10 (current LTS), with shared settings in `Directory.Build.props`
The scaffold's `net8.0` was raised to **`net10.0`**, the current .NET LTS, and `TargetFramework`,
`LangVersion`, `Nullable`, and `ImplicitUsings` moved out of the seven `.csproj` files into a single
`Directory.Build.props`. **Why:** CLAUDE.md calls for the current LTS, and .NET 10 is it; centralising
the shared properties means the next framework bump is a one-line change instead of seven that can
drift apart. Each `.csproj` now carries only what makes it different — its references.

### D2 — Collections on domain records use `EquatableList<T>`, not `List<T>`
A small `EquatableList<T>` (a `List<T>` with structural equality) backs every collection on every
domain record. **Why:** C# records give value equality, but a `List<T>` member compares by
*reference*, so two exercises with identical content would compare unequal. That would silently break
the required save → load → equal persistence test and any future change-detection ("is this exercise
dirty?") built on record equality. Making the collections value-comparable keeps the whole model
genuinely value-typed, which is what "single source of truth" needs to be checkable.

### D3 — Exercise file format: versioned JSON envelope, `.hseep`, written atomically
A saved exercise is a JSON object `{ schemaVersion, exercise }` with the extension **`.hseep`**,
written indented, with **enums serialised as names rather than numbers**, and saved by writing a
sibling `.saving` temp file and moving it into place. **Why:** the schema version is what lets a
future release open today's files (and lets this one refuse a newer file with a clear message rather
than mis-reading it); enum *names* mean reordering an enum can never silently change the meaning of
a saved file; indentation keeps the file readable and diffable, which fits a tool whose premise is
that the planner owns their file (F7); the temp-file-then-move keeps an interrupted save from
destroying the work it was replacing. `.hseep` was confirmed with Jim on 2026-08-09 as the settled
extension, not a placeholder: it is short, unlikely to collide, and names the **doctrine** rather than
the product — so it survives a rename of the app (PLAN §9 item 2 is still open). It remains a single
constant, `ExerciseFileFormat.FileExtension`, if that ever changes.

### D4 — Only `Name` and `Type` are required on an `Exercise`; everything else is optional
Dates, location, scope, sponsor and every collection are optional in the model. Completeness is
reported by validation, never enforced by the type. **Why:** F10 — the guided route must never block
a newcomer on a field they have not thought about yet. A planner who knows only "we're doing a winter
storm tabletop" must be able to start, save, and come back. (This reverses the scaffold's `required`
start and end dates.)

### D5 — Domain validation covers structure and references only; judgement checks live in Services
`ExerciseValidator` checks required text, sane dates, and that every cross-reference resolves
(objective → capability, inject → objective/critical task/controller, corrective action → finding,
and so on). Whether an objective is genuinely SMART, or whether a capability is ever exercised by an
inject, is **not** here — those go to the services-layer validation service in P4. **Why:** the two
kinds differ in nature. A dangling reference is a fact: the model contradicts itself. "Is this SMART?"
is advice, and advice belongs where it can be tuned without touching the model. Issues carry a stable
code and a path (`Objectives[0].Statement`) so the UI can jump to the problem and tests never match
on message text.

### D6 — The 32 core capabilities ship as an embedded JSON resource; their ids are constants
The capability data (official name, plain-language name, description, mission areas) lives in
`ExercisePlanner.Services/Catalog/core-capabilities.json`, embedded in the assembly. The *ids* are
constants in `CoreCapabilityIds` in the Domain, and a test asserts the two sets match exactly in both
directions. **Why:** embedding makes the catalog available offline with no file path to get wrong and
nothing a user can delete (F7); keeping the ids as constants satisfies the no-scattered-string-literals
rule and gives compile-time-safe references for the F18 suggestion mapping; the integrity test is what
stops the two representations drifting apart. Each capability carries a plain-language name and
description alongside the formal one, because F18 requires the picker to lead with plain language.

### D7 — The document matrix is encoded from the research PDF, with one interpretation flagged
`HseepDocumentSet` encodes §7 of `docs/reference/HSEEP_Research_and_Requirements.pdf` — which document
each exercise type needs — as a four-state requirement (`Required`, `RequiredWhenComplex`, `Optional`,
`NotApplicable`), asserted row by row in tests. The "complex only" states are what made `IsComplex` a
field on `Exercise`. **Why:** generating only the documents a type actually requires is a stated domain
rule, and putting the matrix in one tested place (rather than in each generator) keeps it honest.
**One deliberate extension beyond the source, confirmed with Jim on 2026-08-09:** the research matrix
lists MSEL and EEGs as "Complex TTX" for discussion-based exercises; we treat a complex **Game** the
same way. **Why:** a game is scenario-driven exactly as a tabletop is, the SitMan row already groups
TTX and Game together, and EEGs feed the AAR/IP — which is required for *every* exercise type, so a
game that could never produce EEGs would have a required capstone document with no evaluation data
behind it. A seminar and a workshop stay `NotApplicable`: they have no injects to sequence. (The
research PDF's own closing caveat — confirm wording against the live PrepToolkit library before
shipping generated documents — still applies to the *templates*, not to this matrix.)

### D8 — Dropped `coverlet.collector` from the test projects
The `dotnet new xunit` template added `coverlet.collector`; it was removed, leaving xUnit +
`xunit.runner.visualstudio` + `Microsoft.NET.Test.Sdk`. **Why:** CLAUDE.md requires packages to be
listed as approved before being added, and coverage tooling arrived by template default rather than by
a decision. Easy to add back deliberately — it just needs to go on the approved list first.

### D9 — Template filling: exact literals, span-aware replacement, prompts left where we have nothing
FEMA's templates carry **no content controls and no form fields** — every fill-in point is ordinary
bracketed prose (`[Exercise Name]`). Four consequences, all decided together:

1. **Match on exact literals**, declared as constants in `SitManPlaceholders`. The template words the
   same idea differently in different places (`[Date]`, `[Insert Date]`, `[Month, Day, Year]`), and
   uses **both** `[Module name]` and `[Module Name]`, and both `[Provide suggested discussion
   questions]` and the same string with a full stop. Normalising case or punctuation would silently
   merge distinct fill points and leave three module headings and six question subheadings unfilled.
2. **Replace across runs, not within them.** Word stores some placeholders split into several `w:t`
   runs mid-word — 7 of 119 in the SitMan, including the sponsor name in the page header. Matching
   happens on the paragraph's joined text and the result is written back over exactly the runs the
   match covered, so surrounding formatting survives instead of the paragraph being flattened.
3. **Process headers and footers, not just the body.** The SitMan's footers carry the sponsor
   organization and the protective marking, so the whole package is walked.
4. **An unfilled field keeps FEMA's prompt text**, rather than becoming an empty string. The prompt
   tells the planner what belongs there, so a half-finished document stays a usable working draft —
   consistent with D4 (start before you know everything). The same applies to an unmarked exercise:
   `[PROTECTIVE MARKING, AS APPROPRIATE]` stays visible so going unmarked is a visible choice.

**Why this is tested in both directions:** two tests compare our declared constants against the real
committed template — every constant must exist in FEMA's file, and every placeholder in FEMA's file
must be declared. If a template revision rewords or adds a prompt, that fails loudly at build time
instead of quietly shipping a document with an unfilled field. Both tests earned their keep
immediately: they caught a placeholder-matching length limit that made FEMA's two longest prompts
invisible, and the `[Module Name]` / `[Functional Group]` capitalisation variants.

### D10 — DocGen declares what it needs from the catalog; it does not reach up for it
The SitMan needs core-capability *names*, but the seeded catalog lives in Services, which sits above
DocGen. Rather than invert the layering, DocGen declares `ICapabilityNameLookup` and the caller
supplies an implementation over the catalog. **Why:** it keeps the compiler-enforced boundary of F6
intact, and it is what makes `SitManGenerator` testable without dragging the whole services layer
into a DocGen test.

### D11 — Added `Exercise.ThreatOrHazard`, found by the template
The SitMan asks for the exercise's threat or hazard as a first-class overview field, and the domain
model had nowhere to put it. Added as an optional string. **Why:** this is exactly what P1 is for —
proving one document end to end surfaces gaps in the model before a UI is built on top of it. Being
optional and additive, it costs nothing at the file-format level (D3 schema version stays 1).

### D12 — Repeating regions are grown by cloning FEMA's own slots, not rebuilt
FEMA's templates hard-code a fixed number of slots — five objective rows, three module sections, four
functional-group bullets, five acronym rows. Substitution alone can only fill what is already there,
which is why a two-objective exercise was left showing three leftover `[Insert objective]` prompts.
Every repeating region now takes the template's **first slot as a prototype**, deep clones it once per
real item, and deletes the originals. **Why clone rather than build elements from scratch:** the clone
carries FEMA's styling, list numbering, and table borders with it, which is the entire reason we fill
their template instead of recreating it (F5). It also means a planner with *six* objectives gets six
rows, where the template only offered five.

Three details that were not obvious and are worth keeping:

- **A paragraph carrying a section break cannot be deleted with its block.** The break controls page
  layout for everything before it, so such paragraphs are excluded from block boundaries and have
  their text cleared instead. A test asserts the generated document has exactly as many section
  breaks as the untouched template.
- **Missing one wording of a repeated prompt corrupts block boundaries, not just one slot.** FEMA
  writes the question prompt three ways, and `[Provide suggested discussion questions.]` is *not* a
  substring of `[Provide suggested discussion questions]` — the full stop sits inside the bracket. An
  unrecognised paragraph belongs to no block, so it survives deletion and surfaces as a stray prompt
  after the real content.
- **The acronym appendix is de-duplicated against FEMA's own seeded rows.** The template already
  lists HSEEP, SitMan and TTX, so derived entries skip anything already present.

### D13 — Four more model concepts, all found by generating the document
Filling the rest of the SitMan required things the model could not express, so these were added:
**functional groups** (the discussion groupings, reused as every module's question headings),
**per-module scenario events and key issues**, an **exercise schedule**, and a **level plus
jurisdiction on each participating organization** (so the participant appendix can group by Federal /
State / named jurisdiction). `Exercise.RelevantPlans` was added for the same reason.
Acronyms are **derived from the exercise** — organization acronyms and the exercise type's
abbreviation — with planner-supplied entries overriding them, so the list is a starting point rather
than another thing to retype.
**Why record this:** it is the strongest argument yet for P1 preceding P3. Five model gaps surfaced
from generating one document; finding them after an authoring UI had been built around the old model
would have been far more expensive.

### D14 — The MSEL is generated as a native `.xlsx`, built from scratch (not template-filled)
FEMA ships the MSEL only as a legacy binary `.xls` (BIFF), which `DocumentFormat.OpenXml` cannot read,
so there is no file to fill. Rather than add a package for the obsolete format, convert the file by
hand, or force the MSEL into a Word table, the MSEL is **built as a modern `.xlsx`** with the already
-approved `DocumentFormat.OpenXml` (which writes `.xlsx` even though it cannot read `.xls`). No new
NuGet package (respects the approved-package rule).
**Why this is consistent with "template-fill, not recreate" (F5/D9):** that rule protects FEMA's prose
*layouts* from being hand-rebuilt and drifting from doctrine. The MSEL is a **data grid**, not a
layout — reproducing it faithfully means reproducing its *columns*, which HSEEP doctrine standardises
(scenario time; event synopsis; responsible controller + instructions; intended recipient; expected
response; objective / core capability / critical task; notes). Those exact columns are written, so the
output reads as a proper MSEL and stays a working spreadsheet the control staff can sort and filter.
Cosmetic fidelity to FEMA's specific sample file (fonts, colours, logo) is deliberately not attempted;
it carries no operational value for an internal control tool. `MselGenerator` therefore takes no
`ITemplateSource`. The workbook includes the "Normal" cell style so Excel never offers to "repair" it.

### D15 — Generators fill what the model holds; FEMA boilerplate and not-yet-modeled sections are left
Across the P2 documents (ExPlan, C/E Handbook, AAR/IP) each generator declares **every** placeholder in
its template (proven by two-directional completeness tests) but fills only those the model has data for.
FEMA's standing boilerplate — the exercise assumptions, SimCell colour codes, safety/MSEL-handling
procedures, sample multi-day agendas, the venue/weather/map prompts of the scenario appendices, and the
evaluator's Analysis-of-Capabilities narrative — is **left as FEMA wrote it** (D9), because it is
guidance the planner keeps or edits, not data. Two sections are left specifically because the model does
not yet carry their data: the C/E Handbook's **position-by-position assignment matrix** and the AAR/IP's
per-capability **narrative prose**. These are the natural home of the future roster / C/E-assignment
feature (PLAN P5; see `docs/brainstorming/ideas.md`).
**Why record this:** so a later reader does not mistake a deliberately-preserved FEMA prompt for a
missed mapping — the completeness tests guarantee nothing is *unaccounted for*; what is left is left on
purpose. Shared single-value formatting lives in `ExerciseText` and the tables FEMA reuses verbatim
(objectives, schedule, participant appendix, acronyms) live in `CommonRegions`, so the four Word
generators do not each re-implement them.

### D16 — The EEGs are generated as a per-capability set, packaged as a `.zip`
Unlike the other documents, the Exercise Evaluation Guides are not one file: FEMA ships **one guide per
capability per mission area** (48 files). `EegGenerator` produces one filled guide per capability the
exercise carries — picking the template by mission area — and returns the set as a single `.zip`, so
the one-document-one-stream shape the rest of the pipeline (and `DocumentService`) relies on still
holds. `DocumentService.FileExtension` returns `.zip` for the EEGs.
- **Template selection is an explicit map** (`EegTemplateLibrary`), not name-matching: FEMA's EEG file
  names abbreviate the capability names inconsistently ("Operational Communication" without the s,
  "Fatality Management Systems" where the catalog says "Services", "Onscene"), so all 48
  `(mission area, capability id)` → path entries are stated verbatim and covered by a test that every
  mapped path resolves to a shipped file and every one of the 32 capabilities has at least one guide.
- **Mission area is resolved from the map itself** — the first of the exercise's own mission areas that
  has a guide for the capability, else any area that does — so no capability→mission-area catalog
  lookup is needed in DocGen.
- **`ITemplateSource` gained a by-path overload** so the EEG generator can open a specific file while
  all template access still goes through the interface.
- Fill scope: identity, the exercise objective, and the capability's targets/critical tasks (page-1
  definitions filled positionally, since FEMA uses one generic prompt per slot; the rating table filled
  by its numbered back-references). Rating values, source references, venue and the evaluator's own
  details are left as FEMA prompts (D15) — they are the evaluator's to complete during play.
**This completes the full HSEEP document set:** all nine document types now generate from the one
`Exercise` model.

### D17 — Per-exercise assignment slice of the roster idea (C/E assignment matrix filled)
Jim's reusable-roster idea (see `docs/brainstorming/ideas.md`) splits into a small per-exercise slice
and a larger persistent people library. The per-exercise slice is done: `Participant` gained
`ExercisePosition` (the exercise role, distinct from the day-job `Title`) and `AssignedVenue`, and the
C/E Handbook's controller/evaluator **assignment matrix** is now filled from the roster (Name / Role /
Position / Venue), replacing FEMA's sample rows — the section that D15 had left as a prompt for want of
this data. Evaluator→capability needed no new field: `EvaluationGuide` already carries `EvaluatorId` +
`CoreCapabilityId`. The new fields are optional, so persistence and existing exercises are unaffected.
**Still open (deferred to the UI):** the persistent, cross-exercise people library you import from when
staffing a new exercise — it needs an import flow to be meaningful, so it belongs with the authoring UI.
