# The Pure Goo Suit quest

Specified 2026-11-18. Implemented in 0.3.117; in-game acceptance pending (TESTPLAN PS1-PS16). Follows [The Pure Goo Belt](the-pure-goo-belt.md).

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

- **"Okay"**: Nicole says "Let's see what this suit can do." and the quest starts, picking a ruin
  ([Choosing the ruin](#choosing-the-ruin)). The line is chosen before the quest tries to start, so if
  no ruin can be picked the quest does not start and the notification "Nicole can't think of
  anywhere to test the suit right now. Ask her again later." is shown instead. The offer stays.
- **"Maybe later"**: Nicole says "Suit yourself. I'll be here when you're ready." The offer stays.

Asking the topic again repeats all five lines. The five-line version shows while this quest is not
running (`GetQuestRunning`, so a quest stopped by the wait timeout offers again); while it runs,
before stage 70, the topic gives the original four lines. Once stage 70 is reached the topic is retired,
because she no longer wears the black suit.

## Choosing the ruin

The quest picks one Nordic ruin at random from anywhere in Skyrim, not just near the farmhouse
(user decision 2026-11-18), and resets the boss's cell before the player arrives. A ruin qualifies
when its location:

- has `LocSetNordicRuin` and `LocTypeClearable`;
- has a `Boss` location ref type and a map marker (`MapMarkerRefType`). With the two rules above,
  25 Skyrim locations qualify before the exclusions below (counted from static ref data in
  `Skyrim.esm`, Dawnguard and Dragonborn on 2026-11-18);
- is in one of the nine Skyrim holds, not Solstheim (`GetInCurrentLocFormList` against a list of
  the hold locations; `DLC2SolstheimLocation` is its own root);
- is not reserved by another running quest (the location alias reserves it);
- is not one of the ruins that main or faction quests depend on (`GetIsEditorLocation(X) == 0` for
  each, as Dawnguard's `DLC1RH03` does): Bleak Falls Barrow, Ustengrav, Labyrinthian, Ysgramor's
  Tomb, Skuldafn, Forelhost, and also Saarthal (College), Korvanjund (Civil War) and Dead Men's
  Respite (Bards College).

Cleared ruins qualify too. When the quest starts it resets the boss's cell
(`Boss.GetParentCell().Reset()`), as the vanilla Companions radiant quests do
(`CR02QuestScript.psc:14`), so the boss is alive again. Only the boss's cell is reset: other cells
of a multi-cell ruin keep whatever state they had.

The location alias is filled by "Find Matching Location" with those conditions, not closest-first;
the `Boss` and map-marker reference aliases are filled from it, as in CR05 and `DLC1RH03`.

## The adventure

The quest's name is **"The Pure Goo Suit"**. Nicole becomes a temporary companion through a quest
alias with its own follow package, the way vanilla quest companions work. She does not join
`CurrentFollowerFaction` and does not take the player's follower slot. She is made a player
teammate for the adventure only (`SetPlayerTeammate(true, false)`, as the Companions radiant
partner in `CR12QuestScript.psc:20` does), so she fights alongside the player and travels with
them; the teammate flag is cleared when she heads home. She is already essential. She keeps her current outfit (Black Soul-Goo
catsuit, gloves and ballet boots; Warded collar, cuffs and belt).

Objective: "Kill the leader of <ruin>", targeting the ruin's map marker and then the boss.

**Leaving early.** If the player leaves the ruin's location before the boss is dead, Nicole stops
following, goes to the ruin's map marker and waits there, as vanilla followers do when told to wait.
This only applies once the player has been inside the ruin: leaving the farmhouse on the way there
does not count. The objective "Return to Nicole at <ruin>" is shown. Talking to her resumes the adventure:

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

- **Recruiting** uses vanilla's own "Follow me. I need your help." topic,
  `DialogueFavorGenericFollowBranchTopic` (`Skyrim.esm` `0B0EE6`, quest `DialogueFavorGeneric`). Its
  INFO needs `PotentialFollowerFaction` (`05C84D`), `GetRelationshipRank` >= 1, no current
  follower (`PlayerFollowerCount` == 0) and a voice type in `VoicesFollowerNeutral`, which includes
  her `FemaleSultry`. When the quest completes, its script adds her to `PotentialFollowerFaction`
  and raises her relationship rank with the player to 1 if it is lower, so the topic never
  appears earlier. Her responses there are vanilla's voiced generic ones ("Lead the way.", or
  "Looks like you've already got someone with you.").
- **"Of course."** at the end of the quest calls `DialogueFollowerScript.SetFollower` on her when
  `PlayerFollowerCount` is 0, as vanilla's recruit fragment does. `SetFollower` raises her rank to
  3, makes her a teammate and fills vanilla's Follower alias.
- **Dismissing** uses vanilla's `DialogueFollowerDismissTopic` (`05C80C`, "It's time for us to part
  ways."). A Nicole INFO is ordered ahead of the generic `07A1EA`, conditioned on `GetIsID` Nicole
  and `CurrentFollowerFaction` == 1, and repeats the generic fragment (`DismissFollower(0, 0)`
  unless she is already in `DismissedFollowerFaction`):

  > I'll be back at the farm doing research if you need me. Be safe.

- **Vanilla rules that come with it:** a follower told to wait is dismissed after 72 game hours,
  and a follower who enters combat with the player is dismissed (`FollowerAliasScript.psc`).
- **Packages.** While she follows, vanilla's Follower alias gives her `PlayerFollowerPackage`,
  which overrides her own packages. `DismissFollower` just clears the alias, so her code-owned
  schedule and sleep packages take over again and walk her home. The sleep package's door-lock
  flags stay cleared.
- **Gag speak.** Her own gag branch (priority 50) is still chosen ahead of DD's follower branch.
  She stays in `zadDisableDialogueFaction`, so Devious Interests still skips her.
- **Unforgiving Devices** treats members of `CurrentFollowerFaction` as followers
  (`UnforgivingDevicesMain.psc:1493`): opening her device list goes to UD's help menu with
  commands allowed, and her device messages show at any range. Her quest devices must still refuse
  every unlock and struggle route from that menu (play-test item).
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

Black needs no coloring ingredient. Ingredients: `IngotEbony` (`Skyrim.esm` `05AD9D`),
`MountainFlower01Red` (`077E1D`), `TundraCotton` (`03F7F8`), `SoulGemBlackFilled` (`02E504`) and
`UD_ConcentratedBlackGoo`. The recipes create the armored inventory records ("Light Red
Soul-Goo Catsuit" and so on).

## Implementation

The quest record is `GooBelt_PureGooSuit`, not start-game-enabled, built like `GooBelt_PureGooBelt`:
a quest script, a player alias, a Nicole alias, plus the ruin location alias and its boss and
map-marker reference aliases, and the FormList of the nine hold locations.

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
- **Restart**: the quest has no Run Once flag. `Stop()` then `Start()` refills its aliases (as vanilla
  `Survival_HeatCheck.psc:73` relies on); the script resets its own state variables on start.
- **Records**, with FormIDs allocated in `tools/GooBelt.Records/Data/FormIds.cs` (next free = highest
  + 1): the quest; companion follow and wait packages; the recipe-unlock global; 24 forge COBJs named
  `GooBelt_Recipe_SoulGoo<Class><Color><Piece>`; the dialogue topics and INFOs; the Nicole response
  INFO in vanilla's dismiss topic.

- **Dying boss while she waits.** If the boss dies while Nicole is waiting, she resumes following
  (companion state 1), the wait objective hides and the 24-hour backstop starts, as after a normal
  kill (`GooBelt_PureGooSuitQuestScript.BossKilled`).
- **No stage fragments.** Stage logic lives in script functions on the quest script, not in QF stage
  fragments, so a console `setstage` changes the stage but does not run it. Play the dialogue instead.
- **Journal text.** The quest name, description, stage log entries and objectives are in
  `Records/PureGooSuit.cs:85-109`. The ruin alias has no `StoresText` flag; the objective and log
  text use `<Alias=Ruin>`.
- **Ruin alias conditions** (`Records/PureGooSuit.cs`, `Data/GameForms.cs`): `LocationHasKeyword`
  `LocSetNordicRuin` and `LocTypeClearable`, `LocationHasRefType` `Boss`, `GetInCurrentLocFormList`
  `GooBelt_PureGooSuitHolds`, and `GetIsEditorLocation` == 0 for each of nine exclusions. The
  Boss and RuinMarker reference aliases are required (no Optional flag), so the quest fails to start
  without a boss and a marker.
- **The nine holds** (`GooBelt_PureGooSuitHolds`, `Skyrim.esm`): Whiterun `016772`, Haafingar
  `016770`, The Rift `01676C`, Eastmarch `01676A`, The Reach `016769`, Falkreath `01676F`,
  Hjaalmarch `01676E`, The Pale `01676D`, Winterhold `01676B`.
- **The nine exclusions** (`Skyrim.esm`): Bleak Falls Barrow `018EE9`, Ustengrav `0192BF`,
  Labyrinthian `019262`, Ysgramor's Tomb `019265`, Skuldafn `0192AB`, Forelhost `01917A`, Saarthal
  `019299`, Korvanjund `019261`, Dead Men's Respite `019161`.
- **Companion packages.** Global `GooBelt_PureGooSuitCompanionState` (`0x00094A`: 0 none, 1 follow,
  2 wait) gates two packages on Nicole's quest alias: the follow package `0x00094B` (a copy of vanilla
  `PlayerFollowerPackage` `05C84B`) and the wait package `0x00094C` (a Sandbox copy of `101CD0`
  centered on the RuinMarker alias, radius 512).
- **Dismiss override.** `GooBelt_PureGooSuit` overrides vanilla `DialogueFollowerDismissTopic`
  (`05C80C`) holding only our INFO `0x000964`; the copied topic's responses are cleared, since
  Mutagen's `DeepCopy` carries them.
- **Outfit.** `GooBelt_QuestController.IsRedOutfitDue` is true from suit stage 70; `EquipNicoleSet`
  and the pickpocket set-piece check use the red Light pieces then.
- **Dialogue and IDs.** The wearing-topic offer INFO `0x00094E` is ordered ahead of the original
  `0x000923`; the quest's records run `0x000948`-`0x000964` (`Data/FormIds.cs`), and the next free ID is
  `0x000965`. The recipes are `0x000930`-`0x000947`, unlocked by `0x00092F`.
- **Verifier**: `Verify/PureGooSuitVerifier.cs` (quest, aliases, packages, dialogue, conditions) and
  `Verify/SoulGooRecipesVerifier.cs` (the 24 recipes).

## Probe results (2026-11-18)

Verified against `Skyrim.esm`, Dawnguard, Dragonborn and the vanilla and UD script sources, and
recorded above: follower INFO coverage of `FemaleSultry`, the recruit and dismiss topics and their
conditions, the dismiss INFO ordering, the ruin conditions, the ingredient FormIDs, and UD's follower
handling. Still reasoned, unverified, and play-test items (TESTPLAN PS1-PS16):

- quest stages and objectives reset on `Start()` after `Stop()` (CK wiki: Run Once "prevents the
  Quest from being reset when it starts");
- `IsInLocation` includes child locations, and the timing of `OnLocationChange`;
- a teammate with an alias follow package comes along on fast travel;
- the wait package keeps Nicole at the marker;
- the dismiss override's missing FULL merges with the master, and its INFO is ordered ahead of
  `07A1EA` with no PNAM;
- swapping the Black pieces for the Red ones does not trip the Soul-Goo monitor;
- a completed but still running quest answers `GetQuestRunning` == 1;
- `Cell.Reset` respawns the boss;
- `GetInCurrentLocFormList` and `GetIsEditorLocation` match a candidate location through its parent
  chain in a "Find Matching Location" alias;
- `GetRelationshipRank` with a null target compares against the player.
