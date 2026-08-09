# docs/internal — private / local-only

Only this README is tracked. Everything else in this folder is **git-ignored** and never committed —
even though the repository is currently private, this keeps internal/business material out of the tree
so nothing is exposed if the repo is ever made public.

Put here: business/financial notes, any org-specific material, working drafts, and dev-only docs you
don't want published. Public project docs live in the tracked folders instead:

- `docs/planning/` — plan &amp; architecture
- `docs/reference/` — research and reference material

The `.gitignore` rule is `docs/internal/*` with `!docs/internal/README.md`, so anything dropped in this
folder stays private automatically.
