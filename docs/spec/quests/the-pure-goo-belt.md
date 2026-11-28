# The Pure Goo Belt quest

Implementation notes are in the last subsection ("Implementation").

Nicole's next experiment after [Goo Evolution](goo-evolution.md#goo-evolution-quest): a belt made
only of goo shaped with a soul gem, with no metal. The player tests that it blocks goo, then wears it
over cursed Abadon devices and lets it absorb twice the magic the Goo-Steel belt needed, hoping it
evolves the way the Goo-Steel belt did. It does not. Nicole frees the player, gives them the Black
Soul-Goo Chastity Belt recipe, and is now wearing a Soul-Goo suit, which sets up the next quest.

Dialogue rules follow [Goo Protection](goo-protection.md): each response is at most 150 characters,
each player topic at most 80. Player lines are in **bold**.

## Start

Available once Goo Evolution is complete. The existing topic **"Do you have any other ideas for
your research?"** keeps its current answer ("I'm working with the idea of shaping the heated goo
using a soul gem without metal to make something more comfortable."). Until this quest starts, it
gets one more line:

> I actually have a prototype belt that needs testing, if you're interested?

The player answers:

- **"Okay"** with no restraints: Nicole says "Hold still, this won't take long." and the quest
  starts.
- **"Okay"** while wearing any device that carries `zad_Lockable`: Nicole says "I can't start the
  test while you're wearing any restraints." Nothing is removed, the quest does not start, and the
  offer stays. This is the same check Goo Evolution uses.
- **"Maybe later"**: Nicole says "Suit yourself. I'll be here when you're ready." The offer stays.

Once the quest has started, the topic gives its original line only.

## Fitting the belt

The quest's name is **"The Pure Goo Belt"**. Nicole locks the **Prototype Soul-Goo Chastity Belt** on the
player. This is the quest's own copy of the Black Soul-Goo Chastity Belt
([Soul-Goo set](../devices/soul-goo.md#soul-goo-set)) and looks the same. Only this quest uses it,
and nothing else in the game gives it out. The player cannot remove it while the quest runs: it has
no Locks section, and the Soul Key is refused, as with the Goo Evolution belt. Its item description
is "A prototype belt of pure goo, shaped with a soul gem. It holds its form without any metal."

Objective: "Ask Nicole about the test".

## Goo test

**"What's the test?"**

> This belt is made purely of goo, shaped with a soul gem. First, I want to check that it blocks
> concentrated goo as expected.

The player chooses:

- **"Okay (eat goo)"**: Nicole says "Down the hatch." She then force-feeds exactly one
  `UD_ConcentratedBlackGoo` (`UnforgivingDevices.esp` `1553DF`) through `EquipItem`, from the INFO's
  `OnEnd` fragment, as in Goo Protection, and the conversation closes while the goo equips its
  devices.
- **"Maybe later"**: "Suit yourself. I'll be here when you're ready." The stage does not change,
  and the player can ask again.

The goo's devices stay on. Nicole never removes them, so the player escapes them through UD. The
belt blocks the goo's plugs and piercings as the Black Soul-Goo belt does.

Once the goo has finished equipping, a Blocking topic becomes available (objective "Tell Nicole how the
test went"; [Blocking quest lines](../conventions.md#blocking-quest-lines)). There is no player prompt: when the player talks to Nicole at stage 35 she
speaks first. Her response is split into two lines:

> Still no plugs and I'm sure you enjoy being bound if you keep eating the goo.

> Better you than me. Let's move on to the next part of the test.

Nicole removes the belt and locks these on, in this order, as in Goo Evolution:

1. Cursed Inflatable Abadon Plug (Anal), `UnforgivingDevices.esp` `0x13C471`.
2. Cursed Inflatable Abadon Plug (Vaginal), `0x0120CA`.
3. Abadon Jeweled Piercings (Clitoral), `0x13FFB7`.
4. The Prototype Soul-Goo Chastity Belt again.

If a goo device blocks one of these (for example a device carrying `zad_DeviousBelt` refusing a
plug), Nicole removes that device only, then carries on. Every other goo device stays on.

While the belt is on, they cannot be struggled off or removed until Nicole takes the belt off
(it is a put-back cover: [Covered devices are put back](../devices/warded.md#covered-devices-are-put-back)).

Objective: "Talk to Nicole".

## Briefing

A Blocking topic at stage 45 (no player prompt; [Blocking quest lines](../conventions.md#blocking-quest-lines)): when the player talks to Nicole she speaks
first, and the stage advances at the end of the speech. Her answer is split into four responses:

> That should provide the belt enough stimulation.

> I'm hoping that, like the Goo-Steel belt, we can force it to evolve and gain the warding effect.

> Though I'm not optimistic. The methods I used to force it to evolve manually didn't work here.

> Go ahead and do the same thing you did last time, but absorb twice as much magicka damage.

Objective: "Let the belt absorb twice as much magicka as the Goo-Steel belt".

## Absorbing magic

The rules are the same as Goo Evolution's exposure, except that the threshold is doubled:

- The threshold is `2 × (250 + 25 × player level)`, with the level read when Nicole finishes the
  briefing. At level 30 that is 2000, and at level 50 it is 3000. A player who levelled since Goo
  Evolution therefore needs more than twice their old figure.
- Only magic damage counts, using UD's `spellHit` estimate from hostile Destruction spells and
  enchantments (fire, frost, shock). Other schools do not count, and resistances and wards are
  ignored. Counting happens only at this stage.
- A new global, `GooBelt_PureGooThresholdOverride` (default 0), replaces the threshold with any
  positive value. Set it before the briefing, for example for testing.

Every 10% the player sees this notification, with its own wording for this quest:

> The belt has absorbed X% of the magicka.

X is 10, 20 … 90. If one hit crosses several steps, only the highest one shows. At 100% the
notification reads "The belt has absorbed 100% of the magicka." and the objective becomes
"Return to Nicole". The belt does not evolve, and no lockout starts.

## Nicole's new outfit

At 100%, Nicole changes from her Warded set under her mage robes into this outfit. The robes are
gone:

- Black Soul-Goo Catsuit, Gloves and Ballet Boots (the unarmored pieces).
- Warded Goo-Steel Collar, Cuffs (Arms), Cuffs (Legs) and Chastity Belt.

She does not wear the Black Soul-Goo Hood or the Warded Goo-Steel Chastity Bra, and the Warded bra she wore
under her robes comes off. She leaves the bra off, as her line says. She explains why in
[After the quest](#after-the-quest): they are the most uncomfortable parts, and she feels safe
enough without them at home.

She keeps this outfit from now on. `EquipNicoleSet` puts her into it, and pickpocket recovery
covers every worn piece. The Warded bra is not one of her pieces here, so a stolen bra is not
pulled back.

## Release

A Blocking topic at stage 60 (no player prompt; [Blocking quest lines](../conventions.md#blocking-quest-lines)): when the player talks to Nicole she speaks
first. Her response is split into three lines:

> Twice the magicka, and it still hasn't changed.

> Maybe we should let it absorb more to be sure? No. I think this is its limit. I'll let you out and
> tell you how to craft it.

Nicole removes the Prototype Soul-Goo Chastity Belt, and the quest copy is gone. The plugs and piercing stay
on the player and have to be removed through UD, the same deliberate complication as in Goo
Evolution. The recipe unlocks, with the notification "Nicole's findings have unlocked the Black
Soul-Goo Chastity Belt recipe." shown after the Dialogue Menu closes. She then says:

> Thank you for helping with my latest test. I really appreciate all you've done for me.

The quest completes.

**Recipe.** Crafted at a forge, gated by one unlock global:

| Item | Ingredients |
| --- | --- |
| Black Soul-Goo Chastity Belt | 1 filled Black Soul Gem (`SoulGemBlackFilled`, `Skyrim.esm` `0002E504`), 1 Concentrated Black Goo (`UD_ConcentratedBlackGoo`) |

## After the quest

A new topic appears once the quest is complete:

**"What are you wearing, by the way?"**

> I had a feeling the goo belt might not evolve, so I made this suit. It blocks any goo from outside.

> I left off the bra and hood. They are the most uncomfortable parts, and I feel safe enough like
> this at home.

> Technically I only need one Warded piece for the ward, but I like how I look in the set.

> It still needs testing, and I still need the Warded devices to block the cursed traps.

A fifth line, "Could we go on a little adventure together to test it?", offers
[The Pure Goo Suit](the-pure-goo-suit.md#start) until that quest starts.

## Implementation

The quest record is `GooBelt_PureGooBelt`. It is not start-game-enabled and is built the same way
as `GooBelt_GooEvolution`: a quest script, a player alias (so it sees game loads) and a Nicole alias
that the "Talk to Nicole" objectives target. There are no force-greets: the player starts each
conversation.

| Stage | Trigger | Objective |
| --- | --- | --- |
| 10 | "Okay" accepted; belt being fitted (hidden) | none |
| 20 | Belt worn | Ask Nicole about the test |
| 30 | "Okay (eat goo)"; goo equipping (hidden) | none |
| 35 | Goo has finished equipping | Tell Nicole how the test went |
| 40 | Result topic chosen; refitting (hidden) | none |
| 45 | Plugs, piercing and belt worn | Talk to Nicole |
| 50 | Briefing done; threshold read | Let the belt absorb twice as much magicka as the Goo-Steel belt |
| 60 | Threshold reached; Nicole changes outfit | Return to Nicole |
| 100 | Release topic chosen; recipe unlocked | none (complete) |

- **Offer**: a second INFO on the "other ideas" topic, ordered first, conditioned on this quest
  being at stage 0. "Okay" and "Maybe later" are topics on that INFO's quest.
- **Records**, with the FormIDs allocated in `tools/GooBelt.Records/Data/FormIds.cs` (next free = highest + 1):
  - Quest `GooBelt_PureGooBelt`.
  - Belt `GooBelt_PureGooBelt_Inventory` and `GooBelt_PureGooBelt_Rendered`, named "Prototype
    Soul-Goo Chastity Belt". They copy the Black Soul-Goo belt's keywords, slot 49 and DD ArmorAddon, and
    use the Soul Lock with no Locks section.
  - Global `GooBelt_PureGooThresholdOverride`.
  - Recipe-unlock global `GooBelt_SoulGooBeltRecipeUnlocked` (default 0).
  - Forge COBJ for the Black Soul-Goo belt.
  - The dialogue topics and INFOs.
- **Quest lock**: a player int like `GooBelt_EvolutionLocked`, set when the first fitting starts
  and cleared when Nicole frees the player. Nicole's two belt removals (the refit and the release)
  run through `GooBelt_RemovalAuthorized`, as Goo Evolution's do.
- **Fitting**: sequential, waiting for UD's `UDEvent_DeviceLocked` for each device with a
  worn-check fallback after a timeout, reusing Goo Evolution's fitting code. Before each plug or
  the piercing, the worn device holding a conflicting keyword is removed through UD
  (`unlockRestrain`); the keywords that block each piece come from UD's equip filters.
- **Covers**: the quest belt's rendered record joins the put-back cover list alongside the Goo Evolution belt.
- **Goo**: reuse Goo Protection's force-feed. Stage 35 is set when the goo's devices have finished
  equipping, using the same trigger as Goo Protection's stage 60 to 65.
- **Belt family**: the quest belt is one of the "one belt at a time" belts. It obeys a Warded lockout
  (sealed) but never starts or extends one, and has no ward charm.
- **Nicole's outfit**: `EquipNicoleSet` gains a third state, "Soul-Goo outfit due", once the quest
  reaches stage 60. In that state it takes off the robes and the Warded bra, and wears the seven
  pieces (three Soul-Goo, four Warded) through `WearNicolePiece`. The outfit change runs straight
  away, so Nicole changes on screen if the player is nearby.
- **Counter**: the absorbed total and the threshold live on the quest script, as plain variables
  (not arrays, see AGENTS.md); the 10% step last shown is stored too, so a reload does not repeat it.
