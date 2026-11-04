# Goo Resistant Chastity Belt — Plan & Status

Goal: an independent Skyrim SE/AE mod building on Devious Devices NG + Unforgiving Devices, delivering the three phases in `docs/SPEC.md`. This folder is the mod's repo (local git repo on `main`, nothing pushed).

Current status: **Phase 2 core quest/dialogue, forced goo choice, stage-65 result conversation, and early journal shortcut implemented; verifier PASS 442; package 0.3.27 builds; remaining Nicole/texture/CK work is tracked in `TODO.md`** (2026-11-04). The journal now starts `GooProtection` at stage 30 from below stage 20 (or advances stage 20 → 30), skips objectives 10/20, handles asynchronous `Start()`, and re-reads are recipe-unlock-only. The goo test now advances through transient stage 60 to stage 65; talking to Nicole there plays the success lines and advances to stage 70. All six belt ARMOs now use a custom black ground/world mesh, so the inventory preview and dropped model use the same custom latex assets as the worn model; the in-game visual check remains.
Spec update **2026-11-04:** guard/Wylandriah dialogue, early journal shortcut, forced goo choice, three-day return, Nicole belt, and shack decoration are specified in `docs/SPEC.md`; core dialogue/stage implementation is done and the remaining work is tracked in `TODO.md`. Phase 1 is complete: functional tests and the non-global 0.1.17 custom texture are confirmed in-game. The purple cause was TextureSet paths relative to `Data\Textures` being given a `textures\` prefix; 0.1.14 fixed that and the user confirmed both belts render black. 0.1.17 now removes the global `000D62` override: it adds `GooBelt_LatexBlackTS` (00080C) and a female-only `GooBelt_LatexBlackAA` (00080D) copied from DD `058633`, with the `beltPadded:1`/`beltPadded:2` alternate-texture entries; only GooBelt uses the custom texture, and DD's Black Lustrous belt keeps its own. FormIDs 000803-00080B are unchanged from 0.1.14. Verifier **PASS: 231 checks**; rebuild with `tools/build-package.sh 0.1.17` (last archive SHA-256 `60ad33fc...`, ESP `2c2e3bf...`). Phase 2 prep is below.

## Reproducible build (2026-11-02)

- System tools are not committed: `git`, `curl`, `7z`, `unzip`, `mono`, `wine`, and a .NET SDK selected by `global.json` (10.0.403). `mono`/`wine` are package-manager prerequisites; `BUILDING.md` has the Debian/Ubuntu command.
- `tools/bootstrap-deps.sh` clones the three external sources outside this repo, pinned in `tools/deps.lock`: PAPYRUS, UnforgivingDevices, DeviousDevicesNG. `DEPS_DIR` selects the checkout root; `--check` verifies, `--pin` enforces, `--install-dotnet` installs the SDK locally.
- `tools/build-package.sh <version>` runs the Mutagen generator, compiles Papyrus, reads `packaging/` templates, uses `assets/textures/`, zips, and verifies the archive ESP hash/entries. It auto-wires `PAPYRUS_DIR`, `UD_SRC_DIR`, and `GOOBELT_DD_SOURCE` when `DEPS_DIR` is set.
- CI: `.github/workflows/build.yml` installs the system tools, runs the pinned bootstrap, builds a CI-versioned package, and uploads it. No compiler DLLs, PEX, ESP, zips, or dependency checkouts are committed.

## Compaction handoff (2026-11-02)

**Texture status — global fixed, local built.**
- Root cause confirmed: our global `000D62` override used `textures/goobelt/...` and `Textures/devious/...`, but TextureSet paths are relative to `Data\Textures`. Correct paths are `goobelt\latex_2\...`, `devious\devices\...`, `devious\cubemaps\...`; use backslashes and exact case. 0.1.14 was confirmed black in-game.
- **Invisible 0.1.15/0.1.16:** 0.1.15 copied the source ARMA field-by-field and was invisible; 0.1.16 wrongly changed the model path to `Meshes/Devious/...` and was also invisible. The source ARMA raw model path is **`Devious\Devices\beltPadded_1.nif`** (ArmorAddon paths are relative to `Data\Meshes`; do not add `Meshes\`). 0.1.17 deep-copies DD `058633` so every source field is preserved, then remaps only the two alternate textures; verifier 231 checks.
- **0.1.17 local implementation:** custom `GooBelt_LatexBlackTS` (00080C) with D/N + source TX02 `_em` + TX05 environment; custom `GooBelt_LatexBlackAA` (00080D) deep-copied from DD `058633` with the source female `Model.Data` (12 bytes), `WorldModel.Female.Model.File = Devious\Devices\beltPadded_1.nif` (source-relative), and the two alternate-texture entries (`beltPadded:1` index 1, `beltPadded:2` index 0) pointing at the new TS. `SkinTexture` stays empty; male model stays empty. No `000D62` override. DD's belt is unaffected.
- `GenderedItem<Model>` constructor order is **male, female** (`new GenderedItem<Model>(null!, female)`); passing female first puts it in the male slot — this was a real bug found while building the local ARMA.
- FormIDs preserved: 000803-00080B unchanged from 0.1.14; TS/ARMA allocated after existing records at 00080C/00080D. Existing 0.1.14 saves should still resolve the belt forms, but use a save made before the first equip if anything looks odd.
- Build artifact removed during cleanup; rebuild with `tools/build-package.sh 0.1.17` (last archive SHA-256 `60ad33fc...`, ESP `2c2e3bf...`; verifier `PASS: 231 checks`).
- **Test 0.1.17:** install, equip GooBelt and DD's Black Lustrous belt. GooBelt should be custom black latex; DD's should remain DD black. If GooBelt is purple, the custom TS/ARMA is wrong (0.1.14 is the known-good fallback). Check Papyrus log for GooBelt errors.
- **Packaging rule:** use `tools/build-package.sh`; it generates the ESP, compiles PEX, stages `packaging/` + `assets/textures/`, zips, and verifies the archive ESP hash/entries. The old manual staging once shipped a stale 0.1.12 ESP in 0.1.13; the script prevents that.
- **Packaging script:** `tools/build-package.sh <version>` runs the Mutagen generator, compiles Papyrus (unless `SKIP_COMPILE=1`), renders `packaging/README.txt`/`TESTPLAN.txt`, stages the ESP/PEX/textures, builds the zip, and verifies the archive ESP hash and required entries. Use it instead of hand-zipping. Textures default to `assets/textures`; override with `TEXTURE_SOURCE` if needed.
- **MO2:** verified one GooBelt mod, enabled; `GooBelt.esp` last in plugin order; no later `000D62` conflict; no overwrite conflict; textures at `textures/goobelt/latex_2/`. Install 0.1.17 before retesting; 0.1.14 is the last confirmed-good package.
- **Repo cleanup done:** `PAPYRUS/` moved to `../PAPYRUS/`; `DeviousCurses_0.9.0.1.7z` and `DeviousCurses_extracted/` moved to the parent `skyrim_ae/` folder; `tools/compile-papyrus.sh` defaults to `../PAPYRUS`; old diagnostic packages/dirs and `tools/patch-belt-nif.py` removed; `.gitignore` no longer ignores the moved sibling artifacts and now ignores `*.kate-swp`.

## Phase 2 spec and todo (2026-11-02)

Authoritative spec: `docs/SPEC.md`. User decisions locked there: Wylandriah is the Riften court
wizard; Nicole is the essential researcher in an exterior shack near Yngol Barrow; the shack is a
static cell override containing a smelter, forge, enchanting table,
desk, and journal; guards only prompt while devices are visible; the main quest is hidden until the guard
comment; the belt recipe unlocks from the journal; Nicole sells the actual Soul Key repeatedly for
1 Black Soul Gem + 500 gold; the Phase 1 key recipe is removed. Devious Curses is a soft dependency
for visibility, Fuz Ro D-oh is accepted for voice, and manual CK residue is limited to conditional
navmesh/facegen plus optional polish.

- [x] **P2.0 Phase 2 spec draft:** `docs/SPEC.md` written with Wylandriah/Nicole, exterior shack,
  guard-only visibility, hidden journal entry, repeatable actual-key sale, no key recipe, and
  manual-residue definition; independent review still pending.
- [x] **P2.1 Technical spikes:** resolved the runtime shack spawner at `NorTempleExterior01Snow`
  (`0001F6D6:Skyrim.esm`) with no cell/worldspace override, `IsGuardFaction` (`00086EEE`), hidden
  monitor + generated SEQ, `DCursesLib.NumDevicesVisible` soft compile stub, topic-info fragments,
  recipe condition, and a traits-only `POIMageYisra` template for Nicole.
- [x] **P2.2 Mutagen records:** implemented `GooProtection` (`000812`), `GooBelt_GuardMonitor`
  (`000813`), `GooBelt_ShackSpawner` (`000814`), globals `00080E`/`00080F`, `GooBelt_Journal`
  (`000810`), `GooBelt_Nicole` (`000811`), topics `000834/000837/000844`, belt recipe gate, and
  the generated `seq/GooBelt.seq`; removed `GooBelt_Recipe_SoulKey`; no cells or worldspaces.
- [x] **P2.3 Papyrus scripts:** implemented visibility monitor (Devious Curses soft path + DD
  fallback), quest controller, journal read, equip notification, repeatable key sale, Nicole
  enable, trace logging, fail-closed checks; compiled 10 PEX files.
- [x] **P2.4 Verifier:** **PASS: 336 checks** covering the static cell override, merged CK data, dialogue, stages, aliases, recipes, and scripts.
  no key recipe, belt gate, quest stages/aliases/objectives, dialogue conditions/fragments,
  Nicole essential/traits-only template/class/outfit, guard combat/unique gates, fixed TS/ARMA
  FormIDs, and script properties.
- [x] **P2.5 Build/package:** `tools/build-package.sh 0.3.18` builds `GooBelt-Phase2-Test-0.3.18.zip`
  (ESP SHA-256 `7c77307a...`), merging the CK donor (`assets/ck/GooBelt.ck-edited.esp`);
  verifier **PASS: 336 checks**.
- [ ] **P2.6 Manual residue (last):** `docs/manual-ck-residue.md` defines the process. Pending:
  static shack placement/CK polish; Nicole template facegen only if needed; exterior
  navmesh/NAVCUT only if pathing fails; optional shack/furniture offset polish. SEQ is generated,
  so no SSEEdit/CK step is required for it.
- [ ] **P2.7 Play-test:** guard prompt visibility (including clothing-hidden devices), journal
  invisibility before guard comment, Wylandriah, shack/crafting area/journal, belt recipe gate,
  key recipe absence, belt equip stage/no marker, Nicole essential/mage robes, repeatable key sale,
  save/reload, and log review.
- [x] **P2.8 Documentation/status:** `docs/SPEC.md`, `PLAN.md`, `AGENTS.md`,
  packaging templates, and `docs/manual-ck-residue.md` updated with Phase 2 decisions and evidence;
  independent review found and fixed the dialogue-branch, alias, model-path, and seek/sequence
  issues; manual play-test remains.




### Phase 2 implementation evidence (2026-11-02)

- `build/GooBelt.esp` re-read verifier **PASS: 336 checks**; static cell override with
  terrain/navmesh/refs, no `GooBelt_Recipe_SoulKey`, and a generated
  `build/seq/GooBelt.seq` (`05000809`, `05000813`: init and guard monitor).
- FormIDs: `GooBelt_VisibleDD` 00080E, `GooBelt_BeltRecipeUnlocked` 00080F, journal 000810,
  Nicole 000811, main quest 000812, guard monitor 000813, guard topic 000815,
  Wylandriah topic 000834, Nicole topics 000837/00083A/00083E/000840, guard topic 000844.
- 10 PEX compiled: Phase 1's three, the guard monitor, quest controller, journal,
  and three `TIF_GooBelt_*` fragments.
- Devious Curses is not a master; `Scripts/Compat/DCursesLib.psc` is a compile-only signature.
  Fuz Ro D-oh is accepted for unvoiced dialogue.
- Package `build/GooBelt-Phase2-Test-0.3.18.zip`; merged ESP SHA-256
  `7c77307a6784416e9518fe1f3b85c71ccd78c7a29408f1a3c3b2c5456721919b`. The CK-edited donor is
  `assets/ck/GooBelt.ck-edited.esp`; the generated 0.3.8 baseline is
  `build/GooBelt.generated-0.3.8.esp`. `build-package.sh` now auto-merges the donor when
  present (`GOOBELT_CK_SOURCE` override).
- Manual residue documented in `docs/manual-ck-residue.md`: spawner/navmesh validation, optional
  Nicole facegen, and placement polish. Use the correct SSEEdit at
  `/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/SSEEdit64.exe`, not `/usr/bin/xedit`.

### Phase 2 splash-crash debugging (2026-11-03)

- **State:** the game still crashed on the splash screen through `0.2.0`. Fresh log
  `crash-2026-11-03-09-48-04.log` confirms the same `TESQuest::sub_*` / `TESTopic::InitItemImpl`
  stack and `GooProtection`/`GooBelt_NicoleKeyTopic`.
- **Confirmed by live test:** `0.2.2` loads and the game runs; the SNAM fix resolved the
  splash crash. Live test also exposed the guard prompt not firing and a broken spawner anchor
  binding, so `0.2.3` adds a player-initiated guard fallback topic and switches guard conditions
  from `IsGuardFaction` to `GuardDialogueFaction` (`0002BE3B`), matching vanilla guard dialogue.
  Removed the redundant `GetQuestRunning == 0` condition: `GetStage < 10` already covers the
  pre-start state and allows a quest that is running at stage 0.
- **0.2.6/0.2.7 fix quest start:** live log showed the fallback fragment ran but reported
  `stage=0`. `GooProtection` is not Start Game Enabled, and `Start()` initializes the quest
  asynchronously, resetting the stage. `StartMainQuest` now requests `Start()` and applies
  `SetStage(10)` + objective on the next monitor update (`_pendingStart`). Removed the old
  stage-10 repair migration in 0.2.7 because user will use a clean save. Also removed the
  auto-Hello `IsUnique == 0` condition, which could suppress greetings when evaluated against
  the player on some dialogue paths.
- **0.2.8 fixes StartQuest Stopped:** console `StartQuest GooProtection` left the quest
  Stopped and stage 0. The non-optional `Wylandriah` unique-actor alias prevented startup
  while she was in an unloaded cell. Her alias is now Optional + AllowDisabled; the quest can
  start in Whiterun and the alias can fill later.
- **0.2.9 fixes quest markers/shack:** objective 10 now targets Wylandriah's placed reference
  `00019DF0` (forced reference), so the marker does not depend on a filled unique-actor alias.
  The spawner no longer binds the non-persistent `0001F6D6` anchor; it resolves the Bleak Falls
  exterior reference at runtime and falls back to the player when already in
  `BleakFallsBarrowExterior` (`00009B0E`). Intended shack position is anchor
  `(-2304,-43520,6080)` plus `(1200,2400,0)`, i.e. `(-1104,-41120,6080)`; the shack only spawns
  at stage >= 20 once the player is near the anchor.
- **0.3.0 removes the automatic guard Hello** and keeps only the player-initiated guard
  question. Objective 20 now starts on the persistent Bleak Falls map marker
  (`00016232`) and re-points to the exact shack marker after spawn.
- **0.3.1 fixes journal opening:** the journal book was missing `InventoryArt` (vanilla
  journals use `000B7E3D`), which crashed `BookMenuEx` on open. Added it.
- **0.3.2 static shack:** removed the runtime spawner. The shack, furniture, journal, Nicole,
  and marker are now placed references in a `BleakFallsBarrowExterior` cell override, with
  EditorIDs (`GooBelt_Shack`, `GooBelt_Forge`, etc.) for CK editing. Quest aliases are forced
  to the static Nicole/journal/marker refs. Manual CK guide:
  `docs/manual-shack-placement.md`. Building now requires `GOOBELT_SKYRIM_SOURCE` pointing at
  `Skyrim.esm`.
- **0.3.3 Yngol relocation:** moved the static shack group from `BleakFallsBarrowExterior` to
  `YngolBarrowExterior` (`0000B452`) around `(158400, 46400, -13372)`. Yngol's exterior is
  unguarded and the sampled terrain around the marker is level. Fixed the TES4 record FormID
  (must be 0) and recomputed HEDR `NumRecords` after writing the cell override.
- **0.3.4 Anise's Cabin shell:** replaced the single `WRHouseShack01` static with 26 modular
  `Shack*` wall/roof/frame/door pieces copied from `AnisesCabinExterior01`, preserving their
  relative layout. The basement (`AnisesCabin01`) is deliberately not copied. This avoids the
  single shack static's bad ground pivot that buried the building in rock.
- **0.3.5 HEDR 1.70:** CKPE is loaded but still rejects the ESP as too new, so the generator
  writes HEDR 1.70 instead of 1.71; TES4 FormID remains 0 and HEDR count remains CK-compatible.
- **0.3.6 record FormVersion 43:** the installed CK is 1.5.73, which supports HEDR 1.70 but
  not per-record form version 44. The generator now writes all records at FormVersion 43.
- **0.3.8 wilderness cell:** moved the static shack group to Tamriel exterior cell 37,10
  (`0000B474`), northwest of Yngol Barrow, around `(153600, 43008, -13900)`.
- **0.3.9 CK donor:** adopted the user's CK-edited installed ESP, preserving terrain
  (`Landscape`), two navmesh records, and all moved `GooBelt_*` reference placements. Its HEDR
  count is 136. The script-generated donor became `build/GooBelt.generated-0.3.8.esp`.
- **0.3.11 start retry:** the guard fragment was still calling `Start()` while
  dialogue was active; it now queues `_pendingStart` only and retries `Start()` from
  `OnUpdate`, logging the result before applying stage 10.
- **0.3.12/0.3.13 alias fill:** the static Nicole/journal/marker refs are now persistent,
  and the player, Nicole, journal, and shack-objective aliases are optional; Wylandriah stays required with `AllowDisabled | AllowReserved` so her reserved reference can fill. `StartQuest` was still stopping at
  stage 0 because required alias fill was blocking startup.
- **0.3.14 journal marker:** removed the independent XMarker reference; `GooProtection`
  alias 4 `ShackObjective` now points at `GooBelt_JournalRef`, so the stage-20 objective
  marker follows the journal. The cell now has 30 temporary + 2 persistent refs.
- **0.3.16 journal read:** moved `GooBelt_JournalScript` from the Book base to the placed
  journal reference and changed it to `extends ObjectReference`, eliminating the Papyrus
  base-type bind error and allowing `OnRead` to unlock the recipe. Added the recipe-unlocked
  notification.
- **0.3.25 iteration workflow:** `build-package.sh` now derives the packaged PEX list from
  `Scripts/Source/*.psc` (so a new script cannot be silently omitted) and prints a single
  manifest with the verifier result, PEX list, ESP hash, and ZIP hash. Added a read-only
  `--dump` record inspector to `tools/GooBelt.Records`; the one-build-per-change workflow is
  documented in `AGENTS.md`. `GooBelt-Phase2-Test-0.3.25.zip` (ESP `b09e57bc...`).
- **0.3.26 eat-goo choice fix:** the stage-50 Okay INFO had no NPC response, so Skyrim did not
  render the linked choice (the same zero-response issue fixed on "Maybe later"). Added
  **"Down the hatch."**; verifier PASS 430; `GooBelt-Phase2-Test-0.3.26.zip` (ESP
  `09ab180a...`).
- **0.3.27 belt ground-model fix:** inventory and rendered ARMOs used DD's steel-textured
  `beltPadded_go.nif`; only the worn ARMA was black. Added
  `assets/meshes/goobelt/beltPadded_go_black.nif` with its four texture paths remapped to
  the custom latex assets, pointed all six ARMOs at it, and packaged the mesh plus four
  textures. `--dump` now prints ARMO/ARMA/TextureSet details. Verifier PASS 442;
  `GooBelt-Phase2-Test-0.3.27.zip` (ESP `3b88da58...`).
- **0.3.24 stage-65 goo result:** the Okay choice force-feeds and advances to stage 65; the new
  top-level topic **"The test worked, can I have the key please?"** plays Nicole's success
  lines, advances to stage 70, and equips her belt. Verifier PASS 429; package
  `GooBelt-Phase2-Test-0.3.24.zip` (ESP `b09e57bc...`; includes `TIF_GooBelt_NicoleGooDone.pex`).
- **0.3.21 goo-test dialogue:** moved the forced goo feed to the Okay INFO's `OnEnd` fragment so
  the three success lines play before the device equip can close the conversation; gave
  "Maybe later" a real reply so it is a normal linked goodbye choice. Includes the stage-30
  journal shortcut and the updated journal/dialogue text.
- **0.3.18 Nicole return arc:** one-game-day delay before Nicole enables; stage 40 tells the
  player to return tomorrow, stage 50 returns her to the shack, stage 60 records her
  confrontation and key offer. Journal now unlocks a recipe notification. Added Nicole
  confession/lore dialogue and guard/Wylandriah flavour text.
- **0.3.17 Wylandriah alias reservation:** `FreeformRiften14` alias 7 reserves Wylandriah's
  reference (`ReservesLocationOrReference`); our required alias 1 lacked `AllowReserved`, so
  it could not fill and `StartQuest` stopped at stage 0. Added `AllowReserved` while keeping
  the forced reference to `00019DF0`; this is the root of the marker/start loop.
- **0.3.10 build-tool merge:** added `CkMerge.cs`; it merges the donor cell's `Landscape`,
  `NavigationMeshes`, and `GooBelt_*` placement/rotation/scale into each generated ESP.
  `HeaderFix` restores the donor HEDR count (136) when a donor is used. `build-package.sh`
  defaults `GOOBELT_CK_SOURCE` to the committed `assets/ck/GooBelt.ck-edited.esp`.
- **0.3.7 reverted the version downgrade:** HEDR is back to 1.71 and records to FormVersion 44;
  the CKPE `bSupportFormat171` setting is restored to `true`. The three CKPE diagnostic flags
  (`bSkipTopicInfoValidation`, `bOwnArchiveLoader`, `bTintSelectedObjects`) remain disabled.
- **Crash signature:** `EXCEPTION_ACCESS_VIOLATION` at `SkyrimSE.exe+03D3A5D`; probable stack
  passes through `TESQuest`/`TESTopic`; `RBP` is `GooProtection` (`000812`) and `RDI` is
  `GooBelt_NicoleKeyTopic` (`00081A`) during `InitTESThread`.
- **Already changed while debugging:** removed `INFO.Topic`/`Speaker` backlinks, set dialogue
  `DIAL.Version2=3` and `INFO.Version2=6`, added `DialogBranch`/`DialogView` (ENAM/DNAM), set topic
  names/flags, made Nicole/Journal/ShackMarker aliases optional, removed forced marker ref, gave
  Nicole explicit race/voice, and fixed raw model paths.
- **Suspects left, in bisect order:** INFO `VMAD`/TIF fragments; topic conditions
  (`GetIsID`/`IsUnique`/`IsInCombat`/`GetStage`); main-quest aliases/objectives; start-game monitor
  or spawner quest scripts; `GooProtection` `DialogView`/branch wiring; NPC template/head data.
- **Diagnostic rule:** keep the verifier green, but do not treat `PASS: 336` as engine proof. Toggle
  one class of records at a time and get a fresh crash log after each build.
- **Correct tools:** use the SSEEdit installation under
  `/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/` (xEdit supports `-script:"...pas"` for headless
  checks); never `/usr/bin/xedit`.

**Current Phase 2 unknowns:** the splash crash, in-game static shack placement and navmesh,
Nicole template facegen, and the Devious Curses soft-dependency runtime path. These are active
debug/play-test items, not unresolved record design.


## Phases

- [x] **Phase 0 — Tooling spike** (complete; see "Phase 0 verification" and "Phase 0 findings")
  - [x] .NET SDK + Mutagen round-trip. SDK 10.0.403 installed locally with `dotnet-install.sh` under `~/.dotnet` (no root required). `Mutagen.Bethesda.Skyrim` 0.54.4 targets net9/net10 (net8 is incompatible). Committed spike at `tools/mutagen-spike/` creates an ESP with KW + ARMO + CObj plus a second ESP carrying an explicit `Devious Devices - Assets.esm` master and a `zad_DeviousBelt` FormLink, reads both back and asserts 10 fields (incl. header form version 1.71 and the master reference). Mutagen also reads DD/UD production plugins (counts below, ad-hoc check).
  - [x] Live-run the Papyrus loop. `mono` 6.12 runs the managed `PapyrusCompiler.exe` but cannot run the native `PapyrusAssembler.exe` (PE32 i386); `wine` 10 assembles the emitted `.pas` correctly. Wrapper committed at `tools/compile-papyrus.sh` (Mono compile → Wine assemble; include list based on `../PAPYRUS/BUILD_SINGLE.bat`, with the live `../UnforgivingDevices/Scripts/Source` replacing the bundled stale `SRC_UD` snapshot; `UD_SRC_DIR` is required). Verified on a trivial script and on real `UD_AbadonQuest_script.psc` (9,009-byte PEX, disassembles cleanly). CI remains the authoritative gate.
  - [x] Extract and inventory `../DeviousCurses_0.9.0.1.7z` (`7z x ... -o../DeviousCurses_extracted/`; this box's binary is `7z`). Archive ships both `.psc` sources and the `DeviousCurses.dll` SKSE plugin; surface recorded in "Verified context" (Phase 3 dependency).
  - [x] Inventory BOTH goo entry paths. No external/hookable pre-equip veto exists in UD (no external API/function; all published events are post-equip). UD does have internal `OnEquippedFilter` belt/bra sanity filters, but they return 0 for silent scripted equips and are not a veto for goo. Abadon plug/piercing gates are worn-keyword + UD-filter checks; Purified Goo's manager only checks worn category keywords (its slot-aware predicate is dead code). Design consequence recorded; scope resolved below.
- [x] **Phase 1 — Goo Resistant Chastity Belt** (`docs/SPEC.md` Phase 1)
  - [x] **P1.1 Decide the quest-tag removal model** (2026-11-02): register a private removal-token keyword into `UDCustomDeviceMain.UD_QuestKeywords` at init (and re-register on `UD_QuestKeywordUpdate`) so UD's own quest-device path (`unlockRestrain` → `libs.RemoveQuestDevice` → `UD_UnlockToken`) can remove the belt; override `unlockRestrain` in our render script to call `parent.unlockRestrain` only when `_removalAuthorized` (Soul Key/Phase 3) or when UD's debug bulk-cleanup marker `StorageUtil.GetIntValue(Wearer, "UD_blockSlotUpdate") == 1` is set (`UD/UD_CustomDevice_NPCSlot.psc:989`), otherwise no-op. Keep the token on the **inventory** device only; rendered keeps the suppression keywords and normal DD/UD keywords. This avoids the `zad_QuestItem`-without-quest-keyword state desync and the `removeAllDevices` spin.
  - [x] **P1.2 Confirm record sources** (verified 2026-11-02): Steel Chastity Belt = `zad_beltPaddedInventory` (`009A7B:Devious Devices - Integration.esm`, name "Steel Chastity Belt (Padded)"); Concentrated Goo = `UD_ConcentratedBlackGoo` (`1553DF:UnforgivingDevices.esp`); Black Soul Gem and Iron Ingot = vanilla `Skyrim.esm`.
  - [x] **P1.3 Build the Mutagen record generator** (2026-11-02): `tools/GooBelt.Records/` creates 3 inventory/rendered belt pairs (GooResistant/LesserWarding/GreaterWarding), `GooBelt_RemovalToken` + `GooBelt_DeviceKeyword`, `GooBelt_SoulKey`, `GooBelt_InitQuest`, and the two forge recipes. The rendered belt carries `zad_DeviousPlugAnal`/`zad_DeviousPlugVaginal`/`zad_DeviousPiercingsVaginal`; the inventory carries `zad_QuestItem`/`zad_BlockGeneric`/the removal token. The rendered script gets one Soul Lock (difficulty 255 disables lockpicking, accessibility 100 allows the key) and `zad_deviceKey` = Soul Key.
  - [x] **P1.4 Generate + verify the ESP** (2026-11-02): `dotnet run --project tools/GooBelt.Records` writes `build/GooBelt.esp` and re-reads it; **PASS: 231 checks**. Assertions cover masters, record counts, VMAD links/properties, keywords, texture set, custom ArmorAddon, lock list, quest flags, and both recipes. **Packaging rule:** `dotnet run` writes `build/GooBelt.esp`; always copy that file over `build/GooBelt/GooBelt.esp` before zipping, and after zipping extract+hash the ESP to prove the archive contains the new build (the 0.1.13 archive failed this).
  - [x] **P1.5 Implement the scripts** (2026-11-02): `Scripts/Source/GooBelt_BeltRenderScript.psc` extends `UD_CustomBelt_RenderScript`, `GooBelt_EquipScript.psc` extends `UD_CustomDevice_EquipScript` (suppresses the player menu for non-player wearers), zeroes durability/cut/crit/patch values in `safeCheck`/`patchDevice`, no-ops `decreaseDurabilityAndCheckUnlock` (weapon hits cannot wear it), gates `unlockRestrain` to the Soul Key / `UD_blockSlotUpdate` debug cleanup. `Scripts/Source/GooBelt_InitScript.psc` injects the removal token into `UD_QuestKeywords` and re-checks it on a 0.5-game-hour timer. No UD/DD patches.
  - [x] **P1.6 Compile** (2026-11-02): `tools/compile-papyrus.sh` compiled and assembled all three scripts (PEX: `GooBelt_BeltRenderScript.pex` 3,477 B, `GooBelt_InitScript.pex` 1,542 B, `GooBelt_EquipScript.pex` 1,020 B).
  - [x] **P1.7 Loose MO2 test install + play-test** (2026-11-02): user confirmed the full checklist passes; logs reviewed below.
  - [x] **P1.8 Update PLAN/AGENTS** with Phase 1 evidence and tick P1.
  - [x] **P1.9 Retexture to smooth black shiny latex look** (2026-11-02): DD `zadx_chastitybelt_Padded_ls_BlackAA` (`058633:Devious Devices - Expansion.esm`) was the first pass; superseded by the custom P1.10 texture. Female-only model accepted.
  - [x] **P1.10 Custom black-latex texture** (2026-11-02): global 0.1.14 and non-global 0.1.17 confirmed working in-game; DD's belt keeps its own texture. 0.1.17 replaces that diagnostic global override with a non-global custom TextureSet + female-only ArmorAddon so only GooBelt uses the custom texture. Implementation: `GooBelt_LatexBlackTS` (00080C) with `goobelt\latex_2\belt_latex_d.dds`, `goobelt\latex_2\belt_latex_n.dds`, `devious\devices\Naaitsab\lustrous\beltPadded_ls_em.dds` (TX02) and `devious\cubemaps\zad_chitin_e.dds` (TX05); `GooBelt_LatexBlackAA` (00080D) deep-copied from DD `058633` with the source female `Model.Data` (12 bytes), `Devious\Devices\beltPadded_1.nif`, and the `beltPadded:1` index 1 / `beltPadded:2` index 0 alternate-texture entries pointing at 00080C. No `000D62` override; DD's Black Lustrous belt is untouched. FormIDs 000803-00080B unchanged from 0.1.14. Verifier 231 checks. Research/prompt: `docs/custom-texture.md`; final assets under `assets/textures/goobelt/latex_2/`.
  - Scope/design notes:
    - **Female-only worn model (user decision 2026-11-02):** the belt uses DD Expansion's `zadx_chastitybelt_Padded_ls_BlackAA` (`058633`), which ships only a female worn model. Male wearers will not render the belt. This is accepted; do not change without an explicit request. Unisex alternative: `zadNG_beltEboniteBlack_AA` (`A20020`), or a custom ArmorAddon with both genders.
    - Goo-block: intercept plug + genital (vaginal) piercing spawns from BOTH paths (Abadon and Purified Goo) via the three worn keywords on the rendered belt (user decision 2026-11-02: Purified Goo is plug/vaginal-piercing-scoped, not a full any-device block; nipple piercings are deliberately not blocked; no monitor quest needed). Other device categories (collars, gags, nipple piercings, hand restraints, etc.) may still spawn from either path.
    - **First in-game test point:** the compiled belt ESP + device PEX installed loose in MO2 — no recipes or quests needed to smoke-test equip/inescapability/goo blocking. Full FOMOD packaging is Phase 4.
    - **Existing-device behaviour (verified in P1.7):** the belt's `EquipConflictingDevices` is empty and its render slot is 19 (Body, `0x80000`), while DD plugs use slot 18 (anal, `0x40000`) / 27 (vaginal, `0x8000000`) and vaginal piercings use slot 27 (`DecapitateHead`). DD's `OnEquipped` only unequips the **new** device on conflict, so a plug/piercing equipped first survives and the belt equips over it; the belt's worn plug/piercing keywords then block **new** ones. `zadEquipScript.psc:178-190` (self keyword check) / `:700-720` (explicit conflict array) and the DD slot flags above are the evidence.
- **Protect the belt via DD quest-device semantics (verified):** tag all three belt variants with `zad_QuestItem`. DD's removal API refuses to touch a `zad_QuestItem` device except via `libs.RemoveQuestDevice()` with a valid per-mod removal token (`../DeviousDevicesNG/dist/scripts/source/zadLibs.psc:408`, `zadLibs.psc:543-546`, `zadLibs.psc:560-563`, and the token check at `zadLibs.psc:510`); removal stays under THIS mod's control via the Soul Key / Phase-3 destruction flows. UD's removal path honours the same tags (`../UnforgivingDevices/Scripts/Source/UD_CustomDevice_RenderScript.psc:1456-1464` + its own `UD_QuestKeywords` list), which is what stops most UD gameplay/debug removal menu paths (exceptions: debug "Fix Bugs → unequip slot" and lost/unused-device cleanup, below). Caveat: this is framework convention, not an engine-level block — a mod calling RemoveItem/UnequipItemEx directly bypasses it; safe against everything that goes through the DD API.
    - `DDI_Quest_SigTerm` has no local handler now: `RegisterForModEvent` cannot be called from the armor script (log error), so DD debug termination uses its rendered-device token scan and UD debug cleanup uses the registered token. A future local SigTerm handler would belong on the init quest, not the render script.
- **In-game test 1 (2026-11-02) — findings and fixes:**
  - Body invisible: the rendered belt used vanilla body slot 32 (`BipedObjectFlag.Body` = 0x4); DD belts use slot 49 (0x80000). Fixed in the generator and verifier. Hands/feet/head stayed visible because only the body slot was hidden.
  - `RegisterForModEvent` failed on the armor script ("no native object bound"); removed the `DDI_Quest_SigTerm` registration from `GooBelt_BeltRenderScript`. DD debug terminate still finds a non-standard token on the rendered device, and UD "Unlock All" removes the belt (debug path).
  - Soul Key failed to remove: the log showed `No remove device event received`; UD's parent `unlockRestrain` had set `_IsUnlocked`/health 0 before `RemoveQuestDevice`, and the removal token was not registered. Added a `RemovalToken` VMAD property to the rendered form and an on-demand `InjectQuestKeywords` call in `unlockRestrain`, plus trace logs (`GooBelt: ...`).
  - "Abysmal" health was `getRelativeDurability() < 0.1` after the failed unlock zeroed health. `EnforceInescapable` now sets `UD_HealthScalingDisabled` and calls `ResetHealth()`, and the durability/condition getters report max/Perfect.
  - Repeated `Attempt to remove quest item`/`Caught and prevented unauthorized removal attempt` is DD correctly refusing inventory removal; use the UD device menu. The overlaid-menu symptom is expected to disappear once the failed-unlock state is gone; retest.
  - Abadon locked 7 devices while the belt was likely off (the body-slot bug made the user remove it); re-test the goo block with the belt actually worn.
  - **Logs:** `.../compatdata/489830/pfx/drive_c/users/steamuser/Documents/My Games/Skyrim Special Edition/Logs/Script/Papyrus.0.log`. Logging is already enabled by `profiles/Default/skyrimcustom.ini` (`bEnableLogging=1`).
  - **Retest from a save before the first equip**; the old save's belt is stuck at `_IsUnlocked`/0 health.
  - **Second test (2026-11-02):** the Soul Key now works (`GooBelt: authorized unlock (keyCount=1)`, UD `Correct token received -> unlocking quest device`). The token was injected on demand even though init registered it, so UD's `UpdateQuestKeywords`/reload can drop it; the on-demand injection is load-bearing, keep it.
  - **Double inventory menu:** the same belt was worn by both `Boss` and `Shadow`; DD's `OnUnequipped` fires for both actors at the same timestamp, and UD's `DeviceMenu` always resolves `UDmain.Player`, so two player menus opened. Added `GooBelt_EquipScript` (custom inventory script): `OnUnequipped` records the actor, `DeviceMenu` suppresses the menu when that actor is not the player. Install 0.1.2+ for this fix (0.1.3 adds the retexture).
  - The follower copy's belt is still protected by DD and cannot be removed by the player menu; that is intentional for this build.
  - **Test-plan pass + log review (2026-11-02):** no GooBelt errors or `RegisterForModEvent`/`No remove device event` lines. Key removal: `GooBelt: authorized unlock (keyCount=1)` + UD `Correct token received -> unlocking quest device`. Non-player menu suppression: `GooBelt: suppressed player menu for non-player wearer [Actor < (FF000BAA)>]`. The token was injected on demand each time despite init registration, so `UD_QuestKeywords` is being reverted/lost (likely UD `UpdateQuestKeywords`/reload); the on-demand path is load-bearing, not a fallback. Unrelated log noise: `bindc_Main` None errors, `struggleIdlesHob` UD property warnings, and reload binding warnings.

- **Phase 1 play-test checklist (P1.7):** — user confirmed all steps pass on 2026-11-02.
  - [x] Install `build/GooBelt-Phase1-Test-0.1.3.zip` in MO2 after `UnforgivingDevices.esp`; use a save made **before** the first belt equip. Confirm `GooBelt.esp` loads and all three PEX files (`GooBelt_InitScript`, `GooBelt_BeltRenderScript`, `GooBelt_EquipScript`) are present. Log: `.../compatdata/489830/pfx/drive_c/users/steamuser/Documents/My Games/Skyrim Special Edition/Logs/Script/Papyrus.0.log` (logging is already enabled).
  - [x] `help "Goo Resistant Chastity Belt"` then `player.additem <FormID> 1` (base inventory form `xx000803` when the ESP is first in its load position); equip it. Confirm the belt renders and the device menu is UD's.
  - [x] Struggle, cut, and lockpick attempts are unavailable/do nothing; durability/condition do not drop. Confirm the only unlock option is the key.
  - [x] Craft/console-add the Soul Key (`xx000802`), select the key unlock; confirm the belt removes and the key remains (reusable).
  - [x] Craft the belt at a forge from 1 Steel Chastity Belt (Padded) + 1 Concentrated Black Goo; craft the key from 1 Black Soul Gem + 1 Iron Ingot. Confirm both recipes appear and consume the right items. **Phase 2 supersedes the key recipe: it is removed, and the belt recipe is journal-gated.**
  - [x] **Existing-first test:** equip a vaginal/anal plug (and a vaginal piercing), then equip the belt. Both must stay equipped; the belt must equip over them. Then try a new plug/piercing: blocked. Nipple piercings must remain equippable before and after.
  - [x] Trigger Abadon goo (trap/potion) with the belt worn: anal/vaginal plugs and vaginal piercings must not spawn; nipple piercings may still spawn.
  - [x] Trigger Purified Goo with the belt worn: same plug/vaginal-piercing blocks; nipple piercings not blocked.
  - [x] DD MCM Debug "Remove All Devices": belt is removed and the game does not hang (UD debug cleanup path); check `Papyrus.log` for GooBelt errors.
  - [x] Re-equip, save/reload, then confirm the belt is still locked and the Soul Key still removes it (token persistence).
  - [x] Report the `Papyrus.log` `[GooBelt]` lines and any failed step; attach `Papyrus.log` if the belt fails to initialize.

- [ ] **Phase 2 — "Goo Protection" quest** (`docs/SPEC.md` Phase 2)
  - Mutagen: quest record, researcher NPC, hut interior, journal book, dialogue skeleton (simple INFO/QUST chains; flag voice/facegen-dependent polish as manual residue).
  - Scripts: stage logic, "wearing visible DD" detection via DDNG API for the NPC conversation prompt, recipe grant, researcher-sells-blueprints-for-Black-Soul-Gem flow.
- [ ] **Phase 3 — Belt evolution** (`docs/SPEC.md` Phase 3)
  - [x] **Before starting:** removed the 0.2.3–0.2.5 backwards-compatibility migration from
    `GooBelt_GuardMonitorScript.psc` (0.2.7); clean saves only.
  - Warding counter → notification → belt form swaps; Devious Curses integration uses the surface from Phase 0 (`DCurses_WardingGem`/`wardingCharmChance`, `DCurses_EventTriggered`, the standard device keywords).
  - Lesser/Greater Soul Key semantics (lesser reusable, greater destroyed on use), the "locks on a random device" removal side-effect, 2-week in-game crafting timer, researcher transformation (script side; her being in a belt requires outfit swap via script).
- [ ] **Phase 4 — Packaging & walkthrough**
  - FOMOD zipping (build from a clean tree), GitHub Actions workflow for this repo (clone UD's as the base recipe), `WALKTHROUGH.md` recording only the manual residue + play-test checklist.

## Decisions (fixed, don't relitigate without the user)

1. **Independent mod / new repo** — this folder; do not modify `UnforgivingDevices` or `DeviousDevicesNG` in place.
2. **Avoid changing other mods.** Mutagen reads other ESPs as read-only masters and writes only this mod's plugin. The only structural risk spot is the abadon goo-hook — see ladder below.
3. **Follow the existing repo's patterns**: device scripts extend UD's render-script chain; Papyrus style from neighboring scripts; CI recipes borrowed from UD/DDNG workflows.
4. **Goo-block scope (user decision 2026-11-02):** Abadon AND Purified Goo are both plug + **genital (vaginal) piercing**-scoped. The rendered belt carries `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal` and `zad_DeviousPiercingsVaginal`; **nipple piercings are NOT blocked** (user decision 2026-11-02). No monitor quest and no all-18-keyword approach. Other device categories, including nipple piercings, may still spawn from either path.
5. Everything that *can* be automated is automated from this Debian 13 box (requirements: 7-Zip, Mono for the Papyrus front-end, Wine for the native assembler, .NET SDK 9/10 for Mutagen); the user runs Skyrim via MO2 (Proton side) for play-testing; agent reads `Papyrus.log` output from the Proton prefix when netting smoke-test results.

## Goo-block fallback ladder

- (a) External hook in UD's API/module events → no other-mod change. **Checked in Phase 0: none exists.** The viable no-other-mod-change mechanism is DD/UD's own worn-keyword equip-conflict check (four plug/piercing keywords on the rendered belt) plus `zad_BlockGeneric`/`zad_QuestItem` on the inventory form.
- (b) A monitor quest in *this* mod that listens for spawned abadon devices on the wearer and strips/blocks them — scripted, zero edits to other mods, accept small timing lag.
- (c) PR into `UnforgivingDevices` only as a last resort, with user approval — it violates rule 2.

## Open questions / decisions for Phase 1+

Resolved in Phase 0 (evidence in "Verified context"): Mutagen Skyrim SE/AE + quest/dialogue record coverage; Mono/Wine compile loop; Abadon external-hook availability; Purified Goo scope (decision 4); Devious Curses keyword/API surface; DD-NG inescapability being script-level.

- **Resolved (2026-11-02): quest-tag removal model = register + gate.** Register the private token in `UD_QuestKeywords` at init; override `unlockRestrain` so only the Soul Key/Phase-3 flow and UD's `removeAllDevices` debug cleanup may call the parent (the latter detected via `UD_blockSlotUpdate` == 1). Token goes on the inventory device only; `UD_CustomDevice_RenderScript.unlockRestrain` with `zad_QuestItem` and no matching UD keyword would otherwise set `_IsUnlocked = True` and zero health without removing (state desync) and can spin `removeAllDevices`.
- **Phase 3 warding emulation.** Devious Curses' Warding Charm is `DCurses_WardingGem` (MiscItem, FormKey `000845` in `Devious Curses.esp`), consumed by the native DLL with probability `wardingCharmChance` (default 0.5). No outgoing "ward used" mod event exists in the DLL's strings (only `DCurses_EventTriggered`). Candidates: grant/keep a charm in inventory while the belt is worn and detect consumption by item-count monitoring; drive the MCM property to 100%; or accept the chance-based behaviour. Any DLL-behaviour claim here is reasoned from strings/source scripts, not live-probed.
- **Devious Curses interaction with quest-tagged devices.** DC equips through DD's `LockDevice` (DLL strings) and knows `zad_BlockGeneric` + the standard device keywords, so the same conflict/tag semantics should apply; still needs a live test in Phase 3 to confirm a quest-tagged belt does not fight DC's own removal paths.

- **Known-unknowns exposed by the first in-game test:**
  - UD's quest-device cleanup for a custom (non-`PatchedInventoryDevice`) device: `libs.RemoveQuestDevice` takes DD's base path, not UD's mutex/`UD_UnlockToken` path. Confirm the UD slot is released and `removeAllDevices` does not spin; if it does, add `PatchedInventoryDevice`/`PatchedDevice` or an explicit `UDCDmain.unregisterDevice` after removal.
  - The token is injected by `GooBelt_InitScript` on a 0.5-game-hour timer; confirm it survives save/reload and UD's `UpdateQuestKeywords` (if the player changes UD patches in MCM).
  - Phase 3 evolution calls `unlockRestrain(..., bEvolution = True)`; the current gate will block it unless an evolution authorization path is added.
  - **UD MCM `$UD_UNLOCK_ALL` does not inherently skip quest devices.** It calls `UDCDmain.removeAllDevices` (`UD_MCM_Page_Debug.psc:137`), whose loop calls `unlockRestrain` (`UD_CustomDevice_NPCSlot.psc:988-1006`); because our token is registered, parent removal succeeds. Our gate currently lets this debug path through via `UD_blockSlotUpdate` to avoid the loop, so **Unlock All removes the belt**. If the intended behaviour is "skip quest devices", replace that allowance with an unregister-during-sweep + re-register-after path and test it; decision pending user confirmation.
  - Phase 1 spec does not say whether the Soul Key is consumed; current implementation leaves it reusable (`DestroyKey = false`). Confirm the intended behaviour.
  - The recipe uses UD's `Concentrated Black Goo` (`UD_ConcentratedBlackGoo`, `1553DF:UnforgivingDevices.esp`) as the "Concentrated Goo" from the spec.

## Verified context from the original session (believe this, re-verify if suspicious)

- Sibling repos (all `IHateMyKite/*`, branch `main`, no CI on UDN):
  - `../UnforgivingDevices` — Papyrus mod: 203 `.psc` in `Scripts/Source` (keep that dir flat), compile `-all`, `*.pex` gitignored but would ship in a working-tree FOMOD copy. Abadon ("goo") system lives in `UD_AbadonQuest_script`, `UD_AbadonPlug_RenderScript`, `UDAbadonPlugAppetizerMagEffectScript` etc. Device template: `docs/RenderDeviceTemplate.psc` (+ `PatchTemplate.psc`). `UD_Patcher.psc:605` references an "inescapable device" pattern.
  - `../UnforgivingDevicesNative` — the `UDNative` DLL the mod's Papyrus calls (registered as `UD_Native`, 131 scripts reference it). No CI; shipped DLL is the committed one.
  - `../DeviousDevicesNG` — DD NG: C++ plugin repo **plus** 52 Papyrus sources in `dist/scripts/source` and the framework ESP/ESM. PEX are compiled by the `build-papyrus` job inside its `build.yml` (windows-2022, using `IHateMyKite/PapyrusSourcesDD`); scripts use `zad*` naming.
  - `../IHateMyKite.github.io` — generated docs site (read-only for us).
- C++ plugins are Windows-only builds (CI: DDNG `windows-2022`, UD `windows-latest`; UDNative has no CI). The bundled Papyrus compiler is split: `PapyrusCompiler.exe`/`PCompiler.dll` are managed .NET and run under Mono, but `PapyrusAssembler.exe` is a native PE32 i386 and must run under Wine. Verified 2026-11-02: `mono` 6.12 compiles, `wine` 10 assembles (see Phase 0 log). Mutagen is native Linux.
- `../DeviousCurses_0.9.0.1.7z` (parent folder) is **Devious Curses**, not Devious Devices NG — different mod; DDNG material is in the sibling repo. Archive ships `.psc` sources plus the native `DeviousCurses.dll`; extracted to `../DeviousCurses_extracted/` (outside the repo).
- **Quest-device mechanics (verified in sources):** `zadLibs.psc:5-14` + `:79` — `zad_QuestItem`-tagged devices: DD's removal API refuses to remove (`:408`; tighten/untighten ditto `:543`,`:560`); removal only via RemoveQuestDevice + token; `RemoveQuestDevice()` (`zadLibs.psc:500-521`) requires a per-mod `RemovalToken` keyword on the device that is not in `zadStandardKeywords` (`:510`); mods using the tag are strongly encouraged to register for the `DDI_Quest_SigTerm` cleanup event (`:14`); UD honors the same tags via `UD_CustomDevice_RenderScript.psc:1456-1464` + its own `UD_QuestKeywords` list.
- Tools on this box (Debian 13 trixie): 7-Zip binary is `7z` (not `7zz`); `mono` 6.12; `wine` 10 (wine/wine32/wine64 installed by the user; Wine prefix at `~/.wine-papyrus`, created by the local loop); .NET SDK 10.0.403 installed without root via `dotnet-install.sh` into `~/.dotnet` (8.0.427 also present but Mutagen 0.54.4 needs net9/net10). MO2/Proton are user-side.

### Phase 0 verification (2026-11-02)

- **Mutagen:** `tools/mutagen-spike/` (`dotnet run`, target net10.0, `Mutagen.Bethesda.Skyrim` 0.54.4) writes an ESP with KW + ARMO + CObj plus a second ESP with an explicit `Devious Devices - Assets.esm` master and an ARMO linked to `zad_DeviousBelt` (`0x00003330`), reads both back, and asserts 10 fields (incl. header form version `1.71` for SE/AE, master list and FormLink); all pass. Ad-hoc (not committed) reads verified Mutagen handles real `Devious Devices - Integration.esm` (82 armors, 77 keywords, 13 quests, 71 dialogs) and `UnforgivingDevices.esp` (237 armors, 32 keywords, 49 quests, 45 dialogs); all Phase 2 record types exist (`Quest`, `DialogTopic`, `DialogResponses`, `Book`, `Cell`, `Scene`, `StoryManagerQuestNode`; recipes are `ConstructibleObject` — there is no `Recipe` type).
- **Papyrus:** `tools/compile-papyrus.sh` uses an include list based on `../PAPYRUS/BUILD_SINGLE.bat`, with the live `../UnforgivingDevices/Scripts/Source` replacing the bundled stale `SRC_UD` snapshot (`SRC_DD` remains PAPYRUS's DD base, not DDNG's `dist/scripts/source`). Compiles under Mono, assembles each `.pas` under Wine from its own directory (`PapyrusAssembler.exe <basename>`; it has no `-o` and must not be given a path). Verified: trivial script → 530-byte PEX; real `UD_AbadonQuest_script.psc` → 9,009-byte PEX, disassembles cleanly; deliberate syntax error → non-zero exit with the compiler diagnostic; stale `.pex` pruned only when the canonical `$ROOT/Scripts` output dir is used (a user-supplied `OUT_DIR` keeps unrelated PEX files).
- **Devious Curses:** `7z x ../DeviousCurses_0.9.0.1.7z -o../DeviousCurses_extracted/` → 41 files; both `DCursesLib.psc` (331 lines) and `DCurses_MCM.psc` (7,957 lines) are shipped as source, plus the native `DeviousCurses.dll` (PE32+ x86-64, 1.59 MB). Record/keyword/event surface listed below.
- **Goo paths:** traced both Abadon and Purified Goo call chains (below); no external/hookable pre-equip veto exists.

### Phase 0 findings (2026-11-02; source/string-level verified — live game behaviour still needs the Phase 3 smoke test. Path shorthand: `UD` = `../UnforgivingDevices/Scripts/Source`, `DD` = `../DeviousDevicesNG/dist/scripts/source`)

- **UD goo entry points:** abadon devices go through `libs.LockDevice`/`SwapDevices` into `UD_CustomDevice_EquipScript.OnEquipped`; the final same-keyword veto is `UD/UD_CustomDevice_EquipScript.psc:678` (`WornHasKeyword(zad_DeviousDevice) && CheckConflict`), `CheckConflict` at `:988-1023`. UD also has an internal `OnEquippedFilter` (`:434-450`, called at `:715`): `EquipFilterPlug` (`:452-475`) rejects plugs while a belt is worn, `EquipFilterPiercingV` (`:539-578`) rejects vaginal piercings while a belt/harness is worn, `EquipFilterPiercingN` (`:579-603`) rejects nipple piercings while a bra is worn — but all three return 0 when `silent=true`; goo equips are normally silent (no menu open), so the filters only stop manual/non-silent equips. Abadon plug/piercing gates are worn-keyword + UD-filter checks: `UD/UDItemManager.psc:12` (vaginal piercing + `IsDeviceFiltered(0)`), `:15` (nipple piercing + `IsDeviceFiltered(1)`), `:24` (anal plug + `IsDeviceFiltered(3)` + `!UseAnalVariant`), `:31` (vaginal plug + `IsDeviceFiltered(2)`); `AbadonGooEffect`'s master gate is `zad_deviousheavybondage` (`UD/UD_AbadonQuest_script.psc:69`). Purified Goo: `UD/UD_BlackGooBallScript.psc:24-25` → `LockAnyRandomRestrain`; `UD/UD_PurifiedGoo_AME.psc:16` → `LockAllSuitableRestrains`; the selection predicate skips only categories whose keyword is worn (`UD/UD_RandomRestraintManager.psc:577`, `:599`), `_ConflictNone` is keyword-only (`:636`), and the slot-aware `_ConflictNone2` (`:653-669`) is dead code (author comment "Doesn't work!", no callers).
- **Belt blocking design consequence:** put `zad_DeviousPlugAnal`, `zad_DeviousPlugVaginal` and `zad_DeviousPiercingsVaginal` on the **rendered** belt's KWDA (intentionally NOT `zad_DeviousPiercingsNipple` — user decision). The inventory belt's `zad_DeviousDevice` VMAD property must stay `zad_DeviousBelt`, because `GetDeviceKeyword` reads the VMAD property (`DD/zadLibs.psc:753-754`), not the keyword list — extra KWDA entries therefore do not reclassify the belt. `GetWornRenderedDeviceByKeyword` is slot-based (`DD/zadLibs.psc:658-668`), so a belt in slot 49 is not mistaken for a plug/piercing; the block happens at the equip-time worn-keyword check. The internal filters only cover non-silent/manual equips; goo equips are normally silent (no menu open) and bypass them, so the three keywords are essential for the goo managers' category selection and the `:678` check. `zad_BlockGeneric`/`zad_QuestItem` on the inventory form stops `SwapDevices`/`UnlockDevice` removing the belt (`UD/zadlibs_UDPatch.psc:267-269`; `DD/zadLibs.psc:406-411`). Note: `zadlibs_UDPatch.psc` is UD's patched DD script and lives in `UD`, not DDNG.
- **UD/DD removal paths:** there is no "Magic Key" label in UD; Devious Curses has its own magic-key system (`ItemMagicKey` strings). Every player-facing UD removal path (device menu struggle/key/lockpick/cut/escape, timed locks, weapon hits, modifiers, MCM "Unlock all"/per-device "Unlock"/durability) routes through `unlockRestrain` (`UD/UD_CustomDevice_RenderScript.psc:1422-1472`); the quest check is `:1456-1464` against `UDCustomDeviceMain.UD_QuestKeywords` (`UD/UDCustomDeviceMain.psc:188`, filled only by `InjectQuestKeywords` `:3556-3573`). Exceptions: UD debug "Fix Bugs → unequip slot" directly `RemoveItem`s the rendered armor (`UD/UD_CustomDevice_NPCSlot.psc:660-692`, `:691`), and lost/unused-device cleanup directly removes rendered devices (`:725-775`, `:1007-1030`). DD's debug "Remove All Devices" (MCM callback at `DD/zadConfig.psc:1381-1391`) routes to `DDI_DebugTerminate` (`DD/zadLibs.psc:1533-1580`), which takes a non-standard keyword from the **rendered** device as the removal token (`:1556-1569`) and sends `DDI_Quest_SigTerm` (`:1579`). UD registers no `DDI_Quest_SigTerm` handler.
- **UD custom-device record pattern (verified 2026-11-02):** UD's own Abadon belt uses inventory ARMO `UD_AbadonBelt_Inventory` (VMAD `UD_CustomDevice_EquipScript`; props `deviceInventory`, `deviceRendered`, `zad_DeviousDevice`, `libs`, `deviceName`, `deviceKey`, `NumberOfKeysNeeded`, `LockPickEscapeChance`, `KeyBreakChance`, `LockJamChance`, `LockAccessDifficulty`, `DestroyOnRemove`; keywords `zad_InventoryDevice` + `UD_InventoryDevice`) and rendered ARMO `UD_AbadonBelt_ScriptInstance` (VMAD `UD_CustomBelt_RenderScript`; at minimum `deviceInventory` + `UD_DeviceKeyword`; keywords `zad_DeviousBelt`, `zad_Lockable`, `UD_UnforgivingDevice`). This is the template for our belt.
- **Mutagen VMAD round-trip (verified 2026-11-02):** `VirtualMachineAdapter { Version = 5, ObjectFormat = 2 }` with `ScriptEntry` (Local flag) and `ScriptObjectProperty`/`ScriptStringProperty`/`ScriptFloatProperty`/`ScriptBoolProperty` writes and re-reads via `Mutagen.Bethesda.Skyrim` 0.54.4. No VMAD API gap for Phase 1.
- **UD `removeAllDevices` marker (verified):** `UD_CustomDevice_NPCSlot.removeAllDevices` sets `StorageUtil.SetIntValue(getActor(), "UD_blockSlotUpdate", 1)` before its `unlockRestrain` loop (`UD/UD_CustomDevice_NPCSlot.psc:989`); use it to let debug bulk cleanup remove the quest-tagged belt without opening a normal gameplay removal path.

- **Inescapability is script-level:** DD's `Escape` returns before removal when `Chance == 0` (`DD/zadEquipScript.psc:1099-1117`); the chance/timer properties are plain script properties (`:36-58`); difficulty modifiers ignore quest items unless `AllowDifficultyModifier` (`:933-1035`). The DD C++ plugin does not implement struggle/escape/durability, and `SetManipulated` has no quest check (`../DeviousDevicesNG/include/DeviceReader.h:250-255`). Our device script must also override UD's gates: `canBeStruggled` (`UD/UD_CustomDevice_RenderScript.psc:1223-1233`), `isEscapable` (`:1240-1246`), `canBeCutted` (`:1253-1259`), `HaveUnlockableLocks` (`:1266-1275`), `StruggleMinigameAllowed`/`CuttingMinigameAllowed`/`LockMinigameAllowed`/`minigamePrecheck` (`:4067`, `:4081`, `:4182`, `:5998`), and `patchBelt` (`UD/UD_Patcher.psc:208-227`, reaching durability/lock generation in `_PatchFinish`/`_CheckInventoryScript` `:552-643`, incl. belt locks `:702-705`; `UD/UD_CustomBelt_RenderScript.psc:14-16`) will otherwise populate durability/locks from the chance properties, so `patchDevice()` must force zero.
- **Devious Curses 0.9.0.1 surface:** incoming mod events are documented in `../DeviousCurses_extracted/Base/scripts/source/DCursesLib.psc:4-68` — `DCurses_DoEvent` (strArg event name, optional `~theme`, numArg count), `DCurses_SetLewdMark`, `DCurses_EquipOppressiveDevice`, `DCurses_RemoveAllRestraints`, `DCurses_RemoveAllOppressive`; outgoing is `DCurses_EventTriggered(String eventName, String eventSource, Form akActor, String otherEventData)` (`:71-86`; eventName is one of Bondage, SimpleSlavery, Tattoo, Contraption, LewdMark, WickedDevice, AbadonPlug, AbadonSet). Native API: `DCursesLib.GetRandomEquipableDevice()` returns `Armor` (`:92`). Warding Charm is MiscItem `DCurses_WardingGem` (`000845` in `Devious Curses.esp`, "Warding Charm"); the MCM setting `wardingCharmChance` defaults to 0.5 (`DCurses_MCM.psc:407`); the message key is `ItemWardUsed`; the native DLL implements consumption. DC's plugin has 2 keywords (`DCurses_MenuEffect`, `DCurses_RestrictFastTravel`), 2 quests (`DCurses_MCM`, `DCursesLib`), 18 armors (another 18 overridden by `Devious Curses UD.esp`), 5 spells and 16 magic effects. The DLL is PE32+ x86-64 (native, no source), and its strings show it calls DD `LockDevice`/`UnlockDevice` and knows `zad_BlockGeneric` plus the standard `zad_Devious*` keyword set (including PlugAnal/PlugVaginal/PiercingsNipple/PiercingsVaginal/Belt/Harness/HeavyBondage/Suit). All equipping is native; `DCurses_MCM.psc` is the `SKI_ConfigBase` config/tracking script (it also registers animation/mod events) and `DCursesLib.psc` exposes `StartSex`/`SlowStrip`/`OpenDebugMenu`.
- **Mutagen record coverage:** quests, dialogue topics/responses, books, cells, scenes, story-manager quest nodes and constructible objects all exist as Mutagen types. There is no `Recipe` type — crafting recipes are `ConstructibleObject`. `SkyrimRelease.SkyrimSE` writes form version 1.71, valid for SE/AE.

- **Belt world model (verified 2026-11-04):** ARMO `WorldModel` is the inventory-preview and dropped-item model; it cannot use ArmorAddon alternate textures. All six GooBelt ARMOs previously pointed at DD's `Devious\Devices\beltPadded_go.nif`, whose `BSShaderTextureSet` paths are the steel textures, while only the worn ARMA used the custom latex TextureSet. DD's own Black Lustrous inventory (`058630`) has the same steel ground model. Fixed with `goobelt\beltPadded_go_black.nif`; the verifier now reads the NIF and asserts both the custom paths and the absence of the steel paths.
- **Phase 1 generated records (2026-11-02, 0.1.17):** `build/GooBelt.esp` (6,471 B) has custom TextureSet `00080C`, ArmorAddon `00080D`, inventories `000803`/`000805`/`000807`, rendered `000804`/`000806`/`000808`, `GooBelt_SoulKey` `000802`, `GooBelt_InitQuest` `000809`, recipes `00080A`/`00080B`, keywords `000800`/`000801`. FormIDs 000803-00080B are unchanged from 0.1.14; TS/ARMA were allocated after the existing records. Master order: `Skyrim.esm`, `SexLab.esm`, `Devious Devices - Assets.esm`, `Devious Devices - Integration.esm`, `UnforgivingDevices.esp`. The custom ArmorAddon is deep-copied from DD Expansion at build time; the ESP no longer masters Expansion, but the TS environment-mask path still uses DD Expansion assets. `dotnet run --project tools/GooBelt.Records` reports **PASS: 231 checks**.
- **Phase 1 compiled scripts (2026-11-02):** `Scripts/Source/GooBelt_BeltRenderScript.psc` + `GooBelt_InitScript.psc` + `GooBelt_EquipScript.psc` compile via `tools/compile-papyrus.sh`; PEX sizes 3,477 B, 1,542 B and 1,020 B. Loose test archive: `build/GooBelt-Phase1-Test-0.1.12.zip`.
- **Soul Lock encoding (verified against UD decode):** `0x7FE400` = difficulty 255 in bits 15..22 (no lockpicking) + accessibility 100 in bits 8..14. `HaveLockpickableLocks()` false; `NthLockMinigamesAllowed` returns the key bit when `zad_deviceKey` is in the wearer's inventory. `UD_CustomDevice_RenderScript.psc:2420` / `:2440` / `:2450` decode these fields.
- **Custom device VMAD contract (verified):** inventory `UD_CustomDevice_EquipScript` props must include `deviceInventory`, `deviceRendered`, `zad_DeviousDevice`, `libs`, `deviceName`, `deviceKey`; rendered `UD_CustomBelt_RenderScript` props must include `deviceInventory`, `UD_DeviceKeyword`, `zad_deviceKey`, `UD_LockList`, `UD_LockNameList`. Both VMADs write/read through Mutagen (Version 5, ObjectFormat 2).

- **Master order (verified 2026-11-02):** `mod.WriteToBinary`/`BeginWrite` without a load order sorts masters alphabetically; `SkyrimMod.BeginWrite.ToPath(...).WithLoadOrder(loadOrder).Write()` is required so `Skyrim.esm` is first. The generator now builds a minimal `LoadOrder` from `GameForms.Masters`; the ESP master order is `Skyrim.esm`, `SexLab.esm`, `Devious Devices - Assets.esm`, `Devious Devices - Integration.esm`, `UnforgivingDevices.esp`, and the verifier asserts it.

- **Purple texture troubleshooting (online, 2026-11-02):** UESP ARMA `MO2S`/`MO3S` alternate textures are `3D Name` + TXST + `3D Index`; the index is the **shape index** in the NIF and must match the mesh's shape order/names (Nexus "Patching for Texture Sets", UESP ARMA). Step Modifications and the Nexus texture-set threads report purple as the classic **missing/corrupt texture** symptom. Our custom ARMA was missing the source female `Model.Data` (12 bytes, `MO2T` model data) until 0.1.5; copying it is required. The reference-texture diagnostic still rendered purple, so this is the TS/ARMA mapping, not the custom DDS; source TS `000D62` has `Flags=0`, ours was null, now set in 0.1.6.
- **Sources:** https://en.uesp.net/wiki/Skyrim_Mod:Mod_File_Format/ARMA, https://www.nexusmods.com/skyrimspecialedition/articles/9446, https://stepmodifications.org/wiki/Guide:Troubleshooting, https://wiki.nexusmods.com/index.php/Using_Texture_sets_for_Skyrim.

## Custom texture research (2026-11-02)

Full notes and the image-model prompt: `docs/custom-texture.md`. In short:

- Current DD Lustrous Black TextureSet `000D62:Devious Devices - Expansion.esm` uses a 1024 DXT1 diffuse, 1024 DXT5 DirectX normal (alpha = gloss), and `zad_chitin_e.dds` cubemap; the installed "Devious Devices upscaled" replaces the diffuse with 2048 DXT5.
- Custom art target: 2048x2048, BC1/BC3/BC7 diffuse in sRGB; BC3/BC7 tangent-space normal (DirectX Y-, linear, alpha = gloss); reuse the chitin cubemap; 12 mips.
- Apply through a new `TextureSet` + custom female-only `ArmorAddon` (copy `058633`, alternate textures `beltPadded:1` index 1 / `beltPadded:2` index 0). Do not override DD's texture path. A Mutagen spike wrote/re-read this record pair successfully.
- Host tools: GIMP 3.0.4 `file-dds` (BC1-BC5 save, BC7 decode); ImageMagick 7.1.1 (DXT1/DXT5 with mips verified); `texconv`/`gimp-dds-tools` for BC7/sRGB control (not installed yet); no Pillow/nvcompress/compressonator.
- Reference pack generated during research (not committed; derived from DD textures); final runtime assets are `assets/textures/goobelt/latex_2/*.dds`.
- Applied in 0.1.4: Gemini art → brightened diffuse ×3.6, combined normal+gloss; final DDS committed under `assets/textures/goobelt/latex_2/`; final custom TextureSet/ArmorAddon in 0.1.17; 0.1.14 global override and 0.1.17 local build confirmed black in-game.

## Moving to a different PC (reproduction checklist)

1. Clone the four sibling repos above from `https://github.com/IHateMyKite/<name>.git` into the same parent folder as this one, same relative names.
2. Clone `https://github.com/IHateMyKite/PAPYRUS.git` **next to this repo as `../PAPYRUS`**. Its `SRC_UD` is a stripped snapshot; the compile wrapper uses the live `../UnforgivingDevices/Scripts/Source` instead, so the sibling clone from step 1 is required.
3. Copy this entire folder as-is (it self-contains `docs/SPEC.md`, this plan, and `AGENTS.md`); copy `../PAPYRUS`, `../DeviousCurses_0.9.0.1.7z` and `../DeviousCurses_extracted/` separately into the new parent folder.
   The workspace-level `AGENTS.md` snapshot is already inside this repo as `WORKSPACE.md`; place a copy of it at the new parent folder **as `AGENTS.md`** (beside the cloned sibling repos) so sessions starting there load it.
4. Install: 7-Zip (binary may be `7z` or `7zz` depending on distro), Mono (`mono-runtime`) for the Papyrus front-end, Wine for `PapyrusAssembler.exe`, and .NET SDK 9/10 (10.0.403 verified) for Mutagen 0.54.4; your MO2 (Proton) game install with the prerequisite mods from `../UnforgivingDevices/README.md`'s "Required/optional mods" table (that table is UD's own — `docs/SPEC.md` lists none — and predates DDNG's current `0_4_3` release; verify versions).
5. Start a session **inside this folder** — `AGENTS.md` hands it the full state. Phase 0 is complete; on new hardware re-run the Phase 0 verification (above) before starting Phase 1.
6. Record progress by ticking the checkboxes here and moving per-phase learnings into the "Verified context" list; keep those lists current so the next machine picks up cleanly.


## Local Mutagen docs

`../Mutagen-docs` is a sparse clone of Mutagen's `docs` branch for record/API reference. Key
topics: `AssetLink.md` (raw MODL paths), `FormKey-Allocation-and-Persistence.md` (allocator
pitfalls), `Create,-Duplicate,-and-Override.md`, `ModContexts.md`, `Binary-Exporting.md`, and
`Big-Cheat-Sheet.md`. Generated Mutagen code remains authoritative for exact fields.
