# FEMA HSEEP Templates — 2020 doctrine, 508 versions

The official HSEEP template library, used as the **generation templates** the app fills (decision F5:
fill FEMA's templates, never hand-recreate their layout).

## Provenance

| Field | Value |
|---|---|
| Source | FEMA PrepToolkit — <https://preptoolkit.fema.gov/web/hseep-resources> |
| Downloaded | 2026-08-09, as the library-wide `HSEEP-Templates.zip` |
| Doctrine | HSEEP 2020 revision — **the current library**, confirmed by Jim at download time |
| Contents | 95 files across the six phase folders (74 `.docx`, 15 `.pptx`, 3 `.xlsx`, 1 `.xls`, 2 `.pdf`) |

PrepToolkit also offers an **archived templates** section holding superseded revisions. That matters
for the drift risk below: when FEMA publishes a new revision, the version we generated against stays
retrievable rather than disappearing, so an older exercise's output can still be explained.

These are U.S. federal government works. **This project is not affiliated with, endorsed by, or
sponsored by FEMA.**

## Why the whole library is committed

PLAN §8 names FEMA template drift as a top risk, and a versioned folder is the stated mitigation.
Keeping the exact files we generated against — rather than re-fetching whenever someone builds —
means a generator's output can always be reproduced, and a future template revision becomes a visible
diff instead of a silent behaviour change. It also keeps the build offline (F7).

**When updating to a newer FEMA revision:** add the new files under a sibling `hseep-<year>/` folder
rather than overwriting these, and record which revision each generator targets in the table below.

## What each generator targets

| Document | Template | Generator |
|---|---|---|
| Situation Manual | `Design and Development/Situation Manual_…_2020_508.docx` | P1 — in progress |
| Exercise Plan | `Design and Development/Exercise Plan_…_2020_508.docx` | P2 |
| C/E Handbook | `Design and Development/Controller Evaluator Handbook_…_2020_508.docx` | P2 |
| MSEL | `Design and Development/Master Scenario Events List_…_2020_508.xls` | P2 — see note |
| EEGs | `Exercise Evaluation Guides/<Mission Area>/…_2020_508.docx` | P2 |
| Extent of Play Agreement | `Design and Development/Extent of Play Agreement_…_2020_508.docx` | P2 |
| Facilitator Guide | `Design and Development/Facilitator Guide_…_2020_508.docx` | P2 |
| Participant Feedback Form | `Conduct/Participant Feedback Form_…_2020_508.docx` | P2 |
| AAR/IP | `Improvement Planning/After Action Report_Improvement Plan_…_2020_508.docx` | P2 |

## Notes for the generators

**The MSEL ships as legacy `.xls`, not `.xlsx`.** It is the only file in the library in the old binary
BIFF format, which `DocumentFormat.OpenXml` cannot read or write. **Resolved (D14):** the MSEL is
generated as a native `.xlsx` built from scratch with `DocumentFormat.OpenXml` (which *writes* `.xlsx`),
reproducing the doctrinal MSEL columns rather than filling FEMA's `.xls`. So this `.xls` is reference
material only — `MselGenerator` does not read it, and no `.xls` package was added.

**Placeholders are bracketed prose, not stable keys.** The templates use no content controls and no
form fields; fill-in points are plain text like `[Exercise Name]`. Three consequences:

1. The same idea appears under different wording (`[Date]`, `[Insert Date]`, `[Month, Day, Year]`), and
   some differ only by a trailing full stop — so matching must be normalised, and the placeholder →
   model-field mapping has to be an explicit, tested table.
2. Word splits some placeholders across multiple runs mid-word (7 of 119 in the SitMan). Naive
   run-by-run text replacement silently misses those, so runs must be merged at paragraph level first.
3. Many placeholders are *repeating* structures (schedule rows, modules, objectives), not single
   values. Those need region/row cloning, not substitution.

**Some bracketed text is authoring instruction, not a field** — for example
`[Summarize the key scenario events provided in this module.]`. Those are prompts to the planner and
should be filled from authored content or removed, never left in generated output.

## The EEG library independently confirms the core-capability catalog

The `Exercise Evaluation Guides/` folders hold one template per capability per mission area, and the
counts match our seeded catalog (decision D6) exactly:

| Mission area | EEG templates | Catalog |
|---|---|---|
| Prevention | 7 | 7 |
| Protection | 11 | 11 |
| Mitigation | 7 | 7 |
| Response | 15 | 15 |
| Recovery | 8 | 8 |

Two naming differences worth knowing, where we follow the National Preparedness Goal rather than
FEMA's file names: their `Fatality Management Systems` is the NPG's **Fatality Management Services**,
and their `Operational Communication` is the NPG's **Operational Communications**.
