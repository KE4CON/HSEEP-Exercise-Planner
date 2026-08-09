# HSEEP Exercise Planner

**A desktop tool that makes FEMA HSEEP exercise planning fast and consistent — enter the exercise
information once, and generate every required HSEEP document from it.**

> Working title. Status: **planning** (no application code yet). See [`PLAN.md`](PLAN.md).

## The problem it solves

FEMA's HSEEP exercise process requires the *same* facts — exercise name, dates, scope, objectives,
core capabilities, participating organizations, scenario, and injects — to appear across five or more
separate Word documents (Situation Manual, Exercise Plan, Controller/Evaluator Handbook, Master Scenario
Events List, and the After-Action Report/Improvement Plan). Today planners re-type and re-sync all of it
by hand. One late change means editing every document.

## The approach — "enter once, generate all"

One shared data model holds the exercise. The app **generates** each HSEEP document as a view of that
model by filling FEMA's official Word templates. One edit repopulates every document.

## v1 scope

- Shared exercise data model (metadata, SMART objectives, core capabilities, orgs, roster, scenario, injects)
- Generate **SitMan, ExPlan, C/E Handbook, MSEL, and AAR/IP** into official HSEEP `.docx` formats
- Objective → Core Capability mapping with SMART and coverage checks

Fast follow: MSEL timeline builder; AAR → Improvement-Plan corrective-action tracker; roster/feedback.

## Planned stack

C# / .NET + Avalonia (desktop), DocumentFormat.OpenXml for `.docx` generation, System.Text.Json for
persistence, CommunityToolkit.Mvvm. Layered `.csproj`-per-layer (Domain / DocGen / Services / UI).

## Documents

- [`docs/planning/PLAN.md`](docs/planning/PLAN.md) — architecture, data model, phased build plan
- [`docs/reference/HSEEP_Research_and_Requirements.pdf`](docs/reference/HSEEP_Research_and_Requirements.pdf) — the research this is based on
- [`CLAUDE.md`](CLAUDE.md) / [`AGENTS.md`](AGENTS.md) — project context for AI coding tools
- [`HSEEP-Exercise-Planner_Decisions_Log.md`](HSEEP-Exercise-Planner_Decisions_Log.md) — design decisions and why

## License

**Undecided — all rights reserved for now** (see [`LICENSE`](LICENSE)). The repository is private and the
final license (open-source, commercial, or dual-license) has not been chosen.

## Reference

Built to FEMA HSEEP 2020 doctrine and the FEMA PrepToolkit template library.
This project is **not** affiliated with or endorsed by FEMA.
