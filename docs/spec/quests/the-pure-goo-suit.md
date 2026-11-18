# The Pure Goo Suit quest

Specified 2026-11-18; not yet implemented. Follows [The Pure Goo Belt](the-pure-goo-belt.md).

Nicole wants to field-test the Black Soul-Goo suit she made after the Pure Goo Belt failed to
evolve. She joins the player as a temporary companion to clear a Nordic ruin. The suit keeps her
safe from the traps, but it has no armor, so she goes home to improve it. Four days later she is
wearing an armored, enchantable Red version, teaches the player the armored Soul-Goo recipes, and
asks to keep traveling with them. From then on she is a normal follower.

Dialogue rules follow [Goo Protection](goo-protection.md): each response is at most 150 characters,
each player topic at most 80. Player lines are in **bold**. All text uses American spelling.

## Start

The Pure Goo Belt's **"What are you wearing, by the way?"** topic gains a fifth line, shown only
while this quest has not started:

> Could we go on a little adventure together to test it?

The player answers:

- **"Okay"**: the quest starts and picks a ruin ([Choosing the ruin](#choosing-the-ruin)). Nicole
  says "Let's see what this suit can do." If no ruin can be picked, the quest does not start and she
  says "I can't think of anywhere worth testing it right now. Ask me again later." The offer stays.
- **"Maybe later"**: Nicole says "Suit yourself. I'll be here when you're ready." The offer stays.

Asking the topic again repeats all five lines. Once stage 70 is reached the topic is retired,
because she no longer wears the black suit.

## Choosing the ruin

The quest picks one Nordic ruin at random, anywhere in Skyrim, not just near the farmhouse. A ruin
qualifies when it:

- is a draugr crypt (`LocTypeDraugrCrypt`) that can be cleared (`LocTypeClearable`);
- has not been cleared;
- has a boss reference (location ref type `Boss`) and a map marker;
- is in Skyrim, not Solstheim (no Dragonborn locations);
- is not reserved by another running quest;
- is not one of the ruins that main or faction quests depend on: Bleak Falls Barrow, Ustengrav,
  Labyrinthian, Ysgramor's Tomb, Skuldafn and Forelhost.

Picking only uncleared ruins means the boss is always alive. The game cannot reset a whole cell from
a script (reasoned, unverified), and vanilla radiant quests use the same "not cleared" rule instead
of a reset.

The leading approach is a location alias filled by "Find Matching Location" with the keyword,
cleared and reserved conditions, plus boss and map-marker reference aliases filled from it. How the
Solstheim and named-ruin exclusions are expressed (a condition, or a build-time candidate list
generated from `Skyrim.esm` that a script picks from) is decided by a probe at build time.

## The adventure

The quest's name is **"The Pure Goo Suit"**. Nicole becomes a temporary companion through a quest
alias with its own follow package, the way vanilla quest companions work. She does not join
`CurrentFollowerFaction` and does not take the player's follower slot. She fights alongside the
player as a teammate. She is already essential. She keeps her current outfit (Black Soul-Goo
catsuit, gloves and ballet boots; Warded collar, cuffs and belt).

Objective: "Kill the leader of <ruin>", targeting the ruin's map marker and then the boss.

**Leaving early.** If the player leaves the ruin's location before the boss is dead, Nicole stops
following, goes to the ruin's map marker and waits there, as vanilla followers do when told to wait.
The objective "Return to Nicole at <ruin>" is shown. Talking to her resumes the adventure:

**"Let's carry on."**

> Lead the way.

If she is left waiting for 72 game hours, she goes home, the notification "Nicole has returned to
the farmhouse." is shown, and the quest stops. Her offer becomes available again, and accepting it
picks a new ruin.

## After the boss

When the boss dies, the objective becomes "Talk to Nicole". She keeps following until the player
leaves the ruin's location, or for at most 24 game hours. After that she heads home on her own, and
the objective follows her there. This is the backstop that stops her becoming a permanent companion
if the player never speaks to her.

**"How did the test go?"**

> Fairly well. It kept me safe from the traps, but without any armor it's no use.

> I'm going to head home and do some research. Why don't you come visit in a few days?

She stops following and goes home. Objective: "Visit Nicole in a few days".

## Research

While she is researching she is at home on her normal schedule, and a new topic is available:

**"How's the research going?"**

> Well, but quicker with fewer interruptions.

Four game days after the conversation above, the objective changes to "I wonder how Nicole's doing.
I should go and check on her.", and Nicole changes outfit.

## Nicole's new outfit

She replaces the Black Soul-Goo catsuit, gloves and ballet boots with the **Light Red Soul-Goo
Catsuit, Gloves and Ballet Boots** ([Armored sets](../devices/soul-goo.md)). She keeps the Warded
Goo-Steel Collar, Cuffs (Arms), Cuffs (Legs) and Chastity Belt, and still does not wear the bra or
hood. The change is permanent. `EquipNicoleSet` gains a fourth state, "Red outfit due", once this
quest reaches stage 70, and pickpocket recovery covers the new pieces instead of the black ones.

## The new suit

**"I like the new suit. Red suits you."**

> Thank you. It's not just pretty, though. It's armored and enchantable.

> But I couldn't convince the goo to be anything other than a restraint.

> You can craft it yourself by working some ebony into the Soul-Goo, with flowers for the color.

> I really enjoyed our little adventure. Would you let me join you for a bit longer?

The armored Soul-Goo recipes unlock, with the notification "Nicole's findings have unlocked the
armored Soul-Goo recipes." shown after the Dialogue Menu closes. The player answers:

- **"Of course."**: "I'd love to. Exploring with you is always a joy." She becomes the player's
  follower through the vanilla follower system. If the player already has a follower, she says
  instead "You already have someone with you. Come and find me when you're on your own."
- **"Maybe later."**: "Suit yourself. I'll be here when you're ready."

The quest completes either way.

## Follower

From the end of the quest Nicole is a normal vanilla follower (user decision 2026-11-18, replacing
the 2026-11-15 rule in [npcs-and-places.md](../npcs-and-places.md#gag-speak) that she never joins
`CurrentFollowerFaction` or becomes a teammate).

- **Recruiting** uses vanilla's own "Follow me. I need your help." topic. She joins
  `PotentialFollowerFaction` when the quest completes, from the quest script, so the vanilla topic
  never appears earlier.
- **Dismissing** uses vanilla's dismiss topic, with a Nicole-only response ordered first:

  > I'll be back at the farm doing research if you need me. Be safe.

- **Packages.** While she follows, vanilla's `DialogueFollower` Follower alias gives her its follow
  package, which overrides her own packages. Her code-owned schedule and sleep packages are
  unchanged and take over again on dismissal, which walks her home. The sleep package's door-lock
  flags stay cleared.
- **Gag speak.** Her own gag branch (priority 50) is still chosen ahead of DD's follower branch.
  She stays in `zadDisableDialogueFaction`, so Devious Interests still skips her.
- **Follower frameworks** may manage her outfit. Her worn devices are quest items and stay on.

## Recipes

Unlocked by one global, `GooBelt_SoulGooArmorRecipesUnlocked`. Twenty-four forge recipes, one per
armored piece, with no smithing perk requirement (user decision 2026-11-18). Tempering is still
deferred.

| Piece | Every recipe | Light: Ebony Ingots | Heavy: Ebony Ingots | Red adds | White adds |
| --- | --- | --- | --- | --- | --- |
| Catsuit | 1 filled Black Soul Gem, 3 Concentrated Black Goo | 2 | 5 | 2 Red Mountain Flower | 2 Tundra Cotton |
| Gloves | 1 filled Black Soul Gem, 1 Concentrated Black Goo | 1 | 2 | 1 Red Mountain Flower | 1 Tundra Cotton |
| Ballet Boots | 1 filled Black Soul Gem, 1 Concentrated Black Goo | 1 | 3 | 1 Red Mountain Flower | 1 Tundra Cotton |
| Hood | 1 filled Black Soul Gem, 1 Concentrated Black Goo | 1 | 2 | 1 Red Mountain Flower | 1 Tundra Cotton |

Black needs no coloring ingredient. The recipes create the armored inventory records ("Light Red
Soul-Goo Catsuit" and so on).

## Implementation

The quest record is `GooBelt_PureGooSuit`, not start-game-enabled, built like `GooBelt_PureGooBelt`:
a quest script, a player alias, a Nicole alias, plus the ruin location alias and its boss and
map-marker reference aliases.

| Stage | Trigger | Objective |
| --- | --- | --- |
| 10 | "Okay" accepted; ruin picked; Nicole follows | Kill the leader of <ruin> |
| 50 | Boss dead | Talk to Nicole |
| 60 | "How did the test go?" chosen; start time recorded | Visit Nicole in a few days |
| 70 | Four game days after stage 60; outfit change | I wonder how Nicole's doing. I should go and check on her. |
| 100 | "I like the new suit" chosen; recipes unlocked; `PotentialFollowerFaction` | none (complete) |

- **Waiting** is a script state with its own objective ("Return to Nicole at <ruin>"), not a stage,
  because quest stages only move forward.
- **Timers**: the 72-hour wait timeout, the 24-hour post-boss backstop and the four-day research wait
  use game-time updates on the quest script, re-checked on game load and on the player's location
  change. Start times are plain script variables (no script-level arrays, see AGENTS.md).
- **Records**, with FormIDs allocated in `tools/GooBelt.Records/Data/FormIds.cs` (next free = highest
  + 1): the quest; companion follow and wait packages; the recipe-unlock global; 24 forge COBJs named
  `GooBelt_Recipe_SoulGoo<Class><Color><Piece>`; the dialogue topics and INFOs; the Nicole response
  INFO in vanilla's dismiss topic.

## Probes before building

These claims are reasoned from vanilla Skyrim and unverified. Probe each before code depends on it:

1. Vanilla's follower INFOs cover Nicole's voice type `FemaleSultry` (`Skyrim.esm:0x00013AE0`), so the
   recruit and dismiss topics show and are voiced for her.
2. The vanilla recruit topic's conditions: `PotentialFollowerFaction` membership and whether a
   relationship rank with the player is also required.
3. Which vanilla topic is the dismiss topic, and whether a Nicole-only INFO in it overrides the
   generic response.
4. Whether stopping and restarting the quest resets its stages and refills the ruin alias.
5. How to express the Solstheim and named-ruin exclusions ([Choosing the ruin](#choosing-the-ruin)).
6. Whether a quest-alias follow package brings Nicole along on fast travel.
7. FormIDs of `IngotEbony`, Red Mountain Flower and Tundra Cotton in `Skyrim.esm`.
8. Whether bondage mode behaves differently once Nicole is a player teammate.
