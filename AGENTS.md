# AGENTS.md — Nicole's Goo Research

Nicole's Goo Research is an independent Skyrim SE/AE mod (this folder is the mod's repo; `origin` is configured) delivering the features in `docs/spec/README.md`: the Goo-Steel Chastity Belt, the "Goo Protection" quest, the belt-evolution quests and the Warded set, Nicole's Ring, and packaging. Built on Devious Devices NG + Unforgiving Devices, with Devious Curses for the Warded set (the spec calls it "Devious Curses NG"; the 7z in the parent folder is Devious Curses 0.9.0.1's UD-integration build — same mod).

## Read first

1. `docs/spec/README.md` — the consolidated requirements, split into a `docs/spec/` folder (overview and index, `devices/`, `quests/`, NPCs, conventions); `docs/spec/conventions.md` holds the FormID tables and ranges (Record and FormID conventions).
2. `PLAN.md` — current status, feature checklist, decisions, active known-unknowns, open work (in-game tests and unfinished code), and load-bearing verified facts. Follow it; keep its checkboxes/status current and append newly verified facts you learn (with `file:line` evidence).
3. `BUILDING.md` — build, bootstrap and environment commands. `WORKSPACE.md` — in-repo snapshot of the workspace-level AGENTS.md: sibling-repo build/CI/release facts and the live MO2 path. Keep it in sync when the workspace layout changes.
4. `docs/mutagen-notes.md` — records-tool commands (`--dump`, `--verify`), versions and verified Mutagen behavior. `assets/ck/README.md` — the manual CK source. `docs/ck-reference.md` — CK how-to. `docs/ck-nicole-face.md` — Nicole's face export.
5. Git history (`git log`, `git show`) — version and build history and historical justifications live in commit messages; keep history out of the status docs.
6. `WORKSPACE.local.md` (optional, untracked) — machine-local absolute paths (parent folder, game, MO2 instance, SSEEdit, Papyrus log); read it if present.

## Environment

- Host: **Debian 13 (trixie), no Windows toolchain here.** `mono` runs the managed `PapyrusCompiler.exe` and `wine` runs the native `PapyrusAssembler.exe`; `tools/compile-papyrus.sh` wraps both and uses the pinned checkouts in `tools/deps` (`tools/deps.lock`). CI (UD and DDNG compile on push to `main`; UDN has no CI) remains the authoritative gate. Commands, env vars and SDK versions: `BUILDING.md`, `docs/mutagen-notes.md`.
- Record editing via **Mutagen** (C#/.NET, runs natively on Linux).
- 7-Zip installed (binary is `7z` on this Debian 13 box; `7zz` elsewhere; needed for `../DeviousCurses_0.9.0.1.7z` in the parent folder).
- The user runs the game themselves via MO2 (Proton) — play-testing is a user task; generate play-test checklists for that. Reading `Papyrus.log` from the Proton prefix is fair game for smoke-testing.

## Hard rules

- **Don't modify other mods.** `zad_QuestItem` semantics + our own device scripts should make the belt self-contained; the goo-block hook goes through the fallback ladder in `PLAN.md` (UD API hook → monitor quest → PR into UD only as a last resort, with user approval).
- Record edits go only into this mod's plugin (Mutagen reads other ESPs read-only).
- Don't edit the pinned checkouts under `tools/deps` (or any other mod's files) directly;
  bump `tools/deps.lock` and run `tools/bootstrap-deps.sh --refresh` instead.
- Follow UD/DD conventions explicitly documented in the upstream repos: device scripts via UD's
  `docs/RenderDeviceTemplate.psc` (outside the pinned sparse scope; read it on GitHub); keep our
  own `Scripts/Source` flat; quest devices tagged per `zadLibs` rules (see `PLAN.md`).
- **Build MO2 packages with `tools/build-package.sh <version>`.** It generates the ESP, compiles scripts, stages the package templates (version substituted), zips, and verifies the archive ESP hash and contents; do not hand-zip stale staging files.
- **No personal details in commits.** Committed files, commit messages and author/committer
  identities must not contain the maintainer's real name, home-directory username or machine
  hostname. Write paths relative to the repo or its parent folder (`../UnforgivingDevicesNative`),
  or read them from an environment variable or the untracked `WORKSPACE.local.md`; never write an
  absolute `/home/...` path. Commit as the repo's configured identity (`git config user.name`,
  currently `Simplyboo6 <sb6@t3s.uk>`) and never pass `--author` or set `GIT_AUTHOR_*`/`GIT_COMMITTER_*`
  to anything else. A local `pre-commit` hook (untracked, `.git/hooks/`) rejects violations;
  do not bypass it with `--no-verify`.
- **Update `PLAN.md` at batch boundaries, not after every edit.** It is the handoff source of truth: tick feature checkboxes when a batch is complete, append newly verified facts (with `file:line` evidence) to **Verified facts the build relies on**, move resolved items out of **Active known-unknowns**, and refresh **Status** once per batch or session. Version history and historical justifications belong in commit messages; do not append them to `AGENTS.md`, `PLAN.md` or `docs/spec/`.

## Workflow

- Branch/commit hygiene: this repo has an `origin` remote and feature branches; follow the user's branch instruction for each change and do not rewrite published history without asking.
- **Maintain the session todo list from `PLAN.md`:** update it when starting/finishing any task; after a compaction, rebuild it from the feature checkboxes (the in-session todo state is not durable, `PLAN.md` is).
- Any claim about library/API behavior from a review, doc, or memory gets verified against the sources or a minimal dead-simple script before code depends on it ("reasoned, unverified" claims must be labeled as such).
- Each batch ends with: plan checkboxes updated, verification evidence recorded, and manual residue listed for the user (CK polish, in-game testing).
- **Review mode is manual in this repo; this overrides the workspace auto-review default.** Do not spawn a reviewer on routine iterations or after each fix. When the user asks for a review, run one reviewer pass over the named diff → apply findings → one re-review only if the user asks for "full" or "to completion"; anything unresolved gets surfaced as an open finding and snapshotted into `PLAN.md`'s "Active known-unknowns".
- **Stop rules:** if a batch needs more than roughly two generator runs to go green, stop and re-plan or ask instead of adding assertions one at a time. Do not edit the verifier after every generator run to discover what to assert next; specify the assertions for the batch up front.
- **Spelling: American English** in player-facing text, docs and comments (color, armor, armored, toward). Existing identifiers and EditorIDs that use British spelling (e.g. `ArmouredCatsuitList`, `aiColour`) keep their names, because renaming script properties breaks saves; new identifiers use American spelling.

## Build and iteration workflow

These are the maintainer's iteration rules for this repo; follow them by default. Commands are in `BUILDING.md`.

- **One batch = one coherent feature or fix with one acceptance criterion.** Specify the intended records, scripts and verifier assertions first (research once, record verified facts in `PLAN.md` or `docs/mutagen-notes.md`), then make all record, script, verifier and test edits together. Do not regenerate after every individual edit.
- **Fast check inside the batch.** `tools/quick-check.sh` builds the records tool, regenerates the ESP, and runs the verifier without compiling Papyrus or packaging; `--verify-only` when only verifier code changed. Run it once per batch; re-run only after a fix. If the batch is not green after roughly two fix rounds, stop and re-plan or ask.
- **One package build per batch, at the end.** `tools/build-package.sh <version>` runs the full gate; `NO_PACKAGE=1` does generate + Papyrus compile + verify without staging or zipping. Do not run `tools/compile-papyrus.sh` or the Mutagen generator separately unless a gate fails. Do not bump the version or build for a single record field, a doc-only edit, or when `quick-check.sh` answers the question.
- **Never rebuild for docs.** Update `PLAN.md` and `docs/spec/` after the gate, batched at the end; they do not affect the ESP/PEX. Commit code, verifier and tests as one change; the docs update may be a separate commit, and the commit message carries the version/build history.
- **Trust the build manifest.** `build-package.sh` prints the verifier result, packaged PEX count/list, ESP hash and ZIP hash. Use that as the iteration report; do not run `sha256sum`, `7z l`, or extract the archive afterward.
- **The archive PEX list is derived from `Scripts/Source/*.psc`.** Adding a script automatically requires its PEX; a missing PEX fails the build.
- **Inspect records with `--dump`/`--dump-area`/`--verify`** (`docs/mutagen-notes.md`) only when debugging or when the user asks for record-level detail; do not create ad-hoc Mutagen projects or reload `Skyrim.esm` for routine checks.
- **Batch tool calls and reads.** Prefer one larger read/grep over repeated small slices, and avoid overlapping reads.
- **Keep numbered, versioned output.** Continue producing and reporting versioned `0.3.x` packages.

## Durable gotchas

- Generator-owned record IDs are explicit in `Data/FormIds.cs` (never renumber; scrutinize it in
  review); manual scene IDs live in `Data/ManualIds.cs`; other plugins' IDs in `Data/GameForms.cs`.
  `Verify/FormIdAudit.cs` rejects undeclared, ungenerated or duplicate IDs. There is no `NextKey`/`AssignKey` allocator.
  `Scripts/Source/GooBelt_FormIds.psc` is generated from `Papyrus/PapyrusFormIds.cs`
  (`--write-papyrus-ids`); the verifier fails when it is stale. There are no range constants: IDs are named fields in `Data/FormIds.cs`; the next free ID is one above the highest there (procedure: `docs/spec/conventions.md` "Record and FormID conventions").
- Manual-source ownership: code IDs stay below `0x1000`; the legacy placed refs
  (`GooBelt_JournalRef`, `GooBelt_NicoleRef`, `GooBeltNicoleHouseInterior`,
  `GooBelt_NicoleHouseMapMarker`, `GooBelt_Forge`, `GooBelt_Smelter`; `Data/ManualIds.cs`)
  keep their IDs but are manual-owned; new CK records use `>= 0x1000`. `GooBelt_NicoleRef` and
  `GooBelt_JournalRef` must be moved (`Ctrl+M`), never deleted/recreated, and both stay
  persistent. See `assets/ck/README.md`, `docs/ck-reference.md`.
- Nicole has no template; her face is exported from CK and shipped under `assets/`. Any face,
  head-part or weight change needs the files re-copied (`docs/ck-nicole-face.md`).
- Nicole's mood (`tools/voice/nicole-moods.tsv`) never changes within one uninterrupted stretch of her speech: one mood per INFO and per `InvisibleContinue` chain; it may change only after the player picks a choice or in another conversation (`tools/voice/README.md` "Moods"; the verifier checks it).
- Nicole's AI packages are code-owned; the sleep package deliberately has its door-lock flags
  cleared so she cannot lock the player out.
- Skyrim's quest-object flag is applied through a reference alias, not an inventory base object.
  Nicole's belt pickpocket block therefore lives in `GooBelt_NicoleScript.OnItemRemoved`.
- A linked dialogue INFO with zero NPC responses did not render in-game: every linked choice needs
  at least one response line.
- ARMO `WorldModel` needs its own alternate textures (ArmorAddon ones do not carry): see
  `docs/mutagen-notes.md`. The Goo-Steel texture sets name DD's own Lustrous files, so the mod
  needs an installed Devious Devices that has them and ships no DD files.
- Warded textures are procedural (`tools/textures/generate-warded-textures.py`); runes go on the outer
  shell islands only. Regenerating rewrites all nine DDS files; the committed DDS files are the
  authoritative copies. Details: `PLAN.md`, `docs/custom-texture.md`.
- The Warded ward charm is Devious Curses `0x845`, resolved at runtime and never a master. Charm
  state is tracked explicitly and charm references are never deleted; the Goo-Steel items obey a
  Warded lockout (sealed, like the collar and cuffs) but must never start or extend one: no
  `WardedMonitor` or lockout-keyword properties and no charm. Details: `PLAN.md` verified facts.
- Papyrus interns strings case-insensitively across all loaded scripts, so a one-word literal can display in another
  script's casing (`"Status"` showed as "status" in the MCM). MCM text uses `$GooBelt_` translation keys
  (`Interface/Translations/GooBelt_ENGLISH.txt`, generated as UTF-16 LE by `build-package.sh` from
  `assets/interface/translations/GooBelt_ENGLISH.txt`); every other player-visible Papyrus literal must contain a
  space or punctuation. The verifier enforces both.
- **Before any public release:** DD's readme forbids bundling or posting its files or derived works
  without permission. Do not add DD files to the package. Git history before 0.3.55 contains DD
  textures and meshes, so publish a clean history. Warded textures are made to fit DD's UV
  layout, so check with the DD team first.
- Saves from before 0.3.128 are not supported, so new script properties and quest state need no runtime healing for them.
  A Warded item that existed in a save before a script property was added keeps a script instance without it (old
  belt `monitor=None keywords=-1`, fresh one `keywords=3`); test property changes on a freshly spawned item
  (`removeitem`/`additem`).
- Script-level array members added after a save was made cannot be created on that save's existing quest
  instance ("Cannot create an array into a non-array variable"). Use locals or StorageUtil lists; this matters for a save
  made on a current build.
- Live MO2/game instance, SSEEdit, the game's `Skyrim.esm` and the Papyrus log path: `WORKSPACE.local.md` (untracked, machine-local) — read it if present; never inspect drives it marks off-limits.

## Current status

Current state, feature checklists, and verified implementation facts: [`PLAN.md`](PLAN.md). Version,
build history, and historical justifications: git history (`git log`, `git show`). Open manual/play-test work: the "Open work" section of [`PLAN.md`](PLAN.md)
and [`docs/manual-ck-residue.md`](docs/manual-ck-residue.md).
