# HSEEP Exercise Planner User Manual

*How to use every part of the app, step by step — enter the exercise once, generate every document.*

*Generated December 13, 2026 · Markdown is the living source of truth.*


---


# 1. Getting Started

*The main window, how you move through the app, and the one idea that makes it all click.*

> **IN A NUTSHELL** — You fill in the exercise **once**, moving down the list of steps on the left. When you reach **Generate**, the app writes every HSEEP document your exercise needs — filled in, formatted, ready to use. Change something and regenerate; every document updates. That is the whole idea: **enter once, generate all.**


## What this app is for

Planning a FEMA **HSEEP** (Homeland Security Exercise and Evaluation Program) exercise normally means typing the same facts — the exercise name, dates, objectives, organizations, scenario — into five or more separate Word documents, and keeping them all in sync by hand. This app removes that. You enter each fact in **one** place, and it generates the Situation Manual, Exercise Plan, Controller/Evaluator Handbook, Master Scenario Events List, After-Action Report / Improvement Plan, and the rest, all from that single set of information.

You do not have to be an HSEEP expert. The app is organized as a series of plain-language **steps**, each one explaining what it is for, and it suggests answers where it can. A built-in **Help & glossary** step (the last one) defines every term.

> **NEW TO HSEEP?** — Read the short **Help & glossary** step first (it defines every term this manual uses), then come back here. You never have to memorize the jargon — it is always a click away.


## The main window

When the app opens, the window has three parts:

| Part of the window | Where | What it is |
| --- | --- | --- |
| The **toolbar** | Across the top (navy bar) | Buttons for starting, opening, and saving exercises: **New**, **New from example**, **Open…**, **Save**, **Save As…** |
| The **step list** | Down the left side | Every step of building an exercise, in order. Click one to open it. The step you are on is highlighted. |
| The **form** | The large area in the center | The fields for the step you are on. This is where you do your work. |
| The **status line** | Along the bottom | Short messages — for example “Saved Cascading Outage 2026.hseep.” or “New exercise.” |

> _[Figure: The main window with the toolbar labeled at top, the step list on the left, the Basics form in the center, and the status line at the bottom.]_


## Moving through the steps

The step list on the left is the heart of the app. Each entry shows the step name and a one-line description of what it is for. Click any step to jump to it — you can work in any order and return to earlier steps at any time. Nothing is locked, and nothing forces you to finish one step before starting another.

| Step | What you do there |
| --- | --- |
| **Basics** | Name the exercise; set its type, dates, location, sponsor, mission areas, and handling marking. |
| **Objectives** | Write each SMART objective and pick the core capabilities it exercises. |
| **Organizations & People** | List the participating organizations and the roster of people; reuse people from your library. |
| **Scenario** | Write the participant-facing background and the control-only ground truth. |
| **Scenario modules** | For discussion-based exercises: break play into modules with key issues and discussion questions. |
| **Schedule** | Build the agenda — times and activities. |
| **MSEL (injects)** | For operations-based exercises: the timed injects that drive play. |
| **Findings & Improvement Plan** | After the exercise: capture findings and track corrective actions to closure. |
| **Generate** | Review warnings, see which documents your exercise needs, and write them to a folder. |
| **Help & glossary** | A plain-language reference for every HSEEP term the app uses. |

> **WHICH STEPS APPLY TO ME?** — You do not need every step for every exercise. A discussion-based tabletop uses **Scenario modules**; an operations-based exercise uses the **MSEL** instead. Fill in what fits your exercise — the app only generates the documents your type needs, and leaves the rest alone.


## Creating, opening, and saving

Everything you do lives in a single exercise file with a **.hseep** ending — one file per exercise, which you own and can copy, back up, or email.

1. **Start a new exercise:** click **New** for a blank start, or **New from example** to begin from a complete, worked sample you can edit.
2. **Open an existing one:** click **Open…**, find your **.hseep** file, and open it. Its information fills every step.
3. **Save your work:** click **Save**. The first time, the app asks where to put the file and what to name it (it suggests a name from the exercise). After that, **Save** writes to the same file; **Save As…** makes a copy under a new name.
4. **Keep saving as you go.** There is no autosave, so click **Save** after any substantial change — just as you would with any document.

> **THE FASTEST WAY TO LEARN** — Click **New from example** now. It loads a full exercise — “Cascading Outage 2026” — with objectives, organizations, a scenario, injects, and an after-action finding already filled in. Click through the steps to see how a finished exercise looks, then use it as a template for your own by editing the fields and choosing **Save As…**.


## How the rest of this manual is organized

There is one chapter for each step, in the order the steps appear, and each chapter names every field and explains what it does and why it matters. After the step chapters come reference chapters: the **HSEEP documents** the app generates, **Troubleshooting & FAQ**, a **Glossary**, and a **Keyboard & Navigation** reference. You can read straight through, or jump to the chapter for the step you are on.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| The window did not open at all | That is an installation matter, not a usage one — see the **Installation Guide** (Start the App, and its Troubleshooting). |
| I do not see a step I expected | All ten steps are always listed on the left. If the list looks short, widen the window — the step list has a fixed width and the form area grows with the window. |
| I clicked New and lost my work | **New** starts a fresh exercise and does not save the old one. Always **Save** before starting or opening another exercise. There is no undo for **New**. |
| I am not sure where my file went | The first **Save** shows the folder and file name you chose. If unsure, use **Save As…** and deliberately pick a folder you will remember, such as your Documents folder. |


# 2. The Basics Step

*Name the exercise and set its type, dates, location, sponsor, mission areas, and handling.*

> **IN A NUTSHELL** — Basics is the identity of your exercise: its name, type, when and where it happens, who sponsors it, which mission areas it covers, and how sensitive it is. Only the **name** and **type** are truly required — fill in the rest as you know it. Everything here flows into the top of every generated document.


## Opening the step

Click **Basics** at the top of the step list on the left. The form appears in the center. You can change anything here later — the app never locks a field, and a reminder on the step says so.

> _[Figure: The Basics step with the Exercise name field at the top and the type, dates, and handling fields below.]_


## The fields, one by one

Fill in what you know; leave the rest for later. Here is every field on the form:

| Field | What it means / what to enter | Example |
| --- | --- | --- |
| **Exercise name** | The formal name of the exercise. Required. This appears on the cover and in the header of every document. | Cascading Outage 2026 |
| **Exercise type** | How the exercise is run, chosen from the seven HSEEP types (see below). Required. | Tabletop Exercise |
| **This is a complex exercise** | A toggle button. Click it when the exercise is large enough to need the conditional documents (see “complex,” below); when it is on it turns navy and shows a ✓. | (on for a complex tabletop) |
| **Purpose** | One plain sentence: what is this exercise about? It frames the objectives and seeds intro text. | Practise keeping the county connected when the power and phones go down. |
| **Scope** | The formal scope statement: who plays, what is covered, what is not. | A half-day tabletop at the county EOC with EMA and ESV RACES/ARES. |
| **Start date / End date** | Pick the dates from the calendar buttons. A single-day exercise uses the same date, or leave End blank. | September 12, 2026 |
| **Location** | Where the exercise is held. | McHenry County EOC, Woodstock, IL |
| **Sponsor organization** | The organization hosting or sponsoring the exercise. Appears on the cover banner and footer. | McHenry County Emergency Management Agency |
| **Threat or hazard** | The threat or hazard the exercise is built around. | Technological / long-duration power outage |
| **Mission areas** | Click each National Preparedness Goal mission area the exercise addresses (one or more); a chosen area turns navy and shows a ✓. Click it again to unchoose it. | Response, Recovery |
| **Handling / protective marking** | How sensitive the documents are (see below). The app stamps this on every document. | For Official Use Only |
| **Custom marking wording** | Only used when the handling is set to **Custom** — the exact wording to place on the documents. | LAW ENFORCEMENT SENSITIVE |

> **WRITE A PURPOSE FIRST** — A one-sentence **Purpose** — “what is this exercise about?” — makes every later step easier. It is the north star your objectives, scenario, and injects all point back to.


## Choosing the exercise type

Click the **Exercise type** dropdown and pick one of the seven HSEEP types. They run from the simplest, discussion-based formats to the most involved, operations-based ones:

| Type | Family | In brief |
| --- | --- | --- |
| **Seminar** | Discussion-based | Orient people to plans, authorities, or concepts. |
| **Workshop** | Discussion-based | Like a seminar, but produces a tangible product (a plan, an SOP). |
| **Tabletop Exercise** | Discussion-based | A facilitated, no-fault discussion of a scenario. Built around a Situation Manual. |
| **Game** | Discussion-based | A simulation of operations, often with competing teams. |
| **Drill** | Operations-based | Validate one function or capability in one organization. |
| **Functional Exercise** | Operations-based | Validate multiple functions at the command/EOC level; driven by an MSEL. |
| **Full-Scale Exercise** | Operations-based | Multi-agency, real-time, with actual mobilization under ICS. |

The type matters because it decides **which documents your exercise needs**. Discussion-based exercises center on a Situation Manual and scenario modules; operations-based exercises center on an Exercise Plan and the MSEL. The **Generate** step shows exactly which documents your chosen type calls for.

> **YOU CAN CHANGE THE TYPE ANY TIME** — Switching the type never discards your work. Information a type does not use (say, injects on a seminar) is simply kept and not generated — switch back and it is all still there.


### What “complex” changes

Turning on **This is a complex exercise** tells the app the exercise is involved enough to need the *conditional* documents — for a discussion-based exercise, that means the Controller/Evaluator Handbook, the MSEL, and the Exercise Evaluation Guides become required rather than optional. For operations-based exercises those are already required, so this setting mainly affects tabletops and games. The **Generate** step reflects your choice in the “Requirement” column.


## Setting the handling / protective marking

The **Handling / protective marking** dropdown controls the sensitivity banner stamped on your documents. Choose the one that matches your material:

| Choice | What appears on the documents |
| --- | --- |
| **None** | No marking is filled in — FEMA's own “[PROTECTIVE MARKING, AS APPROPRIATE]” prompt is left in place, so an unmarked document is a visible, deliberate choice rather than a silent omission. |
| **For Official Use Only** | “FOR OFFICIAL USE ONLY” is stamped on the cover, header, and footer as appropriate. |
| **Controlled Unclassified Information** | “CONTROLLED UNCLASSIFIED INFORMATION” is stamped in the same places. |
| **Custom** | Your exact wording from the **Custom marking wording** box is used — for a marking your jurisdiction requires. |

> **SENSITIVITY IS YOURS TO CONTROL** — The app stamps the marking you choose, but it never publishes, emails, or transmits anything. Handling generated documents appropriately — who receives them, how they are stored — is up to you.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| The **Generate** step later flags “the exercise needs a name” | Basics **Exercise name** is blank. It is the one always-required field; fill it in. |
| A document shows **[PROTECTIVE MARKING, AS APPROPRIATE]** | Handling is set to **None**. Choose a marking (or leave it, deliberately, if the document is unmarked). |
| I chose **Custom** but no marking appears | Type the wording into the **Custom marking wording** box — Custom uses that text. |
| The end date is before the start date | The Generate step will warn about this. Fix the dates on the calendar buttons. |
| The type dropdown shows odd names | The dropdown uses the official HSEEP names (for example “Full-Scale Exercise”). That is intentional — those are the doctrine names printed in the documents. |


# 3. The Objectives Step

*Write each SMART objective and pick the core capabilities it exercises — with suggestions.*

> **IN A NUTSHELL** — List what you want the exercise to achieve, one **SMART** objective at a time. For each objective, click the **core capabilities** it exercises — or click **Suggest** and let the app propose them from your objective's wording. Objectives are the backbone: the scenario, injects, and evaluation all trace back to them.


## Why objectives come first

In HSEEP, everything hangs off objectives. Each objective maps to one or more of the 32 **core capabilities**; those capabilities drive the evaluation guides and, ultimately, the After-Action Report. Get the objectives right and the rest of the exercise has a clear spine. The app surfaces coverage warnings later (on the **Generate** step) if an objective has no capability, or a capability is never exercised — so it is worth a little care here.


## The layout of the step

The step is split in two: a **list of objectives** on the left with **Add objective** and **Remove** buttons beneath it, and, when an objective is selected, its **editor** on the right.

> _[Figure: The Objectives step: the objectives list on the left, and on the right the objective statement box, the suggestion chips, and the capability buttons.]_


## Adding and removing objectives

1. Click **Add objective**. A new objective appears in the list and opens in the editor on the right.
2. Type the objective in the large **Objective (one SMART sentence)** box (see below).
3. Click the core capabilities it exercises (each one you choose turns navy with a ✓), or click **Suggest** first.
4. To add another, click **Add objective** again. To delete the selected one, click **Remove** (there is no undo, so remove deliberately).
5. Click a different objective in the list at any time to edit it — your changes are kept as you switch.


## Writing a SMART objective

Write each objective as a single sentence that is **SMART**: Specific, Measurable, Achievable, Relevant, and Time-bound. The box shows a faint template to follow when it is empty:

```
By the end of the exercise, [who] will [do what], measured by [how], within [time].
```

| SMART part | Ask yourself | In the example |
| --- | --- | --- |
| **Specific** | Who does what? | “the radio room will establish backup communications with all participating agencies” |
| **Measurable** | How will you know it happened? | “all participating agencies” (a countable target) |
| **Achievable** | Is it realistic for this exercise? | one radio room, one outage — yes |
| **Relevant** | Does it tie to a capability? | maps to Operational Communications |
| **Time-bound** | By when? | “within 30 minutes of the outage” |

A strong example: **“By the end of the exercise, the radio room will establish backup communications with all participating agencies within 30 minutes of the outage.”** The **Generate** step gently flags objectives that look like they might not be measurable or time-bound — as guidance, never as a blocker.

> **MEASURABLE AND TIME-BOUND** — Two quick wins make almost any objective stronger: include a **number or target** (“all agencies”, “within 15 minutes”, “100%”) and a **deadline** (“within 30 minutes”, “by the end of the exercise”). Those two are what the app's SMART checks look for.


## Picking core capabilities

Below the objective box is the list of the 32 core capabilities, each a button you click to choose it (it turns navy with a ✓; click again to unchoose). Every capability is shown in **plain language first, then its formal name** — for example “Warning the public — Public Information and Warning” — so you never have to decode doctrine vocabulary. Choose every capability this objective exercises (usually one, sometimes two).

> **NO SEPARATE CAPABILITIES STEP** — You do not manage a separate list of capabilities. The app builds the exercise's capability list automatically from the ones you choose here, so the mapping chain always stays consistent.


### Letting the app suggest capabilities

You do not have to scan all 32. Write the objective, then use the suggestion helper:

1. With an objective written and selected, look at the **Suggested from your objective** line above the capability list.
2. Click **Suggest**. The app reads your objective's wording and offers a short row of likely capabilities as clickable chips.
3. Click a chip to choose that capability instantly — the chip disappears once it is added.
4. Adjust by hand if you like: click any capability in the full list below to choose or unchoose it. Click **Suggest** again after editing the objective to refresh the chips.

> **SUGGEST, YOU CONFIRM** — The suggestions are a starting point, not a decision — you always confirm. If the objective mentions “communications,” expect **Operational Communications**; if it mentions “warn the public,” expect **Public Information and Warning**.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| **Suggest** offers nothing | The objective may be too short or vague, or already covered. Write a fuller sentence naming what is done (e.g. “communications”, “public warning”), then click **Suggest** again. |
| Generate warns “this objective isn't linked to a core capability” | Choose at least one capability for that objective (or use **Suggest**). The link is what lets the exercise be evaluated. |
| Generate warns an objective “may not be measurable / time-bound” | Add a number/target and a deadline to the sentence. These are warnings only — you can generate anyway. |
| I removed the wrong objective | There is no undo. If you have not saved, close without saving and reopen your last save; otherwise re-add it. Save often to make this painless. |
| A capability I want isn't in the chips | The chips are only the top matches. Scroll the full capability list below and click it directly. |


# 4. The Organizations & People Step

*List the participating organizations and the roster, and reuse people across exercises.*

> **IN A NUTSHELL** — List the **organizations** taking part, then the **people** on the roster. Roles, positions, and venues you set here feed the participant lists and the controller/evaluator assignments in the documents. Save people to your **library** once, and add them to any future exercise without retyping.


## The layout of the step

The step has three areas, stacked: **Participating organizations** at the top, the **Roster** in the middle, and **My people library** at the bottom. Organizations and Roster each work the same way — a list on the left with **Add** and **Remove** buttons, and an editor on the right for the selected item.

> _[Figure: The Organizations & People step showing the organizations list, the roster list with a selected person's editor, and the people library panel at the bottom.]_


## Participating organizations

Click **Add** under the organizations list to create one, then fill in its editor:

| Field | What it means / what to enter | Example |
| --- | --- | --- |
| **Name** | The organization's full name. | McHenry County Emergency Management Agency |
| **Acronym** | Its short form, if any. Used in the acronym appendix and in parentheses after the name. | MCEMA |
| **Level** | Which level of government or sector it belongs to (see below). Groups the participant appendix. | Local |
| **Jurisdiction** | For a **Local** organization, the named jurisdiction it belongs to. This fills FEMA's “Jurisdiction A/B” headings. | McHenry County |

The **Level** dropdown offers: Federal, State, Tribal, Territorial, Local, Non-Governmental, Private Sector, and Unspecified. In the generated participant appendix, organizations are grouped by level, and **Local** ones are gathered under their named **Jurisdiction** — so setting the level and jurisdiction produces a properly organized list automatically.

> **ACRONYMS FILL THEMSELVES** — You do not maintain an acronym list. The app builds each document's acronym appendix from the organization acronyms you enter here (plus the exercise type's abbreviation), skipping any FEMA already seeds.


## The roster

Click **Add** under the roster list to add a person, then fill in the editor. The roster feeds participant lists, the controller/evaluator directories, and the assignment matrix in the Controller/Evaluator Handbook.

| Field | What it means / what to enter | Example |
| --- | --- | --- |
| **Name** | The person's name. | Sam Okafor |
| **Role** | Their HSEEP role in the exercise (see below). | Controller |
| **Organization** | Which participating organization they belong to (pick from the ones you added above). | McHenry County EMA |
| **Exercise position** | The position they fill *in the exercise*, distinct from their day job — fills the C/E assignment matrix. | Lead Controller |
| **Assigned venue** | Where they are assigned during the exercise. | County EOC |
| **Job title** | Their normal day-job title. | Communications Manager |
| **Email / Phone** | Contact details — used in the staff directories. | controller@example.org |

The **Role** dropdown offers the HSEEP roles: Player, Controller, Evaluator, Facilitator, Observer, Actor, Simulator, Exercise Director, Planning Team, Senior Leader, and VIP. Roles decide where a person appears: for example, controllers and the exercise director fill the **Controller Directory** and the assignment matrix, evaluators fill the **Evaluator Directory**, simulators fill the **Simulation Cell Directory**, and players never appear among the control/evaluation staff.

> **POSITIONS DRIVE THE ASSIGNMENT MATRIX** — The **Exercise position** and **Assigned venue** are what fill the Controller/Evaluator Handbook's assignment matrix (Name · Role · Position · Venue). If you leave the position blank, the app falls back to the person's job title.


## Your people library

The **My people library** panel at the bottom is a reusable address book that persists across exercises, so you never retype the same people. It is stored privately on your own computer.


### Saving a person to the library

1. Select a person in the roster so their editor is showing.
2. Click **Save this person to my library** beneath the editor.
3. They appear in the **My people library** panel. Saving the same person again updates their saved entry rather than duplicating it.


### Adding a library person to this exercise

1. Find the person in the **My people library** list.
2. Click **Add to roster** next to their name. They are copied into this exercise's roster, and the app matches them to an existing organization by name if it can.
3. Set their **Role**, **Exercise position**, and **Assigned venue** for *this* exercise — those are specific to each exercise and are not stored in the library.
4. To remove someone from the library permanently, click **Remove** next to their name (this does not affect any exercise that already used them).

> **COPIED IN, NOT LINKED** — Adding from the library **copies** the person into your exercise, so each exercise file stays self-contained. Editing them in one exercise does not change the library entry or any other exercise; update the library with **Save this person to my library** when you want the change kept for next time.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| A person isn't showing in the participant appendix | The appendix lists **organizations**, not individuals. Make sure the person's organization is added and has a **Level** set; add people to the roster for the staff directories. |
| A controller/evaluator isn't in the C/E directory or matrix | Check their **Role** — only control/evaluation roles appear in those tables. Players and observers do not. |
| The assignment matrix shows a job title, not a position | Set the person's **Exercise position**; the matrix uses it, falling back to the job title when it is blank. |
| “Add to roster” didn't set the organization | The app matches by organization **name**. Add the matching organization first (same spelling), or set the person's Organization by hand after adding them. |
| My library looks empty on a new computer | The library lives on each computer. Copy your **people-library.json** file across (its location is in the Installation Guide), or save people again on the new machine. |


# 5. The Scenario Step

*The participant-facing background and the control-only ground truth — kept deliberately apart.*

> **IN A NUTSHELL** — Write two things: a short **Background** that is safe for participants to read, and a fuller **detailed ground truth** meant only for control and evaluation staff. The app keeps them apart so the detailed version never leaks into a player-facing document.


## Why the scenario is split in two

A scenario has two audiences with different needs. Players should know just enough background to react realistically; controllers and evaluators need the full picture — what really happens, when, and how it unfolds. If both lived in one block of text, every document would have to be hand-redacted. Instead, the app stores them separately and sends each to the right documents automatically.

> _[Figure: The Scenario step with the Background box above and the detailed ground truth box below.]_


## The two fields

| Field | Audience | Goes into | What to write |
| --- | --- | --- | --- |
| **Background (participant-facing)** | Players & observers | Situation Manual, Exercise Plan — and the overview of most documents | A short, plain overview (a few sentences): what has happened and its impact, safe for anyone to read. |
| **Detailed ground truth (control & evaluation staff only)** | Controllers & evaluators | Controller/Evaluator Handbook, and the scenario appendices of the operations documents | The full scenario: the complete sequence, timings, and details controllers and evaluators need — never shown to players. |

> **KEEP GROUND TRUTH OUT OF PLAYER DOCUMENTS** — Put anything players should **not** see in **detailed ground truth**, never in **Background**. The Background text appears in participant-facing documents such as the Situation Manual and Exercise Plan; the detailed ground truth does not.


## Writing the background

Keep it to two or three sentences that set the scene and the impact — for example: **“A derecho crosses the county and takes down the commercial power grid.”** This is the overview a participant reads to understand the situation; save the blow-by-blow for the ground truth or, for a discussion-based exercise, for the individual **scenario modules** (next chapter).


## Writing the detailed ground truth

Here you can be thorough. Describe the full sequence and the facts control staff must know to run and evaluate the exercise — for example: **“Control staff only: the outage lasts six hours and the primary repeater fails 90 minutes in.”** For operations-based exercises, the specific timed events belong in the **MSEL** step; for discussion-based exercises, the per-module events belong in **Scenario modules**. Use this field for the overall ground truth that ties them together.

> **WHERE DETAIL LIVES** — Think in layers: **Background** = the short public setup; **detailed ground truth** = the full picture for staff; **Scenario modules** or the **MSEL** = the specific timed events. Each layer feeds the documents that need it.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| Player documents are missing scenario text | The **Background** field is empty. Participant-facing documents draw their scenario overview from Background, not from the ground truth. |
| Sensitive detail appeared in a player document | It was typed into **Background**. Move it to **detailed ground truth**, which only reaches control/evaluation documents, and regenerate. |
| I have lots of timed events to capture | Don't cram them into these boxes. Use **Scenario modules** (discussion-based) or the **MSEL** step (operations-based) for timed, itemized events. |


# 6. The Scenario Modules Step

*Break a discussion-based exercise into modules with key issues and discussion questions.*

> **IN A NUTSHELL** — For a tabletop, workshop, or seminar, break play into **modules** — each a slice of the scenario with its **key issues** and **discussion questions**. These become the module sections of the Situation Manual. Operations-based exercises use the **MSEL** instead and can skip this step.


## What a module is

A discussion-based exercise usually moves through the scenario in stages — for example “The lights go out,” then “Warning the public.” Each stage is a **module**: a short slice of the scenario, the **key issues** it raises, and the **discussion questions** the facilitator puts to the room. The app turns each module into its own section in the Situation Manual.

> **IS THIS STEP FOR ME?** — Modules are for **discussion-based** exercises (Seminar, Workshop, Tabletop, Game). If you are running an operations-based exercise (Drill, Functional, Full-Scale), skip this step and use the **MSEL (injects)** step instead.


## The layout of the step

A **list of modules** on the left, with **Add module** and **Remove** buttons, and an editor on the right for the selected module.

> _[Figure: The Scenario Modules step with the module list on the left and the title, key issues, and discussion questions boxes on the right.]_


## Adding a module

1. Click **Add module**. A new module appears in the list and opens in the editor.
2. Give it a **Module title** — a short name for this stage of the scenario.
3. Fill in **Key issues**, one per line.
4. Fill in **Discussion questions**, one per line.
5. Add more modules with **Add module**, in the order you want them to run. Remove the selected one with **Remove** (no undo).


## The fields

| Field | What it means / how to fill it | Example |
| --- | --- | --- |
| **Module title** | A short name for this stage of the scenario. | The lights go out |
| **Key issues (one per line)** | The short points that summarize what just happened and what players must grapple with. Put each on its own line. | The EOC is on generator power.\nCellular service cannot be relied on. |
| **Discussion questions (one per line)** | The questions the facilitator asks the room during this module. One per line. | What is the backup path to each agency?\nWho staffs the radio room? |

> **ONE PER LINE** — In the **Key issues** and **Discussion questions** boxes, press Enter between items — each line becomes its own bullet or numbered question in the Situation Manual. Blank lines are ignored.

> **KEEPING IT SIMPLE** — The step keeps discussion questions as one shared set per module (asked of everyone). Grouping questions by functional group, and per-module timed scenario events, are handled in the generated template's prompts — the app preserves any such detail already in an exercise you opened, and leaves FEMA's prompts where you have not filled them in.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| My Situation Manual has empty module sections | Add modules here and give each key issues and questions. Empty modules leave FEMA's prompts in place so the document is still a usable draft. |
| Questions all ran together on one line | Put each question on its **own line** (press Enter between them) in the Discussion questions box. |
| I don't see this step's output in my documents | Modules feed the **Situation Manual**, which is a discussion-based document. Operations-based exercise types don't generate a SitMan — that is expected. |
| I removed a module by mistake | There is no undo. Re-add it, or if unsaved, reopen your last save. Save frequently. |


# 7. The Schedule Step

*Build the agenda — times and activities — that fills the schedule appendix.*

> **IN A NUTSHELL** — List the running order for the day — registration, briefings, modules, breaks, the hotwash — as timed **agenda items**. Each item either names its own **activity** or **runs a module** (taking that module's title). This fills the schedule appendix in the Situation Manual, Exercise Plan, and Controller/Evaluator Handbook.


## The layout of the step

A **list of agenda items** on the left, with **Add item** and **Remove** buttons, and an editor on the right for the selected item. Items appear in the order you add them, which is the order they will read in the schedule.

> _[Figure: The Schedule step with the agenda list on the left and the start/end time, activity, and module fields on the right.]_


## Adding an agenda item

1. Click **Add item**. A new line appears in the list and opens in the editor.
2. Enter a **Start time** and, if you like, an **End time**.
3. Either type an **Activity** (like “Registration”) or, if this slot runs a scenario module, pick the module from the **…or this slot runs a module** dropdown.
4. Add the next item with **Add item**. Remove the selected one with **Remove** (no undo).


## The fields

| Field | What it means / how to fill it | Example |
| --- | --- | --- |
| **Start time** | When the item begins. Type it in plain form; the app reads it leniently. | 8:30 AM (or 08:30, or 13:00) |
| **End time** | When it ends. Optional — leave blank for a point-in-time item. | 9:00 AM |
| **Activity** | What happens in this slot, when it is not a module. | Registration, Player Brief, Hotwash |
| **…or this slot runs a module** | Instead of an activity, choose a scenario module. The schedule then shows the module's title. | The lights go out |

> **TYPING TIMES** — You can type times naturally — “**8:30 AM**”, “**8:30**”, or 24-hour “**13:00**” all work. If a time is left blank or can't be read, that slot's time simply appears empty rather than causing an error.

> **ACTIVITY OR MODULE — NOT BOTH** — If you choose a module for a slot, the schedule uses the **module's title** and ignores the typed Activity. Use Activity for non-module items (registration, briefings, breaks, hotwash); use the module dropdown for the slots that actually run your scenario modules.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| A schedule row shows a blank time | The **Start time** was empty or unreadable. Re-type it (e.g. “9:00 AM”). |
| A row shows the wrong title | If a **module** is selected for that slot, it uses the module's title, not the Activity text. Clear the module choice to use the Activity instead. |
| The module dropdown is empty | You have no scenario modules yet. Add them on the **Scenario modules** step first; they then appear here. |
| Items are out of order | Items read in the order they were added. Remove and re-add to reorder (a drag-to-reorder is a future enhancement). |


# 8. The MSEL (Injects) Step

*The timed injects that drive an operations-based exercise, in scenario-time order.*

> **IN A NUTSHELL** — The **Master Scenario Events List (MSEL)** is the ordered list of **injects** — scripted events delivered during play. Each inject has a scenario time, a synopsis, and can name the controller who delivers it and the objective it exercises. The app writes them, sorted by time, into a spreadsheet MSEL. Discussion-based exercises use **Scenario modules** instead and can skip this step.


## What the MSEL is

In an operations-based exercise, play is driven by **injects**: “the primary repeater goes off the air,” “the water utility requests a boil order,” and so on. The MSEL is the master list of those events in the order they occur. Controllers work from it during the exercise. The app generates the MSEL as an **Excel spreadsheet** so control staff can sort and filter it live.

> **IS THIS STEP FOR ME?** — The MSEL is for **operations-based** exercises (Drill, Functional, Full-Scale), and for complex tabletops/games. Simple discussion-based exercises drive play through **Scenario modules** instead.


## The layout of the step

A **list of injects** on the left — each showing its scenario time and synopsis — with **Add inject** and **Remove** buttons, and an editor on the right for the selected inject.

> _[Figure: The MSEL step with the inject list on the left (times and synopses) and the inject editor on the right.]_


## Adding an inject

1. Click **Add inject**. A new inject appears, pre-set a few minutes after the last one, and opens in the editor.
2. Set the **Scenario time (minutes from StartEx)** — how many minutes after the start of play this inject occurs.
3. Write the **Event synopsis** — what happens.
4. Fill in the optional fields: controller instructions, responsible controller, intended recipient, expected response, the objective it exercises, and notes.
5. Add more with **Add inject**. Remove the selected one with **Remove** (no undo).


## The fields

| Field | What it means / what to enter | Example |
| --- | --- | --- |
| **Scenario time (minutes from StartEx)** | Minutes after the start of play. Stored as an offset, so the MSEL survives a change of exercise date. Injects are listed and generated in time order. | 0, 25, 70 |
| **Event synopsis** | What the inject is — the event delivered to players. | Cellular service fails countywide. |
| **Controller instructions** | What the controller does to deliver the inject. | Call the EOC on the control line. |
| **Responsible controller** | The controller who delivers it — chosen from your roster. | Sam Okafor |
| **Intended recipient** | The player or position the inject is aimed at. | Radio Room |
| **Expected response** | What you expect players to do in response. | Radio room activates the backup net. |
| **Exercises objective** | The objective this inject drives — chosen from your objectives. This also counts toward capability coverage. | Establish backup communications… |
| **Notes (planned vs. actual)** | Free notes — for example planned versus what actually happened. | Planned. |

> **SCENARIO TIME, NOT CLOCK TIME** — Enter **minutes from the start of play** (StartEx), not a clock time. Inject one is usually 0; a later event might be 25 or 70. Because these are offsets, moving the exercise to a different date needs no changes to the MSEL.

> **LINK THE OBJECTIVE** — Setting **Exercises objective** on your injects is what lets the app confirm each capability is actually exercised. On the Generate step, a capability that no inject drives is flagged — so linking objectives here clears those coverage warnings.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| Injects are in the wrong order | They sort by **Scenario time**. Adjust the minutes; the list and the generated MSEL reorder automatically. |
| The controller dropdown is empty | Add people to the **roster** first (Organizations & People). Controllers you add there appear here. |
| The objective dropdown is empty | Add objectives first (Objectives step); they populate the **Exercises objective** dropdown. |
| Generate warns a capability “is never exercised by an inject” | Add an inject that drives that capability's objective, or set **Exercises objective** on an existing inject. It is a warning, not a blocker. |
| My MSEL came out as a spreadsheet, not Word | That is intentional — the MSEL is generated as an **.xlsx** so control staff can sort and filter it during play. |


# 9. The Findings & Improvement Plan Step

*Capture after-action findings and track corrective actions to closure.*

> **IN A NUTSHELL** — After the exercise, record what worked and what to improve as **findings**. Turn each area for improvement into a **corrective action** with an owner, a due date, and a status. The app builds the After-Action Report / Improvement Plan from these, and tracks the actions to closure — even across exercises.


## The two halves of the step

The step has two sections stacked: **Findings** at the top and the **Improvement Plan (corrective actions)** below it. Each works as a list with **Add** and **Remove** buttons and an editor for the selected item. Between them sits a live **tracker summary**.

> _[Figure: The Findings & Improvement Plan step: the findings list and editor above, the corrective actions list and editor below, with the tracker summary line between them.]_


## Findings

A **finding** is one observation from the exercise — either a strength or an area for improvement. Click **Add finding**, then fill in the editor:

| Field | What it means / what to enter | Example |
| --- | --- | --- |
| **Kind** | **Strength** (something that went well) or **Area for Improvement** (a gap to fix). Only areas for improvement drive corrective actions. | Area for Improvement |
| **Observation** | State the problem or the strength plainly — no recommendation here; that goes in the corrective action. | The backup radio net took 41 minutes to establish. |
| **Analysis / root cause** | Optional — why it happened. | The backup repeater's power hadn't been tested since installation. |
| **Objective** | The objective this finding relates to (from your objectives). | Establish backup communications… |
| **Core capability** | The capability the finding is about (from the 32). | Operational Communications |
| **Reference** | A supporting plan, policy, procedure, or authority. | County EOP, Annex B |

> **OBSERVATION vs. ACTION** — Keep the **Observation** about *what happened* (“the net took 41 minutes”). Put *what to do about it* (“test the repeater quarterly”) in a **corrective action** below. HSEEP separates these on purpose, and so does the AAR/IP.


## Corrective actions (the Improvement Plan)

Each area-for-improvement finding gets one or more **corrective actions** — the specific fixes, each with an owner and a due date. Click **Add action**, then fill in the editor:

| Field | What it means / what to enter | Example |
| --- | --- | --- |
| **Answers finding** | Which finding this action addresses (pick from your findings). | The backup radio net took 41 minutes… |
| **Corrective action** | The specific fix. | Test the backup repeater's power quarterly. |
| **Responsible organization** | Who owns the fix (from your organizations). | ESV RACES/ARES |
| **Point of contact** | The named person accountable. | Radio Officer |
| **Status** | Not Started, In Progress, Completed, or Cancelled. | In Progress |
| **Due date** | The target date. Pick from the calendar. | December 31, 2026 |
| **Completed on** | The date it was finished — set automatically in spirit when you mark it Completed; fill it in when done. | (blank until done) |
| **Notes** | Any extra detail. | First test scheduled for October. |

> **TRACKED TO CLOSURE — ACROSS EXERCISES** — Corrective actions outlive the exercise that raised them. The app can track them across every exercise you build, so an action from last quarter's tabletop stays visible until it is Completed or Cancelled.


## The tracker summary

Between the two sections is a one-line **tracker summary** — for example “3 action(s): 2 open, 1 completed, 0 cancelled — 1 overdue.” Click **Refresh tracker** to recompute it after you add or change actions. “Overdue” means an open action whose due date has passed as of today.

| Status | Counts as | Means |
| --- | --- | --- |
| **Not Started** | Open | Accepted but not begun. |
| **In Progress** | Open | Being worked. |
| **Completed** | Closed | Done — best paired with a Completed-on date. |
| **Cancelled** | Closed | Closed without completing. |


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| A strength appeared in the Improvement Plan matrix | It shouldn't — only **Area for Improvement** findings feed the matrix. Check the finding's **Kind**. |
| The tracker summary looks stale | Click **Refresh tracker** after adding or editing actions. |
| Generate warns “completed but has no completion date” | Set the **Completed on** date for any action marked **Completed**. |
| The “Answers finding” dropdown is empty | Add at least one **finding** first; corrective actions attach to findings. |
| An action shows as overdue unexpectedly | “Overdue” = open and past its **Due date** as of today. Update the status or the due date. |


# 10. The Generate Step

*Review the checks, see which documents your exercise needs, and write them to a folder.*

> **IN A NUTSHELL** — The Generate step shows two things: the **Checks** (any errors and gentle warnings) and the **document plan** (which documents your exercise type needs). Turn on **Also generate optional documents** if you want them too, click **Choose folder & generate…**, pick a folder, and the app writes every document it can — filled in and formatted.


## Opening the step

Click **Generate** — the last authoring step. The app re-checks your exercise and lists the documents each time you open the step, so what you see is always current.

> _[Figure: The Generate step showing the Checks panel at top, the document plan table in the middle, and the generate controls at the bottom.]_


## The Checks

The top panel lists anything worth your attention, from two sources: **structural errors** (the exercise contradicts itself — a dangling reference, an end date before the start) and **quality warnings** (SMART and coverage advice). If there is nothing to report, it simply says so.

| Severity | Meaning | Does it block generating? |
| --- | --- | --- |
| **Error** | The model contradicts itself — for example the exercise has no name, or a finding points at an objective that no longer exists. | No — but fix these; they usually indicate a real mistake. |
| **Warning** | Guidance — an objective that may not be measurable, a capability no inject exercises, no objectives yet. | No. Warnings never block you; they teach. |

Each row shows the severity, a plain-language message, and where it is (for example “Objectives[2].Statement”). Click **Re-check** any time to refresh the list after making changes on other steps.

> **WARNINGS NEVER STOP YOU** — You can generate a working draft at any point, even with warnings — a half-finished exercise still produces useful documents, with FEMA's prompts left where you haven't filled something in. The checks are there to guide you toward a stronger exercise, not to gatekeep.


## The document plan

The middle panel lists every document your exercise **type** calls for, with three columns:

| Column | What it tells you |
| --- | --- |
| **Document** | The document's short name — SitMan, ExPlan, C-E Handbook, MSEL, EEGs, Extent of Play, Facilitator Guide, Participant Feedback, AAR-IP. |
| **Requirement** | How strongly your type needs it: **Required**, **Optional**, or a conditional note (for example required once the exercise is marked complex). |
| **Status** | **Will generate** (required and the app can produce it), **Optional** (produced only if you ask), or **Not yet supported** (on the roadmap but not built yet). |

> **WHY SOME DOCUMENTS AREN'T LISTED** — The plan reflects your **exercise type** from the Basics step. A discussion-based tabletop lists the Situation Manual; an operations-based exercise lists the Exercise Plan and MSEL instead. Change the type on Basics and the plan updates.


## Generating the documents

1. If you want the optional documents as well as the required ones, click **Also generate optional documents** so it turns navy with a ✓.
2. Click **Choose folder & generate…**.
3. Pick the folder where you want the documents written (a fresh folder named for the exercise works well), and confirm.
4. Watch the status line: it reports how many documents were written and where — for example “Generated 5 document(s) into …”.
5. Open that folder to find your Word (.docx) documents and the Excel (.xlsx) MSEL, each filled in and formatted.

> **WHAT “FILLED IN” MEANS** — Every fact you entered lands in the right place in every document. Anything you left blank keeps FEMA's own prompt text (often shown in [brackets]) so the document is still a usable working draft — fill the field and regenerate to replace the prompt.


## Troubleshooting

| Symptom | What to do |
| --- | --- |
| **Choose folder & generate…** is greyed out | The FEMA template library wasn't found. See the Installation Guide (keep the templates folder with the app). You can still author and save meanwhile. |
| A required document shows **Not yet supported** | That document is on the roadmap but not built yet; everything else still generates. Nothing is hidden — the plan shows the whole set honestly. |
| Documents still contain **[bracketed]** prompts | Those are fields you haven't filled in yet, left as FEMA's guidance. Fill them on the relevant step and regenerate. |
| The status line says a generation error | Read the message — it names the problem. Most often it is a locked file (close the document in Word) or a folder you can't write to (pick another). |
| Nothing generated / “Nothing to generate yet” | Add objectives and details first — an empty exercise has little to produce. Fill in the earlier steps, then generate. |


# 11. The HSEEP Documents

*A reference for every document the app generates — what it is, who reads it, and what feeds it.*

> **IN A NUTSHELL** — The app fills FEMA's official templates to produce up to nine documents. Which ones your exercise gets depends on its **type** (and whether it is marked complex). This chapter is a plain-language reference for each, and points to the steps that fill it.


## The document set at a glance

| Document | Who reads it | What it is |
| --- | --- | --- |
| **Situation Manual (SitMan)** | Players (discussion-based) | The participant handbook for a tabletop/seminar/workshop: background, objectives, and the module discussion questions. |
| **Exercise Plan (ExPlan)** | Players & observers (operations-based) | The “how it runs” document — roles, schedule, participants — deliberately without the detailed scenario. |
| **Controller/Evaluator (C/E) Handbook** | Control & evaluation staff | The staff's guide: overview, detailed scenario, staff directories, and the assignment matrix. |
| **Master Scenario Events List (MSEL)** | Controllers | The timed injects that drive an operations-based exercise — an Excel spreadsheet you can sort and filter. |
| **Exercise Evaluation Guides (EEGs)** | Evaluators | One guide per capability, with its targets and critical tasks and space to rate performance — delivered as a zip of documents. |
| **Extent of Play Agreement (XPA)** | Each participating org | How far an organization will play — its objectives, scenario overview, and participant list. |
| **Facilitator Guide** | The facilitator | A script for running a discussion-based exercise's slide deck. |
| **Participant Feedback Form** | Every participant | The form participants fill in afterward — the app stamps the identity header; participants complete the rest. |
| **After-Action Report / Improvement Plan (AAR/IP)** | Everyone, after | What happened, the capability analysis, and the Improvement Plan matrix of corrective actions. |


## Which steps feed which documents

Because you enter each fact once, a single step often feeds many documents. This table shows where each document's content comes from:

| Document | Fed mainly by these steps |
| --- | --- |
| **SitMan** | Basics, Objectives, Scenario (background), Scenario modules, Schedule, Organizations & People |
| **ExPlan** | Basics, Objectives, Scenario (detailed), Schedule, Organizations & People |
| **C/E Handbook** | Basics, Objectives, Scenario (both), Organizations & People (roles/positions/venues) |
| **MSEL** | MSEL (injects), plus Objectives and the roster for the links |
| **EEGs** | Objectives → capabilities (and their targets/critical tasks) |
| **Extent of Play** | Basics, Objectives, Scenario, Organizations & People |
| **Facilitator Guide** | Basics, Objectives |
| **Participant Feedback** | Basics (identity only) |
| **AAR/IP** | Basics, Objectives, Scenario (background), Findings & Improvement Plan |

> **ONE EDIT, MANY DOCUMENTS** — Change the exercise name once and it updates in every document's cover and header. Fix an objective once and it updates in the SitMan, the ExPlan, the C/E Handbook, the EEGs, and the AAR/IP. That is the whole point of the app.


## Why some documents keep [bracketed] prompts

The app fills FEMA's official templates rather than recreating them. Anything you have not entered keeps FEMA's own **[bracketed prompt]** — the guidance text that tells a planner what belongs there. That is deliberate: a partly finished exercise still produces a usable working draft, with clear reminders of what is left to do, instead of mysterious blanks. Fill the field on the relevant step and regenerate to replace the prompt with your content.

Some prompts are meant to stay. FEMA's standing guidance — the standard exercise assumptions, the SimCell colour codes, the safety and briefing boilerplate, the slide-by-slide facilitator notes, and the evaluator's own narrative in the AAR — is left for you to keep or adapt, because it is guidance, not data the app can fill. So even a fully authored exercise will legitimately contain some bracketed guidance in those documents.


## Notes on two special formats

- **The MSEL is a spreadsheet (.xlsx).** FEMA ships the MSEL only as a spreadsheet, and control staff sort and filter it during play, so the app generates a real Excel file with the doctrinal columns — banner, frozen header, and autofilter included.
- **The EEGs come as a zip.** There is one Evaluation Guide per capability, drawn from different FEMA templates by mission area, so the app packages the set into a single .zip — one Word document inside per capability your exercise exercises.


# 12. Troubleshooting & FAQ

*The common questions and snags, gathered in one place, with the exact answer for each.*


## Frequently asked questions

| Question | Answer |
| --- | --- |
| Do I need an internet connection? | No. The app runs entirely on your computer, needs no account, and never sends anything anywhere on its own. |
| Do I have to fill in every step? | No. Fill in what fits your exercise. The app generates only the documents your **type** needs and leaves the rest; unfilled fields keep FEMA's prompts. |
| Can I change the exercise type later? | Yes, any time. Nothing is discarded — information a type doesn't use is kept and simply not generated. |
| Where are my files? | Your exercises are the **.hseep** files you saved (you chose the folder). Generated documents are in the folder you picked on the Generate step. Your people library is in your user-config folder (see the Installation Guide). |
| Is there an autosave? | No — click **Save** as you work, like any document. Save before **New** or **Open**, which replace the current exercise. |
| Why do documents still show [bracketed] text? | Those are fields you haven't filled in (kept as FEMA's guidance) or FEMA's standing boilerplate that is meant to stay. Fill the field and regenerate to replace your own prompts. |
| Can two people share a people library? | The library is per-computer. You can copy the people-library.json file between computers (see the Installation Guide) to share it. |
| Does the app send anything to FEMA or the cloud? | Never. It is offline-first by design and has no telemetry. |


## Symptom → fix

| Symptom | Fix / where to look |
| --- | --- |
| The app won't open at all | That's installation, not usage — see the **Installation Guide** (Start the App, and its Troubleshooting). |
| **Generate** button is greyed out | The FEMA template library wasn't found. Keep the **templates/hseep-2020** folder with the app (Installation Guide). |
| A required document is “Not yet supported” | It is on the roadmap but not built yet; everything else still generates. |
| A capability shows a coverage warning | Either no objective points at it, or (for operations-based) no inject exercises it. Link an objective (Objectives step) or add/point an inject (MSEL step). |
| An objective is flagged as not measurable/time-bound | Add a number/target and a deadline to the sentence. Warnings don't block generating. |
| A person isn't in a document I expected | Check their **Role** (only staff roles appear in C/E directories) and that their organization has a **Level** (for the participant appendix). |
| Sensitive text showed in a player document | It was in **Scenario → Background**. Move it to **detailed ground truth** and regenerate. |
| I lost work after clicking New/Open | Those replace the current exercise and there's no undo. Save first next time; reopen your last save to recover. |
| A generated file wouldn't overwrite | It was open in Word/Excel. Close it and generate again, or generate into a fresh folder. |

> **THE FASTEST DIAGNOSIS** — When a document isn't right, open the **Generate** step and read the **Checks** panel — it names errors and warnings with the exact field they point to (for example “Objectives[2].Statement”). Fix there, then regenerate.


## When a document still isn't right

- **A field is blank / shows a prompt:** fill it on the step that feeds that document (see the “Which steps feed which documents” table in the previous chapter), then regenerate.
- **A whole section is missing:** it may be a section this exercise type doesn't use (for example, module sections on an operations-based exercise), or a document that's still on the roadmap.
- **FEMA boilerplate remains:** standing guidance (assumptions, colour codes, facilitator slide notes, AAR narrative) is meant to be kept or adapted by you — that's expected even in a finished exercise.
- **Formatting looks off after you edited in Word:** once you add screenshots or hand-edits in Word, don't regenerate over them — the app rebuilds the document from scratch each time.


# 13. Glossary

*Every HSEEP term the app uses, in plain language.*

> **ALSO IN THE APP** — This same glossary is built into the app as the **Help & glossary** step, so a definition is always one click away while you work.


## Terms

| Term | Plain-language meaning |
| --- | --- |
| **HSEEP** | Homeland Security Exercise and Evaluation Program — FEMA's standard way to plan, run, and learn from preparedness exercises. This app follows it so your documents come out doctrine-correct. |
| **Exercise type** | How the exercise is run, simplest to most involved: Seminar, Workshop, Tabletop, Game (discussion-based), then Drill, Functional, Full-Scale (operations-based). The type decides which documents you need. |
| **Discussion-based** | An exercise that talks through a scenario — led by a facilitator, built around a Situation Manual. |
| **Operations-based** | An exercise that actually does things in real time — driven by a Master Scenario Events List. |
| **Complex exercise** | A larger exercise that needs the conditional documents (C/E Handbook, MSEL, EEGs) even when it is discussion-based. Set by a toggle button on the Basics step. |
| **Objective** | One clear thing you want the exercise to achieve, written SMART: Specific, Measurable, Achievable, Relevant, Time-bound. |
| **SMART** | The five qualities of a good objective: Specific, Measurable, Achievable, Relevant, Time-bound. |
| **Core capability** | One of the 32 national capabilities (like Operational Communications). Each objective ties to the capability it exercises; the app suggests likely ones from your wording. |
| **Capability target** | The performance standard a capability is held to during the exercise. |
| **Critical task** | A specific action an evaluator watches for under a capability. Critical tasks drive the EEGs and the MSEL. |
| **Mission areas** | The five phases of emergency management: Prevention, Protection, Mitigation, Response, Recovery. |
| **SitMan (Situation Manual)** | The participant handbook for a discussion-based exercise. |
| **ExPlan (Exercise Plan)** | The “how it runs” document for an operations-based exercise, for players and observers. |
| **C/E Handbook** | Controller/Evaluator Handbook — the control and evaluation staff's guide, with the full scenario and assignments. |
| **MSEL** | Master Scenario Events List — the timed injects that drive an operations-based exercise, in scenario-time order. |
| **Inject** | One scripted event delivered during play, with who delivers it and the response you expect. |
| **EEG** | Exercise Evaluation Guide — an evaluator's data-collection form for one capability. |
| **AAR/IP** | After-Action Report / Improvement Plan — what happened, what to improve, and the corrective actions to fix each gap. |
| **Finding** | An observation from the exercise: a strength or an area for improvement. |
| **Corrective action** | A specific fix for an area for improvement, with an owner and a due date, tracked to closure. |
| **Extent of Play Agreement** | A short agreement with a participating organization about how far it will play. |
| **Facilitator Guide** | A script for running a discussion-based exercise's slide deck. |
| **Functional group** | How the room is split for discussion (e.g. Radio Room, Public Information). |
| **Participant role** | A person's part in the exercise: Player, Controller, Evaluator, Facilitator, Observer, Actor, Simulator, Exercise Director, Planning Team, Senior Leader, or VIP. |
| **FOUO / CUI** | Handling markings for sensitive material: For Official Use Only / Controlled Unclassified Information. The app stamps them; it never publishes or sends anything. |
| **StartEx** | The start of exercise play — scenario times in the MSEL are measured in minutes from StartEx. |
| **Enter once, generate all** | The idea behind this app: enter the exercise information one time, and it fills every HSEEP document for you. |
| **.hseep file** | The single file that holds one whole exercise — safe to copy, back up, or move. |


# 14. Keyboard & Navigation Reference

*How to move around the app, and the standard keys that work in every form.*

> **IN A NUTSHELL** — Everything is reachable by mouse and by the standard keys your operating system already uses — **Tab** to move between fields, **Space** to switch a toggle button on or off, **Enter** for a new line in the multi-line boxes, and the usual copy/paste. There are no special shortcuts to memorize.


## The navigation model

The app has one window and three interactive regions. You never leave the window; you move between steps in the left list, and act with the toolbar at the top.

| Region | How you use it |
| --- | --- |
| **Toolbar** (top) | Click a button: New, New from example, Open…, Save, Save As…. These act on the whole exercise. |
| **Step list** (left) | Click a step to open it. Use the mouse, or click a step then use the **arrow keys** to move between steps once the list has focus. |
| **Form** (center) | Click into a field and type. **Tab** moves to the next field; **Shift+Tab** moves back. |


## Standard keys that work everywhere

| Key | What it does |
| --- | --- |
| **Tab** / **Shift+Tab** | Move to the next / previous field or control. |
| **Space** | Switch the focused toggle button on or off (for example a mission area, or “This is a complex exercise”); open a focused dropdown. |
| **Up / Down arrows** | Move the selection in a list (steps, objectives, roster, injects, …) or a dropdown. |
| **Enter** | In a multi-line box (Purpose, Scope, key issues, questions, synopsis, …), start a new line — one item per line where the field expects a list. |
| **Ctrl+C / Ctrl+V / Ctrl+X** | Copy / paste / cut in any text field (⌘C / ⌘V / ⌘X on a Mac). |
| **Ctrl+A** | Select all text in the focused field (⌘A on a Mac). |
| **Home / End**, **PageUp / PageDown** | Move within a text field or scroll a long form. |

> **NO CUSTOM SHORTCUTS YET** — This version has no app-specific keyboard shortcuts (for example there is no Ctrl+S to save yet) — use the toolbar's **Save** button. Custom shortcuts are a possible future enhancement.


## Full button reference

| Where | Button / control | What it does |
| --- | --- | --- |
| Toolbar | **New** | Start a fresh, empty exercise (replaces the current one — save first). |
| Toolbar | **New from example** | Load the complete worked example to learn from or adapt. |
| Toolbar | **Open…** | Open a saved **.hseep** exercise. |
| Toolbar | **Save** / **Save As…** | Save the exercise; Save As… writes a new copy. |
| Most steps | **Add … / Remove** | Add or remove an item in that step's list (objective, organization, person, module, agenda item, inject, finding, action). |
| Objectives | **Suggest** / capability chips | Suggest capabilities from the objective; click a chip to add it. |
| Organizations & People | **Save this person to my library** / **Add to roster** / **Remove** | Move people between the exercise roster and your reusable library. |
| Findings | **Refresh tracker** | Recompute the open/completed/overdue summary. |
| Generate | **Re-check** | Refresh the checks and the document plan. |
| Generate | **Also generate optional documents** | Include optional documents when generating. |
| Generate | **Choose folder & generate…** | Pick a folder and write the documents. |
