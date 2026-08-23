# Ideas — running scratchpad

Informal back-and-forth. Newest at the top of each section. When something is settled, move it to the
Decisions Log and mark it here as **Decided → F#/D#**.

## Tracking FEMA HSEEP changes over time (2026-08-22, from Jim) — OPEN (v2)
Jim: we'll need to check the FEMA sites regularly for HSEEP changes and fold them in — and some may
need code changes. Good news: the app was built for this ("template drift", PLAN §8). Two kinds of
change, each cheap to catch:
- **Template revisions** (FEMA reissues a .docx with reworded prompts / new fields): we fill FEMA's
  *official* templates from a **versioned folder** (`templates/hseep-2020/`). The **two-directional
  completeness tests** on every document are the tripwire — a reworded or added prompt makes them fail
  loudly and name the mismatch. Absorb by adding a new `templates/hseep-<year>/` folder and updating the
  affected placeholder constants until green. Low effort; cannot silently drift.
- **Doctrine changes** (new/renamed core capabilities, changed document matrix, a new document type):
  touch the seeded catalog JSON, the enums, and `HseepDocumentSet` — localized, well-tested spots, but a
  genuine code change.
- **Process, not a crawler:** automatic website-checking fights the offline-first / no-network design.
  Better: a **quarterly "FEMA watch" checklist** in `docs/internal/` (which fema.gov + PrepToolkit pages
  to check; what to do for each kind of change), optionally backed by a **bundled template manifest**
  (per-file hash + HSEEP vintage) so a maintainer can diff the committed library against a freshly
  downloaded set and see exactly what FEMA changed. An in-app "HSEEP template vintage" indicator could
  show which set the user is on. All v2.
Jim asked whether AI (online or local) could improve HSEEP completion. Yes — it serves the north star
(simplify / auto-populate / teach) well, but must stay optional and privacy-safe. v1 deliberately defers
AI drafting; this is the post-v1 shape.
- **Highest-value uses:** draft SMART objectives from a plain-language goal; capability suggestions
  *with a rationale* (supersedes the keyword `CapabilitySuggester`); draft scenario background +
  control-only ground truth; draft the MSEL injects from scenario+objectives; draft discussion
  questions / EEG critical tasks; AAR help (cluster observations → findings → corrective actions);
  coaching (rewrite a weak objective to be SMART; "explain this HSEEP term").
- **Online vs local (matters because we are offline-first + handle FOUO/CUI):**
  - *Local* (Ollama/ONNX on-device): private, offline, no per-use cost, safe for sensitive content;
    needs a capable machine + model download; quality below frontier models.
  - *Online* (Claude API etc.): higher quality, no local compute; but sends exercise content off the
    machine — unacceptable for FOUO/CUI, needs network + key + cost.
- **Posture to keep our principles:** off by default and fully optional; one `IAiAssistant` interface in
  Services with local + online implementations the user chooses, so the offline core stays untouched and
  testable; **prefer local for sensitive content; gate online behind explicit consent and disable it for
  FOUO/CUI-marked exercises;** everything AI produces is a **draft the planner confirms**, never
  auto-committed (same "suggest, you confirm" pattern as the capability chips). Ties to the deferred-scope
  note in CLAUDE.md ("AI drafting … deferred").

## Reusable roster / people library (2026-08-22, from Jim) — PARTLY DECIDED → D17
**Update (2026-08-22):** the **per-exercise assignment slice is done (D17)** — `Participant` now carries
`ExercisePosition` and `AssignedVenue`, and the C/E Handbook's controller/evaluator assignment matrix is
filled from the roster (evaluator→capability was already covered by `EvaluationGuide`).
**Update (2026-08-22): the persistent people library is now done too** — `LibraryPerson` +
`PeopleLibraryStore` (a local JSON address book under app-data), with the Organizations & People step
able to save a roster member to the library and add library people into the exercise (copied in, so each
exercise file stays self-contained). **This idea is fully delivered.**
Jim's idea: keep a **roster of people defined beforehand** that you draw from to staff an exercise, use
for **assignments in the planning documents**, and reuse **during the exercise**. Feasible — and it's the
piece the C/E Handbook is currently missing (the position→person→venue assignment matrix, and the
evaluator "capability assigned to evaluate", are left as FEMA's sample precisely because the model has no
assignment data yet). Two distinct layers, worth keeping separate:
- **Assignment within one exercise (near-term, small).** We already have `Participant` (name, role, org,
  contact). What's missing to fill the C/E assignment matrix + directories richly is **assignment detail**:
  position/title, function-or-venue, and (for evaluators) which capability they evaluate. Likely a small
  `Assignment` record or a few added fields on `Participant`. This unlocks the C/E Handbook assignment
  table and the EEG evaluator mapping.
- **A people library that persists across exercises (the "beforehand" part).** A personal address book of
  people/orgs (like corrective actions, it outlives one exercise file) that you import from when staffing a
  new exercise. Design tension with **single-source-of-truth + offline-first (F-series)**: an exercise file
  should stay self-contained, so the library is best modeled as a *convenience source you copy from* on
  add, not a live cross-file reference. Decide: copy-in vs. reference.
- **Scope boundary.** "Use during the exercise" for **sign-in, assignment lookup, feedback capture** is in
  scope (authoring/evaluation-adjacent, PLAN P5). Live **conduct-phase** use (inject delivery/simulation)
  stays deferred per the version scope — flag if the roster starts pulling us toward conduct.
- **Where it slots:** PLAN P5 already lists "Roster + participant-feedback capture reused for sign-in, C/E
  assignment, and feedback forms." This is that feature, made concrete. Recommend: finish the P2 document
  set first (AAR/IP, MSEL decision), then do the roster as the P5 build — but the small per-exercise
  assignment slice could come earlier if we want the C/E Handbook assignment matrix filled sooner.

## Context & direction (from 2026-08-08 brainstorm with Jim)
- **First/primary user:** Jim's ESV RACES/ARES group + served agency **McHenry County EMA**. Built to be
  usable by other small orgs too, but that first real user anchors v1.
- **North star (THE goal): simplicity — never feel lost or overwhelmed.** Jim's own experience filling out
  HSEEP forms became overwhelming; eliminating that feeling is the product's reason to exist. Rank
  simplicity/guidance ABOVE feature count when they conflict.
- **All exercise types** in scope (seminar → workshop → TTX → game → drill → FE → FSE), built
  **progressively** (spike one document/type, then expand). Jim has HSEEP in-person + IS training and some
  exercise-development experience — so he's a domain-informed user; lean on doctrine but he has opinions.
- **Usable by complete newcomers — no prior training required (CORE).** Must work for people who have NOT
  taken the HSEEP in-person or IS classes and are brand new to exercise planning. The app **teaches the
  process as you go** so a novice can produce a doctrine-correct exercise without a class. This is a key
  differentiator (FEMA's Exercise Builder and enterprise tools assume you already know HSEEP).
  Implications:
  - Every HSEEP term defined in **plain language, inline** (what's a core capability? SMART? MSEL? EEG?
    discussion- vs operations-based?) — tooltip/expandable "what is this?" + a glossary.
  - Each step explains **what it is, why it matters, and shows a filled-in example**; solve the blank-page
    "where do I even start" problem with examples/starter content.
  - Gentle **guardrails that enforce doctrine** so a novice can't easily produce something wrong (SMART
    helper, objective→capability required, coverage warnings) — teach by guiding, not by gatekeeping.
  - Consider a "first time? extra hand-holding" mode that experienced users (like Jim) can breeze through.
  - Ties to Jim's standing rules: inline field guidance (hams won't read a manual) + plain-language docs.
- **Design implications:**
  - **Guided, step-by-step builder (wizard)** with Back/Next, a progress indicator, and save/resume —
    not one giant intimidating form. (Matches Jim's proven preference in his other apps.)
  - **Progressive disclosure / complexity scales to the exercise:** pick the type first, then only show
    the steps and documents that type needs (a seminar asks far less than an FSE). Keep simple simple.
  - **Plain-language inline help + examples on every field**, and "you can change this later" reassurance.
  - Sensible defaults; nothing required that can be skipped.

## Proposed guided flow (DRAFT — react/edit)
1. **What kind of exercise?** (type) → determines which later steps + documents appear.
2. **The basics** — name, dates, location, sponsor, handling/FOUO level.
3. **What are you trying to accomplish?** — objectives (SMART helper) → pick core capabilities.
4. **Who's involved** — participating orgs; roster + roles.
5. **The scenario** — background; discussion-based → modules + discussion questions; ops-based → injects/MSEL.
6. **Evaluation** — EEGs auto-built from the objectives/capabilities you chose.
7. **Generate documents** — pick which, export to Word/PDF.
8. **(After the exercise)** enter findings → AAR/IP + corrective-action tracker.

## Screen 0 design — choose your route (mockup: `mockups/screen0-choose-route.html`) → F14
The true first screen. Two route cards with full plain-language descriptions:
- **Guided** (default, "recommended if you're new") — step-by-step, explains everything, examples, the
  "help me choose" type helper, hides jargon until explained.
- **Express** (experienced planners) — compact, HSEEP terms used directly, skips tutorials/helper.
Same data + same documents; route only changes guidance/verbosity; **switchable anytime, work carries
over**. Acronyms (SitMan/MSEL/EEG) removed from Guided Screen 1 in favor of plain terms ("discussion
guide," "event timeline," "evaluation sheets"); real names introduced later once understood.

Also on Screen 0: **remember the choice** (skip screen on repeat launch; changeable in Settings) → F15 —
**no login/account, local per-machine preference** (F7). Third path: **"Start from an example or a past
exercise"** (clone/template; ships with ready-made examples) → F16.

## Step 2 design — "The basics" (mockup: `mockups/screen2-the-basics.html`)
Guided path collects: exercise name (needed), date (optional), location (optional), who's running it
(needed; **prefilled from saved settings**), lead planner/POC (optional), and handling level (FOUO vs no
restriction, plain-language, defaults to FOUO). Each field has inline what/why/example help. Big reinforce
of the core value: **"You only type this once — it fills the cover/header of every document."** Express
shows the same fields as one compact form. Auto-save shown in the title bar.

## Step 3 design — "Your goals" (mockup: `mockups/screen3-your-goals.html`) → F17, F18
The make-or-break screen (objectives + core capabilities). Guided approach:
- **Fill-in-the-blank objective builder** ("By the end of the exercise, [who] will [do what]. We'll know
  it worked because [measure].") → writes a SMART objective. Plus **start-from-example** library. Live
  SMART check (guide, not gate). 2–4 objectives recommended. → F17
- **App suggests the core capability** from the objective (plain name first, formal HSEEP name secondary,
  "why this one?"); user confirms or picks from a friendly mission-area-grouped list. Never the cold 32. → F18
- Plain "what's an objective / what's a core capability" help inline.
- RESOLVED → F19: the one-line "purpose/scope" sentence lives at the **top of the Goals step** (optional;
  frames the objectives; seeds the document intro). Not in Basics.

## Screen 1 design — choose exercise type (mockup: `mockups/screen1-new-exercise.html`)
Two doors: **"Not sure? Let's figure it out"** helper + **pick directly** ladder. Type is changeable
anytime without losing work (→ F13). Reworked helper into a plain 2-question tree with concrete examples
and "not sure?" nudges (Jim: earlier wording was still confusing for a newcomer):
- **Q1: What do you mainly want to do?** "Talk it through" (discuss plans/what-ifs, nobody leaves their
  chair) vs "Practice actually doing it" (people/equipment actually used).
- **Q2 (talk-through):** just explain a plan → Seminar · build/update something together → Workshop ·
  walk through a pretend emergency & discuss → Tabletop (most common).
- **Q2 (practice):** one specific task → Drill · decision-makers coordinate from EOC, no field deploy →
  Functional · everyone deploys for real → Full-Scale.
- Each result shows a plain "what this is" + "what you'll produce" + a "What's a __?" link. Coaching:
  "pick the simplest type that meets your goal — you can run a bigger one next time" (teaches the
  progressive approach invisibly).
- OPEN: is the Q-tree wording now clear enough for a true novice? (Jim reviewing the mockup.)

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
- License undecided / all rights reserved for now → **F1**
- Standalone project, not part of FieldCommand → **F2**
- Stack C#/.NET + Avalonia + Open XML → **F3**
- "Enter once, generate all," single source of truth → **F4**
- Fill official templates, don't recreate layouts → **F5**
- Layered architecture / offline-first / v1 = authoring+eval not conduct → **F6, F7, F8**
- Primary user = ESV RACES/ARES + McHenry County EMA (generalizes) → **F9**
- North star = simplicity/never-overwhelmed (beats feature count); all 3 pains confirmed → **F10**
- Teaches-as-you-go, no prior HSEEP training required → **F11**
- All exercise types, built progressively; complexity scales to type → **F12**
