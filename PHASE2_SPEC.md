# Phase 2 — "Goo Protection" Specification

Status: **draft for implementation** (2026-11-02). This document is authoritative for Phase 2;
`spec.md` remains the original requirement source. Where this document and `spec.md` differ,
this document records the user's later decisions.

## 1. Locked decisions

| Decision | Value |
| --- | --- |
| Court wizard | **Wylandriah**, Riften |
| Researcher | **Nicole**, essential, vanilla mage robes |
| Shack | Exterior-only basic shack in the wilderness northwest of **Yngol Barrow** (cell 37,10) |
| Shack placement | Static placed references in an exterior cell override at grid 37,10; editable in Creation Kit; no interior cell |
| Shack contents | Smelter, forge, enchanting table, desk, journal |
| Guard prompt | **Generic guards only**, never named guards |
| Visibility | Devices visible to NPCs; clothing-hidden devices do not count. Prefer Devious Curses `NumDevicesVisible`; fallback documented below |
| Journal visibility | Main quest does not enter the journal until the guard comment is overheard |
| Belt recipe | Gated until the journal is read |
| Key source | **Nicole sells the actual Soul Key item** for 1 Black Soul Gem + 500 gold |
| Key recipe | **Removed/disabled**; Phase 1 `GooBelt_Recipe_SoulKey` is not available |
| Key purchase limit | Repeatable, no cap |
| Devious Curses | **Soft dependency preferred**; hard dependency only if the soft route cannot work |
| Voice | Fuz Ro D-oh soft dependency allowed; no custom voice acting required |

## 2. Assumptions

These are implementation assumptions; revise them rather than silently changing behaviour.

1. The key price is **500 gold** plus one Black Soul Gem.
2. The guard comment is **Say Once**; it fires once per save while the quest is still at stage 0.
3. Hearing the guard comment is enough to start `Goo Protection`; accepting a separate prompt is
   not required. The comment is the quest entry point.
4. The shack—and therefore the journal—exists only from stage 20 onward. Reading the journal then
   advances the quest to stage 30.
5. If the player already wears the GooBelt when the journal advances to stage 30, the quest
   immediately advances to stage 40.
6. The Soul Key remains reusable, as in Phase 1. Nicole can sell additional keys.
7. Existing Soul Keys in a Phase 1 save remain valid; only the forge recipe is disabled.
8. Nicole is essential and cannot be killed by the player or NPCs.
9. The shack uses vanilla static/furniture models; no custom meshes or textures are required.
10. The journal is a vanilla book model with custom text.

## 3. Nicole — backstory and character notes

Nicole was a field researcher attached to the College of Winterhold, studying how the black goo
found in Nordic ruins reacts to enchanted metals and restraint fittings. An expedition into
Yngol Barrow ended badly: a containment vessel failed, a colleague was lost to the goo, and
Nicole was left with a lifelong fear of crowded halls and a stubborn need to understand what
happened. She has lived in a small field shack near the ruin ever since.

The shack is part laboratory, part forge, part apology. Nicole's journal records failed alloys,
the corrosive behaviour of raw goo, and the breakthrough: worked into steel while still warm, the
goo softens the metal just enough to make a skin-tight seal without losing its strength. She is
short with visitors, precise about materials, and uncomfortable being thanked. She keeps a
smelter, forge, and enchanting table because she refuses to depend on a city she no longer trusts.

When the player first arrives she is away gathering concentrated goo and black soul gems. She
returns after the player has equipped the crafted belt, which is when she realises the player is
wearing her unfinished work. She will sell the Soul Key because she needs the Black Soul Gem for
her own research, not because she is generous.

These details are intentionally provisional; the user will revise them.

## 4. Scope

### In scope

- Hidden guard-monitor quest and generic-guard prompt.
- `Goo Protection` quest with stages 10, 20, 30, 40, 50, and 100.
- Wylandriah dialogue and objective.
- Nicole NPC, exterior shack, crafting area, journal, and repeatable key sale.
- Belt recipe gate.
- Removal of the Phase 1 key recipe.
- Read-back verification for all new records.
- A play-test checklist and documented manual residue.

### Out of scope

- Phase 3 evolution, warding, collars, greater keys, or researcher transformation.
- Interior cells, loading doors, custom shack meshes, custom clothing, or custom voice acting.
- FOMOD packaging (Phase 4).

## 5. Quest architecture

### 5.1 `GooBelt_GuardMonitor` (hidden monitor)

- Start Game Enabled, Run Once, quest type **None** (does not appear in the journal).
- No objectives, no quest name, no journal entries.
- Owns the player-initiated guard question and the visibility global.
- A SEQ file is generated automatically by `tools/GooBelt.Records`; see §12.
- On a qualifying guard comment, starts `GooProtection` at stage 10.
- The automatic `Hello` greeting was removed because it was unreliable. The monitor owns one
  player-initiated `Topic`/`Custom` branch with the prompt
  **"I hate the goo in those Nordic ruins."**
- Conditions:
  - Actor is in `GuardDialogueFaction` (`0002BE3B`), the vanilla guard-dialogue faction.
  - `GooBelt_VisibleDD` is 1.
  - `GooProtection` has not reached stage 10.
  - Actor is not in combat.
- The guard response points the player to Wylandriah and runs
  `TIF_GooBelt_GuardComment` to start the quest.

### 5.2 `GooProtection` (main quest)

- Not Start Game Enabled.
- Quest type: Side Quest.
- Starts at stage 10 only from the guard monitor.
- Quest name: **Goo Protection**.
- Stages and objectives:

| Stage | Entry | Objective | Marker | Side effects |
| --- | --- | --- | --- | --- |
| 10 | Guard comment overheard | Talk to Wylandriah in Riften | Wylandriah | Main quest appears in journal |
| 20 | Wylandriah dialogue | Find Nicole's shack near Yngol Barrow | Shack anchor/objective marker | Nicole remains disabled |
| 30 | Journal read at shack | Craft and wear the Goo Resistant Chastity Belt | None | Belt recipe unlocked |
| 40 | GooBelt equipped after stage 30 | Return to Nicole's shack tomorrow | **None** | Nicole returns after one game day |
| 50 | Nicole returns after one game day | Talk to Nicole | Nicole | Tell her you wore the belt |
| 60 | Nicole confrontation | Ask Nicole for a Soul Key | Nicole | Key purchase available |
| 100 | First Soul Key purchase | None | None | Quest completes; repeat purchases remain available |

- Stage 100 is set immediately after the first successful purchase.
- The stage-40 objective must have no alias target and no visible marker.
- Nicole enables only after `Utility.GetCurrentGameTime()` reaches the stored return time
  (one game day); stage 50 is set at that point.
- If the player has already equipped the belt when stage 30 is set, advance directly to stage 40.
- Journal reads before stage 20 do not advance the quest.

## 6. Visibility and guard prompt

### 6.1 Preferred visibility source

If `Devious Curses.esp` is loaded, use `DCursesLib.NumDevicesVisible(player) > 0`.
This is the reference implementation for "devices visible to NPCs", including devices hidden by
clothing. GooBelt does **not** add Devious Curses as a master; the call is guarded by
`Game.GetModByName("Devious Curses.esp") != 255`.

### 6.2 Fallback

If Devious Curses is absent or its native call cannot be used, fall back to a conservative
DD-rendered-device check for exposed categories: belt, collar, gag, heavy bondage, armbinder,
yoke, straitjacket, suit, boots, and gloves. The fallback may false-positive when clothing hides a
device; that is accepted only as a degraded path. It must not false-positive for plugs or
piercings, which are treated as hidden by default.

### 6.3 Refresh

- The monitor samples visibility on a short timer (2 seconds). Equip/unequip events are optional;
  the timer is sufficient for the guard prompt.
- The result is stored in `GooBelt_VisibleDD` (0/1) for dialogue conditions.
- The monitor must not fire dialogue while the player is in combat or already in dialogue.

## 7. Wylandriah

- Actor: vanilla **Wylandriah** in Riften.
- Dialogue available at stage 10 only.
- She explains that a reclusive researcher named Nicole has been studying the goo near Yngol
  Barrow and that Nicole's shack is the best lead.
- Dialogue advances the quest to stage 20 and displays the shack objective.
- No new voice assets; use existing Wylandriah voice lines or Fuz Ro D-oh silent voice as needed.

## 8. Nicole, shack, and crafting area

### 8.1 Shack

- Use static placed references in a `wilderness cell 37,10` cell override. Place the shack,
  crafting stations, desk, journal, Nicole, and an objective marker with stable EditorIDs so they
  are editable in Creation Kit. This intentionally accepts a cell override; see the manual CK
  residue guide.
- The `wilderness cell 37,10` cell override is intentional. Preserve the master cell fields and
  add only the GooBelt refs; accept that other mods editing that cell will need conflict
  resolution. Do not create a partial cell override with missing master data.
- Use a vanilla basic shack model with a roof; no interior cell and no load door.
- Place the following under the roof:
  - Smelter
  - Forge
  - Enchanting table
  - Desk/table with the journal
- The stage-20 objective targets the placed `GooBelt_JournalRef`; there is no separate marker.
- Use `L_NAVCUT` collision primitives or manual placement if a spawned object blocks the existing
  navmesh. Do not edit the vanilla navmesh if NAVCUT is sufficient.

### 8.2 Nicole

- New NPC record, editor ID `GooBelt_Nicole`, name **Nicole**.
- Essential flag set.
- Female, vanilla mage robes, appropriate mage class/AI.
- Use `POIMageYisra` as a **Traits-only** template to avoid custom facegen, with a local mage
  class and mage-robe outfit; verify the effective appearance and template voice in-game.
- Initially disabled; enabled one game day after the belt is equipped.
- Location: at the shack, under or beside the roof.
- Dialogue at stage 50:
  - Player must tell Nicole they put on the belt; she reacts with surprise and anger at the
    snooping, then offers to sell a key.
  - Additional lore topics explain why she built the belt and what happened at Yngol Barrow.
- Key-sale dialogue is available at stage 60+:
  - If the player has 1 Black Soul Gem and 500 gold: sell one Soul Key.
  - If not: explain the price and do not remove anything.

## 9. Journal and belt recipe

- New `Book` record `GooBelt_Journal`, placed on the desk under the roof.
- Journal text contains Nicole's research notes and backstory; it is readable once the shack has
  spawned at stage 20.
- On read:
  - If `GooProtection` is at stage 20, advance to stage 30.
  - Set `GooBelt_BeltRecipeUnlocked` to 1.
  - If the player already wears the GooBelt, immediately advance to stage 40.
  - Show a notification that the belt recipe is now craftable.
  - Set the one-game-day return timer for Nicole.
- The Phase 1 belt `ConstructibleObject` remains, but gains a condition requiring
  `GooBelt_BeltRecipeUnlocked == 1`.
- The Phase 1 Soul Key `ConstructibleObject` is removed/disabled entirely; there must be no
  craftable key recipe in the final plugin.

## 10. Key sale

- Nicole sells the actual `GooBelt_SoulKey` item for:
  - 1 × `BlackSoulGem` (`Skyrim.esm` `0002E500`)
  - 500 × `Gold001` (`Skyrim.esm` `0000000F`)
- The transaction is atomic:
  - Check both counts.
  - Remove both.
  - Add one `GooBelt_SoulKey` to the player.
  - If the main quest is at stage 40, set stage 50 and then 100.
- Repeat purchases are allowed after completion; they do not change the quest stage.
- If either item is missing, no items are removed and no stage changes.
- Nicole does not use a vendor faction for this transaction; it is dialogue/script driven.

## 11. Devious Curses dependency

- Soft dependency is the default:
  - No `Devious Curses.esp` master.
  - Compile against a minimal `DCursesLib` signature stub or an optional include path.
  - Runtime guard by `Game.GetModByName`.
- If Papyrus cannot bind the native function safely without a hard dependency, use a hard
  dependency and add the master plus build dependency. Record the decision in `PLAN.md`.
- The fallback in §6.2 remains the behaviour when Devious Curses is absent.

## 12. Record contract

- Reserve new FormIDs from `00080E` onward; do not reuse `000803–00080D`.
- New records:
  - `GooBelt_GuardMonitor` and `GooProtection` quests
  - Five player dialogue branches and the `GooProtection`/guard `DialogView`s
  - `GooBelt_VisibleDD` global
  - `GooBelt_BeltRecipeUnlocked` global
  - `GooBelt_Journal` book
  - `GooBelt_Nicole` NPC
  - Guard, Wylandriah, and Nicole dialogue topics/responses
  - `build/seq/GooBelt.seq` generated from the Start Game Enabled quests
- Existing records:
  - Keep all Phase 1 belt/key/init records and FormIDs.
  - Remove the Soul Key `ConstructibleObject`.
  - Add the belt recipe condition.
- Placement:
  - One `Yngol Barrow` wilderness `CELL` override at grid 37,10 is generated; no worldspace
    override.
  - The shack, furniture, journal, Nicole, and objective marker are static placed refs in a
    `wilderness cell 37,10` cell override.
  - No interior cell or loading door.
- Masters: keep the current Phase 1 master order; do not add Devious Curses under the soft path.

## 13. Script contract

- `GooBelt_GuardMonitorScript` (extends Quest):
  - Owns `GooBelt_VisibleDD` and the main quest link.
  - Samples visibility every 2 seconds until the main quest starts.
  - Starts `GooProtection` at stage 10 and displays objective 10.
- `GooBelt_QuestController` (extends Quest):
  - Handles stage entries, recipe unlock, the one-game-day Nicole return timer, and key sale.
  - Provides `NicoleConfronted()` and `TryBuySoulKey()` for Nicole dialogue.
- `GooBelt_JournalScript` (extends ObjectReference, attached to the placed journal ref):
  - `OnRead` advances stage 20 → 30, unlocks the belt recipe, and shows a notification.
- `GooBelt_EquipScript` (extends UD_CustomDevice_EquipScript):
  - `OnEquipped` checks the player and advances stage 30 → 40.
- All scripts use `GooBelt:` trace prefixes and fail closed with a trace if required forms are
  missing.

## 14. Persistence and edge cases

- Save/reload at every stage.
- Quest already running, completed, or reset.
- Guard comment delivered twice; cooldown and stage checks prevent duplicates.
- Player reads the journal before meeting Wylandriah.
- Player equips the belt before reading the journal.
- Player has no Black Soul Gem or insufficient gold.
- Player buys a key repeatedly.
- Player already owns a Soul Key from a Phase 1 save.
- Nicole disabled/enabled across save/reload.
- Console `SetStage` jumps.
- No key recipe available at any forge.
- Belt recipe unavailable before stage 30 and available after.

## 15. Manual CK residue

**Definition:** manual CK residue is any final artifact that cannot be produced deterministically
by Mutagen, Papyrus, or this repo's build scripts and must be authored or regenerated in Creation
Kit or an equivalent editor because it is editor-generated binary or spatial data. Each item must
record the artifact, reason, researched workaround, fallback, and verification.

Current expected residue:

1. **Exterior navmesh** — only if the existing navmesh plus `L_NAVCUT` cannot support Nicole's
   pathing around the shack. Creation Kit is the practical generator/finaliser; xEdit fixes
   deleted navmesh, not generates it.
2. **Nicole facegen** — only if the vanilla template approach fails to produce a correct face.
   Prefer `Use Traits` template inheritance; CK Ctrl+F4 is the fallback.
3. **Optional visual polish** — lighting, clutter, occlusion, and fine placement. Not required for
   functional acceptance.

Not CK residue:
- Static shack/furniture/journal/Nicole, NPC record, essential flag, outfit, quests,
  dialogue, aliases, globals, and recipe conditions: all Mutagen/Papyrus.
- No cell/worldspace override is generated.
- Voice: Fuz Ro D-oh or bundled silent FUZ.
- SEQ: generated by `tools/GooBelt.Records` into `build/seq/GooBelt.seq` and packaged.

## 16. Acceptance tests

### Automated

- `tools/GooBelt.Records` generates and re-reads the plugin.
- Verifier asserts:
  - One `wilderness cell 37,10` cell override for static shack refs; no runtime spawner.
  - No Soul Key recipe.
  - Belt recipe has the unlock condition.
  - Quest stages, objectives, aliases, and scripts.
  - Guard, Wylandriah, and Nicole dialogue conditions.
  - Nicole essential/outfit/template/enable state.
  - Globals, fixed TS/ARMA FormIDs, and no key recipe.
- Papyrus scripts compile.
- Package build succeeds.

### Manual

- Guard comments only with visible DD; clothing-hidden devices do not trigger.
- Quest does not appear in the journal before the guard comment.
- Wylandriah directs to Nicole's shack.
- Shack has smelter, forge, enchanting table, desk, journal under roof.
- Journal unlocks the belt recipe; key recipe is unavailable at a forge.
- Belt equip advances to "Find a way to remove the belt" with no marker.
- Nicole appears after equip, is essential, wears mage robes.
- Repeatable key sale: exact gem/gold removal, one key added, no partial removal.
- Save/reload and repeat purchase.
- Fuz Ro D-oh subtitles, if used.

## 17. Research references

- [Quest Data Tab](https://ck.uesp.net/wiki/Quest_Data_Tab) — quest type None, Start Game Enabled,
  SEQ requirement.
- [SEQ format reference](https://github.com/Avick3110/houseCARL/pull/91).
- [CK navmesh guidance](https://skyrimck.uesp.net/wiki/Category:Navmesh).
- [NAVCUT](https://skyrimck.uesp.net/wiki/NAVCUT).
- [xEdit deleted-navmesh tool](https://www.nexusmods.com/skyrimspecialedition/mods/89312).
- [Template Data](https://skyrimck.uesp.net/wiki/Template_Data).
- [Fuz Ro D-oh](https://www.nexusmods.com/skyrimspecialedition/mods/15109).
