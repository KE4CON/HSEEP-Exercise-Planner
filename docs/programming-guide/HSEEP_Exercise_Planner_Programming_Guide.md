# HSEEP Exercise Planner Programming Guide

*How and why the code works — a maintainer's guide, grounded in the real source.*

*Generated August 22, 2026 · Markdown is the living source of truth.*


---


# 1. What It Is

*The product thesis, the tech stack, and how to read this guide.*

> **IN ONE SENTENCE** — The HSEEP Exercise Planner stores one exercise in a single immutable domain model and **projects** it into every FEMA HSEEP document, so a planner enters each fact once and the app fills all the documents.


## What This Is / What It Is For

This is the maintainer's book for the HSEEP Exercise Planner. It explains **how** the code works and, just as importantly, **why** it is shaped the way it is, so the next person to touch it can change it confidently. It is written to be readable by a curious non-specialist and precise enough for a maintainer, and every claim is grounded in the real source — class and method names are quoted as they appear in the code.

The product itself is a cross-platform desktop app that makes FEMA **HSEEP** (Homeland Security Exercise and Evaluation Program) exercise planning fast and consistent. The operator enters the exercise information once, and the app generates every required HSEEP document from that single source instead of re-typing the same facts across five or more Word files.

> **JARGON, IN PLAIN WORDS** — **HSEEP** is FEMA's standard method for planning and evaluating exercises. A **domain model** is the set of plain data types that represent the problem (here, an exercise and its parts). To **project** the model means to read it and produce something else from it (here, Word/Excel documents) without changing it.


## The thesis: enter once, generate all

The same facts — name, dates, scope, objectives, core capabilities, organizations, roster, scenario, injects — appear across the SitMan, ExPlan, C/E Handbook, MSEL, and AAR/IP. The design decision that drives the whole codebase is to store them in **one** place, the `Exercise` record, and to treat every document as a read-only **view** of that record. One edit repopulates every document; no field is stored twice.

That single decision explains most of the architecture that follows: an immutable domain model at the center, a generation layer that only ever reads it, services that orchestrate, and a UI that edits a bindable copy and projects it back.


## The technology stack, and why

| Choice | What | Why |
| --- | --- | --- |
| Language / runtime | C# on **.NET 10** (current LTS), nullable reference types on, `LangVersion` latest — set once in `Directory.Build.props` | One modern, memory-safe, cross-platform runtime; shared build settings keep each project file tiny. |
| UI | **Avalonia** with **CommunityToolkit.Mvvm** | One UI codebase for Windows, macOS, and Linux; a lightweight MVVM toolkit (source-generated `ObservableObject`/`RelayCommand`) rather than a heavier framework. |
| Document generation | **DocumentFormat.OpenXml** (the Open XML SDK) | Fills FEMA's official `.docx` templates and writes the `.xlsx` MSEL, with no dependency on Word/Excel being installed. |
| Persistence | **System.Text.Json** | An exercise is a local JSON file the planner owns — no database, no account, no network. |

> **JARGON, IN PLAIN WORDS** — **MVVM** (Model-View-ViewModel) is a UI pattern that keeps the screen (View) separate from the data and logic behind it (ViewModel). **Open XML** is the file format inside a modern `.docx`/`.xlsx` — really a zip of XML — which the SDK lets us read and edit directly.


## How to read this guide

Each chapter follows the same rhythm: it opens with a one-sentence version and a “What This Is / What It Is For,” then answers **What it does → Why it was built this way → How it works**, with jargon explained inline in callouts like the ones above. Each chapter closes with **Why It Matters / Design Takeaways** and a **maintainer's rule** — the one thing to remember when changing that part.

The chapters, in order: the layered architecture; the domain model; the core-capability catalog and the mapping chain; the document-generation engine; the individual document generators; the services layer; the UI; testing; and finally a maintainer's playbook for the changes you are most likely to make.

> **MAINTAINER'S RULE** — Before changing anything, keep the thesis intact: **no field is stored twice, and documents only ever read the model.** If a change would store the same fact in two places, or make a generator mutate the exercise, stop and rethink — that is the invariant the whole design rests on.


# 2. Architecture & Layers

*Four projects, one direction of dependency, boundaries the compiler enforces.*

> **IN ONE SENTENCE** — The solution is four projects — Domain, DocGen, Services, UI — that depend only downward, and the dependencies are wired so the compiler refuses to let a lower layer reach up.


## What This Is / What It Is For

The code is split into four separate projects (`.csproj`), one per layer. Each has a single responsibility, and each may reference only the layers beneath it. This keeps concerns from bleeding together — the rules of HSEEP stay out of the UI, the Open XML plumbing stays out of the services, and so on — and it means a change in one layer has a small, predictable blast radius.


## The four layers

| Layer | Project | Responsibility | May reference |
| --- | --- | --- | --- |
| **L1 Domain** | `ExercisePlanner.Domain` | Pure model types (records) + structural validation. No I/O, no UI. | nothing (only the framework) |
| **L2 DocGen** | `ExercisePlanner.DocGen` | Turn an `Exercise` + an official template into a `.docx`/`.xlsx`. Knows Open XML; nothing about the UI. | Domain |
| **L3 Services** | `ExercisePlanner.Services` | Peer services over the domain: store, catalog, document orchestration, validation, improvement tracking, suggestions. | Domain, DocGen |
| **L4 UI** | `ExercisePlanner.UI` | Avalonia views and view models (the authoring app). | Services, Domain |

Each layer except the UI has a matching test project (`*.Tests`). The UI has none by deliberate choice — its logic lives in the services it calls, which are tested, so the UI stays thin.


## Why this way

The layering mirrors the thesis. The **Domain** is the single source of truth, so it depends on nothing and can be reasoned about in isolation. **DocGen** only ever reads the domain to produce documents, so it sits just above and never reaches sideways into services. **Services** orchestrate — they are the seam the UI calls — so they sit above DocGen. The **UI** is the outermost shell and depends on everything below but is depended on by nothing.

> **JARGON, IN PLAIN WORDS** — A **layer** here is just a project with a defined job. A **dependency** is “project A uses code from project B,” declared as a `ProjectReference` in A's `.csproj`. **Downward-only** means references point from outer layers toward the Domain, never the reverse.


## How the boundaries are enforced

The boundaries are not merely a convention in a document — they are compiled in. Each project's `.csproj` lists exactly the `ProjectReference`s its layer is allowed. `ExercisePlanner.DocGen.csproj` references only Domain; `ExercisePlanner.Services.csproj` references Domain and DocGen; `ExercisePlanner.UI.csproj` references Services and Domain. Because Domain references nothing, a type in Domain literally cannot see a type in Services — the code would not compile. That turns an architectural rule into a guarantee.

A concrete example of the discipline this forces: DocGen needs a capability's display name, which lives in the Services catalog — but DocGen may not reference Services. So DocGen declares an interface, `ICapabilityNameLookup`, stating what it needs, and lets the caller supply it. Services implements that interface (see the `DocumentService` adapter) and passes it down. The dependency points the right way, and the layering holds.


## Where new code belongs

- A new **data type** describing part of an exercise → Domain (a record), plus any structural checks in `ExerciseValidator`.
- A new **document** or a change to how one is filled → DocGen.
- A new **cross-cutting operation** (orchestration, a new kind of validation, a new store) → Services.
- A new **screen or field** → UI, editing the bindable draft and projecting it back to the domain.
- Something DocGen or the UI needs from a higher layer → declare an **interface** in the lower layer and implement it above (as with `ICapabilityNameLookup`).

> **MAINTAINER'S RULE** — Never add an upward `ProjectReference` to make something convenient. If a lower layer needs something from a higher one, express the need as an interface in the lower layer and implement it above. The day the layers can reference each other freely is the day the architecture stops protecting you.


# 3. The Domain Model

*The immutable Exercise record and its parts — the single source of truth.*

> **IN ONE SENTENCE** — `Exercise` is one immutable C# record holding the whole exercise as a graph of smaller records; every collection uses `EquatableList<T>` so two exercises compare equal by value, which is what makes save/load round-trips and change detection reliable.


## What This Is / What It Is For

The Domain layer is the heart of the product: the plain data types that represent an exercise, plus the structural rules that keep the graph coherent. Everything else reads from here. There is no I/O and no UI in this layer — just types and pure logic — so it is small, fast to test, and easy to reason about.


## The Exercise record

`Exercise` (in `Exercise.cs`) is a `sealed record`. It carries the metadata (name, type, dates, location, sponsor, handling, mission areas, purpose, scope, threat/hazard) and the collections that make up the exercise: `Objectives`, `Capabilities`, `Organizations`, `Participants`, `FunctionalGroups`, `Schedule`, `Acronyms`, a `Scenario`, `Injects`, `EvaluationGuides`, `Findings`, and `CorrectiveActions`. Each element is itself a small record — `ExerciseObjective`, `ExerciseCapability`, `ParticipatingOrganization`, `Participant`, `Inject`, `Finding`, `CorrectiveAction`, and so on.

Only two properties are `required`: `Name` and `Type`. Everything else is optional, so a planner can start with what they know and fill in the rest. Completeness is *reported* by validation, never *enforced* by the constructor — the app must never block progress on a field the user has not thought about yet.

> **JARGON, IN PLAIN WORDS** — A **record** is a C# type built for immutable data: you create it, you don't change it. To make an edited copy you use a **with-expression** — `exercise with { Name = "…" }` — which returns a new record, leaving the original untouched.


## Why immutable

Immutability is a direct consequence of the thesis. If documents are read-only views of the model, the model should not change under them. Records give value semantics for free: two `Exercise` values with the same contents are equal, and a `with` edit produces a new value rather than mutating shared state. That makes the save → load → equal round-trip trustworthy and makes it safe to hand the same `Exercise` to several generators at once.


## EquatableList: the one catch, solved

Records compare their properties by value — but a plain `List<T>` compares by **reference**, which would silently break record equality the moment a collection was involved. So every collection on every domain record uses `EquatableList<T>` (in `EquatableList.cs`), a `List<T>` subclass that implements `IEquatable<EquatableList<T>>` to compare element by element. This is what keeps the whole model genuinely value-comparable, which the persistence round-trip test relies on.

> **JARGON, IN PLAIN WORDS** — **Value equality** means two objects are equal when their contents match. **Reference equality** means they are equal only if they are literally the same object in memory. `EquatableList<T>` exists to give lists the former.


## The mapping chain, in the types

HSEEP's mapping chain — Program Priorities → Objectives → Core Capabilities → Capability Targets → Critical Tasks — is expressed directly in the records. An `ExerciseObjective` holds `CoreCapabilityIds`; an `ExerciseCapability` holds `Targets`; a `CapabilityTarget` holds `CriticalTasks`. Critical tasks are the leaf everything downstream (the EEGs, the MSEL) points at. Cross-references between parts are stored as ids (`Guid` or capability-id strings), never by copying the referenced object — so nothing is stored twice.

`Exercise` also exposes small helpers that walk this graph, such as `FindCriticalTask(Guid)`, which searches every capability's targets for a task by id. These keep graph-walking logic in one tested place instead of scattered across generators.


## Where validation lives

The Domain owns **structural** validation only — the checks that are pure facts about the model: required text is present, dates are sane, and every cross-reference resolves to something that exists. `ExerciseValidator.Validate(exercise)` returns a list of `ValidationIssue`s, each with a `ValidationSeverity` (`Error` or `Warning`) and a stable `Code` from `ValidationCodes` so tests and the UI never match on message text. `ExerciseValidator.IsCoherent(exercise)` is true when there are no errors.

**Judgement** checks — is an objective really SMART? is a capability exercised by any inject? — are deliberately *not* here. They are advice, not invariants, and they live one layer up in the services' `ValidationService` (see the Services chapter). Keeping the two apart means the Domain answers only questions with a definite yes/no.

> **MAINTAINER'S RULE** — New collection on a domain record? Use `EquatableList<T>`, not `List<T>` — or you silently break value equality and the persistence round-trip. New cross-reference? Store an **id**, never a copy of the referenced object. New rule? If it is a definite fact about the model it belongs in `ExerciseValidator` (with a new `ValidationCodes` entry); if it is advice, it belongs in `ValidationService`.


# 4. The Core-Capability Catalog

*The seeded 32 capabilities, why they are an embedded resource, and how they are looked up.*

> **IN ONE SENTENCE** — `CoreCapabilityCatalog` is read-only reference data — the 32 National Preparedness Goal core capabilities — bundled as an embedded JSON resource and loaded once into a frozen dictionary keyed by id; the exercise stores capability **ids**, and everything else is looked up here.


## What This Is / What It Is For

HSEEP is built on the 32 core capabilities across the five mission areas. The app needs their official names, plain-language names, descriptions, and mission-area membership in order to suggest capabilities, show them in plain language, and print their names in documents. That reference data is the `CoreCapabilityCatalog`, in the Services layer.


## Where the data lives

The 32 capabilities are defined in `Catalog/core-capabilities.json` and marked as an **embedded resource** in `ExercisePlanner.Services.csproj` (`<EmbeddedResource Include="Catalog\core-capabilities.json" />`). `CoreCapabilityCatalog.Load()` reads that resource stream at startup and deserializes it into `CoreCapability` records. Each `CoreCapability` has an `Id`, a formal `Name`, a `PlainLanguageName`, a `Description`, and its `MissionAreas`.

> **JARGON, IN PLAIN WORDS** — An **embedded resource** is a file compiled *into* the program's DLL rather than sitting loose on disk. That means it is always present, has no path to get wrong, and cannot be deleted by accident — exactly what you want for read-only reference data.


## Why an embedded resource, loaded once

Two reasons. First, offline-first reliability: the catalog is part of the binary, so it is available with no file paths and nothing for a user to misplace. Second, performance and safety: the catalog is loaded a single time behind a thread-safe `Lazy<CoreCapabilityCatalog>` exposed as `CoreCapabilityCatalog.Default`, and stored in a `FrozenDictionary<string, CoreCapability>` keyed by id. It is immutable, so it is safe to share across the whole app.

> **JARGON, IN PLAIN WORDS** — A **FrozenDictionary** is a dictionary optimized for the “build once, read many times” case — a little slower to create, faster to look up, and impossible to modify afterward. `Lazy<T>` means the value is computed the first time it is asked for, then reused.


## How ids connect everything

The catalog's ids are stable slug strings (for example `operational-communications`), and they are also declared as constants in the Domain's `CoreCapabilityIds` — so code refers to `CoreCapabilityIds.OperationalCommunications` rather than a bare string literal. `CoreCapabilityIds.All` lists all 32. Across the model, an objective, a finding, or an evaluation guide references a capability by that id; the catalog resolves the id to its names and description with `Find(id)`, `Get(id)`, `Contains(id)`, and `InMissionArea(area)`.

This is the same “store an id, look up the rest” rule from the domain chapter, applied to reference data: the exercise never copies a capability's name, so if the catalog's wording is ever corrected, every document picks up the change with no edits to any exercise.


## The derived acronym list

A small related helper, `ExerciseAcronyms.For(exercise)` (in the Domain), builds each document's acronym appendix from the exercise itself — the organizations' acronyms plus the exercise type's doctrine abbreviation — with the planner's own entries taking precedence. It is another instance of deriving output from the model rather than asking the user to retype.

> **MAINTAINER'S RULE** — To change capabilities, edit `Catalog/core-capabilities.json` **and** keep the `CoreCapabilityIds` constants in step — the ids are the contract between the exercise and the catalog. Never hard-code a capability name in code or a template mapping; resolve it through the catalog so a wording fix is a one-line data change, not a code hunt.


# 5. The Generation Engine

*How DocGen fills FEMA's official templates — placeholders, run-spanning replacement, and repeating regions.*

> **IN ONE SENTENCE** — DocGen fills FEMA's official `.docx` templates in place: `DocxPlaceholderFiller` replaces bracketed prompts even when Word has split them across runs, and `DocxRepeater` grows or shrinks repeating sections by cloning the template's own slots — so output stays doctrine-faithful.


## What This Is / What It Is For

DocGen is the layer that turns an `Exercise` plus an official template into a finished document. Its guiding rule is **template-fill, not recreate**: rather than rebuilding FEMA's layouts in code, it opens FEMA's own `.docx` and fills the blanks. That keeps every document matching FEMA's formatting exactly and makes tracking a template revision a matter of swapping a file, not rewriting layout code.


## The template source seam

All template access goes through the `ITemplateSource` interface, so generation can be tested against fixtures without touching the real library. `FileSystemTemplateSource` is the production implementation, reading from the committed `templates/hseep-2020` folder. It resolves a document type to a file via `HseepTemplateLibrary` (which maps each `HseepDocumentType` to its FEMA file name, kept verbatim so a newer library revision is a copy rather than a rename). It also offers a by-path overload used by the EEGs, which are one file per capability rather than one per document type.

Every generator implements `IDocumentGenerator`: a `DocumentType` property and `GenerateAsync(exercise, output, cancellationToken)`. The universal pattern inside is: copy the template into a `MemoryStream` (never touch the file on disk), open it with `WordprocessingDocument`, fill it, save, and copy the result to the caller's stream.

> **JARGON, IN PLAIN WORDS** — A **run** is Word's unit of text with uniform formatting; a single visible word can be split across several runs. A **placeholder** here is FEMA's bracketed prompt text, like `[Exercise Name]`. The templates have no form fields — the fill-in points are ordinary prose — so matching happens on text.


## DocxPlaceholderFiller: the substitution engine

`DocxPlaceholderFiller.Fill(document, values)` replaces every bracketed placeholder the `values` map covers, and it solves two problems that trip up naïve string replacement:

- **Word splits placeholders across runs.** `[Exercise Name]` may be stored as `[Exer` + `cise Name]`. So matching is done on the paragraph's *whole* text, and the replacement is written back across exactly the runs the match covered — preserving surrounding formatting instead of flattening the paragraph.
- **Placeholders live in headers and footers too**, not just the body — the sponsor and the protective marking sit in footers — so `AllParagraphs` walks the body, every header part, and every footer part.

Along the way it also handles the details that make output look finished: `ClearFillHighlight` removes FEMA's yellow “replace me” highlight from anything actually filled (prompts left alone keep theirs); `LeftAlignJustifiedTableValue` stops a long value stretching across a justified table cell; and `SplitOnNewlines` turns a multi-line value into one paragraph per line (so each line is a “last line” and is not stretched). A companion method, `FindPlaceholders(document)`, lists every bracketed prompt still present — the basis of the completeness tests.


## DocxRepeater: repeating regions

FEMA's templates hard-code a fixed number of slots — five objective rows, three module sections, five acronym rows. Substitution alone can only fill what is there. `DocxRepeater` grows and shrinks these to fit the real data using one approach everywhere: take the template's first slot as a **prototype**, deep-clone it once per item, fill each clone, then delete the originals. Cloning rather than building elements from scratch is what preserves FEMA's styling, numbering, and borders.

`Repeat(prototype, items, fill)` does this for a single repeated element (a table row, a bullet); `RepeatBlock(prototypeBlock, extraBlocks, items, fill)` does it for a multi-element slot (a whole module section is a heading plus everything under it). Helpers like `RowsContaining`, `ParagraphsContaining`, `CellParagraphs`, and `SetText` locate and fill the slots. If an exercise has nothing for a region, the slots are simply removed — or, where a section break must stay for page layout, the prompt text is cleared but the paragraph is kept.

> **JARGON, IN PLAIN WORDS** — A **prototype** is the one template slot we copy. **Deep clone** means copying an element and everything inside it, so the copy carries all of FEMA's formatting. A **section break** controls page layout; deleting one would reflow the document, so those paragraphs are emptied rather than removed.


## Shared building blocks

Two helpers keep the individual generators from repeating themselves. `ExerciseText` holds the single-value formatters shared across documents — date ranges, duration, handling marking, mission areas, the objective and capability lists, the participant summary, the point-of-contact block, and the role display names — each returning `null` (never an empty string) when there is nothing to say, so the caller leaves FEMA's prompt in place. `CommonRegions` holds the tables FEMA reuses verbatim across templates — the objectives table, the schedule, the participant appendix, and the acronyms — each parameterized by the calling document's own placeholder strings so every document keeps its own completeness test honest.

> **MAINTAINER'S RULE** — Fill FEMA's template; never recreate its layout. Match placeholders on whole-paragraph text (they split across runs), and grow repeating regions by **cloning the template's own slot**, not by constructing elements — that is what keeps the output byte-faithful to FEMA. And leave a prompt in place whenever the model has nothing for it: a blank is worse than FEMA's own guidance.


# 6. The Document Generators

*One generator per document, the placeholder-constant discipline, and the two special formats.*

> **IN ONE SENTENCE** — Each Word document has a generator, a class of placeholder-string constants, and (if it has repeating tables) a regions helper; the MSEL is built from scratch as a native `.xlsx` and the EEGs are produced as a per-capability set zipped together.


## What This Is / What It Is For

This chapter is the map of the individual generators. Each produces one HSEEP document by filling FEMA's official template with the engine from the previous chapter. Learn the pattern once and every generator reads the same way.


## The three-part pattern

| Part | Example | Job |
| --- | --- | --- |
| A **placeholders** class | `SitManPlaceholders`, `ExPlanPlaceholders`, `CehbPlaceholders`, `AarPlaceholders`, `XpaPlaceholders`, `FacilitatorGuidePlaceholders`, `FeedbackFormPlaceholders`, `EegPlaceholders` | Verbatim bracketed strings from the template, as named constants. |
| A **generator** | `SitManGenerator`, `ExPlanGenerator`, `CehbGenerator`, `AarGenerator`, `XpaGenerator`, `FacilitatorGuideGenerator`, `FeedbackFormGenerator`, `MselGenerator`, `EegGenerator` | Implements `IDocumentGenerator`; builds the single-value map and calls the regions. |
| A **regions** helper | `SitManRegions`, `ExPlanRegions`, `CehbRegions`, `AarRegions`, `XpaRegions` (plus shared `CommonRegions`) | Grows and fills the document's repeating tables/sections. |

A generator's `GenerateAsync` grows the repeating regions first (so any single-value placeholder that survives inside a cloned row still gets filled), then calls `DocxPlaceholderFiller.Fill` with a `BuildValues` map of the single-value placeholders. `BuildValues` only adds an entry when the model actually has a value, which is how unfilled fields keep FEMA's prompt.


## Why placeholders are named constants

FEMA's templates carry no stable keys — the fill-in points are prose, brackets included, sometimes with FEMA's own inconsistencies (near-duplicate prompts that differ only by a trailing period, or different capitalisation in a heading than in body text). So each placeholder is a **named constant** quoting the template verbatim. That means a template revision that rewords a prompt shows up as one edit in one place, and the mapping can be tested for completeness.

Every Word document has two reflection-based tests that pair the constants against the real template: one asserts **every declared constant exists in FEMA's template**, the other asserts **every placeholder in the template is declared by a constant**. Together they guarantee nothing drifts — if FEMA rewords or adds a prompt, a test fails and names it. This is also the tripwire for absorbing future FEMA revisions (see the maintainer's playbook).

> **JARGON, IN PLAIN WORDS** — **Reflection** is code inspecting itself at runtime — here, listing all the `public const string` fields on a placeholders class so a test can check them against the template without anyone maintaining a second list.


## The MSEL: a native .xlsx built from scratch

The MSEL is the one document that is **built**, not template-filled. FEMA ships it only as a legacy binary `.xls`, which the Open XML SDK cannot read — so there is no file to fill. But the MSEL is a data grid, not a prose layout, so reproducing it faithfully means reproducing its **columns**, which HSEEP doctrine standardizes. `MselGenerator` writes a modern `.xlsx` with `SpreadsheetDocument`: the doctrinal columns (scenario time, synopsis, responsible controller, instructions, recipient, expected response, objective, capability/critical task, notes), a handling banner, a bold header, sensible column widths, frozen panes, and an autofilter. It uses only the already-approved Open XML SDK, so no new dependency was added, and it includes the `Normal` cell style so Excel never offers to “repair” the file.


## The EEGs: a per-capability set, zipped

The Exercise Evaluation Guides are not one file: FEMA ships one guide per capability per mission area — 48 files. `EegGenerator` produces one filled guide per capability the exercise carries, choosing the template by mission area, and returns the set as a single `.zip` so the one-document-one-stream shape holds. Template selection is an **explicit map** in `EegTemplateLibrary` (all 48 `(mission area, capability id) → path` entries), because FEMA's file names abbreviate capability names inconsistently (“Operational Communication” without the s, “Fatality Management Systems” where the catalog says “Services”), so name-matching is unreliable. Each guide is filled from the exercise's own capability targets and critical tasks — the page-1 definitions positionally, the rating table by its numbered back-references — with the evaluator's rating fields left as prompts.


## What is filled, and what is left

Generators fill only what the model holds. FEMA's standing boilerplate — the exercise assumptions, SimCell colour codes, safety and briefing procedures, sample agendas, the facilitator's slide notes, and the evaluator's Analysis-of-Capabilities narrative — is deliberately left in place, because it is guidance the planner keeps or adapts, not data the app can fill. The completeness tests still require every such prompt to be *declared*; leaving it unfilled is a choice, not an oversight. Two sections that need data the model does not richly carry — parts of the C/E assignment matrix beyond position/venue, and the AAR narrative — are also left by design.

> **MAINTAINER'S RULE** — Adding or changing a filled field means changing three things in step: the **placeholders** constant (verbatim from the template), the generator's `BuildValues` (or the regions helper), and — if the template itself changed — re-running the two completeness tests until green. Never fill a field with an empty string to “clear” a prompt; omit it from the map and let FEMA's guidance stand.


# 7. The Services Layer

*Orchestration, validation, improvement tracking, persistence, and suggestions — the seam the UI calls.*

> **IN ONE SENTENCE** — The Services layer is the set of peer services the UI calls — `DocumentService`, `ValidationService`, `ImprovementService`, `ExerciseStore`, `PeopleLibraryStore`, `CapabilitySuggester` — each consuming the Domain (and, for generation, DocGen) and each independently testable.


## What This Is / What It Is For

Services sit above the Domain and DocGen and below the UI. They are where cross-cutting operations live so the UI can stay thin and the Domain can stay pure. The UI never touches a generator or the Open XML SDK directly — it calls a service.


## DocumentService — orchestration

`DocumentService` is the seam the UI calls to turn an exercise into documents. It owns the set of generators in a `FrozenDictionary<HseepDocumentType, IDocumentGenerator>`, wiring each to the template source and to the capability catalog (via a private `CatalogCapabilityNames` adapter that implements DocGen's `ICapabilityNameLookup` — the layering trick from Chapter 2). Its key methods:

- `PlanFor(exercise)` maps the HSEEP document matrix (`HseepDocumentSet`) onto what is implemented, returning a `DocumentPlanItem` per document with its requirement, whether it is required at this complexity, and whether the app can generate it yet. Not-yet-built documents surface as `IsSupported = false` rather than being hidden.
- `GenerateAsync(exercise, type, stream)` dispatches to the right generator, or throws `NotSupportedException` for one not built.
- `GenerateToDirectoryAsync(exercise, dir, includeOptional)` writes the required (optionally also optional) supported documents to files, using `SuggestedFileName` and `FileExtension` (`.xlsx` for the MSEL, `.zip` for the EEGs, `.docx` otherwise).


## ValidationService — the judgement layer

`ValidationService` is the counterpart to the Domain's `ExerciseValidator`: it holds the checks that are *advice*, not invariants, and everything it raises is a `Warning` — it guides, never blocks. `Review(exercise)` returns the judgement warnings alone; `Validate(exercise)` returns the Domain's structural errors followed by those warnings, so the UI can present both together. Its codes are in `QualityValidationCodes`.

It does two things. **SMART advice**, per objective: heuristics flag statements that look not-measurable (no number/quantifier), not-time-bound (no deadline/duration), too vague (very short), or not linked to a capability. **Coverage**, across the mapping chain: no objectives at all; a capability the exercise carries that no objective points at; and — only once the MSEL has injects, so an exercise with none is not spammed — a capability that no inject exercises. A well-formed exercise raises nothing, which is asserted against the fully-populated sample.

> **JARGON, IN PLAIN WORDS** — A **heuristic** is a rule of thumb that is usually right, not a proof — here, simple word checks that suggest whether an objective reads as measurable or time-bound. It is guidance the planner can ignore.


## ImprovementService — the corrective-action lifecycle

`ImprovementService` tracks Improvement Plan corrective actions to closure. Because actions are immutable records, its lifecycle methods return a *new* action: `Start`, `Complete(on)`, `Cancel`, `Reopen`, and a general `Transition` guarded by an allowed-transitions matrix so an impossible move throws rather than corrupting the tracker. Completing always records a date; every non-completed state clears it. `Apply(exercise, actionId, change)` returns a new exercise with one action swapped, leaving the original untouched.

For reporting it offers `IsOpen`, `IsOverdue(asOf)` (always against a supplied date, never the wall clock, so it stays deterministic), the `Open` / `Overdue` / `DueThrough` filters, and a by-state `Summarize`. `Track(exercises)` flattens the corrective actions of many exercises into one register, each tagged with its source exercise and the finding it answers — the persist-across-exercises view.


## The stores

`ExerciseStore` (implementing `IExerciseStore`) loads and saves an exercise as a local file — a versioned JSON envelope (`ExerciseFile`) written to a `.hseep` file with `System.Text.Json`. Saving is **atomic**: it writes to a sibling temp file and moves it into place, so an interrupted save can never leave a half-written exercise where the planner's work used to be. Saving is unconditional — an exercise that does not yet validate is still the planner's work and must be saveable; validation reports, it does not gate.

`PeopleLibraryStore` persists the reusable people library (`LibraryPerson` records) as one local JSON file under the user's application-data folder. It is small and forgiving: a missing or corrupt file reads as an empty library rather than throwing, and it saves atomically like the exercise store.


## CapabilitySuggester

`CapabilitySuggester.Suggest(objectiveText)` powers the objective step's F18 suggestions. It scores each catalog capability by how many of its own distinctive words appear in the objective, with a strong boost when the capability's name (formal or plain-language) appears verbatim, and returns the top matches. It is deliberately simple and explainable — guidance the planner confirms — and it is unit-tested with representative objectives.

> **MAINTAINER'S RULE** — Put orchestration and judgement here, not in the UI or the Domain. A new kind of *advice* is a `ValidationService` check with a `QualityValidationCodes` entry (a `Warning`); a new *invariant* belongs in the Domain's `ExerciseValidator`. Keep time-dependent logic testable by passing the date in (as `IsOverdue(asOf)` does) rather than reading the clock.


# 8. The UI

*Avalonia MVVM, the bindable draft that bridges immutable records, and how steps are wired.*

> **IN ONE SENTENCE** — The UI is an Avalonia MVVM app whose shell (`MainWindowViewModel`) owns a bindable `ExerciseDraft` and a list of step view models; the draft projects to and from the immutable `Exercise`, and a `ViewLocator` maps each step view model to its view by naming convention.


## What This Is / What It Is For

The UI is the authoring app the planner uses. It consumes only Services and Domain, holds no HSEEP rules of its own, and stays deliberately thin — its logic is in the services it calls, which is why the layer has no test project. It runs on Windows, macOS, and Linux from one codebase.


## Boot and view location

`Program.Main` builds the Avalonia app (`BuildAvaloniaApp` with `UsePlatformDetect().WithInterFont()`). `App.OnFrameworkInitializationCompleted` creates the `MainWindow`, then builds the `MainWindowViewModel` around it — the window is created first because the storage prompts need a top-level window. Views are matched to view models by `ViewLocator`, an `IDataTemplate` that turns `…ViewModels.FooViewModel` into `…Views.FooView` by naming convention. That is what lets the shell swap the current step just by changing which view model is showing.

> **JARGON, IN PLAIN WORDS** — In **MVVM**, a **view** is the XAML screen and a **view model** is the plain C# object behind it holding its data and commands. A **data template** tells the UI which view to draw for a given view-model type; the `ViewLocator` is a data template that picks the view by name.


## The shell and the steps

`MainWindowViewModel` is the shell. It holds the current `Draft`, an observable `Steps` collection, and the `CurrentStep` bound to the content area. It builds the services it needs — `CoreCapabilityCatalog`, `ExerciseStore`, `ValidationService`, `PeopleLibraryStore`, and (if the template library is found via `TemplateLibraryLocator`) a `DocumentService`. Its commands are `New`, `NewFromExample`, `Open`, `Save`, and `SaveAs`. `BuildSteps()` recreates the step view models around the current draft, so `New`/`Open` simply build a fresh draft and fresh steps.

Every step derives from `StepViewModel`, which carries the shared `Draft`, a `Title`, and a `Description`. The steps, in order, are `BasicsViewModel`, `ObjectivesViewModel`, `OrganizationsViewModel`, `ScenarioViewModel`, `ModulesViewModel`, `ScheduleViewModel`, `InjectsViewModel`, `FindingsViewModel`, `GenerateViewModel`, and `HelpViewModel`. When the Generate step becomes current, the shell calls its `Refresh()` so the checks and document plan are always up to date.


## ExerciseDraft: editing an immutable model

The domain `Exercise` is immutable, which is right for the model but awkward to two-way bind. So the UI edits `ExerciseDraft` — a bindable working copy built from CommunityToolkit.Mvvm's `[ObservableProperty]` — and projects it back. `ToExercise()` builds an immutable `Exercise` from the draft; `FromExercise(exercise, catalog)` loads one in for editing. Sub-drafts (`ObjectiveDraft`, `OrganizationDraft`, `ParticipantDraft`, `InjectDraft`, `FindingDraft`, `CorrectiveActionDraft`, `ModuleDraft`, `ScheduleItemDraft`) mirror the domain records the same way.

Two design points matter. First, **capabilities are derived**: `ToExercise` builds the exercise's capability list from the union of the objectives' and findings' selected capability ids, so the mapping chain is always coherent without a separate capabilities screen. Second, the draft **preserves what it does not edit**: `ToExercise` starts from the original exercise (`_original with { … }`), so parts the UI has no form for — evaluation guides, and any richer detail on a loaded exercise — survive an open → edit → save round-trip rather than being silently dropped.

> **JARGON, IN PLAIN WORDS** — `[ObservableProperty]` is a source generator: you write a private field and it generates a public property that notifies the UI when it changes. **Two-way binding** means edits in the screen flow into the object and vice versa — easy with a mutable draft, hard with an immutable record, which is why the draft exists.


## Prompts, converters, and compiled bindings

- **Storage prompts** are abstracted behind `IStoragePrompts` so view models stay free of Avalonia storage types; `AvaloniaStoragePrompts` drives the real file/folder pickers, and `NullStoragePrompts` backs the design-time view model.
- **Plain-language enums**: `EnumDisplayConverter` shows the exercise type by its doctrine name and other enums as humanized words, so dropdowns never read like code identifiers.
- **Compiled bindings** are on by default (`AvaloniaUseCompiledBindingsByDefault` with `x:DataType` on every view), so binding paths are type-checked at **build** time — a strong safety net given the UI has no automated tests.
- **Teaching built in**: `HelpViewModel` carries a plain-language glossary, and `CapabilitySuggester` powers the objective suggestions, both serving the simplify/teach mandate.

> **MAINTAINER'S RULE** — Keep the UI thin: put logic in a service, not a view model, so it can be tested. Edit through `ExerciseDraft`, and when you add a draft field remember to handle it in **both** `ToExercise` and `FromExercise` — and preserve anything the UI does not edit via `_original with { … }`, or an open→save will quietly drop it. Keep `x:DataType` on every view so the compiler keeps checking your bindings.


# 9. Testing

*What is tested, why the completeness tests matter most, and how the suite is organized.*

> **IN ONE SENTENCE** — Each layer except the UI has an xUnit test project; the most important tests are the two-directional completeness tests that prove every document's placeholder mapping matches FEMA's real template exactly, so a FEMA revision fails loudly instead of shipping a broken document.


## What This Is / What It Is For

The suite exists to make change safe. It runs against the real committed FEMA templates and the real catalog, not mocks of them, so it catches the failure that matters most for this product: a document that silently stops matching FEMA. There are three test projects — `ExercisePlanner.Domain.Tests`, `ExercisePlanner.Services.Tests`, and `ExercisePlanner.DocGen.Tests` — using xUnit.

> **JARGON, IN PLAIN WORDS** — **xUnit** is the test framework; a `[Fact]` is one test case. A **round-trip** test saves something and loads it back to prove the two match. A **fixture** is shared test data or setup.


## The completeness tests — the FEMA tripwire

Every Word document has a pair of reflection-based tests, and they are the backbone of the suite:

- **Every declared constant exists in FEMA's template** — opens the real template, calls `DocxPlaceholderFiller.FindPlaceholders`, and asserts each `public const string` on the placeholders class is present.
- **Every placeholder in the template is declared** — the reverse: asserts the template contains no bracketed prompt that the placeholders class has not declared.

Together they mean the mapping cannot drift. If FEMA reissues a template with a reworded or new prompt, one of these tests fails and names the exact mismatch — turning “track FEMA template revisions” from a vague chore into a concrete, guided task. `TestTemplates` locates the committed `templates/hseep-2020` library by walking up to the solution folder, so the tests read the same files the app ships.


## The rest of the suite

| Area | What it checks |
| --- | --- |
| **Generation** (DocGen.Tests) | For each document: it produces a readable package; details entered once appear in the output; filled placeholders are gone; the committed template is never modified; repeating regions grow/shrink; and the completeness pair above. The MSEL tests read the generated `.xlsx` back; the EEG tests verify the 48-entry map resolves and every capability has a guide. |
| **Domain** (Domain.Tests) | Structural/referential validation, value equality (including `EquatableList`), and the mapping-chain helpers. |
| **Persistence** (Services.Tests) | Save → load → equal for a fully-populated exercise, and the atomic-write behavior; the same for the people library store. |
| **Validation** (Services.Tests) | SMART and coverage warnings fire on weak exercises and stay silent on a well-formed one; everything is a warning, never an error. |
| **Improvement** (Services.Tests) | The corrective-action lifecycle transitions (allowed and disallowed), overdue/summary reporting against a fixed date, and cross-exercise `Track`. |
| **Orchestration** (Services.Tests) | `DocumentService` supports the right document types, `PlanFor` marks required/supported correctly, and generating to a directory writes the expected files. |


## A representative sample: SampleExercise

The Services tests share a `SampleExercise.FullyPopulated()` fixture — every collection non-empty and every cross-reference wired — so a round-trip actually exercises the whole model, and the validation baseline test can assert that a genuinely complete exercise raises *no* quality warnings (proving the heuristics do not false-positive).


## Why the UI has no test project

By deliberate choice, the UI layer has no automated tests. Its logic lives in the services it calls, which are tested; the UI itself is kept thin, and its bindings are type-checked at build time by compiled bindings. Manual smoke-launching confirms the app starts and the views resolve. Pushing logic down into a testable service, rather than into a view model, is the pattern that keeps this honest.

> **MAINTAINER'S RULE** — Run the whole suite before every commit; treat a red completeness test as a FEMA-drift alarm, not a nuisance to silence. New document → add both completeness tests. New service logic → test it in the service, not through the UI. Keep the tests reading the **real** committed templates and catalog, so they keep catching the failure that matters.


# 10. Extending It — a Maintainer's Playbook

*Recipes for the changes you are most likely to make, and the standards to keep.*

> **IN ONE SENTENCE** — Most changes follow a fixed recipe — the completeness tests tell you when a template change is fully absorbed, the three-part pattern tells you what a new document needs, and the layering tells you where each piece goes.


## What This Is / What It Is For

This closing chapter is the how-to for real maintenance. Each recipe names the files you touch and the test that tells you when you are done.


## Recipe: absorb a FEMA template revision

When FEMA reissues a template (reworded prompts, a new field), the completeness tests turn this into a guided task:

1. Drop the new template files into a new versioned folder, for example `templates/hseep-<year>/`, keeping FEMA's file names verbatim, and point `HseepTemplateLibrary` (and `EegTemplateLibrary` for EEGs) at them.
2. Run the document's two completeness tests. **“Every placeholder in FEMA's template is declared”** fails and names any prompt FEMA added or reworded.
3. Update that document's placeholders constants to match the template verbatim, and add mappings in the generator/regions for any genuinely new field.
4. Run the tests again until both pass. Green means the mapping matches the new template exactly — nothing dropped, nothing stale.

> **WHY THIS IS SAFE** — You cannot forget a changed prompt: the reverse completeness test fails until every template prompt has a constant, and the forward test fails if a constant no longer matches. The compiler and the tests, not your memory, guarantee the absorption is complete.


## Recipe: add a new document generator

1. Add the template to the library folder and map it in `HseepTemplateLibrary` (or resolve it by path for a multi-file document like the EEGs).
2. Create a **placeholders** class of `public const string` constants quoting every bracketed prompt in the template verbatim.
3. Create a **generator** implementing `IDocumentGenerator`: copy the template to a `MemoryStream`, grow repeating regions (reuse `CommonRegions` where the tables are FEMA's shared ones), then `DocxPlaceholderFiller.Fill` with a `BuildValues` map. Reuse `ExerciseText` for shared single values.
4. If it has repeating tables of its own, add a **regions** helper.
5. Register the generator in `DocumentService`'s generator array (and set its `FileExtension` if it is not a `.docx`).
6. Add the two completeness tests plus content tests, mirroring an existing document's test file.


## Recipe: add a field or a wizard step

Adding a **field** to an existing concept:

1. Add the property to the Domain record (immutable; keep collections `EquatableList<T>`).
2. If it can dangle or contradict, add a structural check in `ExerciseValidator` with a new `ValidationCodes` entry; if it is advice, add a `ValidationService` check instead.
3. Handle it in the UI's matching sub-draft in **both** `ToExercise` and `FromExercise`.
4. Map it into any document that should show it (placeholders + generator), and extend the persistence round-trip fixture so the save/load test covers it.

Adding a whole **step**: create a `StepViewModel` subclass and its `…View`, register it in `MainWindowViewModel.BuildSteps()` in the right order, and (if it edits new data) wire that data through `ExerciseDraft`. The `ViewLocator` finds the view automatically by name.


## Recipe: change a capability

1. Edit `Catalog/core-capabilities.json` (the embedded resource).
2. Keep the `CoreCapabilityIds` constants in step — the ids are the contract between the exercise and the catalog.
3. Run the Domain and Services tests; the catalog and suggester tests confirm the change is consistent.


## The house coding standards

- C# 12 on the current .NET LTS; nullable reference types on everywhere.
- `async`/`await` for all I/O, with a `CancellationToken` threaded through async paths.
- **Records** for immutable domain data; **CommunityToolkit.Mvvm** (`[ObservableProperty]`, `[RelayCommand]`) for the UI — not ReactiveUI.
- No magic strings: HSEEP field names, template placeholder keys, and capability ids live in dedicated constants/catalog files, not scattered literals.
- Do not swallow exceptions silently.
- Do not add a NuGet package without listing it in the approved set first.
- Keep DocGen (Open XML) logic out of view models and services; keep UI code out of Domain and DocGen.

> **MAINTAINER'S RULE** — Whatever you change, protect the two invariants everything rests on: **no field is stored twice**, and **documents only read the model**. Let the completeness tests, the layering, and value equality do their jobs — when a change fights them, the change is usually wrong, not the guardrail.
