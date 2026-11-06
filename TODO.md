# Phase 2 TODO

Open work only. `docs/SPEC.md` is authoritative; `PLAN.md` and `AGENTS.md` hold current status,
decisions, and verified implementation facts.

Current state: core quest/dialogue, the early journal shortcut, the stage-65 goo result, the
belt visuals, Nicole's NPC code pass, the manual CK source/build-merge migration, and the
farmhouse code prerequisites and the CK farmhouse conversion are integrated. `0.3.35` builds
with verifier **PASS ~560** and 13 PEX from the tracked `assets/ck/GooBelt.esp` source. The
snowy `Farmhouse01Snow` exterior and `GooBeltNicoleHouseInterior` interior are in place, owned by
Nicole through the code-owned `GooBelt_NicoleHouseFaction`. Remaining work is the CK/xEdit smoke
test, in-game acceptance, Nicole's custom facegen and voice, and her programmatic faction
membership. Guides: `docs/ck-farmhouse-exterior.md` and `docs/ck-farmhouse-interior.md`.

Tags:

- **[code]** Papyrus/Mutagen/verifier work.
- **[CK]** Creation Kit or manual-source work.
- **[test]** requires an in-game check.
- **[voice]** AI-generated voice/FUZ/LIP work.

## Manual CK source and build merge

Implemented 2026-11-05. The tracked CK source is `assets/ck/GooBelt.esp` (same ModKey as the
output). It contains the world scene plus three code-visible stubs: `GooBelt_Nicole` (0x811),
`GooBelt_Journal` (0x810), and `GooBelt_NicoleHouseFaction` (0x854). The source NPC is copied
into the output for appearance/template ownership; the source journal and faction stubs are
skipped and the Mutagen records win. `--add-source-stubs` inserts or repairs the code-owned stub,
including `Can Be Owner`.
Code applies Nicole's gameplay fields and injects all code-owned scripts and quest bindings. New
CK records use `>= 0x1000`; legacy scene refs `0x82E`-`0x833` keep their IDs.

- [x] **[code]** Headless source/merge spike PASS (2026-11-05), including same-ModKey source,
      stubs, new interior cell/static/ref, code-record preservation, five masters, and HEDR
      counts. Artifacts: `build/manual-source-spike/`.
- [x] **[code]** Add `--bootstrap-source` and `--verify-source`; bootstrap the tracked source from
      the 0.3.30 output, strip code VMAD, replace the source NPC's code class/combat-style links
      with vanilla links, and reserve `NextFormID = 0x1000`.
- [x] **[code]** Add `ManualSource.Load/Apply/ResolveRequiredRefs/InjectBindings`: copy all source
      world/cell/ref/new records, copy the source NPC, skip the source journal and faction stubs,
      add interior cells, inject journal/Nicole VMAD, and bind aliases by EditorID.
- [x] **[code]** Remove `World.BuildStaticShack` and all hard-coded scene coordinates.
- [x] **[code]** Make the journal a stub-only source record; Mutagen keeps the real name, text,
      model, inventory art, and recipe gate.
- [x] **[code]** NPC field contract: the source NPC owns appearance/Traits/template; code owns
      name, flags, stats, level, class, combat style, spells/perks, AI data, packages, outfit,
      scripts, and quest bindings.
- [x] **[code]** Replace `HEDR.NumRecords` with a recursive records+groups count and patch the
      written `NextFormID` to the reserved manual range (Mutagen normalizes it to max+1).
- [x] **[code]** Update FormID ownership: code IDs `< 0x1000`, legacy refs `0x82E`-`0x833`,
      manual new records `>= 0x1000`; source/manual refs and output NextFormID are verified.
- [x] **[code]** Update `FormIdAudit`, `ContentVerifier`, and `EspVerifier`; output now passes
      **536 checks** with the manual world, variable scene contents, and source-owned NPC.
- [x] **[code]** `build-package.sh` defaults to `assets/ck/GooBelt.esp`, requires it, stages
      `assets/meshes`/`assets/textures` recursively, and derives asset archive entries.
- [x] **[code]** Migration: bootstrap source from the 0.3.30 baseline, retire
      `assets/ck/GooBelt.ck-edited.esp`, build `0.3.31`, and compare against the baseline. The
      dump and NPC/cell/ref/book comparison differ only in the corrected HEDR count.
- [ ] **[CK]** Smoke-open `assets/ck/GooBelt.esp` in CK/xEdit, add a test interior cell/light,
      save, rebuild, and confirm no missing refs, unwanted masters, renumbering, or header
      warnings. Decide whether the old donor's `NAVI` record is needed.
- [ ] **[test]** After the CK smoke test, verify the farmhouse, furniture, journal, Nicole, and
      navigation in game; confirm the stage-20 marker still points at the journal.

## Nicole NPC and voice

- [x] **[code]** Replace `CombatMageElemental` with a custom class/combat style and spell
      list focused on Alteration (armour/utility), Conjuration (summons/undead), and Restoration.
- [x] **[code]** Give Nicole PC-level scaling with sensible min/max levels, perks, stats,
      and AI packages; verify she does not default to Destruction.
- [x] **[code]** Update `Verify/ContentVerifier.cs` for Nicole's custom class/combat style, level scaling, spell
      list, perks, and AI packages.
- [x] **[code]** Have Nicole equip the belt after the forced goo test and keep it equipped.
- [x] **[code]** Block pickpocketing Nicole's belt; return and re-equip the inventory or rendered
      belt if the player removes it.
- [ ] **[CK][code]** Facegen pass: remove the `Traits` template from Nicole. The source NPC owns
      all Traits/appearance fields; code applies only gameplay fields without overwriting them.
      Ensure the final record matches the facegen export. Keep `Is CharGen Face Preset` unchecked.
- [ ] **[CK]** Author Nicole's custom face on the source stub. Select her under
      `Actors -> Actor -> Actor -> <Race> -> <Gender>` in the Object Window and use Ctrl+F4 to
      export `FaceGeom/GooBelt.esp/<FormID>.nif` and `FaceTint/GooBelt.esp/<FormID>.dds`.
- [ ] **[code]** Package the exported facegen assets and verify the final NPC's appearance fields
      match the source stub before packaging; no Traits template and no code override of
      appearance fields.
- [ ] **[test]** Confirm Nicole renders the custom face in game (no dark face or mismatched tint)
      and after save/reload.
- [ ] **[CK][code][test]** Give Nicole a code-owned daily routine: work outdoors at the forge and
      smelter during the day, then move inside at night to potter around, cook/eat, and sleep.
      Confirm or add a reachable cooking station in `GooBeltNicoleHouseInterior` (none is
      currently specified), then replace the single sandbox package in `Records/Npcs.cs` with a
      small routine package set (outdoor forge/smelter work, interior sandbox/cooking, and sleep
      in the house bed). Verify she switches at dusk/night and returns outdoors in the morning.
      CK cannot set these packages because the generator clears and replaces Nicole's package
      list; only the station, bed, and station placement are CK-owned.
- [ ] **[voice][test]** Generate AI voice lines for all Nicole Phase 2 lines with one consistent
      voice; package FUZ/LIP files and verify subtitles/timing.

## In-game acceptance

- [ ] **[test]** Guard path: visible DD → guard → Wylandriah → house/journal → craft → equip →
      3-day wait → Nicole → goo → key.
- [ ] **[test]** Wylandriah-first path: talk to her before a guard → stage 20 → house/journal →
      craft → equip → 3-day wait → Nicole → goo → key.
- [ ] **[test]** Journal-shortcut path: read the journal before guard/Wylandriah → stage 30 →
      craft → equip → 3-day wait → Nicole → goo → key.
- [ ] **[test]** Re-read the journal at stage 40; stage, objectives, and the Nicole return timer
      are unchanged.
- [ ] **[test]** Guard and Wylandriah topics disappear at their stage limits.
- [ ] **[test]** The stage-50 response and both choices disappear after stage 50.
- [ ] **[test]** All three top-level topics and the key sale work at stage 70 and after stage 100.
- [ ] **[test]** Key purchase removes exactly 1 Black Soul Gem + 500 gold, adds 1 key, and sets
      stage 100.
- [ ] **[test]** Save/reload at stages 30, 40, 50, 60, 65, 70, and 100.
- [ ] **[test]** "Okay (eat goo)" force-feeds exactly one `UD_ConcentratedBlackGoo` and advances
      through stage 60 to 65; "Maybe later" leaves stage 50 and can be retried.
- [ ] **[test]** The stage-65 result topic plays all three lines, advances to stage 70, equips
      Nicole's belt, and disappears after 70.
- [ ] **[test]** Nicole uses the custom class/spells/perks: she levels with the player, summons or
      raises undead, uses Alteration armour/utility and Restoration heals/wards/turn-undead, and
      does not default to Destruction or melee.
- [ ] **[test]** Nicole sandboxes around the house, desk, journal, forge, smelter, and enchanting
      table.
- [ ] **[test]** At stage 70+, try to pickpocket the inventory belt and the rendered belt from
      Nicole (including with Perfect Touch); both are returned and re-equipped, with no duplicate
      belt left in the player's inventory.
- [ ] **[test]** Save/reload after a pickpocket attempt; Nicole still wears the complete belt.
- [ ] **[test]** Review `Papyrus.0.log` for GooBelt errors.

## Belt visuals

- [ ] **[test]** Inspect the belt in the inventory, on the ground, and worn in-game; the black
      latex must match in all three.
- [ ] **[test]** Confirm DD's own belt is unchanged and no global texture override is used.
- [ ] **[test]** Confirm the belt renders correctly on Nicole.

## Farmhouse conversion

Decisions: exterior shell `Farmhouse01Snow` (snowy, matching Yngol Barrow), interior is a copy of
the Loreius Farm layout, ownership through code-owned `GooBelt_NicoleHouseFaction` (`0x000854`,
source stub) so the player can be welcomed later by membership, journal and Nicole moved inside
by hand. Step-by-step guides: `docs/ck-farmhouse-exterior.md` and
`docs/ck-farmhouse-interior.md`.

- [x] **[code]** Replace the `"legacy shack refs are present" >= 32` verifier check with functional
      checks: only journal and Nicole are code-enforced; the forge, smelter, enchanting table, and
      desk are CK-owned scene content. Recorded in `PLAN.md`.
- [x] **[code]** Wording sweep "shack" -> "farmhouse"/"house": quest objective texts in
      `Records/Quests.cs`, the `HouseObjective` alias, `GooBelt_QuestController` notifications, and
      `docs/SPEC.md`. The journal and dialogue text contained no "shack" occurrences. Kept "near
      Yngol Barrow"; left the unused `SetShackMarker` function alone.
- [x] **[code]** Faction bridge decided and implemented: code-owned `GooBelt_NicoleHouseFaction` at
      `0x000854` with a source stub, typed `FormKey` in `FormIds.NicoleHouseFaction`; CK re-points
      cell/furniture ownership against the existing stub. `--add-source-stubs` inserts a missing
      stub and adds `Can Be Owner`.
- [x] **[code]** Integrate the CK farmhouse source: restore journal/Nicole persistence, restore
      `GooBelt_Desk` from the journal table, remove unrelated interior-cell overrides, normalise the
      interior cell, and verify the interior/doors/refs in `ManualSource` and `ContentVerifier`.
  `0.3.36` also adds the code-owned `GooBelt_NicoleHouseLocation` and Fast-travel marker.
- [x] **[code]** Add Nicole as a rank-0 member of `GooBelt_NicoleHouseFaction` programmatically in
      `Npcs.ApplyProfile`, and verify it in `ContentVerifier` along with the code-owned house
      location and fast-travel marker.
- [x] **[code]** Welcome the player into `GooBelt_NicoleHouseFaction` at rank 0 when Nicole returns
      at stage 50, and reapply it on load for existing stage-50 saves, so the house interior is no
      longer trespass after she is home. The controller property is verified by `ContentVerifier`.
- [x] **[CK]** Exterior: clear the 26 `GooBelt_ShackPart_*` refs, place `Farmhouse01Snow`, add and
      seat the matching door (read its base object from a vanilla reference via **Use Info**), keep
      the stations, and rebuild the exterior navmesh under the new footprint and up to the
      threshold. The stations are CK-owned scene content, not verifier-required.
- [x] **[CK]** Create `GooBeltNicoleHouseInterior` (`Nicole's House`) from the Loreius Farm layout, with
      the vanilla lighting template/image space/acoustic space, no location, and faction ownership.
- [x] **[CK]** Add a reachable double bed owned by the faction.
- [x] **[CK]** Link both doors with teleport, keep both persistent, and confirm the portal appears
      after navmesh finalization.
- [x] **[CK]** Move `GooBelt_JournalRef` and `GooBelt_NicoleRef` inside with `Ctrl+M` (never
      `Ctrl+V`/`Ctrl+D`), confirm FormIDs `00000832`/`00000833`, keep both persistent, and keep
      Nicole initially disabled.
- [x] **[CK]** Finalize and check the interior navmesh.
- [x] **[CK]** Save all placements, decoration, and structural changes into
      `assets/ck/GooBelt.esp` (the manual source), never into `build/GooBelt.esp`. Only the three
      code-visible stubs and the required EditorIDs are code-aware; everything else is copied
      generically.
- [ ] **[CK]** While placing `GooBelt_NicoleHouseMapMarker` (`docs/ck-map-marker.md`), fix the
      floating rocks around the farmhouse exterior: drop each to the ground with `F`, adjust the
      landscape or tuck it under a static, and confirm none float in-game.
- [ ] **[test]** Exterior: house sits on the ground, threshold usable, stations reachable, no
      floating/clipping.
- [ ] **[test]** Interior: door works both ways, journal readable on the table, lighting matches the
      copied vanilla room, Nicole paths and sits, follower follows, door portal works.
- [ ] **[test]** Faction ownership: trespass while the house is empty/before stage 50 and steal
      prompts on her containers; no trespass after the stage-50 welcome membership is granted.
- [ ] **[test]** Confirm the stage-20 objective still points at the journal after the move and that
      Nicole interacts with the player inside.

