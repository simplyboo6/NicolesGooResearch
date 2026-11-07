# AGENTS.md — Goo-Steel Chastity Belt

Independent Skyrim SE/AE mod (this folder is the mod's repo; `origin` is configured) delivering the four phases of `docs/SPEC.md`: the Goo-Steel Chastity Belt, the "Goo Protection" quest, the belt-evolution/Soul Key arc, and packaging. Built on Devious Devices NG + Unforgiving Devices, with Devious Curses upon Phase 3 (the spec calls it "Devious Curses NG"; the 7z in the parent folder is Devious Curses 0.9.0.1's UD-integration build — same mod).

## Read first

1. `docs/SPEC.md` — the consolidated requirements (phases 1–4).
2. `PLAN.md` — current plan, phase checklist, decisions, known-unknowns, and load-bearing verified facts. Follow it; keep its checkboxes/status current and append newly verified facts you learn (with `file:line` evidence).
3. `TODO.md` — the remaining Phase 2 implementation/test work.
4. `WORKSPACE.md` — in-repo snapshot of the workspace-level AGENTS.md: sibling-repo build/CI/release facts. Keep it in sync when the workspace layout changes.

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
- **Keep `PLAN.md` updated as work goes.** It is the handoff source of truth: tick phase checkboxes when completed, append newly verified facts (with `file:line` evidence) to **Verified facts the build relies on**, move resolved items out of **Active known-unknowns**, and refresh **Current status** at the end of every session.

## Workflow

- Branch/commit hygiene: this repo has an `origin` remote and feature branches; follow the user's branch instruction for each change and do not rewrite published history without asking.
- **Maintain the session todo list from `PLAN.md`:** update it when starting/finishing any task; after a compaction, rebuild it from the phase checkboxes (the in-session todo state is not durable, `PLAN.md` is).
- Any claim about library/API behavior from a review, doc, or memory gets verified against the sources or a minimal dead-simple script before code depends on it ("reasoned, unverified" claims must be labeled as such).
- Each phase round ends with: plan checkboxes updated, verification evidence recorded, and manual residue listed for the user (CK polish, in-game testing).
- When the user asks for a review, run one reviewer pass over the named diff → apply findings → one re-review only if the user asks for "full" or "to completion"; anything unresolved gets surfaced as an open finding and snapshotted into `PLAN.md`'s "Known-unknowns". Do not auto-spawn a reviewer on routine iterations.

## Build and iteration workflow

These are Tim's iteration rules for this repo; follow them by default.

- **One package build per change, at the end.** Batch all source, record, and script edits, then run `tools/build-package.sh <version>` once. Do not run `tools/compile-papyrus.sh` or the Mutagen generator separately unless the package build fails; the package build already runs both.
- **Never rebuild for docs.** Update `PLAN.md`, `TODO.md`, and `docs/SPEC.md` after the build; they do not affect the ESP/PEX.
- **Trust the build manifest.** `build-package.sh` prints the verifier result, packaged PEX count/list, ESP hash, and ZIP hash. Use that as the iteration report. Do not run `sha256sum`, `7z l`, or extract the archive afterwards.
- **The archive PEX list is derived from `Scripts/Source/*.psc`.** Adding a script automatically requires its PEX; a missing PEX fails the build.
- **Inspect records with `dotnet run --project tools/GooBelt.Records -- --dump [plugin]`.** Use it only when debugging or when the user asks for record-level detail; do not create ad-hoc Mutagen projects or reload `Skyrim.esm` for routine checks. Use `--verify [plugin]` to run the verifier against an existing ESP without rebuilding.
- **Reviews run only when the user asks.** One review at the end, not after each fix.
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
  The old code-owned location `0x000855` is retired. Nicole's appearance is the vanilla
  `NordFemalePreset09` template with **Use Traits** (no facegen assets). The vanilla presets carry
  `MaleEvenToned`, so the build overrides the selected preset's voice to `FemaleSultry`; non-preset
  templates keep their own voice.
- Nicole's AI packages are code-owned and retargeted from vanilla Alvor packages; the sleep package
  deliberately has its door-lock flags cleared so she cannot lock the player out.
- Skyrim's quest-object flag is applied through a reference alias, not an inventory base object.
  Nicole's belt pickpocket block therefore lives in `GooBelt_NicoleScript.OnItemRemoved`, which
  returns and re-equips either the inventory or rendered belt.
- A linked dialogue INFO with zero NPC responses did not render in-game. Every linked choice
  needs at least one response line; the stage-50 Okay choice uses **"Down the hatch."**.
- ARMO `WorldModel` is the inventory-preview and ground model and cannot use ArmorAddon
  alternate textures. The belt uses `goobelt\beltPadded_go_black.nif`; its NIF texture paths
  are length-prefixed `SizedString` values, so `tools/patch-belt-ground-model.py` patches only
  equal-length paths.
- `--dump` prints quests/dialogue plus ARMO, ARMA, and TextureSet details; use it before
  creating any ad-hoc Mutagen inspector.
- Live MO2/game instance: `/mnt/NVME2/skyrim_se_adult_new`. Use its SSEEdit at
  `/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`; the game's `Skyrim.esm` is at
  `/mnt/NVME2/SteamLibrary/steamapps/common/Skyrim Special Edition/Data/Skyrim.esm`. Do not
  inspect `/mnt/Disky`.

## Current status

Phase 2 implementation is generated and compiling (updated 2026-11-06): `docs/SPEC.md` is the single authoritative specification; it consolidates the Phase 1/2 brief, the locked Phase 2 decisions, Nicole's backstory, the Phase 3 arc, and the packaging contract. Records: `GooProtection` 000812, `GooBelt_GuardMonitor` 000813, globals 00080E/00080F, journal 000810, Nicole 000811; dialogue topics are generated for the guard, Wylandriah, and Nicole. Verifier **PASS: 562 checks**. The farmhouse exterior and interior refs are CK-authored in a wilderness cell override at Tamriel grid 37,10 (`0000B474`) and `GooBeltNicoleHouseInterior`; only `GooBelt_JournalRef` and `GooBelt_NicoleRef` are code-enforced, while the forge, smelter, enchanting table, and desk are CK-owned scene content. `build/seq/GooBelt.seq` is generated automatically and packaged. 15 PEX compile, including the hidden monitor, quest controller, journal, equip notification, Nicole recovery script, and seven TIF fragments. The Phase 1 key recipe is removed; the belt recipe is gated from the journal; Nicole sells the actual Soul Key repeatedly for 1 Black Soul Gem + 500 gold. Devious Curses is a soft compile/runtime dependency via `Scripts/Compat/DCursesLib.psc`; Fuz Ro D-oh is accepted for voice. Historical: package `GooBelt-Phase2-Test-0.3.39.zip` builds (ESP SHA-256 `8ad3c7e5...`; ZIP hash varies with timestamps); all QUST `QuestFormVersion` fields are `0`, dialogue topics carry `SNAM` (`CUST`/`HIT_`), and the guard monitor has a player-initiated fallback topic; the automatic Hello greeting is removed. Stage 50 now adds the player to `GooBelt_NicoleHouseFaction` at rank 0 so Nicole's house is no longer trespass. The duplicate belt-equip return notification is removed; the stage-40 objective carries the message. **Status:** `0.2.2` loads; splash crash fixed by setting DIAL `SNAM` (`CUST`/`HIT_`). Live testing found the guard prompt not firing; `0.2.3` uses `GuardDialogueFaction` and adds a player guard fallback topic; `0.2.4` drops the redundant `GetQuestRunning == 0` guard condition (stage < 10 is sufficient); `0.2.6`/`0.2.7` defer `SetStage(10)` until after the non-SGE quest has started, and 0.2.7 removes the old stage-10 save migration and the auto-Hello `IsUnique` condition; 0.2.8 makes the Wylandriah alias optional so the quest can start before Riften is loaded; 0.2.9 forces objective 10 to Wylandriah's placed ref and fixes the runtime Bleak Falls anchor fallback for the shack; 0.3.0 removes the automatic Hello greeting and starts objective 20 on the Bleak Falls map marker; 0.3.1 adds the journal `InventoryArt` and reliable Wylandriah marker; 0.3.2 replaces the runtime shack spawner with static placed refs; 0.3.3 relocates them to Yngol Barrow exterior and fixes the TES4/HEDR header counts; 0.3.4 rebuilds the shack from Anise's Cabin modular shell (no basement); 0.3.5 writes HEDR 1.70 and 0.3.6 writes FormVersion 43 for CK 1.5.73; 0.3.7 reverts both to HEDR 1.71 / FormVersion 44 and restores CKPE `bSupportFormat171=true`; 0.3.8 moves the shack to wilderness cell 37,10; 0.3.9 adopts the CK-edited ESP; 0.3.10 adds automatic CK donor merging; 0.3.11 defers/retries Start(); 0.3.12/13 make startup refs persistent and all aliases optional; 0.3.14 points the shack objective at the journal; 0.3.16 moves the journal OnRead script to the placed reference; 0.3.17 adds `AllowReserved` to the Wylandriah alias after finding `FreeformRiften14` reserves her reference; 0.3.18 adds the 24-hour Nicole return, conversation/lore, and recipe notification; 0.3.26 fixes the stage-50 eat-goo choice rendering; 0.3.27 adds the custom black ground/world belt model so inventory and ground use the same custom latex assets; 0.3.28 adds Nicole's custom Alteration/Conjuration/Restoration class and combat style, PC-level scaling, tiered spells/perks, sandbox package, pickpocket recovery guard, and explicit FormID registry/manifest; 0.3.29 raises her magicka offset from +100 to +500 after play-testing showed she fell back to melee when out of magicka; 0.3.30 reorganises the records tool into `Records/`, `Data/`, `Verify/`, and `Infrastructure/`, adds `--verify`/`--help`, and preserves the ESP hash; 0.3.31 replaces the legacy full CK donor and `CkMerge` with the tracked partial `assets/ck/GooBelt.esp` source, copies the source NPC for appearance/template ownership, applies Nicole gameplay in Mutagen, fixes the recursive HEDR count and uniforms `NextFormID`, and passes 536 checks; 0.3.32 adds the code-owned `GooBelt_NicoleHouseFaction` stub and replaces the legacy-ref count with per-ref station checks (548 checks); 0.3.33 sets the faction's required `Can Be Owner` flag in the code record and source stub; 0.3.34 integrates the CK farmhouse conversion (`Farmhouse01Snow`, `GooBeltNicoleHouseInterior`, linked doors, journal/Nicole moved inside) and passes 560 checks. In-game visual/AI/pickpocket checks remain. The runtime shack spawner is removed; the exterior is the `Farmhouse01Snow` static and the interior is `GooBeltNicoleHouseInterior`, with `GooBelt_JournalRef` and `GooBelt_NicoleRef` enforced; the forge, smelter, enchanting table, and desk are CK-owned scene content. Remaining manual/play-test residue: in-game farmhouse/interior acceptance, Nicole's preset-template appearance and movement speed, Nicole AI/belt/pickpocket checks, house map marker/fast travel, belt visual check, decor, and polish; see `docs/manual-ck-residue.md`. Manual CK source: edit `assets/ck/GooBelt.esp` (same ModKey) directly; it contains the world scene, the source-owned `GooBelt_NicoleHouseLocation` LCTN and `GooBelt_NicoleHouseMapMarker` reference, plus the `GooBelt_Nicole`/`GooBelt_Journal`/`GooBelt_NicoleHouseFaction` stubs. The build copies world/cell/ref/new records generically, copies the source NPC, skips the source journal and faction stubs, and injects code bindings. See `TODO.md`, `PLAN.md`, and `assets/ck/README.md`. Use the SSEEdit under `/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`, not `/usr/bin/xedit`.

`0.3.45` (branch `goo-steel-chastity-bra`) adds the user-facing Goo-Steel rename and the post-quest **Goo-Steel Chastity Bra**: stage-70+ Nicole topic, forge recipe gated by `GooBelt_BraRecipeUnlocked`, female-only inescapable Soul Key device, and a custom bra TS/ARMA/ground NIF. The bra blocks only other chastity bras and nipple piercings; plugs and genital piercings stay belt-only. `0.3.46` replaces the generated Goo-Steel maps with DD's **Lustrous Black** maps (belt TS `000D62`, bra TS `05862A`) copied from **Devious Devices upscaled** into the mod-owned `goobelt/latex_2` paths; the six DDS files are the future-editing surface, and records/NIFs/paths are unchanged. Verifier **PASS 688**, 15 PEX; ESP SHA-256 `84e7635c...` (unchanged from 0.3.45). In-game bra/dialogue/texture acceptance remains.

`0.3.47` moves Nicole to the vanilla `NordFemalePreset09` appearance template with **Use Traits** (no facegen, Speed Mult 100), makes the house location `GooBelt_NicoleHouseLocation` (`0x002B94`) and map marker `GooBelt_NicoleHouseMapMarker` (`0x002630`) source-owned, retires code-owned `0x000855`, removes a moved vanilla XMarker override, and adds `--prune-test-overrides` and `--repair-house-marker`; verifier **PASS 688** (ESP SHA-256 `3fc93070...`). The CK smoke test is complete, and the source keeps only `Skyrim.esm` as a master. `0.3.48` makes Nicole's daily routine code-owned (forge 08:00-14:00, smelter 14:00-20:00, eat/relax 20:00-00:00, sleep 00:00-08:00), IDs `0x00085F`-`0x000862`, verifier **PASS 709** (ESP SHA-256 `cec7774e...`); in-game routine/pathing still needs play-testing. `0.3.49` overrides the selected `NordFemalePreset` voice to `FemaleSultry` because the vanilla presets use `MaleEvenToned`; verifier **PASS 712** (ESP SHA-256 `9cd35c41...`).

Phase 1 functional tests pass (user-confirmed 2026-11-02). Texture root cause fixed: TextureSet paths are relative to `Data\Textures`; 0.1.14 (global 000D62 override) and 0.1.17 (non-global) were confirmed black in-game. 0.1.17 is the non-global build: custom `GooBelt_LatexBlackTS` (00080C) + `GooBelt_LatexBlackAA` (00080D) copied from DD `058633` with the source female `Model.Data` and `beltPadded:1`/`beltPadded:2` alternate textures; DD's belt keeps its own texture. FormIDs 000803-00080A unchanged; package via `tools/build-package.sh 0.1.17`; verifier 231 checks. 0.3.27 adds `goobelt\beltPadded_go_black.nif` and points all belt ARMOs at it, fixing the record-level inventory/ground steel-texture mismatch; in-game visual check remains. Confirmed: GooBelt custom black, DD belt normal black. Repo cleanup done; generated DLL/PEX/build outputs removed and `.gitignore` updated. Reproducible build is via `tools/bootstrap-deps.sh` + `tools/build-package.sh`; external revisions are pinned in `tools/deps.lock` and fetched into `tools/deps`; CI is `.github/workflows/build.yml`. Belt is **female-only** (user decision 2026-11-02). `../DeviousCurses_0.9.0.1.7z` = Devious Curses (NOT Devious Devices NG — that lives in the pinned DeviousDevicesNG checkout); extracted to `../DeviousCurses_extracted/` (outside the repo).
