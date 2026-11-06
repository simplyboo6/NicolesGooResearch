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

## Manual CK source and build merge

Implemented 2026-11-05. The tracked CK source is `assets/ck/GooBelt.esp` (same ModKey as the
output). It contains the world scene plus three code-visible stubs: `GooBelt_Nicole` (0x811),
`GooBelt_Journal` (0x810), and `GooBelt_NicoleHouseFaction` (0x854). The source NPC is copied
into the output for appearance/template ownership; the source journal and faction stubs are
skipped and the Mutagen records win. `--add-source-stubs` inserts or repairs the code-owned stub,
including `Can Be Owner`.
Code applies Nicole's gameplay fields and injects all code-owned scripts and quest bindings. New
CK records use `>= 0x1000`; legacy scene refs `0x82E`-`0x833` keep their IDs.

- [ ] **[CK]** Smoke-open `assets/ck/GooBelt.esp` in CK/xEdit, add a test interior cell/light,
      save, rebuild, and confirm no missing refs, unwanted masters, renumbering, or header
      warnings. Decide whether the old donor's `NAVI` record is needed.
- [ ] **[test]** After the CK smoke test, verify the farmhouse, furniture, journal, Nicole, and
      navigation in game; confirm the stage-20 marker still points at the journal.
- [ ] **[CK] Add fast travel marker according to guide.

## Nicole NPC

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
- [ ] **[code][test]** Once the house has a bed and food, add sleep/eat AI packages and verify
      Nicole's daily schedule. Packages are code-owned (`Records/Npcs.cs` clears and replaces
      Nicole's package list), so CK cannot set them; playtest whether the existing sandbox already
      uses the new bed before writing a Sleep package.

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

