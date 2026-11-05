# Phase 2 TODO

Open work only. `docs/SPEC.md` is authoritative; `PLAN.md` and `AGENTS.md` hold current status,
decisions, and verified implementation facts.

Current state: core quest/dialogue, the early journal shortcut, the stage-65 goo result, the
belt visuals, and Nicole's NPC code pass are implemented. `0.3.30` builds with verifier
**PASS 558** and 13 PEX. Remaining work is Nicole's voice pass, in-game acceptance, and
Creation Kit/shack polish.

Tags:

- **[code]** Papyrus/Mutagen/verifier work.
- **[CK]** Creation Kit or donor-plugin work.
- **[test]** requires an in-game check.
- **[voice]** AI-generated voice/FUZ/LIP work.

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
- [ ] **[code][test]** Once the CK shack has a bed and food, add sleep/eat AI packages and verify
      Nicole's daily schedule.
- [ ] **[voice][test]** Generate AI voice lines for all Nicole Phase 2 lines with one consistent
      voice; package FUZ/LIP files and verify subtitles/timing.

## In-game acceptance

- [ ] **[test]** Guard path: visible DD → guard → Wylandriah → shack/journal → craft → equip →
      3-day wait → Nicole → goo → key.
- [ ] **[test]** Wylandriah-first path: talk to her before a guard → stage 20 → shack/journal →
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
- [ ] **[test]** Nicole sandboxes around the shack, desk, journal, forge, smelter, and enchanting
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

## Creation Kit, shack, and donor

- [ ] **[CK]** Add a bookshelf, dresser, and bed under the roof.
- [ ] **[CK]** Add candles/table lighting without clipping or making the interior too dark.
- [ ] **[CK]** Fix roof gaps/clipping and check the shack inside and outside.
- [ ] **[CK]** After furniture and lighting are final, add small clutter in moderation.
- [ ] **[CK]** Check collision and navmesh around the new furniture; use `L_NAVCUT` only if
      needed; do not delete vanilla navmesh.
- [ ] **[CK][test]** Check Nicole's face against the template; generate facegen only if needed.
- [ ] **[CK]** Save the final placements and decoration into
      `assets/ck/GooBelt.ck-edited.esp` so the build carries them forward.
- [ ] **[test]** Confirm Nicole can path around the shack and interact with the player.
- [ ] **[test]** Confirm the stage-20 objective still points at the journal.
