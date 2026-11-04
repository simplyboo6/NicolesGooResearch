# Phase 2 TODO

Phase 2 work remaining after the spec update. Work core quest and dialogue changes first; Creation
Kit and world-decoration work is last.

Tags:

- **[code]** Papyrus/Mutagen/verifier work.
- **[CK]** Creation Kit or donor-plugin work.
- **[test]** requires an in-game check.
- **[voice]** AI-generated voice/FUZ/LIP work.
- **[docs]** plan, test-plan, or release-note updates.

## Current baseline

The committed `0.3.18` build (`e95999b`) implements the older Phase 2 flow. Its 336-check
verifier passes against that old behaviour, not this spec. The main gaps are:

- guard-only entry, one-day return, key sale at stage 60, no goo test;
- old long dialogue and old journal text;
- no Wylandriah-first or early-journal entry;
- Nicole uses `CombatMageElemental` (Destruction), with no level scaling, spell focus, AI
  packages, belt, facegen, or AI voice;
- no shack furniture/lighting/clutter;
- world/inventory belt texture not verified.

Key files: `tools/GooBelt.Records/Phase2Records.cs`,
`tools/GooBelt.Records/GameForms.cs`, `tools/GooBelt.Records/EspVerifier.cs`,
`Scripts/Source/GooBelt_QuestController.psc`, `Scripts/Source/GooBelt_GuardMonitorScript.psc`.

## Decisions (2026-11-04)

- [x] **Return delay:** 3 game days.
- [x] **Guard monitor:** keep `GooBelt_GuardMonitor`; add the stage-0 Wylandriah topic to it.
- [x] **Old lore topics:** remove the old two; use the new three.
- [x] **Journal dates:** 17th Last Seed – 19th Hearthfire, 4E 199.
- [x] **Nicole NPC:** custom class/combat style, Alteration + Conjuration, level scaling, perks,
      AI packages.
- [x] **AI voice:** all Nicole Phase 2 lines, one consistent voice model.
- [x] **Post-100:** keep the three topics and repeatable key sale.
- [ ] **Goo detection:** prefer player-alias `OnMagicEffectApply` for
      `UD_ConcentratedBlackGoo_ME` (`1553DA`), gated to stage 60; verify in game. Use
      `OnItemRemoved` only if it can be proven not to fire for drops/transfers/crafting.

## Core quest and dialogue

- [ ] **[code][test]** Remove the guard and Wylandriah dialogue as the quest progresses:
      guard topic stage < 10; Wylandriah topic stage 0/10 only; gone at stage 20.
- [ ] **[code]** Add Wylandriah as a first entry point. Host her stage-0 topic on the SGE monitor,
      start `GooProtection` at stage 20, and skip stage 10.
- [ ] **[code]** Replace the guard prompt with
      `"I hate the traps in these damned ruins."`
- [ ] **[code]** Replace the guard response with
      `"I hear Wylandriah in Riften does research into a lot of strange things, perhaps she can help?"`
- [ ] **[code]** Replace Wylandriah's prompt with
      `"Do you know anything about the traps in the ruins?"`
- [ ] **[code]** Split Wylandriah's lore into short responses: traps/arousal, curse/goo source,
      goo shaping into restraints, and Nicole at Yngol Barrow.
- [ ] **[code]** Update `GooProtection` to stages 10, 20, 30, 40, 50, 60, 70, 100; add the
      stage-60 goo objective and stage-70 key objective, and update stage logs and description.
- [ ] **[code]** Change the Nicole return timer from one to **three game days**; update objective
      40, notifications, and traces.
- [ ] **[code]** Replace the stage-50 Nicole topic with
      `"I, err... put on the belt in your journal"` and the four short response lines.
- [ ] **[code]** Add the stage-60 `"I've eaten the goo"` topic, available only after the exact
      ingredient is consumed; advance to stage 70.
- [ ] **[code]** Add the stage-70 key-sale topic (`"I need a Soul Key."`) and move key purchase
      from stage 60 to stage 70.
- [ ] **[code]** Remove the stage-50 prompt after stage 50 and the stage-60 prompt after stage 60.
- [ ] **[code]** Remove the old "Why did you make the belt?" and "What happened at Yngol
      Barrow?" topics.
- [ ] **[code]** Add the three top-level topics:
  - `"How are you doing? It must be lonely out here"`
  - `"Where do you think the research could go from here?"`
  - `"Why does the key need a soul gem?"`
- [ ] **[code]** Keep the three topics and repeatable key sale available after stage 100.
- [ ] **[code][test]** Audit dialogue against the short-line standard: player topics ≤80
      characters; each NPC response ≤150 characters and one or two sentences.
- [ ] **[code][test]** Ensure Wylandriah-first entry starts at stage 20 and the guard topic is
      gone when the quest starts that way.

## Journal and entry shortcut

- [ ] **[code]** Replace `JournalText` in `Phase2Records.cs` with the eight dated entries from
      `docs/SPEC.md`; remove the old "Give me a day" text.
- [ ] **[code][test]** Reading the journal below stage 20 must start `GooProtection` at stage 30
      (or advance to it), unlock the recipe, and skip objectives 10/20. Handle asynchronous
      `Start()`.
- [ ] **[code][test]** Reading at stage 20 advances normally to 30; reading at 30+ only unlocks
      the recipe and does not reset stages, objectives, or the Nicole timer.
- [ ] **[code][test]** Reading before the guard/Wylandriah leaves both topics unavailable because
      the quest is already at stage 30.
- [ ] **[code]** Keep the recipe notification exactly:
      `Nicole's notes have unlocked the Goo Resistant Chastity Belt recipe.`
- [ ] **[code]** Keep the belt recipe gated by `GooBelt_BeltRecipeUnlocked == 1`; keep the Soul
      Key forge recipe removed.

## Scripts and records

- [ ] **[code]** `GooBelt_QuestController`:
  - add a direct Wylandriah start at stage 20;
  - implement the early journal start/skip to stage 30;
  - change the timer to 3 days;
  - add stage 60/70 flow;
  - add `NicoleBeltConversation()`, `NicoleGooConsumed()`, and `NicoleTestComplete()`;
  - update `TryBuySoulKey()` for stage 70 and stage 100;
  - equip the belt on Nicole after the test.
- [ ] **[code]** `GooBelt_JournalScript`: support the early-start/skip path without racing
      `Start()`.
- [ ] **[code]** `GooBelt_EquipScript`: keep stage 30 → 40 notification working after an early
      journal start.
- [ ] **[code]** Add/update fragments for the stage-50, stage-60, and three top-level topics.
- [ ] **[code]** Add the exact goo item property and consumed-state global. Use
      `UD_ConcentratedBlackGoo` (`1553DF`), not `UD_BlackGoo`; detect consumption through
      `OnMagicEffectApply` for `UD_ConcentratedBlackGoo_ME` (`1553DA`) if verified, otherwise
      the filtered `OnItemRemoved` fallback.
- [ ] **[code]** Add the Nicole belt property/equip path and keep it across save/reload.
- [ ] **[code]** Update `EspVerifier` for stages 60/70, new topics, journal shortcut, goo
      consumed-state, Nicole belt, and PC-level/spell checks.
- [ ] **[code]** Keep `GooBelt_GuardMonitor`; extend it with the pre-guard Wylandriah topic.
- [ ] **[code]** Regenerate `build/seq/GooBelt.seq` after SGE quest changes.

## Nicole NPC and voice

- [ ] **[code][test]** Replace `CombatMageElemental` with a custom class/combat style and spell
      list focused on Alteration (armour/utility) and Conjuration (summons/undead).
- [ ] **[code][test]** Give Nicole PC-level scaling with sensible min/max levels, perks, stats,
      and AI packages; verify she does not default to Destruction.
- [ ] **[code][test]** Have Nicole equip the belt after the stage-60 test and keep it equipped.
- [ ] **[voice][test]** Generate AI voice lines for all Nicole Phase 2 lines with one consistent
      voice; package FUZ/LIP files and verify subtitles/timing.

## Belt visuals

- [ ] **[code][test]** Inspect the belt in the inventory, on the ground, and worn; the black
      latex must match in all three.
- [ ] **[code]** Fix the inventory/world model, ArmorAddon, TextureSet, or inventory art if the
      custom black-latex appearance is not used consistently.
- [ ] **[test]** Confirm DD's own belt is unchanged and no global texture override is used.
- [ ] **[test]** Confirm the belt renders correctly on Nicole.

## Verification and release

- [ ] **[test]** Guard path: visible DD → guard → Wylandriah → shack/journal → craft → equip →
      3-day wait → Nicole → goo → key.
- [ ] **[test]** Wylandriah-first path: talk to her before a guard → stage 20 → shack/journal →
      craft → equip → 3-day wait → Nicole → goo → key.
- [ ] **[test]** Journal-shortcut path: read journal before guard/Wylandriah → stage 30 → craft →
      equip → 3-day wait → Nicole → goo → key.
- [ ] **[test]** Guard and Wylandriah topics disappear at their stage limits.
- [ ] **[test]** Stage-50/60 prompts disappear after their stages.
- [ ] **[test]** All three top-level topics and key sale work at stage 70 and after stage 100.
- [ ] **[test]** Key purchase removes exactly 1 Black Soul Gem + 500 gold, adds 1 key, and sets
      stage 100.
- [ ] **[test]** Save/reload at stages 30, 40, 50, 60, 70, and 100.
- [ ] **[test]** Consuming the exact UD ingredient advances the test; dropping/transferring it
      does not.
- [ ] **[test]** Review `Papyrus.0.log` for GooBelt errors.
- [ ] **[docs]** Update `PLAN.md`, `AGENTS.md`, and `packaging/TESTPLAN.txt`.
- [ ] **[code]** Re-run the verifier and `tools/build-package.sh`; update package hashes in
      `PLAN.md`.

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
