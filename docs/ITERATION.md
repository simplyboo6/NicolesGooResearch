# Iteration contract

This file defines how a change is made in this repo. It exists because the old loop was
"one edit, one generator run, one doc edit, one rebuild" repeated for hours. The goal is one
coherent batch at a time, with the fast check inside the batch and the package build at the end.

## Definitions

- **Batch** — one coherent feature or fix with one acceptance criterion. A batch may touch
  records, scripts, the verifier, and tests together. It is not a single edit.
- **Fast check** — `tools/quick-check.sh`: builds the records tool, regenerates the ESP, and runs
  the verifier. No Papyrus compile, no texture staging, no ZIP.
- **Verifier-only check** — `tools/quick-check.sh --verify-only`: runs the verifier against the
  existing `build/GooBelt.esp`. Use when only verifier code changed.
- **Release gate** — `tools/build-package.sh <version>`: full generate, Papyrus compile, package
  staging, ZIP, and archive verification.

## The loop

1. **Specify the batch.** Write down the intended records, scripts, and verifier assertions
   before editing. If the batch needs research, do it once and record verified facts in
   `PLAN.md` or `docs/mutagen-notes.md`.
2. **Make all edits.** Records, scripts, verifier, and focused tests for the batch go in
   together. Do not stop to regenerate after each assertion.
3. **Run the fast check once.** Fix failures only; re-run after a fix. If the batch is still not
   green after roughly two fix rounds, stop and re-plan or ask — do not keep adding assertions
   one at a time.
4. **Run the release gate once.** `tools/build-package.sh <version>` at the end of the batch.
   Use `NO_PACKAGE=1` when you only need generate + Papyrus compile + verify.
5. **Update docs once.** `PLAN.md`, `TODO.md`, `docs/SPEC.md`, and `CHANGELOG.md` are updated
   after the gate. Docs never trigger a rebuild.
6. **Checkpoint.** Commit the code, verifier, and tests as one change; commit the docs/version
   update separately if that keeps the history readable.

## Review

Review mode is **manual** in this repo. Do not spawn a reviewer on routine iterations or after
each fix. Run one review only when the user asks for it.

## What not to do

- Do not bump the version or run `build-package.sh` for a single record field or a doc-only edit.
- Do not edit the verifier after every generator run to discover what to assert next; specify
  the assertions for the batch up front.
- Do not append version history to `AGENTS.md`, `PLAN.md`, or `docs/SPEC.md`. Put it in
  `CHANGELOG.md` and keep the status paragraphs short.
- Do not rebuild for doc changes.
- Do not run a full package build when `tools/quick-check.sh` answers the question.

## Useful commands

```sh
# Fast inner loop: records build + ESP generation + verifier
tools/quick-check.sh

# Verifier only (no regeneration)
tools/quick-check.sh --verify-only

# Full generate + Papyrus compile + verify, no archive
NO_PACKAGE=1 tools/build-package.sh 0.3.49

# Release gate
tools/build-package.sh 0.3.49

# Focused record inspection
dotnet run --project tools/GooBelt.Records -- --dump-area npcs,packages build/GooBelt.esp
```
