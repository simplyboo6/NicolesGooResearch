# Goo Resistant Chastity Belt — Plan & Status

Goal: an independent Skyrim SE/AE mod built on Devious Devices NG + Unforgiving Devices,
delivering the four phases in `docs/SPEC.md`.

Current status (2026-11-04): Phase 2 core quest/dialogue, the early journal shortcut, the
stage-65 goo result, and the belt visuals are implemented. `0.3.27` builds with verifier
**PASS 442**. Remaining work is Nicole's NPC/voice pass, in-game acceptance, and Creation
Kit/shack polish; see `TODO.md`.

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
- Live MO2 instance: `/mnt/NVME2/skyrim_se_adult_new`. Use its SSEEdit installation
  (`/mnt/NVME2/skyrim_se_adult_new/SSEEdit 4.1.5f/`), not `/usr/bin/xedit`, and do not inspect
  `/mnt/Disky`.

## Phase status

- [x] **Phase 0 — tooling spike:** Mutagen generation/read-back, Mono+Wine Papyrus compile,
  and the UD/DD/Devious Curses API surfaces were inventoried.
- [x] **Phase 1 — Goo Resistant Chastity Belt:** three belt variants, female-only custom black
  latex, quest-tag removal gate, Soul Key, and in-game tests are complete.
- [ ] **Phase 2 — "Goo Protection" quest:** core dialogue, stages, journal shortcut, goo test,
  key sale, and belt visuals are implemented. Open: Nicole's custom NPC/voice pass, in-game
  acceptance, and shack decoration/navmesh. See `TODO.md`.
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

## Active known-unknowns

- In-game static shack placement, navmesh/NAVCUT, and Nicole's pathing around the shack.
- Nicole's custom class/combat style, level scaling, perks, AI packages, facegen, and voice.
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
- **Records:** Phase 1 FormIDs `000800`–`00080D` are fixed; Phase 2 starts at `00080E`. The
  generator writes masters in explicit load order with `Skyrim.esm` first.
- **Inescapability:** DD/UD's struggle, cut, lockpick, and durability paths are script-level;
  `GooBelt_BeltRenderScript`/`GooBelt_EquipScript` override the relevant gates and force zero
  durability/lock chances. Keep the inventory VMAD (`UD_CustomDevice_EquipScript`) and rendered
  VMAD (`UD_CustomBelt_RenderScript`) property contracts in `RecordBuilder` unchanged unless the
  device API changes.

## Reproduction checklist

1. Clone this repo beside the sibling checkouts and run `tools/bootstrap-deps.sh`.
2. Set `GOOBELT_SKYRIM_SOURCE` to the live game's `Data/Skyrim.esm` (path above).
3. Build with `tools/build-package.sh <version>` and install the resulting ZIP in MO2.
4. Use `--dump` for record checks and the live MO2 logs for play-test failures.
