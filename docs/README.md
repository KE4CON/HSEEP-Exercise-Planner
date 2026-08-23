# Documentation

This folder holds the HSEEP Exercise Planner's documentation, split into **public** material (what
users and contributors read) and an **`internal/`** area (engineering notes users don't need). It
follows the house documentation standard (see `CLAUDE.md`).

## Layout

```
docs/
  docs_generators/        The ONE shared house style (style.py), imported by every guide's build.py
  installation-guide/     build.py + chapters/*.json + the generated .md (source of truth: the JSON/MD)
  user-manual/            build.py + chapters/*.json + the generated .md
  programming-guide/      build.py + chapters/*.json + the generated .md
  published/              The finished, shareable .docx deliverables (tracked in git)
  internal/              Engineering docs that don't ship to users
  planning/              PLAN.md and design notes
  brainstorming/         Open ideas (not commitments)
  reference/             The HSEEP research PDF and other source material
```

## The three core documents

| Document | Folder | What it is |
| --- | --- | --- |
| **Installation Guide** | `installation-guide/` | Get the app running on Windows/macOS/Linux — Word doc with screenshot placeholders. |
| **User Manual** | `user-manual/` | How to use every part of the app, step by step — Word doc with screenshot placeholders. |
| **Programming Guide** | `programming-guide/` | How and why the code works, for maintainers — a code book, no screenshots. |

## How the pipeline works

**Markdown is the living source of truth.** Each guide's content lives as per-chapter JSON in its
`chapters/*.json`. Running that guide's `build.py`:

1. renders the chapters into a styled `.docx` in `docs/published/` (navy + gold house style), and
2. writes a Markdown mirror alongside the `build.py` for easy reading and diffing.

All three guides import the same `docs_generators/style.py`, so they look identical.

### Building a guide

From a guide's folder (with Python 3 and `python-docx` installed):

```bash
python build.py
```

That regenerates the `.docx` in `docs/published/` and the `.md` mirror. Chapter blocks support
`h1`/`h2`/`p`/`steps`/`bullets`/`callout`/`screenshot`/`code`/`table`, with `**bold**`, `` `code` ``,
and `__italic__` inline.

### Screenshots

The Installation Guide and User Manual include **screenshot placeholders**. Add real screenshots by
hand in Word only **after** the text is final — once screenshots are in, don't regenerate the `.docx`;
make further changes in Word (or ship dated amendment supplements). The Programming Guide has no
screenshots.
