# Goo Resistant Chastity Belt — Plan & Status

Goal: an independent Skyrim SE/AE mod built on Devious Devices NG + Unforgiving Devices,
delivering the four phases in `docs/SPEC.md`.

Current status (2026-11-05): Phase 2 core quest/dialogue, the early journal shortcut, the
stage-65 goo result, belt visuals, Nicole's NPC code pass, and the manual CK source/build-merge
migration are implemented. Build dependencies (`PAPYRUS`, `UnforgivingDevices`,
`DeviousDevicesNG`) are now fetched into `tools/deps` by `tools/bootstrap-deps.sh` from the
pins and sparse patterns in `tools/deps.lock`; only `Skyrim.esm` stays external. A clean
`tools/bootstrap-deps.sh` fetch and a full `tools/build-package.sh` run were exercised on
2026-11-05, with `GOOBELT_SKYRIM_SOURCE` pointing at the live game's `Data/Skyrim.esm`.
`0.3.31` builds from the tracked `assets/ck/GooBelt.esp` source with verifier **PASS 536** and
13 PEX. The legacy full donor and
`CkMerge` are retired. `0.3.32` added the code-owned `GooBelt_NicoleHouseFaction` stub and
replaced the legacy-ref count with per-ref station checks. `0.3.33` added the faction's required
`Can Be Owner` flag to both the code record and the source stub. `0.3.34` integrated the CK farmhouse conversion (exterior `Farmhouse01Snow`, `GooBeltNicoleHouseInterior`, linked doors, journal/Nicole moved inside); `0.3.39` reports **PASS 562** and 13 PEX after dropping the station/desk checks, adding the stage-50 player welcome into Nicole's household faction, removing the duplicate belt-equip return notification, switching Nicole to `FemaleSultry`, and rewording the stage-50 opening line. Remaining work is the CK/xEdit smoke test, in-game acceptance, Nicole's custom facegen and voice, and house polish.

## Build and dependencies

- `tools/bootstrap-deps.sh` fetches the pinned external sources into this repo at
  `tools/deps` (PAPYRUS, UnforgivingDevices, DeviousDevicesNG; pins and sparse scope in
  `tools/deps.lock`). Use `--check` to verify, `--refresh[=NAME]` to re-fetch after a pin
  change, and `--install-dotnet` to install the SDK locally. Papyrus compiles against the
  pinned UD GitHub tree at `tools/deps/UnforgivingDevices/Scripts/Source`; no sibling
  clones are required (setting `UD_SRC_DIR` opts back into a live checkout).
- `tools/build-package.sh <version>` runs the Mutagen generator, compiles Papyrus, stages the
  package, zips it, and prints one manifest (verifier, PEX list, ESP hash, ZIP hash). Build
  once per change, at the end; do not rebuild for docs.
- `GOOBELT_SKYRIM_SOURCE` points at the game's `Data/Skyrim.esm` for class/combat-style
  records copied by the generator; without it the generator falls back to
  `tools/deps/Skyrim.esm`, then `../Skyrim.esm` (on this box:
  `/mnt/NVME2/SteamLibrary/steamapps/common/Skyrim Special Edition/Data/Skyrim.esm`).
- CI is `.github/workflows/build.yml`; it runs the pinned bootstrap and uploads the package.
- Record inspection: `dotnet run --project tools/GooBelt.Records -- --dump [plugin]`.
- Existing-plugin verification: `dotnet run --project tools/GooBelt.Records -- --verify [plugin]`.
- Manual CK workflow: edit `assets/ck/GooBelt.esp` in CK and rebuild. Source validation:
  `dotnet run --project tools/GooBelt.Records -- --verify-source assets/ck/GooBelt.esp`.
  Insert a missing code-owned stub with `--add-source-stubs`.
  Bootstrap from a full output: `--bootstrap-source <full-plugin> <source>`.
  The build copies the world/cell/ref/new records generically, copies the source NPC for
  appearance/template ownership, skips the source journal and faction stubs, and injects code
  bindings.
- Live MO2 instance: `/mnt/NVME2/skyrim_se_adult_new`. Use its SSEEdit installation
  (`/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`), not `/usr/bin/xedit`, and do not inspect
  `/mnt/Disky`.

## Phase status

- [x] **Phase 0 — tooling spike:** Mutagen generation/read-back, Mono+Wine Papyrus compile,
  and the UD/DD/Devious Curses API surfaces were inventoried.
- [x] **Phase 1 — Goo Resistant Chastity Belt:** three belt variants, female-only custom black
  latex, quest-tag removal gate, Soul Key, and in-game tests are complete.
- [ ] **Phase 2 — "Goo Protection" quest:** core dialogue, stages, journal shortcut, goo test,
  key sale, belt visuals, Nicole's custom NPC code, and the farmhouse code prerequisites are
  implemented. Open: the farmhouse CK conversion, Nicole's voice pass, and in-game acceptance.
  See `TODO.md`.
- [ ] **Phase 3 — belt evolution:** warding counter, Lesser/Greater Soul Keys, Nicole's
  self-experiment, and Devious Curses integration.
- [ ] **Phase 4 — packaging and walkthrough:** FOMOD, release workflow, and walkthrough.

## Locked decisions

- Independent mod: do not edit `UnforgivingDevices`, `DeviousDevicesNG`, or other mods.
- The belt is female-only (user decision 2026-11-02).
- Goo blocking covers Abadon and Purified Goo for anal/vaginal plugs and vaginal piercings;
  nipple piercings are intentionally not blocked.
- Phase 2 uses a 3-game-day Nicole return, an early journal shortcut, a forced stage-50 goo
  choice, a stage-65 result conversation, and a repeatable stage-70 Soul Key sale. The Soul Key
  is reusable.
- Nicole uses a custom Alteration/Conjuration/Restoration class and `csHumanMagic`-derived
  combat style, a static tiered spell list (no runtime swaps), and `DefaultSandboxEditorLocation256`.
- Nicole's belt cannot be retained after pickpocketing: the placed-NPC script recovers the
  inventory or rendered belt and re-equips it.
- Manual CK work lives in the CK-editable partial source `assets/ck/GooBelt.esp` with the same
  ModKey as the output. It contains the manual world scene, future interior, and three
  code-visible stubs (`GooBelt_Nicole` 0x811, `GooBelt_Journal` 0x810,
  `GooBelt_NicoleHouseFaction` 0x854). The build copies world/cell/ref/new records
  generically, copies the source NPC for appearance/template ownership, skips the source journal
  and faction stubs, applies Nicole's gameplay fields, and injects code bindings. There is no
  per-item code or coordinate list.
- The source is the only place manual placement, navmesh, decoration, house interior, and Nicole's
  appearance/template are authored. The full `assets/ck/GooBelt.ck-edited.esp` donor is retired.
- Code IDs stay below `0x1000`; new manual records use `>= 0x1000`; legacy manual refs
  `0x82E`-`0x833` remain fixed for save stability. Required refs are resolved by EditorID.
- The exterior-only shack rule is replaced: a house interior and loading door are allowed, with
  the interior CK-authored in the manual source.
- Exterior conversion is decided: the modular `GooBelt_ShackPart_*` shell is replaced by the
  vanilla snowy farmhouse static `Farmhouse01Snow` in the same grid 37,10 cell, and the interior
  is a cleaned-up copy of the Loreius Farm layout in a new `GooBeltNicoleHouseInterior` cell. Cell and
  furniture are owned by `GooBelt_NicoleHouseFaction` so the player can be welcomed later through
  faction membership. The faction is code-owned at `0x000854` and mirrored by a source stub, with
  `Can Be Owner` ticked so CK lists it in the Owner dropdown. CK re-points ownership only against
  the existing stub; adding Nicole's rank-0 membership programmatically is a tracked TODO because
  CK crashed on that edit. `GooBelt_JournalRef` and `GooBelt_NicoleRef` move
  inside with CK's FormID-preserving `Ctrl+M`, keeping `00000832`/`00000833`. Guides:
  `docs/ck-farmhouse-exterior.md`, `docs/ck-farmhouse-interior.md`; work items in `TODO.md`.
- Nicole gets a custom facegen. The final NPC must not inherit Traits from a template; the source
  stub owns Traits/appearance fields and code owns gameplay fields.

## Active known-unknowns

- In-game farmhouse placement, exterior/interior navmesh/portals, and Nicole's pathing.
- Nicole's AI spell selection, sandbox behaviour, belt rendering, and pickpocket guard need
  play-testing.
- CK/xEdit must still smoke-open `assets/ck/GooBelt.esp`, add/save an interior cell/light,
  rebuild, and confirm no missing refs, unwanted masters, renumbering, or header warnings.
- CK must confirm it accepts a source plugin containing the target cell, three local stubs, and new
  `>= 0x1000` records without adding unwanted masters or renumbering.
- Spike required: confirm the source/EPS facegen path and folder behaviour with the final output
  named `GooBelt.esp`, and that Ctrl+F4 exports from a stub NPC with no script/quest data.
- Facegen design: UESP documents Traits as race, gender, height, weight, voice, death item,
  sounds, animation, and Character Gen (head/hair/eyes/tint/morphs). Those semantics and the CK
  "Use Traits blocks Character Gen Morphs saves" issue still need a CK spike.
- In-game validation of the converted interior: door portal, lighting, Nicole's sandbox pathing,
  and follower traversal across the exterior/interior cells.
- Welcome mechanic: stage 50 now adds the player to `GooBelt_NicoleHouseFaction` at rank 0 (and
  reapplies it on load for existing stage-50 saves); in-game trespass and container-ownership
  checks remain play-test items. The related `REL` record is still not authored. Nicole's sleep
  package depends on the same code-owned package list.
- Nicole's custom facegen and voice remain.
- Phase 3: Devious Curses warding-charm consumption detection has no confirmed outgoing event;
  candidates are item-count monitoring, forcing the MCM chance to 100%, or accepting the
  chance-based behaviour.
- Phase 3: the current `unlockRestrain` gate must be extended to authorize evolution unlocks.

## Verified facts the build relies on

- **Model paths:** ArmorAddon/ARMO `Model.File` values are raw paths relative to `Data\Meshes`;
  TextureSet paths are relative to `Data\Textures` and must not include a `textures\` prefix.
- **Belt visuals:** ARMO `WorldModel` is the inventory-preview/ground model and cannot use
  ArmorAddon alternate textures. All six belt ARMOs use `goobelt\beltPadded_go_black.nif`, with
  `tools/patch-belt-ground-model.py` remapping the NIF's length-prefixed texture strings.
- **Dialogue:** player topics require a `DialogBranch`/`DialogView`; topics carry `SNAM`;
  linked choices need at least one NPC response line to render in-game. `build/seq/GooBelt.seq`
  covers start-game-enabled quests and is regenerated automatically.
- **Manual source implementation (2026-11-05):** `assets/ck/GooBelt.esp` is the tracked CK
  source (same ModKey, Skyrim-only master; the current CK source reserves up to `0x20CE`). `--bootstrap-source` creates it
  from a full output; `--verify-source` validates it; `--add-source-stubs` inserts or repairs the
  code-owned stub, including `Can Be Owner`. The generator copies the world/cell/ref/new records, copies the source NPC,
  skips the source journal and faction stubs, applies code gameplay, injects VMAD, and binds
  aliases by EditorID. `0.3.31` built with **PASS 536** and 13 PEX; the baseline comparison showed
  only the corrected HEDR count changed. The `0.3.34` source adds the CK farmhouse conversion, and
  `ManualSource.Apply` now copies only the `GooBeltNicoleHouseInterior` interior cell.
- **Farmhouse code prerequisites (2026-11-05):** the verifier no longer requires station refs;
  journal and Nicole plus functional structural checks (cells, navmesh, doors, ownership) are kept,
  while the forge, smelter, enchanting table, and desk are CK-owned scene content. The station
  sweep no longer blocks shell deletion. `GooBelt_NicoleHouseFaction` is code-owned at `0x000854`
  with a source stub carrying `Can Be Owner`; `--add-source-stubs` inserts or repairs the stub and
  `ManualSource.Apply` skips it so the code record wins. `0.3.39` builds with the reduced **562** checks and 13 PEX after dropping the station/desk checks, adding the stage-50 player welcome, removing the duplicate belt-equip return notification, switching Nicole to `FemaleSultry`, and rewording the stage-50 opening line.
- **Manual source/merge spike (headless PASS, 2026-11-05):** a partial `GooBelt.esp` with the
  target cell, `GooBelt_Nicole`/`GooBelt_Journal` stubs, a new interior cell, a new static, and a
  placed ref was written and read back, then merged into a code-only target. The source needed
  only `Skyrim.esm`; the merged output kept the five real masters, code NPC/book won over the
  stubs, new records copied, no duplicate FormKeys appeared, `NextFormID` ended at `0x1003`, and
  HEDR counts matched records+groups (source 57, merged 129). Artifacts:
  `build/manual-source-spike/`. CK/xEdit smoke-open remains.
- **Mutagen filename/ModKey rule (verified in spike):** Mutagen refuses to write a plugin whose
  filename does not match its ModKey (`GooBelt.esp != GooBelt.source.esp`). The manual source must
  therefore be named exactly `GooBelt.esp` in its own directory.
- **Generic top-level copy caveat (verified in spike):** `EnumerateMajorRecords()` also yields
  nested placed refs, landscape, and navmesh records. A generic copier must skip
  `IPlacedGetter`/`ILandscapeGetter`/`INavigationMeshGetter` plus worldspaces/cells before calling
  `GetTopLevelGroup`, or it throws `Unknown major record type`.
- **HEDR record counting (verified by parsing binaries, 2026-11-05):** `HEDR.NumRecords` equals
  file records excluding TES4 plus groups. Checked against the former donor
  `assets/ck/GooBelt.ck-edited.esp` (97 records + 39 groups = 136), `Skyrim.esm`
  (869687 + 50494 = 920181), and `Update.esm` (16487 + 4898 = 21385). `build/GooBelt.esp`
  `0.3.30` stamped 136 but actually contained 88 records + 32 groups = 120 because `HeaderFix`
  copied the donor count. `0.3.31` computes and writes the real count (120).
- **The former legacy donor was not a manual-only source (verified by parsing, 2026-11-05):**
  `assets/ck/GooBelt.ck-edited.esp` was a full ~0.3.18 snapshot with 9 masters (including
  `Update.esm`, `Dragonborn.esm`, `SexLabAroused.esm`, and DD Expansion/Contraptions), stale
  QUST/ARMO/DIAL/BOOK/NPC records, `GooBelt_ShackMarkerRef` at `0x833`, and `GooBelt_NicoleRef`
  at `0x834`. Copying it wholesale would collide with current records and regress content; the
  new source must be bootstrapped/cleaned first.
- **Legacy placement ownership (pre-0.3.31):** `Records/World.cs` created the cell and refs from
  hard-coded coordinates, while `Infrastructure/PluginIO.cs` copied only landscape/navmesh/
  placement from the donor. Both were removed in 0.3.31.
- **Devices:** the inventory ARMO uses `UD_CustomDevice_EquipScript`, the rendered ARMO uses
  `UD_CustomBelt_RenderScript`, and the removal token is registered in
  `UDCustomDeviceMain.UD_QuestKeywords` and injected on demand. Soul Lock value `0x7FE400`
  encodes difficulty 255 and accessibility 100.
- **Records:** all GooBelt FormIDs are explicit in `Data/FormIds.cs` and checked against the
  `Data/FormIdManifest.cs` snapshot on every build. Phase 1 uses `000800`–`00080D`, Phase 2
  `00080E`–`000854`, Nicole's class/combat style are `000852`/`000853`,
  `GooBelt_NicoleHouseFaction` is `000854`, and the next free code-owned ID is `000855`. The
  written output `NextFormID` follows the CK source (currently `0020CE`), so the manual range and
  all CK-created records stay reserved. No
  `NextKey`/`AssignKey` allocator remains. Masters are written in explicit load order with
  `Skyrim.esm` first. The source migration keeps code IDs `< 0x1000`, moves the existing placed
  refs `0x82E`-`0x833` to manual ownership (IDs unchanged), and reserves `>= 0x1000` for new CK
  records.
- **Nicole:** custom class `GooBelt_NicoleClass` (Alteration/Conjuration/Restoration = 3 each,
  Destruction = 0), custom `GooBelt_NicoleCombatStyle` copied from `csHumanMagic`, traits-only
  `POIMageYisra` template (to be removed for custom facegen), `PcLevelMult` 1.0 with min 10 /
  max 50, +50 health / +500 magicka, `DefaultSandboxEditorLocation256`, and a static tiered
  spell/perk list. No Destruction spells or perks.
- **House welcome:** `GooBelt_QuestController.WelcomePlayerToHouse` adds the player to
  `GooBelt_NicoleHouseFaction` at rank 0 when stage 50 is set and again on load for saves at
  stage 50 or later; the controller property is bound to `0x000854` and checked in
  `ContentVerifier` (`Scripts/Source/GooBelt_QuestController.psc:157`,
  `tools/GooBelt.Records/Records/Quests.cs:60`).
- **Belt recovery:** `GooBelt_NicoleScript` on `GooBelt_NicoleRef` watches `OnItemRemoved` and
  returns/re-equips either the inventory or rendered belt; `GooBelt_QuestController` re-equips on
  player load. Skyrim's quest-object flag is alias-based, so the script guard is the reliable
  block for this dynamically equipped inventory item.
- **Play-test log (2026-11-05):** Nicole cast Revenant (`00096D94`), Close Wounds (`000B62EF`),
  Oakflesh/Stoneflesh (`0005AD5C`/`0005AD5D`), and Conjure Flame Atronach (`000204C3`); no
  Destruction spells appeared. The pickpocket guard logged recovery after a removal attempt. The
  08:58 stack dump was UD_ModifierManager/UD slot load, not a GooBelt error.
- **In-repo dependency fetch (verified 2026-11-05):** `tools/bootstrap-deps.sh` clones each lock
  entry with `--filter=blob:none --no-checkout --sparse`, applies the lock's no-cone patterns,
  then fetches and checks out the pinned SHA (`tools/bootstrap-deps.sh:196-218`; pins and scopes
  in `tools/deps.lock:9-11`). A clean `--pin` into `/tmp/opencode/deps` measured PAPYRUS 9.9 MB
  (compiler/assembler/Flags/SRC only, no `Natural Docs`/`GeneratedDocu`), UnforgivingDevices
  4.1 MB with 203 `.psc` under `Scripts/Source`, and DeviousDevicesNG 4.5 MB
  (`Devious Devices - Expansion.esm`, 3,828,110 bytes). `--check` re-validated the same tree
  without network; `--refresh` and `--refresh=PAPYRUS` re-fetched after removal; a second
  `--pin` stayed on the same three SHAs. Compile defaults now point at these checkouts
  (`tools/compile-papyrus.sh:16,20`) and `tools/GooBelt.Records` still builds against Mutagen
  0.54.4 with 0 warnings.
- **Inescapability:** DD/UD's struggle, cut, lockpick, and durability paths are script-level;
  `GooBelt_BeltRenderScript`/`GooBelt_EquipScript` override the relevant gates and force zero
  durability/lock chances. Keep the inventory VMAD (`UD_CustomDevice_EquipScript`) and rendered
  VMAD (`UD_CustomBelt_RenderScript`) property contracts in `Records/Items.cs` unchanged unless the
  device API changes.

## Reproduction checklist

- `0.3.30` reorganises the records tool into `Records/`, `Data/`, `Verify/`, and
  `Infrastructure/`, adds `--verify`/`--help`, and keeps the ESP hash unchanged.

1. Run `tools/bootstrap-deps.sh`; it fetches the pinned sources into `tools/deps`.
2. Set `GOOBELT_SKYRIM_SOURCE` to the live game's `Data/Skyrim.esm` (path above), or copy
   that file to `tools/deps/Skyrim.esm`.
3. Build with `tools/build-package.sh <version>` and install the resulting ZIP in MO2.
4. Use `--dump` for record checks; the verifier's FormID audit rejects moved or duplicate IDs.
5. Use the live MO2 logs for play-test failures.
