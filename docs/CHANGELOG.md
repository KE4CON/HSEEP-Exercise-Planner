# HSEEP-Exercise-Planner — Change Log

A running list of changes, newest first, so you can see at a glance what was done and when. Each entry
notes the pull request (PR) it landed in, so it can always be traced back in the git history.
(KE4CON Engineering Standard — `standards/AUDIT-TRAIL.md`, §1.)

---

## 2026-12-19 — Engineering foundation

- Align Codex and Claude with the Full tier. Record review gaps and the proposed recovery exercise in the findings ledger. No runtime changes.

## 2026-12-19 — Emergency operations

- Sync KE4CON 1.5.0 for Claude and Codex. P17 review remains open. No operator trial is claimed.

## 2026-12-14

- **Engineering Standard 1.4.1 (PR #24).** Updated the shared rules from 1.3.2. Before proposing a change, check prior decisions, corrections and commitments. Explain what changed and keep the approved choice until the owner agrees to a replacement.

## 2026-12-13

### The buttons along the top are easy to read again (PR #23)

- **New**, **New from example**, **Open…**, **Save** and **Save As…** were dark gray on the dark blue bar and hard
  to read. They now have white lettering on a light panel, brighten when the mouse is over them, and darken a
  little when clicked.

### Moved to Avalonia 12, the same version as SDS Studio (PR #22)

- The program now runs on Avalonia 12 (the toolkit that draws its windows), like SDS Studio, IcomRigControl and
  ActivationPlanner.
- The four tick boxes — **This is a complex exercise**, each **mission area**, each **core capability**, and
  **Also generate optional documents** — are now buttons you click on and off: when on, they turn navy and show
  a ✓. (Avalonia 12's tick box can stay invisible until clicked, so all KE4CON programs use these buttons
  instead.) **Space** still switches the selected one on and off. The User Manual is updated to match.
- The separate security fix from yesterday is no longer needed: Avalonia 12 itself brings the fixed part.

---

## 2026-12-12

### Automatic checks, a security update, and safe file names on every computer (PR #21)

- **File names:** documents created on a Mac or Linux computer could get names with characters Windows
  doesn't allow (for example the colon in "Tabletop: Winter Storm - SitMan.docx"), so they couldn't be copied
  to a Windows computer or many USB sticks. Names are now cleaned the same way on every computer.
- **Security:** a part the user interface uses on Linux (Tmds.DBus.Protocol) had a published high-severity
  security advisory; it is updated to the fixed version.
- Every proposed change is now built and tested on Windows, macOS and Linux, and any compiler warning
  stops it.
- The engineering standard copy is updated to 1.3.2.

### Adopted the KE4CON Engineering Standard 1.2.2 — registration (Pass 1)

This project now follows the KE4CON Engineering Standard: a copy is in `standards/`, CLAUDE.md imports its one-page summary, and a weekly check warns when the copy falls behind. Nothing in the project's code or documents changed. The adoption audit (comparing the project with every part of the standard and fixing the gaps) follows in later pull requests; its findings go in `docs/internal/audit/FINDINGS.md`.

---

## History before the changelog

To be summarized during the adoption audit from the git history and the project's own notes.
