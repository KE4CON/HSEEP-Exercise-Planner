# AGENTS.md — Project Instructions for AI Agents

You are working on the **HSEEP Exercise Planner**: a C#/.NET + Avalonia cross-platform **desktop** app
that helps plan FEMA HSEEP exercises. Its purpose is **"enter once, generate all"** — store the exercise
in one data model and generate every required HSEEP document (SitMan, ExPlan, C/E Handbook, MSEL, AAR/IP)
from it, by **filling FEMA's official Word templates**. The authoritative context is `CLAUDE.md`; this
file is the short version for other coding agents.

## Project goals
- One shared exercise data model entered once (metadata, SMART objectives, core capabilities, orgs,
  roster, scenario, injects).
- Generate the HSEEP document set into official `.docx` formats via template-fill (Open XML).
- Objective → Core Capability mapping with SMART and coverage checks.
- Later: MSEL timeline builder; AAR → Improvement-Plan corrective-action tracker; roster/feedback.

## Architecture rules
- Keep pure model + validation in `ExercisePlanner.Domain` only. No I/O, no UI there.
- Keep Open XML document generation in `ExercisePlanner.DocGen` only, behind interfaces.
- Keep business logic in `ExercisePlanner.Services` only.
- Keep UI in `ExercisePlanner.UI` only (Avalonia + CommunityToolkit.Mvvm).
- `ProjectReference` direction enforces the boundaries at compile time. Do not add file-system or UI
  dependencies to `Domain`.
- Single source of truth: never store a field twice; documents are views of the model.
- Generate by filling FEMA's official templates; never hand-recreate their layouts.

## Coding standards
- C# nullable reference types; `async/await` for I/O with cancellation tokens.
- Immutable **records** for domain models.
- No magic strings/numbers — placeholder keys and core-capability IDs live in constants/catalog files.
- Do not swallow exceptions.

## Testing expectations
- Test document field-mapping, SMART/coverage validation, persistence round-trip, and the
  corrective-action tracker. New logic ships with tests.

## Build commands (once the solution exists)
```bash
dotnet restore
dotnet build
dotnet test
```

## Constraints
- Offline-first: no account, no backend, no telemetry. Network only for an explicitly opt-in feature.
- License is **undecided (all rights reserved)** — do not add an open-source license or invite outside
  contributions until the author decides.
- Not affiliated with or endorsed by FEMA.

## Shared emergency operations doctrine

Read CLAUDE.md and standards/ESSENTIALS.md at session start. Apply P17 in standards/PRINCIPLES.md. Keep frequent tasks consistent across supported platforms. Guide setup and recovery without commands or operating system expertise. Preserve safety checks. Record test evidence and gaps for the next assistant.

Proposed operator check. Reopen a saved exercise, correct one shared field and verify the affected documents without overwriting the original.

## KE4CON engineering foundation

Read CLAUDE.md and standards/ESSENTIALS.md at session start. Apply the Full tier defined in standards/ADOPTION.md to every change. Use standards/VERSION for the pinned version. Follow all principles, QA gates, audit records, development workflow, documentation and distribution rules. Apply STACK-DOTNET.md to .NET work.

Check the active phase and prior decisions first. Keep verified evidence separate from assumptions. Review docs/internal/audit/FINDINGS.md and update it with test results and remaining gaps. Keep docs/CHANGELOG.md current. For operator workflows include the P17 recovery check. Preserve stricter project rules. Sync upstream changes through scripts/sync_standard.py from Engineering-Standards.
