# Phase 2 TODO

Open work only. `docs/SPEC.md` is authoritative; `PLAN.md` and `AGENTS.md` hold current status,
decisions, and verified implementation facts.

Current state: see `PLAN.md` for the current status and `CHANGELOG.md` for build history. Open
work is the unchecked items below; the latest implemented batches are the Goo-Steel bra
(0.3.45–0.3.46), Nicole's exported face, daily routine, and voice (0.3.47–0.3.50), and the Warded
cuffs, recipes, Goo Evolution and Trapped in Wards quests (0.3.63). Guides:
`docs/ck-farmhouse-exterior.md`, `docs/ck-farmhouse-interior.md`, and
`docs/ck-nicole-appearance-template.md`.

Tags:

- **[code]** Papyrus/Mutagen/verifier work.
- **[texture]** texture conversion, DDS, and NIF work.
- **[CK]** Creation Kit or manual-source work.
- **[test]** requires an in-game check.

## Warded Goo-Steel set (console-spawned; in-game acceptance)

Items exist since 0.3.51. The Daedric textures and the ARMO-alternate-texture ground and
inventory models are confirmed in game through 0.3.54 (runes correct and legible, worn and in the
inventory preview). The other items below are unconfirmed.

Test the 0.3.56 procedural textures in game: shell gloss, rune legibility, brushed metal parts and
the Goo-Steel look now that it reads DD's own files. Tests G1 and W2 in `packaging/TESTPLAN.txt`.

- [ ] **[test]** `player.additem` each Warded item (`help "Warded Goo-Steel" 4` for the form IDs)
      and equip it.
- [ ] **[test]** Each item locks, is inescapable, and is removable with the Soul Key.
- [ ] **[test]** Blocking per item: belt blocks plugs and genital piercings; bra blocks other
      bras and nipple piercings; collar blocks only other collars and collar harnesses.
- [ ] **[test]** Equipping the Warded belt does not advance Goo Protection.
- [x] **[test]** Runes are correct and legible, worn and in the inventory preview, on all three
      items (the normal-map green-channel direction is confirmed correct).
- [ ] **[test]** Save/reload with each Warded item equipped.
- [x] **[test]** Ward charm regenerates with no charm accumulation (0.3.57, reworked 0.3.59 after
      the 0.3.58 accumulation bug; user play-test 2026-11-07).
- [ ] **[test]** Ward charm, still open: own-charm count preservation (R-F) and the granted charm
      being undroppable and unsellable (R-G); the ward test rig and W6-W9 in
      `packaging/TESTPLAN.txt`.
- [x] **[test]** Removal lockout (0.3.58; user play-test 2026-11-07): it blocks removal; the Locks
      button is hidden while sealed; the Soul Key is refused while sealed; the lockout lifts and
      the devices can then be removed; the expiry notification shows; the start popup appears;
      counting works for 3 separate belt devices and 1 nipple piercing; time adds across belt and
      bra (expiry 65.19 to 70.19); a collar equipped before the lockout began was tested.
- [ ] **[test]** Removal lockout, still open (L4, L7 in `packaging/TESTPLAN.txt`): a collar added
      mid-lockout, and the expiry notification surviving sleep and reload.
- [ ] **[test]** Plug (Pair) counts as 1 (L1): deliberately skipped by the user, neither passed
      nor failed.
- [ ] **[code]** Add MCM support (the mod has no MCM today) to configure (a) the Warded lockout
      calculation, the min and max days per device (`LockoutMinDaysPerDevice` 1.0 and
      `LockoutMaxDaysPerDevice` 3.5 in `GooBelt_WardedMonitorScript`), and (b) how long the
      player waits for Nicole to return in the Goo Protection quest (currently 3.0 game days,
      `GooBelt_NicoleReturnTime` set in `Scripts/Source/GooBelt_QuestController.psc:79`), and (c) the
      Goo Evolution exposure threshold (currently `250 + 25 * level`, or
      `GooBelt_EvolutionThresholdOverride`; `GooBelt_EvolutionQuestScript`).

## Warded cuffs, recipes, Goo Evolution and Trapped in Wards (0.3.63; in-game acceptance)

Implemented in 0.3.63 and not yet played. Test labels are in `packaging/TESTPLAN.txt`. Its cuffs
tests are W10-W12 (after G1; the ward charm section further down has W6-W9): "Cuffs visuals",
"Cuffs grant the ward" and "Warded recipes".

- [ ] **[test]** Warded cuffs (arms and legs): runes legible and the right way up on the body,
      since two rune bands per cuff are rotated 180 degrees in atlas space (W10); the ward
      is granted while either cuff is worn (W11); the cuffs are sealed by a lockout but never
      start one (L4).
- [ ] **[test]** Warded forge recipes: hidden until `GooBelt_WardedRecipesUnlocked` is 1, then all
      five listed; each consumes its base item, Concentrated Black Goo and one filled Black Soul
      Gem (an empty one is refused); the Goo-Steel recipes are unchanged (W12).
- [ ] **[test]** Goo Evolution offer, refusal while wearing any DD device, and the fitting order
      (E1, E2).
- [ ] **[test]** The player starts the briefing and result talks from the "Talk to Nicole"
      objectives (no force-greets); Nicole visibly casts the analysis spell (E3, E7).
- [ ] **[test]** Evolution (0.3.65) swaps only the belt: the plugs and piercing stay on under the
      Warded belt, no lockout or Trapped in Wards starts, UD's HUD icons stay correct, UD's evolve
      explosion plays and the evolved message shows; Nicole's removal of the Warded belt is not
      refused and leaves the plugs and piercing on the player; the recipe notification shows after
      the dialogue closes (E6, E8).
- [ ] **[test]** Quest lock on the evolving and Warded belts, including the refused Soul Key and
      the scripted removal authorization (E4, E6, E8).
- [ ] **[test]** UD calls `onSpellHitPost` for the player's belt; exposure counts hostile
      Destruction hits and the 25/50/75% notifications fire (E5).
- [ ] **[test]** Evolution, the `LockDevice`/`unlockRestrain` timing (15 s polls), completion
      calling the non-running Goo Evolution quest's script from a Goo Protection fragment, and the
      recipe unlock (E6, E8).
- [ ] **[test]** Nicole wears all five Warded pieces a day after completion and the pickpocket
      recovery works with the five-piece set (E9).
- [ ] **[test]** Save and reload at each Goo Evolution stage (E10).
- [ ] **[test]** Covered devices are put back (0.3.67): Magic Key or remove-all under the Warded belt,
      Warded bra and special belt re-locks the plugs/piercings serially; lockout time and charm
      unchanged; UD debug unlock exempt; nothing without PO3 (R1-R7). Unverified in game: that
      `RemoveKeywordOnForm` makes `WornHasKeyword` false at once, that the DC Magic Key emits
      `OnItemRemoved` on the rendered device, and that an unfiltered alias is cheap enough.
- [ ] **[test]** Trapped in Wards: the first lockout after Goo Evolution is held across time and
      reload, the "I, err..." release starts the countdown, and "How long..." (gated by comparing
      `GameDaysPassed` with the `GooBelt_WardedLockUntilPlayer` global) shows "Less than a day",
      "1 day" or "N days" (TW1-TW7).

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
      `GooBelt_BraRenderScript`; use the custom bra TS/ARMA and (since 0.3.54) DD's `braPadded_go.nif` with ARMO alternate textures.
      Inventory: clothing/vendor/SexLabNoStrip/`zad_InventoryDevice`/`UD_InventoryDevice`/
      `zad_QuestItem`/`zad_BlockGeneric`/removal token/device keyword. Rendered:
      clothing/vendor/SexLabNoStrip/`zad_DeviousBra`/`zad_Lockable`/`zad_QuestItem`/
      `UD_UnforgivingDevice`/device keyword. Do not add plug or genital-piercing keywords.
- [x] **[code]** Add the forge recipe (1 Steel Chastity Bra (Padded) + 1 Concentrated Black
      Goo) gated by `GooBelt_BraRecipeUnlocked == 1`.
- [x] **[code]** Add `GooBelt_QuestController.BraRecipeUnlocked` and `UnlockBraRecipe()`.
- [x] **[code]** Add the stage-70+ Nicole topic
      "Do you know how to make a goo-steel chastity bra to block piercings?" with
      response "You already know, it's the same process as the chastity belt." and
      `TIF_GooBelt_NicoleBra`. Hide the topic once the recipe is unlocked.
- [x] **[code]** Verifier: bra records, recipe, TS/ARMA/NIF, dialogue, controller property.
      Assert the bra blocks only bras and nipple piercings; assert no plug or genital-piercing
      keywords on the bra, and assert the belt still has them.

### Textures (Lustrous Black base, 0.3.46; mod-owned copies removed in 0.3.55)

- [x] **[texture]** Replace the six `assets/textures/goobelt/latex_2/{belt,bra}_latex_{d,n,em}.dds`
      files with DD's Lustrous Black maps from **Devious Devices upscaled** (2048 DXT5 diffuse,
      1024 DXT5 normal, 1024 DXT1 env mask). Keep the chitin cubemap, records, and both ground
      NIFs unchanged.
- [x] **[texture]** Verify DDS dimensions/formats/mips and rebuild `0.3.46` (ESP hash unchanged).
- [ ] **[test]** In-game: belt and bra match DD's Lustrous Black items worn, in inventory, and on
      the ground.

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
      `tools/patch-bra-ground-model.py` (historical: the NIF and tool were deleted in 0.3.55 when
      ground models moved to ARMO alternate textures).
- [x] **[texture]** Verify DDS dimensions/mips and NIF texture paths.

## Manual CK source and build merge

Implemented 2026-11-05. The tracked CK source is `assets/ck/GooBelt.esp` (same ModKey as the
output). It contains the world scene plus three code-visible stubs: `GooBelt_Nicole` (0x811),
`GooBelt_Journal` (0x810), and `GooBelt_NicoleHouseFaction` (0x854). It also carries the
source-owned `GooBelt_NicoleHouseLocation` LCTN, the `GooBelt_NicoleHouseMapMarker` reference
(bound as the location's `WorldLocationMarkerRef`), the updated exterior/interior navmesh, and
the moved scene refs, including the rocks. Nicole has no template; her face is exported from CK (files in `assets/`). The source NPC is copied into the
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
- [x] **[CK][code]** Appearance: Nicole has no template, Speed Mult `100`, and her CK-exported
      FaceGeom NIF/DDS are tracked in `assets/` and packaged (0.3.50).
      Guide: `docs/ck-nicole-appearance-template.md`.
- [ ] **[test]** Confirm Nicole renders her exported face in game (no dark/gray face), moves at
      normal speed, and after save/reload.
- [ ] **[test]** Verify Nicole's routine in game: she paths through the door, uses the forge
      (08:00-14:00) and smelter (14:00-20:00), eats/relaxes inside (20:00-00:00), sleeps in the
      bed (00:00-08:00), does not lock the door, and the routine survives save/reload.
