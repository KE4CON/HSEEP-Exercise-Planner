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
*(none yet — application code not started; project is at the planning stage)*
