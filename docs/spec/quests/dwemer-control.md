# Dwemer Control quest

The Dwemer Implant ([implant](../devices/implant.md)) is findable in Alftand from the start of a
game, whether or not Nicole's research has pointed the player there. Taking it installs it and
grants the three Fortify effects it carries. A player who finds and equips it early can raise it
with Nicole from [Goo Protection](goo-protection.md) stage 70 (the same timing as the bra-unlock
topic); the found-first path is a conversation, not a quest. The journal quest **Dwemer Control**
starts only after The Pure Goo Suit, from Nicole's post-suit research question.

Dialogue rules and formatting follow [Goo Protection](goo-protection.md#dialogue-style-and-line-lengths).

## Locked decisions

| Decision | Value |
| --- | --- |
| Ruin | **Alftand Animonculory** (`Skyrim.esm` `0x056C1B`), the unlocked chest in the entry bedroom |
| Quest start | Only from the post-Pure-Goo-Suit research topic; the found-first conversation never starts a visible quest |
| Manager | Hidden Start Game Enabled `GooBelt_DwemerControlMonitor`, with the final conversation on its own dialogue view |
| Research topic | Merged into the existing `GooBelt_NicoleResearchTopic`, prompt **"Where will your research go from here?"** |
| Found-first timing | Available from Goo Protection stage 70 (same as the bra-unlock topic) |
| Wellness | Three constant **Dwemer Implant** abilities with visible Fortify effects (+50 Health, Magicka, Stamina) |
| Removal | The MCM Debug Remove destroys the implant and its abilities; Stop only stops the implant's modes |
| Voice | Ten new Nicole lines; one mood per INFO |

## Acquisition and the Alftand chest

The implant is placed in the chest by the hidden manager quest, not by a manual cell edit. The chest
is a vanilla reference in `Alftand Animonculory`; its exact FormKey is probed at implementation and
added to `Data/GameForms.cs` as `AlftandAnimonculoryChest`. The manager and the visible quest declare
optional, unforced chest aliases (a forced alias to the temporary reference stays empty while its cell
is unloaded). Seeding resolves the chest by FormID (`GooBelt_Utils.AlftandChest()`) and only writes
while the player and the chest share a loaded cell; it force-fills both chest aliases when it
succeeds. Alftand is unowned, so taking the implant is not a crime, and the vanilla
Alftand/Blackreach quests are unaffected. There is no new Creation Kit cell work.

The manager quest `GooBelt_DwemerControlMonitor` is a hidden Start Game Enabled quest
(Type None, no stages or objectives). It has:

| Alias | Flags / target |
| --- | --- |
| 0 Player | optional, unique player, run on the player, script `GooBelt_DwemerControlPlayerAlias` |
| 1 Chest | optional, unforced (`Specific Reference: None`); filled by the manager while its cell is loaded |

On `OnInit`, on every game load, and on every Alftand location event or watch tick (the watch is gated
below), the manager calls `EnsureChestItem()`: if `GooBelt_DwemerImplantFound` is 0 and the player holds neither the inventory
nor the rendered implant, it adds exactly one `GooBelt_Implant_Inventory` to the chest when the chest
does not already contain one. A chest reset therefore restores an untaken implant; once the player
has taken it, the found global prevents a second copy. The manager traces the placement; when the
chest or its cell is not available it does nothing (rather than duplicating). The
one-second watch runs only while the player is in `AlftandLocation`, and only while the visible quest
is at stage 10 or `GooBelt_DwemerImplantFound` is 0; this also seeds the chest for a player who
enters the Animonculory before starting the quest (found-first path).

The manager is Start Game Enabled, so a new game starts it. On an existing save, the existing
one-second implant ticker (`GooBelt_ImplantTickerScript`) starts it if it is not running, before or
at the first load, so old saves receive the chest item without a new alias being added to an
already-running quest.

### Taking the implant

`GooBelt_DwemerControlPlayerAlias.OnItemAdded` forwards the event to the manager. The manager
filters for `GooBelt_Implant_Inventory` and ignores a second copy once
`GooBelt_DwemerImplantFound` is 1. The sequence is deferred until the container menu closes (a
`RegisterForSingleUpdate` poll of `Utility.IsInMenuMode()`), then:

1. Show the first popup.
2. Show the second popup.
3. Lock and equip the implant through `zadLibs.LockDevice` (the same path as
   `GooBelt_InitScript.InstallImplant`). The rendered implant is the worn record.
4. Show the third popup.
5. Set `GooBelt_DwemerImplantFound = 1` and, if `GooBelt_DwemerControl` is running at stage 10,
   set it to stage 20.

The manager never starts the visible quest. If the lock fails, it traces and leaves the inventory
item with the player, who can equip it manually; the wellness abilities are added when the implant is
equipped. A failed `zadLibs.LockDevice` sets an internal failure flag so the watch does not retry and
re-show the popups; a retry remains on load or a new item-add event, and the player can equip the
item by hand. A chest item's engine Quest Item flag keeps it from being dropped. The three messages are
`Message` records with the `MessageBox` flag and one "OK" button; they are not dialogue responses,
so the 150-character dialogue limit does not apply.

Popup texts:

1. "You feel something pierce your skin and see a spider crawling underneath the skin of your arm. It disappears into your chest, and sharp pains shoot down your chest before an electrical jolt in your pelvis."
2. "ERROR. UNEXPECTED BIOLOGY FOUND. ADAPTING... NON-SNOW ELF BIOLOGY FOUND. SAFETIES INITIALIZED. POWER REALLOCATED."
3. "You feel a sense of wellness, as if you are healthier, can run farther, and have magical power welling up inside you."

### Debug and console acquisition

The chest is the normal path. The existing MCM Debug **Install Dwemer Implant** and the console
`cqf GooBelt_InitQuest InstallImplant` remain: they lock the implant through the same path and set
`GooBelt_DwemerImplantFound = 1` (the Init script owns the global property). They do not replay the
three chest popups. A console `player.additem` reaches the manager's `OnItemAdded` if the manager is
running; otherwise the next load's `EnsureChestItem`/load check sees the implant, sets the global and
does not add a chest copy. Existing saves that already wear an implant get the found global set on
load and the wellness abilities from the script. The MCM Stop action leaves the implant and its
abilities in place; the MCM Remove action destroys the implant and therefore the abilities.

## The wellness abilities

The implant adds three constant ability spells, each named **Dwemer Implant**
(`GooBelt_DwemerImplantWellnessHealth`, `GooBelt_DwemerImplantWellnessMagicka` and
`GooBelt_DwemerImplantWellnessStamina`, `0x000B32`-`0x000B34`), each carrying one visible
`ValueModifier` effect:

| Effect | Actor value | Magnitude |
| --- | --- | --- |
| Fortify Health | Health | 50 |
| Fortify Magicka | Magicka | 50 |
| Fortify Stamina | Stamina | 50 |

The three `MagicEffect` records are `GooBelt_DwemerImplantFortifyHealth`,
`GooBelt_DwemerImplantFortifyMagicka` and `GooBelt_DwemerImplantFortifyStamina`. They are
`ConstantEffect`/`Self`, have no duration or area, are not `HideInUI`, and use no resist value or
magic skill. The ability spells are `SpellType.Ability`/`ConstantEffect`/`Self` with magnitude 50 and
`ManualCostCalc`. The armor records carry no enchantment and the rendered armor stays nameless (a
named rendered armor would appear as a second inventory item). `MagicDisallowEnchanting` stays on
both records; it only prevents the player from enchanting the item at an altar.

The render script adds the three spells to the wearer from `InitPostPost`, `OnEquipped` and
`FastTick`; the one-second ticker also adds them while the rendered item is equipped and removes them
when it is not. The render script removes them when the rendered item leaves the wearer. The
spell names are the Active Effects source, so each effect is listed once with **Dwemer Implant** as
its source while worn. The MCM Stop action leaves the implant and the abilities worn; the MCM Remove
action destroys them with the implant. Console installs get the same abilities. The implant's item
description gains a sentence naming the fortification, and the third chest popup describes it. The
in-game source name and the removal/reload behavior are open checks in `PLAN.md`.

## The merged research topic

The existing `GooBelt_NicoleResearchTopic` is renamed from "Where do you think the research could go
from here?" to **"Where will your research go from here?"**. Its existing three-line INFO and the
Goo Evolution offer keep their content and conditions: the original INFO and the offer are gated on
Goo Evolution being at stage 0, so the topic still carries the Evolution experiment before it
starts. The separate "Do you have any other ideas for your research?" topic is unchanged.

A new INFO, `GooBelt_DwemerResearchInfo`, is added to the same topic, branch and Goo Protection
view. It is offered only when all of the following hold:

- `GooProtection` is at stage 70 or later;
- `GooBelt_PureGooSuit` is at stage 100;
- `GooBelt_DwemerImplantFound` is 0;
- the player holds neither `GooBelt_Implant_Inventory` nor `GooBelt_Implant_Rendered`;
- `GooBelt_DwemerControl` is not running;
- the speaker is Nicole.

Its five responses are:

- "I've completed the goals I initially set out to do."
- "There's still much unknown about the goo, such as where it came from."
- "For now, though, I'm happy to let that mystery lie unsolved."
- "I once found an old tome that reported the Dwemer tried different ways to get the Snow Elves to submit to them."
- "The tome pointed to Alftand. Perhaps there's something interesting there?"

The INFO's `OnEnd` fragment `TIF_GooBelt_DwemerResearch` ensures the manager is running and has the
chest item, then starts `GooBelt_DwemerControl` at stage 10. The quest starts only after Nicole's
lines finish; if the player interrupts the conversation, the stage does not change and the question
can be asked again. There is no restraint check and no "Okay"/"Maybe later" choice: the player can
ask while wearing devices, and the implant is slotless.

The new INFO is not gated on Goo Evolution stage 0; that restriction stays on the original INFO and
the Evolution offer only. It is inserted ahead of the Evolution offer, so a console jump that leaves
Goo Evolution at 0 still offers the post-suit question; on the normal chain The Pure Goo Suit's
completion has already gated the offer out. `DialogueVerifier`'s existing "every research INFO
requires Goo Evolution 0" assertion is narrowed to those two, the DC INFO's position is asserted,
and the topic's INFO count becomes three.

## The found-first conversation

The final conversation lives on the hidden manager quest, not on Goo Protection and not on the
visible quest. `GooBelt_DwemerImplantTopic` is a top-level player topic on
`GooBelt_DwemerControlMonitor`, priority 70, in the manager's own view
(`GooBelt_DwemerControlView`). Its prompt is:

> **"Something dug under my skin..."**

It is offered only when all of the following hold:

- `GooProtection` is at stage 70 or later (the same timing as the bra-unlock topic);
- `GooBelt_DwemerImplantFound` is 1;
- `GooBelt_DwemerImplantDiscussed` is 0;
- the speaker is Nicole;
- `GooBelt_DwemerControl` is not at stage 100 (a non-running quest reads as stage 0).

This path is available before The Pure Goo Suit so an implant found or equipped early can be
discussed; it never starts the visible quest.

Its five responses are:

- "It seems the Dwemer did try other methods to control the Snow Elves."
- "I'm not sure how you can remove it. If you even can."
- "At least it doesn't seem to be hurting you."
- "It's completely fascinating, but hard to study something I can't reach."
- "I'm sorry I can't be more help."

The response works for both paths: it is Nicole's deduction from the device, so it does not assume
she sent the player to Alftand or told them about the tome. The initial research INFO is the only
place the tome is mentioned.

The INFO's `OnEnd` fragment `TIF_GooBelt_DwemerImplant` sets
`GooBelt_DwemerImplantDiscussed = 1`. If `GooBelt_DwemerControl` is running, it sets stage 20 if the
quest is still below 20 and then sets stage 100. If the quest is not running, it changes no quest
state: the found-first path never creates a visible quest. The topic is not Goodbye; the player can
keep talking after the lines, and the discussed global removes the topic from the menu. If the lines
are interrupted before `OnEnd`, the global is not set and the topic can be chosen again.

The final topic is an ordinary player prompt, not a Blocking line. It does not add an entry to the
seven Blocking quest-progress stages, and the follower/gag branches keep their existing exclusions.
A gagged Nicole still uses the existing gag branch; the normal topic menu returns after `canTalk`
is set.

## The visible quest

`GooBelt_DwemerControl` is a non-Start-Game-Enabled Side Quest named **Dwemer Control**. It has no
quest script and no dialogue view: the manager owns acquisition, the research INFO starts the
quest, and the final INFO completes it. The journal is visible only after the research INFO runs.

Quest description:

> Nicole's old tome points to Alftand. Perhaps there is something there that will settle her
> research.

| Stage | Trigger | Objective | Log |
| --- | --- | --- | --- |
| 10 | The post-suit research INFO finishes | Objective 10: Search the Alftand Animonculory for anything unusual (target: Animonculory door, alias 2); objective 11 has the same text and targets the chest (alias 1). The manager displays one at a time. | Nicole's old tome points to Alftand. She thinks the Dwemer may have tried other things to control the Snow Elves. |
| 20 | The manager acquires the implant while the quest is running | Talk to Nicole (target: Nicole) | I found a strange Dwemer device in a chest. It's under my skin now. Nicole might know something. |
| 100 | The final conversation's `OnEnd` | none | Nicole thinks the device was an attempt to control the Snow Elves. The device is part of me now. |

Quest aliases:

| ID | Name | Flags / target |
| --- | --- | --- |
| 0 | Nicole | optional, forced to the placed `GooBelt_NicoleRef`, `AllowDisabled` |
| 1 | Chest | optional, unforced (`Specific Reference: None`); the manager fills it with `AlftandAnimonculoryChest` while its cell is loaded (objective 11) |
| 2 | Alftand | optional, forced to the Animonculory's persistent door (`Skyrim.esm:05704B`; objective 10) |

The stage-10 marker uses two fixed-target objectives because Skyrim resolves an objective's target
alias when it is displayed and does not re-resolve it when the alias changes later. Objective 10
always targets the persistent Animonculory door back to the Glacial Ruins (`Skyrim.esm:05704B`,
alias 2), which exists before the chest's temporary reference and cell load. Objective 11 has the
same text and targets the chest (alias 1). The manager fills the unforced chest alias while the
player and chest share a loaded cell, and only then hides objective 10 and shows objective 11.
Leaving the cell hides objective 11 and shows objective 10 again. From the surface the compass
routes to Alftand's entrance; from the Glacial Ruins it routes to the door into the Animonculory. Because `Alftand01` and `Alftand02` share
`AlftandLocation`, `OnLocationChange` does not fire between them; while the player is in
`AlftandLocation` the manager keeps a one-second watch (only while the visible quest is at stage 10
or `GooBelt_DwemerImplantFound` is 0) so the swap also happens on cell changes that keep the same
location. The fixed-target objectives also heal a quest already at stage 10 on an older save: the
manager fills the chest alias and shows objective 11 in the cell, while objective 10 uses the forced
door alias outside. The surface map marker (`015D4A`) remains only as a last-resort lookup fallback
when the door lookup fails. Chest seeding resolves the chest by the same lookup and only writes inside
its loaded cell; both chest aliases are filled on success. The stage-20
marker points at Nicole. There is no Player alias and no location alias: the stage-10 marker is a
reference alias, not a location alias, and the objective text names Alftand and the Animonculory
directly. A console `setstage` changes the stage but runs no script logic.

## Line lengths of the new lines

`DialogueVerifier` enforces the shared limits (`Verify/DialogueVerifier.cs:245-249`). All new lines
are within them:

| Speaker | Line | Length |
| --- | --- | --- |
| Nicole | I've completed the goals I initially set out to do. | 51 |
| Nicole | There's still much unknown about the goo, such as where it came from. | 69 |
| Nicole | For now, though, I'm happy to let that mystery lie unsolved. | 60 |
| Nicole | I once found an old tome that reported the Dwemer tried different ways to get the Snow Elves to submit to them. | 111 |
| Nicole | The tome pointed to Alftand. Perhaps there's something interesting there? | 73 |
| Nicole | It seems the Dwemer did try other methods to control the Snow Elves. | 68 |
| Nicole | I'm not sure how you can remove it. If you even can. | 52 |
| Nicole | At least it doesn't seem to be hurting you. | 43 |
| Nicole | It's completely fascinating, but hard to study something I can't reach. | 71 |
| Nicole | I'm sorry I can't be more help. | 31 |
| Player | Where will your research go from here? | 38 |
| Player | Something dug under my skin... | 30 |

The three popups are `Message` records, not dialogue responses, so the 150-character rule does not
apply to them. The voice rule still applies: all responses of one INFO share one mood. The initial
research INFO is voiced in one mood (proposed `curious`); the final INFO is voiced in one mood
(proposed `wry`). The existing research INFO and Evolution offer keep their current moods. Any
Papyrus display literal in the new scripts contains a space or punctuation, per `AGENTS.md`.

## Records and scripts

New code-owned FormIDs begin at `0x000B22`; the exact allocation is made in
`tools/GooBelt.Records/Data/FormIds.cs` at implementation. The block covers:

- the manager quest `GooBelt_DwemerControlMonitor` and its view
  `GooBelt_DwemerControlView`;
- the visible quest `GooBelt_DwemerControl`;
- the globals `GooBelt_DwemerImplantFound` and `GooBelt_DwemerImplantDiscussed` (0/1, default 0);
- the three acquisition messages (`GooBelt_DwemerImplantPierceMsg`,
  `GooBelt_DwemerImplantErrorMsg`, `GooBelt_DwemerImplantWellnessMsg`);
- the three wellness ability spells `0x000B32`-`0x000B34` and their three magic effects;
- the research INFO `GooBelt_DwemerResearchInfo`;
- the final topic `GooBelt_DwemerImplantTopic`, its INFO and its branch.

Scripts (flat under `Scripts/Source`):

- `GooBelt_DwemerControlMonitorScript` (Quest, on the manager): chest placement,
  acquisition sequence, found/discussed state, visible-quest stage advance, load/location re-check.
- `GooBelt_DwemerControlPlayerAlias` (ReferenceAlias on the player): forwards `OnItemAdded`,
  `OnPlayerLoadGame` and `OnLocationChange` to the manager.
- `TIF_GooBelt_DwemerResearch`: starts `GooBelt_DwemerControl` at stage 10 after the research INFO.
- `TIF_GooBelt_DwemerImplant`: sets the discussed global and completes the visible quest if it is
  running.

There is no `GooBelt_DwemerControlQuestScript`: the visible quest is stage, objective and alias data
only. `GooBelt_ImplantRenderScript` and the one-second ticker add and remove the wellness abilities,
with the spell forms resolved at runtime by `GooBelt_Utils` so older implant instances need no new
property. `GooBelt_InitScript.InstallImplant` gains a `GooBelt_DwemerImplantFound` property and sets
it; `GooBelt_ImplantTickerScript` gains the manager-start fallback. `GooBelt_Utils` gains
`DwemerControlMonitor()`, `DwemerControlQuest()`, `AlftandChest()`,
`AlftandAnimonculoryDoor()` and `AlftandLocation()` lookups. `GameForms` gains
`AlftandAnimonculoryChest` and `AlftandAnimonculoryDoor` and keeps `AlftandLocation`.
`Papyrus/PapyrusFormIds.cs` and
`Scripts/Source/GooBelt_FormIds.psc` are regenerated because the marker and chest scripts look the
Skyrim forms up by ID.

The research INFO is on the existing `GooBelt_NicoleResearchTopic` and its existing branch/view.
The final topic is on the manager's view, so the Goo Protection view and its exact branch list stay
unchanged. The manager quest is hidden; the visible quest is the only journal entry.

## Persistence and edge cases

- Save/reload at every stage; the found and discussed globals, the chest item, the quest stage and
  the wellness abilities all persist. The manager is Start Game Enabled and the ticker restores a
  missing manager on an older save.
- Found first after Goo Protection stage 70: the chest item works, the popups play, the final topic
  appears, no visible quest is created, and the conversation plays once.
- Found first before Goo Protection stage 70: the implant works, but the final topic waits for
  Goo Protection stage 70. The research INFO is hidden by the found global.
- Asked first, then found: the quest is at stage 10, the manager advances it to 20, and the final
  topic completes it.
- Found first, then asked: the research INFO is hidden by the found global; only the final
  conversation exists, and it does not create the visible quest.
- Asked first, never found: the quest stays at stage 10 with its Animonculory door/chest objective.
- Interrupted research lines: the quest does not start and the question can be asked again.
- Interrupted final lines: the discussed global and stage 100 are not set; the topic can be chosen
  again.
- Console `setstage` on the visible quest: stage changes without script logic; the final topic still
  uses the found/discussed globals. Console `set GooBelt_DwemerImplantFound to 1` and
  `set GooBelt_DwemerImplantDiscussed to 1` are the debug state overrides.
- MCM Remove before the conversation: the found global stays 1, so the final conversation remains
  available; the implant and the wellness abilities are gone. MCM Stop leaves both.
- Chest reset before taking: the manager re-adds one implant. Chest reset after taking: the found
  global prevents a new copy.
- Duplicate/console implant: the manager does not add a second chest copy; the wellness abilities are
  added by the render script and ticker, and the rendered record stays nameless.
- Nicole is a follower or at the farmhouse: the final topic is on the manager and appears wherever
  she is. Gagged Nicole uses the existing gag branch first, then the normal menu. The visible quest's
  Nicole alias is `AllowDisabled` for console starts before she is enabled.
- The player is belted or restrained: no restraint check on the research INFO; the implant is
  slotless and the final conversation is unaffected. The implant's own belt seal only disables its
  mode controls.
- The Animonculory door is persistent and the chest is a temporary reference. Outside the chest's
  cell the marker points at the Animonculory's door (the compass routes to the nearest load door on
  the way); inside, the manager swaps it to the chest. `OnLocationChange` alone misses cells that
  share a location, so a one-second watch, run only while the player is in `AlftandLocation` and the
  quest is at stage 10 or the implant is not yet found, drives the swap. The Alftand surface map
  marker is only a fallback if the door lookup fails.
- Alftand's vanilla quests and respawns: the chest is a vanilla reference and the manager restores
  the item after a reset; it does not edit Alftand's cell or navmesh.
- Saves made before the quest was added: the manager starts on load, the chest item appears, and an
  already-worn implant gets the found global and the wellness abilities on load.

## Automated verification

`DwemerControlVerifier` (new) asserts the manager quest and its view, both quests, aliases
(Nicole, the chest and the optional Animonculory door on the visible quest), globals, messages, the
exact stage/objective and marker targets (stage 10 at the door/chest alias and stage 20 at Nicole),
the chest reference, the three wellness ability spells and their effects, the script properties, and
the marker script sources (fixed door/chest objectives and chest alias fill before objective 11). Existing verifiers are updated:

- `EspVerifier`: 17 → 19 quests, 18 → 20 globals, 165 → 166 dialogue topics, 25 → 28 messages,
  42 → 43 dialogue branches, 27 → 28 top-level branches; spells stay at 2, magic effects 2 → 5.
- `WardedMenuVerifier`: messages 25 → 28.
- `DialogueVerifier`: the research topic has three INFOs; the "every research INFO requires Goo
  Evolution stage 0" assertion is narrowed to the original INFO and the offer; the new prompt and
  the research INFO conditions/lines/fragment are asserted, including its position ahead of the
  Evolution offer; the final topic joins the
  progress-topic priority list. The Goo Protection view stays at eleven branches; the manager view
  adds the twenty-eighth top-level branch.
- `ImplantVerifier`: asserts the three Dwemer Implant wellness abilities, the three Fortify effects,
  +50 magnitudes, visible/constant/self, no armor enchantment and the nameless rendered record.
- `GooSteelVerifier.VerifyInitQuest`: asserts the found global property on `GooBelt_InitScript`.
- `McmVerifier`: asserts the ticker's manager start fallback; the Install/Stop/Remove behavior is
  unchanged apart from the found global and the wellness abilities.
- `VoiceVerifier`: ten new lines, their moods, `tools/voice/lines.json`, the audio files and the
  one-mood-per-INFO rule.
- `FormIdAudit`: the new block from `0x000B22`; `PapyrusFormIdsVerifier` if the generated file
  changes.

## Manual acceptance

DC1/DC1a in `docs/testplan-full.txt` and the shipped smoke test (`packaging/TESTPLAN.txt`) now
cover these checks. The core checks:

- DC1: post-suit, ask **"Where will your research go from here?"** — five lines, quest starts at
  stage 10; outside Alftand the marker points at the ruin entrance, in the Glacial Ruins it points
  at the door to the Animonculory; the journal still names the Alftand Animonculory.
- DC1a: inside the Alftand Animonculory the marker switches to the entry-bedroom chest; leaving and
  re-entering swaps back to the doorway then the chest, and a save/reload inside the cell (or an old
  stage-10 save) corrects itself.
- DC2: take the implant — the three popups appear after the chest menu closes, the implant equips,
  the three Fortify effects show with source **Dwemer Implant**, and the quest reaches stage 20.
- DC3: talk to Nicole with **"Something dug under my skin..."** — five lines, quest completes.
- DC4: found first after Goo Protection stage 70 — no visible quest, final topic appears once, no quest is created.
- DC5: found first before Goo Protection stage 70 — final topic waits for stage 70.
- DC6: asked first then found — stage 10 → 20, final conversation completes.
- DC7: chest reset before/after taking — one copy is restored before, none after.
- DC8: save/reload at stages 0/10/20/100 and with the implant worn.
- DC9: MCM Install, Stop and Remove; console `cqf GooBelt_InitQuest InstallImplant`; the +50 shows
  and disappears with the implant; Stop leaves it.
- DC10: the merged research topic's old lines/Evolution offer still work before Goo Evolution; the
  research lines work after The Pure Goo Suit; "Do you have any other ideas for your research?" is unchanged.
- DC11: console stage/global jumps and the `Found`/`Discussed` overrides.
- DC12: gagged/follower/away Nicole, a belted player, and a console-started visible quest before
  Nicole is enabled.

Console commands:

```
set GooBelt_DwemerImplantFound to 1
set GooBelt_DwemerImplantDiscussed to 1
setstage GooBelt_DwemerControl 10
setstage GooBelt_DwemerControl 20
setstage GooBelt_DwemerControl 100
cqf GooBelt_InitQuest InstallImplant
player.additem <GooBelt_Implant_Inventory> 1
player.equipitem <GooBelt_Implant_Inventory>
```

## Voice

Ten new Nicole responses: the five research lines and the five final lines. Each INFO gets
one mood; the proposal is `curious` for the research INFO and `wry` for the final INFO. The rows go
in `tools/voice/nicole-moods.tsv`, the manifest is regenerated with the records tool, and the audio
files are generated with `tools/generate-voice.sh` and committed. The existing research INFO and
Evolution offer lines keep their current moods; the prompt change does not affect their audio. The
popups are not voiced.

## Compatibility and manual residue

- No new masters and no edits to other mods. The quest references `Skyrim.esm` only; the implant
  already carries the DD/UD records.
- No new Creation Kit residue: the chest is a vanilla reference, the item is added by script, and
  no cell, navmesh, mesh or texture is authored.
- The implant remains slotless, genderless and invisible worn; the wellness comes from ability spells,
  not a body slot. The implant carries no `zad_Devious` type keyword and does not block or swap other
  devices.
- The visible quest is hidden until the research INFO; the hidden manager never appears in the
  journal.
- Save compatibility: the new Start Game Enabled manager is started by the existing ticker on an
  older save; the globals default to 0; an existing implant gets the found state on load.
- No new FOMOD option or package asset beyond the compiled scripts, the ESP records and the voice
  files.
