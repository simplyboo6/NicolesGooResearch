# AGENTS.md — Nicole's Goo Research

Nicole's Goo Research is an independent Skyrim SE/AE mod (this folder is the mod's repo; `origin` is configured) delivering the four phases of `docs/SPEC.md`: the Goo-Steel Chastity Belt, the "Goo Protection" quest, the belt-evolution quests and the Warded set, and packaging. Built on Devious Devices NG + Unforgiving Devices, with Devious Curses upon Phase 3 (the spec calls it "Devious Curses NG"; the 7z in the parent folder is Devious Curses 0.9.0.1's UD-integration build — same mod).

## Read first

1. `docs/SPEC.md` — the consolidated requirements (phases 1–4).
2. `PLAN.md` — current plan, phase checklist, decisions, known-unknowns, and load-bearing verified facts. Follow it; keep its checkboxes/status current and append newly verified facts you learn (with `file:line` evidence).
3. `TODO.md` — the remaining Phase 2 implementation/test work.
4. `WORKSPACE.md` — in-repo snapshot of the workspace-level AGENTS.md: sibling-repo build/CI/release facts. Keep it in sync when the workspace layout changes.
5. `docs/ITERATION.md` — the batch/verification loop contract and the manual review policy.
6. `CHANGELOG.md` — version and build history; keep history out of the status docs.

## Environment

- Host: **Debian 13 (trixie), no Windows toolchain here.** Local loop verified in Phase 0: `mono` 6.12 runs the managed `PapyrusCompiler.exe`, `wine` 10 runs the native `PapyrusAssembler.exe`; `tools/compile-papyrus.sh` wraps both and takes the compiler and UD sources from the pinned checkouts in `tools/deps` (`tools/deps.lock`), so no sibling clones are required. CI (UD and DDNG compile on push to `main`; UDN has no CI) remains the authoritative gate.
- Record editing via **Mutagen** (C#/.NET, runs natively on Linux). Verified with .NET SDK 10.0.403 (`~/.dotnet`, installed without root via `dotnet-install.sh`) and `Mutagen.Bethesda.Skyrim` 0.54.4 (needs net9/net10; net8 is incompatible). Spike at `tools/mutagen-spike/`.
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
- **Update `PLAN.md` at batch boundaries, not after every edit.** It is the handoff source of truth: tick phase checkboxes when a batch is complete, append newly verified facts (with `file:line` evidence) to **Verified facts the build relies on**, move resolved items out of **Active known-unknowns**, and refresh **Current status** once per batch or session. Version history belongs in `CHANGELOG.md`.

## Workflow

- Branch/commit hygiene: this repo has an `origin` remote and feature branches; follow the user's branch instruction for each change and do not rewrite published history without asking.
- **Maintain the session todo list from `PLAN.md`:** update it when starting/finishing any task; after a compaction, rebuild it from the phase checkboxes (the in-session todo state is not durable, `PLAN.md` is).
- Any claim about library/API behavior from a review, doc, or memory gets verified against the sources or a minimal dead-simple script before code depends on it ("reasoned, unverified" claims must be labeled as such).
- Each phase round ends with: plan checkboxes updated, verification evidence recorded, and manual residue listed for the user (CK polish, in-game testing).
- **Review mode is manual in this repo; this overrides the workspace auto-review default.** Do not spawn a reviewer on routine iterations or after each fix. When the user asks for a review, run one reviewer pass over the named diff → apply findings → one re-review only if the user asks for "full" or "to completion"; anything unresolved gets surfaced as an open finding and snapshotted into `PLAN.md`'s "Known-unknowns".
- **Stop rules:** if a batch needs more than roughly two generator runs to go green, stop and re-plan or ask instead of adding assertions one at a time. Batch doc-only edits for the end of the batch.

## Build and iteration workflow

These are Tim's iteration rules for this repo; follow them by default.

- **One batch = one coherent feature with one acceptance criterion.** Make all record, script, verifier, and test edits for the batch together; do not regenerate after every individual edit. See `docs/ITERATION.md`.
- **Fast check inside the batch.** `tools/quick-check.sh` builds the records tool, regenerates the ESP, and runs the verifier without compiling Papyrus or packaging. Use `--verify-only` when only verifier code changed. Run it once per batch; re-run only after a fix.
- **One package build per batch, at the end.** `tools/build-package.sh <version>` runs the full gate. `NO_PACKAGE=1` performs the generate + Papyrus compile + verify gate without staging or zipping. Do not run `tools/compile-papyrus.sh` or the Mutagen generator separately unless a gate fails.
- **Never rebuild for docs.** Update `PLAN.md`, `TODO.md`, `docs/SPEC.md`, and `CHANGELOG.md` after the gate; they do not affect the ESP/PEX.
- **Trust the build manifest.** `build-package.sh` prints the verifier result, packaged PEX count/list, ESP hash, and ZIP hash. Use that as the iteration report. Do not run `sha256sum`, `7z l`, or extract the archive afterwards.
- **The archive PEX list is derived from `Scripts/Source/*.psc`.** Adding a script automatically requires its PEX; a missing PEX fails the build.
- **Inspect records with `dotnet run --project tools/GooBelt.Records -- --dump [plugin]` or `--dump-area <areas> [plugin]`.** Use it only when debugging or when the user asks for record-level detail; do not create ad-hoc Mutagen projects or reload `Skyrim.esm` for routine checks. Use `--verify [plugin]` to run the verifier against an existing ESP without rebuilding.
- **Batch tool calls and reads.** Prefer one larger read/grep over repeated small slices, and avoid overlapping reads.
- **Keep numbered, versioned output.** Continue producing and reporting versioned `0.3.x` packages; the workflow changes must not remove the numbered build output.

## Durable gotchas

- Generator-owned record IDs are explicit in `Data/FormIds.cs` with a `Data/FormIdManifest.cs`
  snapshot; manual scene IDs live in `Data/ManualIds.cs`. `Verify/FormIdAudit.cs` rejects moved,
  missing or duplicate IDs. There is no `NextKey`/`AssignKey` allocator.
- Manual-source ownership split: code IDs stay below `0x1000`; existing placed refs
  `0x82E`-`0x833` keep their IDs but become manual-owned; new CK records use `>= 0x1000`.
  `GooBelt_NicoleRef` and `GooBelt_JournalRef` must be moved, never deleted/recreated, and both
  must stay persistent.
- The house location `GooBelt_NicoleHouseLocation` and map marker `GooBelt_NicoleHouseMapMarker`
  are source-owned; both cells link the location, and the marker is its `WorldLocationMarkerRef`.
  The old code-owned location `0x000855` is retired. Nicole has no template: her face is
  exported from CK and shipped as `assets/{meshes,textures}/actors/character/facegendata/...
  /GooBelt.esp/00000811.{nif,dds}` (lowercase, no TGA; `build-package.sh` fails if missing).
  Saving the plugin in CK writes these to MO2 `overwrite/` here; any face, head-part or weight
  change needs them re-copied (see `docs/ck-nicole-appearance-template.md`). Her voice is
  `FemaleSultry` on her own record.
- Nicole's AI packages are code-owned and retargeted from vanilla Alvor packages; the sleep package
  deliberately has its door-lock flags cleared so she cannot lock the player out.
- Skyrim's quest-object flag is applied through a reference alias, not an inventory base object.
  Nicole's belt pickpocket block therefore lives in `GooBelt_NicoleScript.OnItemRemoved`, which
  returns and re-equips either the inventory or rendered belt.
- A linked dialogue INFO with zero NPC responses did not render in-game. Every linked choice
  needs at least one response line; the stage-50 Okay choice uses **"Down the hatch."**.
- ARMO `WorldModel` is the inventory-preview and ground model. ArmorAddon alternates do not
  carry to it, but ARMO world models have their own `MO2S`/`MO4S` alternates (Mutagen
  `ArmorModel.Model.AlternateTextures`). Each armor uses DD's `Devious\Devices\*_go.nif` with
  entries copied from DD's inventory ARMO and pointed at our texture set (verified in game on
  0.3.54). The mod ships no DD-copied meshes or Goo-Steel textures; the Goo-Steel texture sets
  name DD's own Lustrous files.
- Warded textures are entirely procedural, from `tools/generate-warded-textures.py` (layout and
  words in `tools/warded-rune-layout.json`, island materials in `tools/warded-materials.json`,
  Daedric outlines in `tools/daedric-glyphs.json`); it reads DD's `_go` meshes for UVs only. Runes
  must go on the outer shell islands, not the inner padding islands (see `PLAN.md`). Regenerating
  rewrites all nine DDS files, and the committed DDS files are the authoritative copies.
- The Warded ward charm is a real Devious Curses charm (`Devious Curses.esp` `0x845`, resolved at
  runtime, never a master) placed in the player's inventory by `GooBelt_WardedMonitor` and held by
  its quest-object `WardCharm` alias; DC's native check removes one with no outgoing event, so the
  monitor infers consumption from the inventory removal. Charm state is tracked explicitly
  (`_charmGranted`, `_ignoreRemovals`), and charm references are never deleted: inferring from
  `GetParentCell()`/`IsDeleted()` does not detect an inventoried reference. The removal lockout is a StorageUtil
  timestamp (`GooBelt_WardedLockUntil`) read by `GooBelt_WardedMonitorScript.IsSealed`; the render
  scripts gate on it only where `ObeysWardedLockout` is set, so the Goo-Steel items must never get
  the property or the equip script's lockout properties.
- **Before any public release:** DD's readme forbids bundling or posting its files or derived works
  without permission. Do not add DD files to the package. Git history before this change contains
  DD textures and meshes, so publish a clean history. Warded textures are made to fit DD's UV
  layout, so check with the DD team first.
- A Warded item that existed in a save before a script property was added keeps a script instance
  without it (0.3.60: old belt `monitor=None keywords=-1`, fresh one `keywords=3`). Test property
  changes on a freshly spawned item (`removeitem`/`additem`), not on an old one.
- Script-level array members added after a save was made cannot be created on that save's existing quest
  instance (0.3.69: "Cannot create an array into a non-array variable"). Use locals or StorageUtil lists.
- `--dump` prints every section (quests/dialogue plus ARMO, ARMA, and TextureSet details);
  `--dump-area <areas>` prints a subset. Use them before creating any ad-hoc Mutagen inspector.
- Live MO2/game instance: `/mnt/NVME2/skyrim_se_adult_new`. Use its SSEEdit at
  `/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`; the game's `Skyrim.esm` is at
  `/mnt/NVME2/SteamLibrary/steamapps/common/Skyrim Special Edition/Data/Skyrim.esm`. Do not
  inspect `/mnt/Disky`.

## Current status

Current state, phase checklists, and verified implementation facts: [`PLAN.md`](PLAN.md). Version
and build history: [`CHANGELOG.md`](CHANGELOG.md). Open manual/play-test work: [`TODO.md`](TODO.md)
and [`docs/manual-ck-residue.md`](docs/manual-ck-residue.md).

As of `0.3.63` (2026-11-07), the Goo-Steel belt/bra, the Phase 2 quest, Nicole's NPC code, the
manual CK farmhouse source, and the full Warded set (belt, bra, collar and both cuffs, with
generated rune textures) are implemented. The Goo Evolution and Trapped in Wards quests, the five
Warded forge recipes and Nicole's Warded set are implemented too, and none of them is play-tested
yet. Wearing a Warded piece grants a non-consuming Devious Curses ward charm and equipping one
over blocked devices starts a shared removal lockout. The last recorded gate is verifier **PASS
1694** with 28 PEX (0.3.67). In-game acceptance remains for the 0.3.63 additions, Nicole's exported
face/voice/routine, the bra visuals and blocking, the house map marker/fast travel, and polish. The
Goo-Steel belt/bra texture sets use DD's own Lustrous Black files, so the mod needs an installed
Devious Devices that has them.
