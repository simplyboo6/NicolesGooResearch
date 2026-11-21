# The Pure Goo Suit quest

Specified 2026-11-18. Implemented in 0.3.117, fixed to Yngol Barrow in 0.3.120; in-game acceptance pending (TESTPLAN PS1-PS25). Follows [The Pure Goo Belt](the-pure-goo-belt.md).

Nicole wants to field-test the Black Soul-Goo suit she made after the Pure Goo Belt failed to
evolve. She joins the player as a temporary companion to test it in Yngol Barrow, the barrow next to her farmhouse. The suit keeps her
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

- **"Okay"** with no restraints: Nicole says (user decision 2026-11-19, replacing "Let's see what
  this suit can do."):

  > Wonderful. You'll need protecting too, so I made you a suit of your own.

  > Hold still while I seal you in. Only I can take it off, so don't lose me in there.

  > The inner door takes a coral dragon claw, so keep an eye out for one inside.

  The quest starts, with its aliases forced to Yngol Barrow ([The ruin: Yngol Barrow](#the-ruin-yngol-barrow)),
  and she locks [the player's suit](#the-players-suit) on the player. The forced aliases always fill,
  so there is no "no ruin" fallback and no player-facing failure text; if `Start()` fails anyway the
  script only writes a `Debug.Trace` line and nothing is locked on. The offer stays.
- **"Okay"** while wearing any device that carries `zad_Lockable`: Nicole says "I can't start the
  test while you're wearing any restraints." Nothing is removed, the quest does not start, and the
  offer stays. This is the same check The Pure Goo Belt uses.
- **"Maybe later"**: Nicole says "Suit yourself. I'll be here when you're ready." The offer stays.

Asking the topic again repeats all five lines. The five-line version shows while this quest is not
running (`GetQuestRunning`, so a quest stopped by the wait timeout offers again); while it runs,
before stage 70, the topic gives the original four lines. Once stage 70 is reached the topic is retired,
because she no longer wears the black suit.

## The ruin: Yngol Barrow

User decision 2026-11-19, replacing the random ruin pick: the quest always uses Yngol Barrow, next
to Nicole's farmhouse. Verified in `Skyrim.esm` (probe 2026-11-19):

- `YngolBarrowLocation` `0192C9` (parent `WinterholdHoldLocation`) has a single interior cell,
  `YngolBarrow01` `0151F5`, and the map marker reference `YngolBarrowMapMarker` `016271`.
- The only `Boss` location-ref-type reference is `0B797E` (persistent, base `LvlDraugrAmbushBossMale`
  `0B7989`), "Yngol's Shade" while vanilla `dunYngolBarrowQST` `0434A3` runs.
- The barrow's other 11 draugr are disabled by vanilla design, so the boss is the only enemy. The
  user accepts a single boss fight, and the objective reads "Defeat the guardian of Yngol Barrow".
- The Coral Dragon Claw door is not handled by script; the "Coral Dragon Claw hint" below tells the player what it needs.

The `Ruin` alias is a specific-location alias forced to `YngolBarrowLocation` (Stores Text kept, no
Find Matching conditions), and the `Boss` and `RuinMarker` aliases are forced to `0B797E` and
`016271`. **None of the three reserves anything.** Vanilla's `dunYngolBarrowQST` starts on the
player's first entry and its location alias 10 lacks `AllowReserved`, so reserving the location would
probably keep it from starting (UESP bug: a generic draugr and no Helm of Yngol). The boss is not
reserved either.

### Coral Dragon Claw hint

The barrow's inner door takes a coral dragon claw. The barrow's own claw sits past the pillar-puzzle gate (the clue book is on the
dead scholar; probe of `Skyrim.esm`, 2026-11-19), and Birna in Winterhold sells one at Birna's Oddments (UESP). Offering to buy
Birna's claw disables the barrow's copy (vanilla `FreeformWinterholdA` fragment), which is why the hint names the barrow first.
Nicole says so in two places (user-approved text, 0.3.121):

- the third line of "Okay" (above);
- a quest topic, shown only at stage 10 with Nicole as the subject, in its own branch of the suit quest's view like the other quest topics:

  > Player: How do we get past the inner door?

  > It needs a coral dragon claw. There's usually one in the barrow, past the pillar puzzle.

  > If someone's taken it, Birna in Winterhold sells one. Her shop is Birna's Oddments.

  No fragment; the topic ends nothing and can be asked repeatedly.

When the quest starts it resets the boss's cell (`Boss.GetParentCell().Reset()`), as the vanilla
Companions radiant quests do (`CR02QuestScript.psc:14`), so the boss is alive again on later runs.
Later runs (reasoned, unverified): once the vanilla quest has stopped, the boss returns as a plain
draugr boss, and the claw door stays open.

## The adventure

The quest's name is **"The Pure Goo Suit"**. Nicole becomes a temporary companion through a quest
alias with its own follow package, the way vanilla quest companions work. She does not join
`CurrentFollowerFaction` and does not take the player's follower slot. She is made a player
teammate for the adventure only (`SetPlayerTeammate(true, false)`, as the Companions radiant
partner in `CR12QuestScript.psc:20` does), so she fights alongside the player and travels with
them; the teammate flag is cleared when she heads home. She is already essential. She keeps her current outfit (Black Soul-Goo
catsuit, gloves and ballet boots; Warded collar, cuffs and belt) and puts on the Black Soul-Goo hood
when the adventure starts. She takes the hood off again when she heads home (companion state 0),
whichever way that happens. She also puts the hood on whenever she enters combat in the Soul-Goo or Red outfit (from
The Pure Goo Belt stage 60) and takes it off 10 real seconds after combat ends, unless she is back in combat or the
adventure still needs it. Each change is a UD lock or unlock, so the hood shows a moment after combat starts and goes a
moment after the 10 seconds.

Objective: "Defeat the guardian of <ruin>" (user decision 2026-11-19), targeting the boss. The ruin
alias must have the Stores Text flag, or text replacement shows "[...]" (seen in 0.3.117).

### The player's suit

A quest-only set of four pieces, **Nicole's Spare Soul-Goo Catsuit, Gloves, Ballet Boots and Hood**:
copies of the Black Soul-Goo pieces ([Soul-Goo set](../devices/soul-goo.md)) that look and block
the same. Only this quest uses them, and nothing else in the game gives them out. Like the
Prototype Soul-Goo Chastity Belt, they have no Locks section and the Soul Key is refused, so only
Nicole can remove them. Item description: "Nicole's spare suit of pure goo, shaped with a soul gem.
Only she can open it."

Nicole removes them in [After the boss](#after-the-boss), or through the fallback topic below, and
keeps them: they leave the player's inventory (user decision 2026-11-19). Her removals run through
`GooBelt_RemovalAuthorized`, as The Pure Goo Belt's do.

**Fallback.** If the player still wears any of the spare pieces while the adventure is over (the
quest is stopped by the wait timeout, or is at stage 60 or later), Nicole has a topic:

**"Can you get me out of this suit?"**

> Of course. Hold still.


**Leaving early.** If the player leaves the ruin's location before the boss is dead, Nicole stops
following, goes to the ruin's map marker and waits there, as vanilla followers do when told to wait.
This only applies once the player has been inside the ruin: leaving the farmhouse on the way there
does not count. The objective "Return to Nicole at <ruin>" is shown. Talking to her resumes the adventure:

**"Let's carry on."**

> Lead the way.

If she is left waiting for 72 game hours, she goes home, the notification "Nicole has returned to
the farmhouse." is shown, and the quest stops. Her offer becomes available again, and accepting it
starts a new run.

## After the boss

When the boss dies, the objective becomes "Talk to Nicole". She keeps following until the player
leaves the ruin's location, or for at most 24 game hours. After that she heads home on her own, and
the objective follows her there. This is the backstop that stops her becoming a permanent companion
if the player never speaks to her.

**"How did the test go?"**

> Fairly well. It kept us both safe from the traps, but without any armor it's no use.

> Hold still and I'll let you out of yours.

> I'm going to head home and do some research. Why don't you come visit in a few days?

She removes the player's suit, stops following and goes home. Objective: "Visit Nicole in a few
days", with no quest marker.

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

- **"Of course."**: "Let's go." (user decision 2026-11-19, replacing "I'd love to. Exploring with
  you is always a joy."). She becomes the player's
  follower through the vanilla follower system. If the player already has a follower, she says
  instead "You already have someone with you. Come and find me when you're on your own."
- **"Maybe later."**: "Suit yourself. I'll be here when you're ready."

The quest completes either way.

## Follower

From the end of the quest Nicole is a normal vanilla follower (user decision 2026-11-18, replacing
the 2026-11-15 rule in [npcs-and-places.md](../npcs-and-places.md#gag-speak) that she never joins
`CurrentFollowerFaction` or becomes a teammate).

- **Her own follower quest.** Her voice type `GooBelt_NicoleVoice` is not in vanilla's `VoicesFollowerNeutral` list, so none
  of vanilla's follower INFOs apply to her. The quest `GooBelt_NicoleFollower` (`0x9A4`, start-game-enabled, priority 60)
  copies the ones she needs, conditions and fragments from `Skyrim.esm`, with her own voiced lines, so no vanilla topic is
  overridden. Every INFO has `GetIsID` Nicole. Her fragments are `TIF_GooBelt_NicoleFollower*`; the follow, wait and
  re-recruit ones take vanilla's `DialogueFollower` quest (`0750BA`) as `pDialogueFollower`.
- **Menu topics** (player prompts, vanilla's priorities; all need `CurrentFollowerFaction` == 1 unless noted):
  - "Follow me." (95): not a potential hireling and `WaitingForPlayer` == 1. She says "Right behind you."
  - "Wait here." (95): not a potential hireling and `WaitingForPlayer` == 0. She says "I'll be here. Try not to get yourself
    sealed into anything."
  - "I need to trade some things with you." (25): not a potential hireling. She says "What do you need me to carry? Mind the
    soul gems." and the inventory opens.
  - "I need you to do something." (75): enters favor mode. She says "Of course. What is it?"
- **Favor mode.** While `IsInFavorState` == 1, a blocking branch with no prompt (vanilla's
  `DialogueFollowerDoingFavorBlocking`) plays "Did you still need something?" when the dialogue opens, with the choices "Yes.
  Let me show you." ("Show me.", favor mode stays on) and "No. Never mind." ("All right.", ends favor mode). Her favor
  answers are vanilla's Favors-category subtypes with one INFO each: SHOW "What do you need?", AGRE "Consider it done.", REFU
  "No. Not that.", FEXT "Anything else?" (not at the Shrine of Boethiah) and MREF "Absolutely not."
- **Re-recruiting** after dismissal uses her own copy of "Follow me. I need your help." (`Skyrim.esm` `0B0EE6` with INFOs
  `0B0EE9` and `05C829`). It needs not a potential hireling, `PotentialFollowerFaction` (`05C84D`), `GetRelationshipRank` >= 1
  and `CurrentFollowerFaction` == 0, and `PlayerFollowerCount` == 0 for "I was hoping you'd ask. Lead the way." (which calls
  `SetFollower`) or == 1 for "You already have someone with you. Come and find me when you're on your own." When the quest
  completes, its script adds her to `PotentialFollowerFaction` and raises her relationship rank with the player to 1 if it is
  lower (`GooBelt_PureGooSuitQuestScript.psc:437-440`), so the topic never appears earlier.
- **Follower greetings and goodbyes** (HELO and GBYE, as vanilla's `0284F6` and `026B30`): waiting (`WaitingForPlayer` == 1)
  "Are we heading out?" or "Ready when you are."; following "I'm right here.", "Still with you." or "Something on your mind?"
  (the hellos also need not a current hireling). Goodbyes: waiting "I'll stay put, then."; following "Lead on." or "After you."
- **Staged greetings** when she is not a follower (`CurrentFollowerFaction` == 0), by `GetStage` of the two quests (completion
  is stage 100):
  - A, Goo Protection < 100: hello "What now?" or "If you're here about the belt, make it quick."; goodbye "Close the door on your way out."
  - B, Goo Protection >= 100 and The Pure Goo Suit < 100: hello "Back again? Good. I have notes to compare." or "Mind the
    forge. It's still hot."; goodbye "Try not to break anything I made." The forge line also needs `GetInCell` on her house
    interior `GooBeltNicoleHouseInterior`, so it plays only inside the house; outside it only the other line is valid.
  - C, The Pure Goo Suit >= 100: hello "There you are. I was starting to wonder." or "Come in. I've missed having someone
    to talk to."; goodbye "Be careful out there."
- **Detection barks** (while she follows, `CurrentFollowerFaction` == 1): NOTC "Stay close. Don't let them touch the goo.",
  "Here they come!" or "You picked the wrong researcher."; COTN "Is everyone in one piece?" or "That's done. Let me catch my
  breath."; ALTN "Must have been nothing."; LOTN "Gone. Or hiding. Neither is comforting." Each needs `GetRandomPercent` <= 35, the
  limiter vanilla uses on most of its NOTC and COTN barks, so she does not comment on every fight. She has no attack, hit or
  death grunts, which is accepted. A non-follower Nicole does not bark at home.
- **No gag, no speech.** Every greeting, goodbye, favor answer and bark has `WornHasKeyword` `zad_DeviousGag` (`Devious Devices - Assets.esm` `007EB8`) == 0 on her, as does
  the favor-blocking INFO (DD's gag branch is blocking at priority 50, so our priority-60 blocking branch must not let a
  gagged Nicole speak). Her gag speak is in [npcs-and-places.md](../npcs-and-places.md#gag-speak).
- **Allow Default Dialog is off** on her voice type on purpose. With the flag she becomes eligible for the zero-condition
  generic INFOs of other voice types (about 618 in `Skyrim.esm`), which would play silent. Without it, a topic that is
  missing for another reason shows up as a failure rather than a silent stock line.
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

### Location comments

Specified 2026-11-19 (user decisions: vanilla trigger boxes only, no `OnLocationChange`, no new
triggers, no custom voice type). While she follows, Nicole comments at vanilla's follower-comment
trigger boxes with her own lines instead of the stock ones, the way Serana does.

**How vanilla does it** (probed in `Skyrim.esm`/`Dawnguard.esm`/`Dragonborn.esm` with Mutagen,
2026-11-19):

- About 180 placed triggers run `WICommentTriggerScript` (base `defaultWICommentTRIG`:
  `FollowerFaction` = `WIFollowerCommentFaction`, `FollowerPackage` = `PlayerFollowerPackage`).
  An actor in that faction or running that package fires the trigger once; it disables its linked
  ref and sends `CommentKeyword.SendStoryEvent(akRef1 = actor)`. The keywords are
  `WICommentEntrances` (15 triggers), `WICommentSetPiece` (63, views) and `WICommentDanger` (85).
  All are in dungeons or wilderness, with none in cities, inns, the College or Blackreach. Yngol Barrow
  has one of each.
- The Script Event node holds the single quest node `WIFollowerCommentNode` (flags 0, so the event
  is not shared on). It tries its quests in order. `Skyrim.esm` lists `FollowerCommentary01`-`03`
  (`04C49D`, `04C6EB`, `04C727`). `Dawnguard.esm` overrides the node and puts Serana's
  `DLC1NPCCommentary03`, `02`, `01` first, gated by a `DLC1NPCMentalModel` quest variable.
- Each commentary quest's event condition is `GetEventData` keyword. Its one alias is filled from
  event Ref1 and needs `PotentialFollowerFaction`, which Nicole has. Its lines are `GetIsVoiceType`
  gated, entrance lines also use `LocationHasKeyword` (e.g. `LocSetCave`), and one scene plays a line.
- `FemaleSultry` (Nicole's voice before 0.3.124) has five stock lines here ("What a sight...", "I smell blood.", "Oh, look. A Nordic
  ruin.", "A dwarven city. A place of mystery and death.", "Look, a cave. An exciting place to
  venture, if you know what you're doing.").

**Design.**

- Vanilla comment triggers fire only for actors in `WIFollowerCommentFaction` or running the vanilla
  `PlayerFollowerPackage`. During the adventure Nicole runs our copy `GooBelt_PureGooSuitFollowPackage` (`0x94B`) and is
  not a vanilla follower, so triggers do not fire for her until she becomes a normal follower after the quest completes.
- Three quests, `GooBelt_NicoleCommentaryEntrances`, `GooBelt_NicoleCommentarySetPiece` and
  `GooBelt_NicoleCommentaryDanger`, not run-once.
  Each has a Script Event start condition `GetEventData` keyword = its keyword and one alias,
  Nicole, filled from event Ref1 with the single alias condition `GetIsID` Nicole. Nicole never
  speaks a vanilla commentary line (user decision 2026-11-19): whenever she fires a trigger our
  quest starts and takes the event, and if none of her lines matches (an uncovered entrance such
  as a cave or fort, or she is gagged) she stays silent. Every line carries `GetIsID` Nicole and
  `WornHasKeyword` `zad_DeviousGag` == 0. Other followers fail the alias and fall through to
  Serana's and vanilla's quests unchanged.
- If one of our quests is still running when she fires another trigger of the same type, the
  Story Manager cannot start it and the event would fall through to a vanilla line. The quest
  therefore stops as soon as its line ends. The stock line can still play if the same trigger type
  fires again within those few seconds, an accepted gap (closing it would mean overriding the three
  vanilla quests too).
- `WIFollowerCommentNode` is overridden in our plugin (Dawnguard is already a master) with our three
  quests first, then Dawnguard's six in Dawnguard's order. This is the one vanilla-record override
  the feature needs. Another mod that overrides the same node conflicts, and the last one loaded wins.
- Our lines are conditioned on `GetIsID` and are voiced (0.3.124, `GooBelt_NicoleVoice`); the stock `FemaleSultry` lines never
  apply to her.
- Each quest plays its line through a generated one-line scene copied from vanilla's
  `WIFollowerChatter01Scene` (`04C6D3`): Begin on Quest Start, Stop Quest on End, one dialogue
  action on a Scene-category topic. Vanilla's scene fragment only writes a commented-out trace, so
  ours has no script. Built in 0.3.123 (`Records/DialogueNicoleCommentary.cs`).

**Lines** (random within each group; specific-place lines are ordered first):

| Quest | Condition | Line |
| --- | --- | --- |
| Entrances | `GetInCurrentLoc` `YngolBarrowLocation` | Yngol Barrow. The goo traps are still in there, and so are the draugr. They always come back. |
| Entrances | `LocationHasKeyword` `LocSetNordicRuin` | Another barrow. If these draugr are anything like Yngol's, they won't stay dead. |
| Entrances | `LocationHasKeyword` `LocSetDwarvenRuin` | The Dwemer bound metal without any goo. I'd trade every note I own to know how. |
| Entrances | `LocationHasKeyword` `LocSetDwarvenRuin` | Dwarven scrap smelts down into ingots. My smelter could use the work. |
| Entrances | `LocationHasKeyword` `LocTypeFalmerHive` | Falmer are blind, but their hearing is sharp. Tread lightly. |
| Entrances | `LocationHasKeyword` `LocTypeFalmerHive` | Where there are Falmer, there are chaurus. Mind their spit. |
| Entrances | `LocationHasKeyword` `LocTypeWarlockLair` | Warlocks. If they've been filling black soul gems, I want them. |
| Entrances | `LocationHasKeyword` `LocTypeVampireLair` | If one bites you, cure it within three days. I'm not studying vampirism too. |
| SetPiece | `GetInCurrentLoc` `YngolBarrowLocation` | Every time I come back here, I tell myself it's for the research. |
| SetPiece | none | Two years in a farmhouse with my notes. I'd forgotten Skyrim could look like this. |
| Danger | `GetInCurrentLoc` `YngolBarrowLocation` | Mind the goo traps. I've seen what they do to someone without a suit. |
| Danger | none | Careful. The last time I ignored a feeling like this, someone else paid for it. |

Entrance coverage (location keywords of the 15 vanilla entrance-trigger locations, probed 2026-11-19): Yngol Barrow and
Bloodskal Barrow (Nordic ruin), Kagrenzel (Dwemer ruin and Falmer hive, so one random group of four), Boulderfall Cave and
Highpoint Tower (warlocks), Redwater Den (vampires). The other eight (bandit, animal and plain caves, Moesring Pass,
the Volkihar dungeon) have no line and she stays silent. View (63) and danger (85) triggers always have a line.

Lore checks: draugr "always come back" and the goo traps come from her journal
([goo-protection.md](goo-protection.md)); "two years" is 4E 199 to 4E 201; Sanguinare Vampiris
turns after three days and any cure disease works; Dwarven scrap smelts into Dwarven metal ingots.

**Not yet verified in game (reasoned, unverified; tracked in `PLAN.md` "Active known-unknowns"):** whether two quests listed in one node are tried in order
until one starts; whether `LocationHasKeyword` sees a parent location's keywords in sub-cells;
whether Fuz Ro D-oh covers lines played by `Say` or a scene; whether a spent trigger re-arms on
cell reset.

## Nicole's worn pieces (0.3.118)

Play-test of 0.3.117: once Nicole was a follower, UD's help menu let the player unlock her Warded
cuffs with their own Soul Key, and she was left stuck in an animation loop. UD lists every device
registered on an actor and has no flag that hides one, and UD's trade handler opens the same menu
when a worn device's inventory item is taken.

So in every outfit state, Nicole wears **her own quest-unique copies** of each device (user decision
2026-11-19): real DD/UD devices with the source device's look, keywords and effects, plus
`zad_QuestItem`, named with the prefix "Nicole's " (e.g. "Nicole's Warded Goo-Steel Collar"). They
have no Locks section and are always sealed: every key, lockpick, struggle, cut and repair route is
refused for every actor, and only the mod's own authorized swaps remove them. Their inventory
records are ordinary playable records (user decision 2026-11-19): the pieces are visible in her
inventory and trade menu but cannot be removed, because a piece the player takes is returned to her
(`GooBelt_NicoleScript.OnItemRemoved`). The Warded copies never start or extend a lockout and have no ward charm. The copies
cover the Goo-Steel belt, the five Warded pieces (since 0.3.126 she wears the Goo-Steel belt and the Warded bra never, and the Warded belt only in the Soul-Goo outfit;
in the Warded stage she wears only the collar and cuffs), the Black Soul-Goo catsuit, gloves, ballet boots
and hood, and the Light Red catsuit, gloves and ballet boots. Saves from before 0.3.118 are not
supported for Nicole's devices: nothing swaps the real devices an earlier build gave her. The spare
suit is deleted when Nicole removes it. Her pickpocket recovery ignores UD's own item moves, so it
cannot race a UD operation again. Every piece that comes off her (the hood, the swapped Black, Goo-Steel or bra pieces)
goes through UD's authorized unlock with the mod's removal token, like the player's spare suit, never a plain item removal, and every
piece that goes on her is locked through DD's lock flow (`zadLibs.LockDevice`, one piece at a time, waiting for UD's device-locked
event) so UD registers it and the authorized removal finds it. A stolen piece is pulled back and re-equipped through the same path. UD's
own removal is given up to 10 seconds to finish before the mod forces its cleanup. Every one of Nicole's rendered pieces carries DD's `zad_NoHide`
keyword (user decision), so DD NG's hider never hides her devices; she wears no normal armor over them except her robes before the Soul-Goo outfit, which are allowed to show.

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

The same global also unlocks two belt recipes (0.3.128), at the forge with no perk requirement: the Red Soul-Goo Chastity Belt
(1 filled Black Soul Gem, 1 Concentrated Black Goo, 1 Red Mountain Flower) and the White Soul-Goo Chastity Belt (the same with 1 Tundra
Cotton).

Black needs no coloring ingredient. Ingredients: `IngotEbony` (`Skyrim.esm` `05AD9D`),
`MountainFlower01Red` (`077E1D`), `TundraCotton` (`03F7F8`), `SoulGemBlackFilled` (`02E504`) and
`UD_ConcentratedBlackGoo`. The recipes create the armored inventory records ("Light Red
Soul-Goo Catsuit" and so on).

## Implementation

The quest record is `GooBelt_PureGooSuit`, not start-game-enabled, built like `GooBelt_PureGooBelt`:
a quest script, a player alias, a Nicole alias, plus the ruin location alias and its boss and
map-marker reference aliases, all forced to Yngol Barrow records and none reserving.

| Stage | Trigger | Objective |
| --- | --- | --- |
| 10 | "Okay" accepted; Yngol Barrow aliases filled; player's suit locked; Nicole follows in her hood | Defeat the guardian of <ruin> |
| 50 | Boss dead | Talk to Nicole |
| 60 | "How did the test go?" chosen; player's suit removed; start time recorded | Visit Nicole in a few days (no marker) |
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
  `Records/PureGooSuit.cs` (objective 10, objective 60 with no target). The Ruin alias has
  `StoresText`, so `<Alias=Ruin>` resolves in the objective and log text.
- **Ruin aliases** (`Records/PureGooSuit.cs`, `Data/GameForms.cs`): `Ruin` has `SpecificLocation` =
  `YngolBarrowLocation` (`0192C9`) and `StoresText` only; `Boss` and `RuinMarker` have `ForcedReference`
  `0B797E` and `016271`. No alias carries a reserve flag or conditions. The holds FormList (retired
  FormID `0x000949`, no longer generated) and the nine ruin exclusions were removed.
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
  `0x000923`; the quest's records run `0x000948`-`0x000964` (`Data/FormIds.cs`); 0.3.118 adds `0x000965`-`0x00098A`
  (above), so the next free ID is `0x00098B`. The recipes are `0x000930`-`0x000947`, unlocked by `0x00092F`.
- **The player's spare suit.** Four DD/UD pairs `0x000965`-`0x00096C`
  (`GooBelt_Spare{Catsuit,Gloves,Boots,Hood}_{Inventory,Rendered}`), copies of the Black pieces with `DeviceSpec.NoLocks`
  (no `UD_LockList`), `KeyUnlockable` false, `ObeysPureGooSuitLock` (sealed while the player StorageUtil
  `GooBelt_PureGooSuitLocked` is set) and an obey-only Warded lockout (it never starts one). The rendered records are the
  last entries of the four Soul-Goo rendered form lists. `FitSuit` fits them through `GooBelt_Utils.FitDeviceAndWait`
  after `Start()` succeeds and again on load at stage 10; `RemoveSuit()` removes them with `GooBelt_RemovalAuthorized`
  and destroys them. The Okay refusal INFO is `0x00096D`; the fallback topic is `0x00096E`-`0x000970` on `GooProtection`,
  with `TIF_GooBelt_PureGooSuitRemove.psc`.
- **Nicole's hood.** `GooBelt_QuestController.IsHoodDue` is true while the companion state is above 0, or while the combat flag
  is set (0.3.127): `GooBelt_NicoleScript.OnCombatStateChanged` calls `SetNicoleInCombat`, which sets the flag and fits the
  hood when combat starts, and arms a 10 real-second `RegisterForSingleUpdate` (the controller's only `OnUpdate`) when it ends;
  `OnUpdate` clears the flag unless she is in combat again, then `SetNicoleHood` removes the hood if the adventure does not
  need it. Only while the Soul-Goo or Red outfit is due. `ResetNicoleCombatHood` clears a stale flag when she loads. The hood
  comes off whenever the state returns to 0 and she is out of combat.
- **Nicole's own devices.** Thirteen quest-unique DD/UD pairs `0x000971`-`0x00098A`
  (`GooBelt_Nicole<Piece>_{Inventory,Rendered}`, `Records/Items/NicoleDevices.cs`): GooSteelBelt, WardedBelt, WardedBra,
  WardedCollar, WardedArmCuffs, WardedLegCuffs, BlackCatsuit, BlackGloves, BlackBoots, BlackHood, RedCatsuit, RedGloves,
  RedBoots. Named "Nicole's " + the source name, `zad_QuestItem`, `NicoleOnly`, `NoLocks`, `KeyUnlockable` false,
  playable inventory records (visible in her inventory and trade menu), no Warded lockout or charm wiring. `IsUdForcedRemoval` ignores `UD_blockSlotUpdate` for
  `NicoleOnly` devices (`GooBelt_DeviceRenderScript.psc:149-151`, `GooBelt_BeltRenderScript.psc:32`).
  `GooBelt_QuestController` uses only these pairs; there is no swap of earlier-build devices (saves from before 0.3.118 are not
  supported for them). `GooBelt_NicoleScript.OnItemRemoved` returns a piece the player takes in trade, and ignores removals while `UDLockOperations` > 0,
  `UD_blockSlotUpdate` is set, or the destination is `UDCDmain.EventContainer_ObjRef`
  (`GooBelt_NicoleScript.psc:49-58`).
- **Verifier**: `Verify/PureGooSuitVerifier.cs` (quest, aliases, packages, dialogue, conditions),
  `Verify/SuitDevicesVerifier.cs` (the spare suit and Nicole's own devices) and
  `Verify/SoulGooRecipesVerifier.cs` (the 24 recipes).

## Probe results (2026-11-18)

Verified against `Skyrim.esm`, Dawnguard, Dragonborn and the vanilla and UD script sources, and
recorded above: follower INFO coverage of `FemaleSultry`, the recruit and dismiss topics and their
conditions, the dismiss INFO ordering, the Yngol Barrow records (2026-11-19), the ingredient FormIDs, and UD's follower
handling. Still reasoned, unverified, and play-test items (TESTPLAN PS1-PS25):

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
- vanilla `dunYngolBarrowQST` still starts on the first entry while our quest runs, since we reserve
  nothing, so Yngol's Shade and the Helm of Yngol still work;
- `GetRelationshipRank` with a null target compares against the player.
