# Goo Resistant Chastity Belt — Plan & Status

Goal: an independent Skyrim SE/AE mod built on Devious Devices NG + Unforgiving Devices,
delivering the four phases in `docs/SPEC.md`.

Current status (2026-11-05): Phase 2 core quest/dialogue, the early journal shortcut, the
stage-65 goo result, belt visuals, and Nicole's NPC code pass are implemented. `0.3.30` builds
with verifier **PASS 558** and 13 PEX. The records tool is split into `Records/`, `Data/`,
`Verify/`, and `Infrastructure/`; use `--verify` for existing plugins. Remaining work is
Nicole's voice pass, in-game acceptance, and Creation Kit/shack polish; see `TODO.md`.

## Build and dependencies

- `tools/bootstrap-deps.sh` clones the pinned external sources outside this repo:
  PAPYRUS, UnforgivingDevices, and DeviousDevicesNG (`tools/deps.lock`). Use `--check` to
  verify, `--pin` to enforce, and `--install-dotnet` to install the SDK locally.
- `tools/build-package.sh <version>` runs the Mutagen generator, compiles Papyrus, stages the
  package, zips it, and prints one manifest (verifier, PEX list, ESP hash, ZIP hash). Build
  once per change, at the end; do not rebuild for docs.
- `GOOBELT_SKYRIM_SOURCE` must point at the live game's `Data/Skyrim.esm` for the cell override
  (on this box: `/mnt/NVME2/SteamLibrary/steamapps/common/Skyrim Special Edition/Data/Skyrim.esm`).
- CI is `.github/workflows/build.yml`; it runs the pinned bootstrap and uploads the package.
- Record inspection: `dotnet run --project tools/GooBelt.Records -- --dump [plugin]`.
- Existing-plugin verification: `dotnet run --project tools/GooBelt.Records -- --verify [plugin]`.
- Live MO2 instance: `/mnt/NVME2/skyrim_se_adult_new`. Use its SSEEdit installation
  (`/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`), not `/usr/bin/xedit`, and do not inspect
  `/mnt/Disky`.

## Phase status

- [x] **Phase 0 — tooling spike:** Mutagen generation/read-back, Mono+Wine Papyrus compile,
  and the UD/DD/Devious Curses API surfaces were inventoried.
- [x] **Phase 1 — Goo Resistant Chastity Belt:** three belt variants, female-only custom black
  latex, quest-tag removal gate, Soul Key, and in-game tests are complete.
- [ ] **Phase 2 — "Goo Protection" quest:** core dialogue, stages, journal shortcut, goo test,
  key sale, belt visuals, and Nicole's custom NPC code are implemented. Open: Nicole's voice
  pass, in-game acceptance, and shack decoration/navmesh. See `TODO.md`.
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

## Active known-unknowns

- In-game static shack placement, navmesh/NAVCUT, and Nicole's pathing around the shack.
- Nicole's AI spell selection, sandbox behaviour, belt rendering, and pickpocket guard need
  play-testing.
- Nicole's facegen and voice remain.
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
- **Devices:** the inventory ARMO uses `UD_CustomDevice_EquipScript`, the rendered ARMO uses
  `UD_CustomBelt_RenderScript`, and the removal token is registered in
  `UDCustomDeviceMain.UD_QuestKeywords` and injected on demand. Soul Lock value `0x7FE400`
  encodes difficulty 255 and accessibility 100.
- **Records:** all GooBelt FormIDs are explicit in `Data/FormIds.cs` and checked against the
  `Data/FormIdManifest.cs` snapshot on every build. Phase 1 uses `000800`–`00080D`, Phase 2
  `00080E`–`000851`, Nicole's class/combat style are `000852`/`000853`, and `NextFormID` is
  `000854`. No `NextKey`/`AssignKey` allocator remains. Masters are written in explicit load
  order with `Skyrim.esm` first.
- **Nicole:** custom class `GooBelt_NicoleClass` (Alteration/Conjuration/Restoration = 3 each,
  Destruction = 0), custom `GooBelt_NicoleCombatStyle` copied from `csHumanMagic`, traits-only
  `POIMageYisra` template, `PcLevelMult` 1.0 with min 10 / max 50, +50 health / +500 magicka,
  `DefaultSandboxEditorLocation256`, and a static tiered spell/perk list. No Destruction spells
  or perks.
- **Belt recovery:** `GooBelt_NicoleScript` on `GooBelt_NicoleRef` watches `OnItemRemoved` and
  returns/re-equips either the inventory or rendered belt; `GooBelt_QuestController` re-equips on
  player load. Skyrim's quest-object flag is alias-based, so the script guard is the reliable
  block for this dynamically equipped inventory item.
- **Play-test log (2026-11-05):** Nicole cast Revenant (`00096D94`), Close Wounds (`000B62EF`),
  Oakflesh/Stoneflesh (`0005AD5C`/`0005AD5D`), and Conjure Flame Atronach (`000204C3`); no
  Destruction spells appeared. The pickpocket guard logged recovery after a removal attempt. The
  08:58 stack dump was UD_ModifierManager/UD slot load, not a GooBelt error.
- **Inescapability:** DD/UD's struggle, cut, lockpick, and durability paths are script-level;
  `GooBelt_BeltRenderScript`/`GooBelt_EquipScript` override the relevant gates and force zero
  durability/lock chances. Keep the inventory VMAD (`UD_CustomDevice_EquipScript`) and rendered
  VMAD (`UD_CustomBelt_RenderScript`) property contracts in `Records/Items.cs` unchanged unless the
  device API changes.

## Reproduction checklist

- `0.3.30` reorganises the records tool into `Records/`, `Data/`, `Verify/`, and
  `Infrastructure/`, adds `--verify`/`--help`, and keeps the ESP hash unchanged.

1. Clone this repo beside the sibling checkouts and run `tools/bootstrap-deps.sh`.
2. Set `GOOBELT_SKYRIM_SOURCE` to the live game's `Data/Skyrim.esm` (path above).
3. Build with `tools/build-package.sh <version>` and install the resulting ZIP in MO2.
4. Use `--dump` for record checks; the verifier's FormID audit rejects moved or duplicate IDs.
5. Use the live MO2 logs for play-test failures.
