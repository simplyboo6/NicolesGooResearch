# Phase 2 TODO

Open work only. `docs/SPEC.md` is authoritative; `PLAN.md` and `AGENTS.md` hold current status,
decisions, and verified implementation facts.

Current state: core quest/dialogue, the early journal shortcut, the stage-65 goo result, the
belt visuals, Nicole's NPC code pass, the manual CK source/build-merge migration, and the
farmhouse code prerequisites and the CK farmhouse conversion are integrated. `0.3.46` builds
with verifier **PASS 688** and 15 PEX from the tracked `assets/ck/GooBelt.esp` source. The
snowy `Farmhouse01Snow` exterior and `GooBeltNicoleHouseInterior` interior are in place, owned by
Nicole through the code-owned `GooBelt_NicoleHouseFaction`. The `goo-steel-chastity-bra` branch
adds the user-facing Goo-Steel rename and the post-quest Goo-Steel Chastity Bra, including its
mod-owned Lustrous Black texture base. Remaining work is in-game acceptance, Nicole's
preset-template appearance and voice, and the bra's in-game visual/blocking tests. Guides:
`docs/ck-farmhouse-exterior.md`, `docs/ck-farmhouse-interior.md`, and
`docs/ck-nicole-appearance-template.md`.

Tags:

- **[code]** Papyrus/Mutagen/verifier work.
- **[texture]** texture conversion, DDS, and NIF work.
- **[CK]** Creation Kit or manual-source work.
- **[test]** requires an in-game check.

## Goo-Steel rename

- [x] **[code]** Rename user-facing belt strings to Goo-Steel: item name, descriptions,
      stage-30 log/objective, recipe notification, Nicole belt trace, and verifier expectations.
      Keep existing EditorIDs/FormIDs (`GooBelt_GooResistant_*`) for save stability.
- [x] **[docs]** Update `docs/SPEC.md`, `PLAN.md`, `AGENTS.md`, `packaging/README.txt`, and
      `packaging/TESTPLAN.txt` to Goo-Steel.
- [ ] **[test]** Confirm the in-game item name, quest text, recipe notification, and packaging
      all say Goo-Steel.

## Goo-Steel Chastity Bra

Post-quest optional item unlocked by Nicole at stage 70+. It is female-only, inescapable, uses
the reusable Soul Key, and blocks **only other chastity bras and nipple piercings**. Plugs and
genital piercings remain solely the belt's responsibility.

### Records and scripts

- [x] **[code]** Add `GooBelt_BraRecipeUnlocked` 0x856, bra inventory/rendered 0x857/0x858,
      recipe 0x859, bra TS 0x85A, bra ARMA 0x85B, and bra topic/branch/info 0x85C-0x85E; update
      `FormIds.cs`, `FormIdManifest.cs`, and `Phase2End`/`NextFree`.
- [x] **[code]** Add `ZadDeviousBra` (`00003DFA:Devious Devices - Assets.esm`),
      `SteelBraInventory` (`01775A:Devious Devices - Integration.esm`), and the Expansion bra
      ARMA source (`0012D3:Devious Devices - Expansion.esm`).
- [x] **[code]** Build the bra inventory/rendered ARMOs with `GooBelt_EquipScript` and
      `GooBelt_BraRenderScript`; use the custom bra TS/ARMA and `braPadded_go_black.nif`.
      Inventory: clothing/vendor/SexLabNoStrip/`zad_InventoryDevice`/`UD_InventoryDevice`/
      `zad_QuestItem`/`zad_BlockGeneric`/removal token/device keyword. Rendered:
      clothing/vendor/SexLabNoStrip/`zad_DeviousBra`/`zad_Lockable`/`zad_QuestItem`/
      `UD_UnforgivingDevice`/device keyword. Do not add plug or genital-piercing keywords.
- [x] **[code]** Add the forge recipe (1 Steel Chastity Bra (Padded) + 1 Concentrated Black
      Goo) gated by `GooBelt_BraRecipeUnlocked == 1`.
- [x] **[code]** Add `GooBelt_QuestController.BraRecipeUnlocked` and `UnlockBraRecipe()`.
- [x] **[code]** Add the stage-70+ Nicole topic
      "Do you know how to make a chastity goo-steel chastity bra to block piercings?" with
      response "You already know, it's the same process as the chastity belt." and
      `TIF_GooBelt_NicoleBra`. Hide the topic once the recipe is unlocked.
- [x] **[code]** Verifier: bra records, recipe, TS/ARMA/NIF, dialogue, controller property.
      Assert the bra blocks only bras and nipple piercings; assert no plug or genital-piercing
      keywords on the bra, and assert the belt still has them.

### Textures (Lustrous Black base, 0.3.46)

- [x] **[texture]** Replace the six `assets/textures/goobelt/latex_2/{belt,bra}_latex_{d,n,em}.dds`
      files with DD's Lustrous Black maps from **Devious Devices upscaled** (2048 DXT5 diffuse,
      1024 DXT5 normal, 1024 DXT1 env mask). Keep the chitin cubemap, records, and both ground
      NIFs unchanged.
- [x] **[texture]** Verify DDS dimensions/formats/mips and rebuild `0.3.46` (ESP hash unchanged).
- [ ] **[test]** In-game: belt and bra match DD's Lustrous Black items worn, in inventory, and on
      the ground.
- [ ] **[docs]** Future edits go in the six mod-owned DDS files; documented in
      `docs/custom-texture.md`.

### Textures (programmatic, historical 0.3.45)

- [x] **[texture]** Extract the Steel Chastity Bra (Padded) `braPadded_d/n/em` textures to PNG
      references under `build/texture-research/bra/source/`.
- [x] **[texture]** Use `tools/convert-goo-latex-textures.py` with the existing Goo-Steel belt
      latex maps as the style reference and the Steel Chastity Bra (Padded) source as the target.
      The `agy`/Gemini path was abandoned for the final assets.
- [x] **[texture]** Generate the flat diffuse (belt interior colour + tiny noise), normal and
      env maps: 2048 diffuse/normal, 1024 env mask, DXT5/DXT1, then install under
      `assets/textures/goobelt/latex_2/`.
- [x] **[texture]** Save the reusable conversion tool and document it in
      `docs/custom-texture.md` and `PLAN.md`.
- [x] **[texture]** Copy DD's `braPadded_go.nif` to
      `assets/meshes/goobelt/braPadded_go_black.nif` and patch the four texture paths with
      `tools/patch-bra-ground-model.py`.
- [x] **[texture]** Verify DDS dimensions/mips and NIF texture paths.

## Manual CK source and build merge

Implemented 2026-11-05. The tracked CK source is `assets/ck/GooBelt.esp` (same ModKey as the
output). It contains the world scene plus three code-visible stubs: `GooBelt_Nicole` (0x811),
`GooBelt_Journal` (0x810), and `GooBelt_NicoleHouseFaction` (0x854). It also carries the
source-owned `GooBelt_NicoleHouseLocation` LCTN, the `GooBelt_NicoleHouseMapMarker` reference
(bound as the location's `WorldLocationMarkerRef`), the updated exterior/interior navmesh, and
the moved scene refs, including the rocks. Nicole's current appearance is the vanilla
`NordFemalePreset09` template with **Use Traits** ticked. The source NPC is copied into the
output for appearance/template ownership; the source journal and faction stubs are skipped and
the Mutagen records win. `--add-source-stubs` inserts or repairs the code-owned stub, including
`Can Be Owner`; `--prune-test-overrides` removes saved non-house interior-cell overrides from the
manual source; `--repair-house-marker` rebinds the location's marker and removes a moved override
of the vanilla XMarker. Code applies Nicole's gameplay fields and injects all code-owned scripts
and quest bindings. New CK records use `>= 0x1000`; legacy scene refs `0x82E`-`0x833` keep their
IDs.

- [x] **[CK]** Smoke-open `assets/ck/GooBelt.esp` in CK/xEdit, add a test interior cell/light,
      save, rebuild, and confirm no missing refs, unwanted masters, renumbering, or header
      warnings. Complete; the stray test-cell override was pruned with `--prune-test-overrides`.
- [x] **[CK]** Add fast travel marker according to guide.
- [x] **[CK]** Fix floating rocks.

## Nicole NPC

- [x] **[code]** NPC AI: Nicole has a code-owned 24-hour routine built from retargeted vanilla
      packages — forge 08:00-14:00, smelter 14:00-20:00, eat/relax inside 20:00-00:00, sleep
      inside 00:00-08:00; packages in `Records/Packages.cs`, IDs 0x00085F-0x000862.
- [x] **[CK][code]** Appearance: Nicole uses the vanilla `NordFemalePreset09` template with
      **Use Traits** ticked, Speed Mult `100`, and no facegen NIF/DDS exported or packaged.
      Guide: `docs/ck-nicole-appearance-template.md`.
- [ ] **[test]** Confirm Nicole renders the preset face in game (no dark/gray face), moves at
      normal speed, and after save/reload.
- [ ] **[test]** Verify Nicole's routine in game: she paths through the door, uses the forge
      (08:00-14:00) and smelter (14:00-20:00), eats/relaxes inside (20:00-00:00), sleeps in the
      bed (00:00-08:00), does not lock the door, and the routine survives save/reload.
