# Nicole's Ring

Follows [The Pure Goo Suit](the-pure-goo-suit.md).

After Nicole has traveled with the player for 14 game days, the player can ask to marry her. She
accepts on one condition: the player wears a ring of hers that never comes off. They marry at the
Temple of Mara through the vanilla ceremony, and she locks her ring on the player afterward. The
ring is bound to the ward in her collar: while the player wears it, her collar stays on and the
player decides every other device she wears. She stays a follower, may move into the player's
house, and gives Lover's Comfort.

There is no journal entry: the tracking quest is hidden, and the vanilla courting
quest already shows "Speak to Maramal about arranging your wedding" and "Attend your wedding
ceremony".

Dialogue rules follow [Goo Protection](goo-protection.md#dialogue-style-and-line-lengths): each
response is at most 150 characters, each player topic at most 80. Player lines are in **bold**.
All text uses American spelling and avoids "wife" and "husband", so it works for any player. Every
Nicole line is voiced with `tools/generate-voice.sh`; the mood is given in parentheses.

## Locked decisions

- No Amulet of Mara and no Maramal introduction: our dialogue starts the vanilla courting quest at
  its "agreed to marry" stage.
- The vanilla ceremony, Lover's Comfort and moving her into a house the player owns are kept. The spouse
  store and its income are not.
- Nicole stays a follower after the wedding.
- Her farmhouse does **not** become a player home. If the player chooses not to move her, or owns no house, she
  keeps living there alone on her own AI. No Hearthfire adoption in her house. She never offers `0C57DF`
  (`RelationshipMarriageWeddingSpouseHouse`, "Living with you would be perfect.") or `0C57E7`
  (`RelationshipMarriageFINSpouseHouse`, "Your old place would suit us just fine."): vanilla's "move into the spouse's own house"
  topics, whose fragments move the spouse to FIN's `SpouseHouse` alias and set FIN stage 20, which gives the player the spouse door's
  owner faction, key and bed faction. For Nicole that would make her farmhouse a player home. We do not override either topic and no INFO of ours links to them,
  so she never offers them.
- The ring has no body slot, so it conflicts with nothing. It may show a finger visual (see
  "The ring"); otherwise it is invisible when worn.
- Her Warded collar is the one piece the player can never remove.
- Devices other mods lock onto her are removed and destroyed; devices the player locks on her are
  allowed; quest-flagged devices from other mods are left alone.
- Nether's Follower Framework (NFF) is a soft dependency: the plugin does not master it.
- Divorce (through NFF) removes the ring and revokes the controls.
- The player keeps the vanilla Bonds of Matrimony ring as well: that one is for the public
  ceremony, Nicole's is the private agreement.

## Dependencies

- **HearthFires.esm becomes a master**, inserted between `Dawnguard.esm` and `Dragonborn.esm` to
  match the load order. It ships with every SE/AE install. It is needed because HearthFires owns
  the winning versions of the post-wedding house topics and quest, and the adoption, kidnapping
  and skeever lines below.
- **NFF (soft):** runtime code resolves its forms with `Game.GetFormFromFile` and guards all use
  with `Game.GetModByName("nwsFollowerFramework.esp") != 255`, as Devious Curses is guarded today.
  Without NFF, the vanilla follower system is used and the Elope and Divorce paths never happen.

## Relationship timer

- The hidden quest `GooBelt_NicoleMarriage` is start-game enabled. Its script registers for a
  one-game-hour `OnUpdateGameTime` and also re-checks on game load.
- Time counts only after The Pure Goo Suit is complete (stage 100) and only while
  `Nicole.IsPlayerTeammate()`. That covers following and waiting where the player told her to
  wait, and excludes time when she is dismissed home.
- Each tick adds the elapsed `GameDaysPassed` to a plain float script variable (no script
  arrays; see AGENTS.md). The proposal unlocks at 14.0 days. The counter keeps running but is
  only compared against 14.
- The dialogue conditions do not read the script: GetVMQuestVariable on its variables did not make the proposal show in game (0.3.136).
  The script mirrors its state into three short globals with `SyncGlobals()` (after every state change, at the end of each tick, on game load and
  at init): `GooBelt_NicoleMarriageState` (`000ABF`, the state), `GooBelt_NicoleProposalReady` (`000AC0`, 1 once the counter is at least 14) and
  `GooBelt_NicoleRingControls` (`000AC1`, 1 once the device controls are unlocked). Every condition below is a GetGlobalValue on one of them.

## Proposal

Player topic in `GooBelt_NicoleMarriage`, on Nicole's follower menu. Its conditions:

- `GooBelt_NicoleProposalReady` is 1 (the timer is at least 14 days);
- `GooBelt_NicoleMarriageState` is "none" or "declined";
- the player is not gagged (`WornHasKeyword zad_DeviousGag` on the player is 0);
- neither Nicole nor the player is in `PlayerMarriedFaction` (`0C6472`);
- `RelationshipMarriage` (`074793`) stage 20 is not done, so the player is not engaged to anyone
  else;
- Nicole is not in `MarriageExcludedFaction`.

The dialogue:

- **"Nicole, will you marry me?"**
  1. (warm) "Marry you? I'd hoped you might ask."
  2. (warm) "I'll say yes, but I want one thing from you first."
  3. (warm) "A ring of mine, not the temple's. Once it's on, it stays on."
- **"I'll wear it. Always."** (warm) "Then yes. Speak to Maramal at the Temple of Mara. I'll be there."
  - Fragment, the same as vanilla `TIF__000CDA0A` plus our additions:
    - Add Nicole to `PotentialMarriageFaction` (`019809`). The wedding and post-wedding quests
      will not fill their love-interest alias without it.
    - Add her to `JobMiscFaction` (`051599`). This makes the stage-10 `SpouseShop` skip the store
      (`RelationshipMarriageSpouseHouseScript.psc:196-198`).
    - Add her to `MarriageAskedFaction`, call `RelationshipMarriage` `LoveInterest.ForceRefTo(Nicole)`
      and `SetStage(20)`.
    - Set our state to "engaged".
    - If the player is gagged, show a notification that a gag will block the ceremony vows.
- **"What kind of ring never comes off?"** (warm) "The kind that means something. I'll explain once
  it's on you, I promise." This returns to the two other choices.
- **"I can't promise that."** (warm) "Then I can't say yes. Not yet. Ask me again when you can."
  The state becomes "declined".

The factions are added at runtime, not on her NPC record, so nothing marks her marriageable before
the proposal. Her custom voice type is in no `VoicesMarriage*` list, so the vanilla "Interested in
me?" lines never show for her.

## Vanilla marriage flow (verified in `Skyrim.esm`, `Update.esm` and `HearthFires.esm`)

Per-INFO conditions, fragment code and winning headers are in [the P1 probe results](../../nicoles-ring-probes.md); the build batches copy from there.
`Update.esm` overrides none of the probed topics; `HearthFires.esm` (and for `026AF5`, `Dragonborn.esm`) holds the winning versions.

- **Courting.** `RelationshipMarriage` is start-game enabled. Stages 5, 10 and 15 carry no state.
  Its only objectives are 10 (speak to Maramal) and 20 (attend the wedding). Setting stage 20
  without stage 10 is safe.
- **Booking.** Maramal's "I'd like to have a wedding at the temple." (`026BAA`) checks only that
  the love interest has rank > 0 and is alive, that stage 20 is done and stage 30 is not, and that
  the speaker is Maramal. There is no amulet check.
- **The wedding quest** (`07404E`), stage by stage:
  - 10: dismisses her if she is in `CurrentFollowerFaction` and moves the actors.
  - 100: rank 4, `PlayerMarriedFaction` for both, a Bonds of Matrimony ring each, a second
    dismiss, and the event that starts `RelationshipMarriageFIN`.
- **The post-wedding quest** (`021382`):
  - Lover's Comfort (`PlayerSleepQuestScript.psc:42`) needs FIN running, FIN stage ≥ 10, and the
    player in the same location as her. Any bed qualifies, so it works while she follows.
  - The city house aliases carry sandbox packages that apply when she is dismissed.
- **Following.** The `DialogueFollower` quest (priority 50) outranks FIN (45), so following wins
  over the house packages. *Reasoned:* alias package stacks are ordered by quest priority.

## Engagement and wedding lines

Each line is our own INFO added to the vanilla topic, conditioned on `GetIsID` Nicole plus the
vanilla INFO's other conditions without its voice-type check. The vanilla topics are overridden
holding only our INFOs (as the Pure Goo Suit dismiss override does); their TopicInfo fragments copy
the vanilla fragment.

| Vanilla topic | When | Nicole |
| --- | --- | --- |
| Courting hello `026AF5` (as INFO `026B5B`) | engaged, wedding not booked | (warm) "Have you spoken to Maramal yet? I've already planned what to wear. Within limits." |
| Courting hello `026AF5` (as INFO `0CD87B`) | wedding booked | (playful) "I'll see you at the temple. Try not to be late; I keep careful records." |
| Wedding blocking `075CA1` (as `075CAB`) | wedding day, in the temple | (warm) "I never pictured this in a temple. I pictured it in a laboratory, frankly. This is better." |
| Wedding blocking `075CA1` (as `075CAC`) | the player walked out | (angry) "You asked me. Remember that. Just go." |

- **Winning versions.** `Dragonborn.esm` overrides the courting hello `026AF5` (its header and INFOs win), so our override
  copies that header. USSEP rewrites `075CAB`'s conditions (and leaves `075CAC`'s as they are), so our `075CAB` INFO uses
  conditions that hold with or without USSEP: `GetIsID` Nicole, wedding stage 10 done, stage 150 not done, in the Temple of Mara cell.
- **Vows.** The love interest's vow INFO `07478E` "I do. Now and forever." has no conditions. It is the only INFO of topic
  `074785` and is spoken by scene action 9 in phase 8 of `074791`, which completes on `IsSceneActionComplete(action 9)`; the
  scene's phases have no timers. We ship only her voice and lip files:
  - `Sound/Voice/Skyrim.esm/GooBelt_NicoleVoice/relationsh__0007478e_1.fuz`
  - the file name is verified from the voices BSA.
  - The text stays vanilla, (warm).
- **Gag warning.** On wedding stage 10, if the player wears a gag, show a notification that the
  vows are blocked. The ceremony itself is vanilla and is not altered.

## Jilting (vanilla `RelationshipMarriageBreakUp`, `07431B`)

Our INFOs go in the three break-up topics.

- **What starts it.** Wedding stage 200 (the player walked out or called the wedding off) sets Nicole's relationship rank with the player to
  -2, which fires the quest's `CHRR` event (rank below 0). Its `LoveInterest` alias is an external alias to courting `074793` alias 0
  with no conditions, so Nicole fills it as long as our proposal fragment `ForceRefTo`'d her into the courting alias (as the vanilla
  yes-INFOs do). No faction or rank condition is involved. Stage 0 removes her from `MarriageCourtingFaction` and sets courting stage 250.

| Topic | Nicole | Effect |
| --- | --- | --- |
| Blocking `074315` | (angry) "You left me at the temple. I don't know what to say to you." | none |
| Reconcile `074314` ("It was a mistake. Can we start over?") | (warm) "All right. Because it's you, we'll try again." | the vanilla fragment: break-up stage 100, rank 3, courting faction, courting stage 20 |
| Hurtful `074313` ("I never loved you, anyway.") | (angry) "Then get out of my sight." | the vanilla fragment: break-up stage 200, rank -2, `MarriageExcludedFaction` |

For the hurtful choice, our fragment also:
- dismisses her if she follows;
- removes her from `PotentialFollowerFaction`, which with rank -2 also hides the recruit topic
  (needs rank ≥ 1, `DialogueNicoleFollower.cs:195-197`);
- removes the player from `GooBelt_NicoleHouseFaction`, so the farmhouse is trespass again;
- sets our state to "spurned".

The state is permanent. No later content may undo it without its own design. This is reachable
only after every current quest is complete; a future quest that needs Nicole must check the state.

## The ring is locked on (post-wedding greeting)

FIN's post-wedding forcegreet topic `02E118` gets our INFO. It plays her ring lines before the
usual question:

1. (warm) "Give me your hand. Maramal's ring is for everyone else."
2. (warm) "This one is just for us."
3. (warm) "There. It's sealed now. There's no clasp to look for."
4. (warm) "Married. It feels less like an experiment than I thought it would. Where are we living, then?"

The fragment:
- sets FIN stage 5, like the vanilla fragment;
- asks the quest script to lock the ring on the player, asynchronously with
  `RegisterForSingleUpdate`, through `GooBelt_Utils.FitDeviceAndWait`;
- sets the state to "married";
- links to the house choices.

A force-greet plays only the first line of an INFO, so the lines are chained one per INFO: line 1
stays in the `02E118` INFO (with the fragment, so the ring lock is requested as early as before), lines
2 to 4 are our own topics of the marriage quest in a plain branch (neither top-level nor blocking: a Blocking branch's starting topic plays on any activation whose INFO conditions pass, and these INFOs are gated only by `GetIsID`; reasoned, unverified that a plain branch's topics still play when linked; the chained lines carry the first line's gate, which tests FIN stage 10 and not the stage 5 the first line's fragment sets, so it holds for the whole speech), each an InvisibleContinue INFO
that links to the next, as vanilla's `003D71` links to `003D72`. The last one links to the house
choices and the farmhouse choice. The last topic (`GooBelt_NicolePostWeddingLine4Topic`) holds two INFOs. Ahead of the choices
INFO, for a player who owns none of the 28 houses the choices test (`HousePurchase` `::{city}HouseVar_var`, `BYOHRelationshipAdoptable`
`::BYOHAdoption_PlayerOwns_BYOH{homestead}_var`, `CCHouseQuest` `PlayerOwns_CCHouse01`-`20`, each `== 0`, ANDed), there is a goodbye INFO
(`GooBelt_NicoleMarriagePostWeddingLine4NoHouseInfo`, `0x000AED`) with no links: (warm) "Married. It feels less like an experiment than I
thought it would. Until you have a home of your own, I'll stay on at the farmhouse." Its fragment is the farmhouse choice's
(`TIF_GooBelt_MarriageFarmhouse`: FIN stage 10 only). The children variant (`003D71`) chains the same way: its first line
and the fragment stay in `003D71`, its last chained INFO links to `003D72`.

## Where she lives

The house topics come from HearthFires' winning versions; the fragment logic is copied from those
(for example `TIF__000CD52C.psc`), not from `Skyrim.esm`.

- **Player houses.** Our INFOs go in the city topics `0C57E0`-`0C57E3` and `0C57E5` (`0C57E4` is not a house topic),
  in the HearthFires homestead topics `RelationshipMarriageWeddingFalkreathHouse`, `...HjaalmarchHouse` and `...PaleHouse`
  (`HearthFires.esm:003D6E`-`003D70`), plus the Creation Club house topics `RelationshipMarriageWeddingCCHouseTopic01`-`20`
  (`HearthFires.esm`, `000B75`-`000C58`):
  - All of them share one response: (warm) "Then I'll move my things there. Some of my notes may
    come with me. Most of them."
  - `0C57DF` is not offered (see "Locked decisions"): neither the greeting's choices nor the children variant's link to it.
  - The fragments are the HearthFires ones: FIN stage 10, then `MoveSpouse` to the house alias, and no stage 20.
    HearthFires' INFOs carry extra conditions: `GetInFaction(BYOHRelationshipAdoptionFaction)` on the player `== 0`, or the child-bedroom variable, and the house-owned variable
    (`HousePurchase`, `BYOHRelationshipAdoptable` or `CCHouseQuest`); copy each topic's own set.
- **Her farmhouse.** No "you can always stay with me" choice is offered; her house is not a spouse
  house. A player with no house hears the no-house last line above and she stays at the farmhouse with no choices. A player with a
  house gets, with the house choices, our own topic in `GooBelt_NicoleMarriage`, linked from her `02E118` INFO:
  - **"Stay at your farmhouse for now."** (warm) "I'll keep the forge warm. Come and find me
    whenever you like."
  - Its fragment sets FIN stage 10 only: no `MoveSpouse` and no stage 20, so the player gets no
    ownership. She keeps her own farmhouse packages, and Lover's Comfort works.
  - Because she is in `JobMiscFaction`, `SpouseShop` adds no merchant faction, so no income
    accrues (`LoveInterestFINScript` pays only `JobMerchantFaction`).
- **Moving later.** The vanilla "I'd like us to move somewhere else." (`0C57EE`) gets
  (warm) "Oh? Where would you like us to go?". The destinations `0C57E8`-`0C57EB` and `0C57ED` (`0C57E7` is vanilla's spouse-house topic, never offered; `0C57EC` is a Misc topic of spoken
  spouse lines, not a choice), the homestead topics `HearthFires.esm:003D6B`-`003D6D` and the Creation Club topics
  `RelationshipMarriageFINCCHouseTopic01`-`20` (`HearthFires.esm`, `0009AD`-`000B60`) share (warm) "I'll get everything ready and meet you there, my love."
  Their fragments copy HearthFires'.
- **Re-hiring after the wedding.** The script remembers whether she was following before booking: it records
  `IsPlayerTeammate()` when the proposal is accepted and on each hourly tick while `RelationshipMarriageWedding` is not
  running. Once booking starts that quest the snapshot is not overwritten, so a dismiss after booking does not cancel the
  re-hire; the ceremony's own dismissal is the one the flag is for. While the wedding quest runs it polls every 3 real seconds (`RegisterForSingleUpdate`): at stage 10
  it warns about a gag and re-runs `EquipNicoleSet`; at stage 100 it re-runs `EquipNicoleSet` again and, after stage 100 and the ring lock,
  calls `DialogueFollower.SetFollower(Nicole)` if she was following (until the lock exists, right after stage 100). Each step runs once per
  ceremony. NFF replaces `DialogueFollowerScript` but keeps `SetFollower`, `DismissFollower`,
  `FollowerWait` and `FollowerFollow` (checked in its PEX strings).
- **Outfit after dismissals.** NFF may reset follower outfits on dismiss (its update notes). After
  each wedding dismiss the controller re-runs `EquipNicoleSet`.

## Spouse lines

These are our INFOs in the vanilla topics, conditioned on Nicole. Each one copies the conditions of
the vanilla INFO it mirrors, without the voice-type check.

| Topic | Kind | Nicole |
| --- | --- | --- |
| FIN hello `02137B` (as `0C5D0B`) | greeting | (warm) "Hello, my love. Back from another adventure, I see." |
| FIN hello `02137B` (as `0C644A`) | greeting | (warm) "Yes, my love? What do you need?" |
| Cooking `0C6446` ("Would you mind cooking something for me?") | player | (wry) "I cook the way I run experiments: precisely, and with no complaints accepted. Here. Another tomorrow." |
| Goodbye `0C57DE` | goodbye | (warm) "Be careful out there, my love." |

- **Cooking.** The fragment copies vanilla's: `Game.GetPlayer().AddItem(FoodMarriageMeal)`. The daily limit is not in the fragment: it is the INFO's reset field, 24 (no say-once flag), which our INFO copies.
- **Excluded from the hello topic.** `02137B` also holds vanilla's say-once "I'm going to start a
  small store" announcement (`0479F5`, `0CCD5A`-`0CCD5F`). We add nothing for it, and nothing for
  the store topic `0D0651`.

### HearthFires family lines

- **"How are the kids?"**
  - Our own topic in `BYOHRelationshipAdoption`, copying the pattern another mod (Kallax,
    `kgcKalx_DIAL_RelationshipAdoption_AskSpouseReKids`, `kinggathcreations_kallax.esm`) uses: its own `TopLevel` branch (category Player,
    `StartingTopic` the topic), quest `BYOHRelationshipAdoption`, priority 30, category Topic/`CUST`, an empty topic name, and one INFO per prompt
    with the prompt on the INFO, flags 0, no fragment and a SharedInfo response. The adoption quest's spouse alias (alias 1) is External to
    FIN's love interest and FIN's fragment also force-fills it (`QF_RelationshipMarriageFIN_00021382.psc:192-195`).
    Conditions: `GetInCurrentLocAlias(24)` (`CurrentHomeHouse`), `GetIsAliasRef(1)` and `GetVMQuestVariable(numChildrenAdopted_var)`.
  - Two prompts mirror vanilla `008772`: "How's <Alias.ShortName=Child1> doing?" with one child,
    "How are the kids?" with two.
  - There is one response per home slot (`currentHome_var`). Every Creation Club house and
    homestead shares the last slot.

  | Home | Nicole (warm) |
  | --- | --- |
  | Solitude | "They're well. Solitude is safe, and the libraries keep them busy." |
  | Windhelm | "Well enough. There's history in every stone here for them to learn." |
  | Markarth | "They're fine, though I worry. Between the Forsworn and the mines, I keep them close." |
  | Riften | "Fine, my love, though I keep an eye on their pockets. Riften teaches bad habits." |
  | Whiterun | "Happy. Plenty of children to play with and plenty of sunshine." |
  | Homesteads and others | "Wonderful. Fresh air, open space, and room for them to explore." |

- **Wedding with children.** `02E118`'s INFOs do not play when the player is in `BYOHRelationshipAdoptionFaction`; `HearthFires.esm`'s
  topics `003D71` (`...BlockingWithAdoptionTopic`, INFO flag `InvisibleContinue`, links to `003D72`) and `003D72`
  (`RelationshipMarriageAdoptionLimiterTopic`, links to every house topic) take over. They are topics, not INFOs.
  Our variant is an INFO in `003D71` and one in `003D72`, each conditioned on `GetIsID` Nicole:
  - `003D71` (flag `InvisibleContinue`, conditions as vanilla's including the player in `BYOHRelationshipAdoptionFaction`): the first three
    ring lines, then (warm) "This is the happiest day of my life. Where shall we live?". Its fragment is the same as `02E118`'s (FIN stage 5,
    state "married", the ring-lock request) and it links to `003D72`.
  - `003D72`: (warm) "But you have children. We'll need somewhere with room for all of us." It links to the 28 house topics HearthFires'
    INFOs link to, without `0C57DF`.
  - The variant keeps the ring lines. The farmhouse choice is not offered, since there is no room
    for children there.
- **Kidnapped (BanditAttack2).** Our INFOs mirror `0008A2`-`0008A5` (`HearthFires.esm`, topic `000884`), including their TIF fragments
  (`BYOH_TIF__010008A4` and `...A5` set quest stage 100):
  - (warm) "Please, let's get out of here."
  - (warm) "I'm so glad to see you. Let's go home." (restrained)
  - (warm) "I knew you'd come for me!" (shared, as `000973`)
- **Skeevers.** Our INFO mirrors `0008A7` (`HearthFires.esm`; it has no `GetIsAliasRef`, so ours adds `GetIsID` Nicole to its location and married-faction conditions): (wry) "Could you look in the basement? Something is
  scratching down there, and it isn't my research."
- **Not added:** the Dawnguard vampire-spouse thanks (`014738`) and the Goldenhills steward
  lines. These show as silent subtitles.

## The ring

- **Records:**
  - `GooBelt_NicoleRing_Inventory` / `_Rendered`, a DD/UD pair named "Nicole's Ring".
  - Description: "Bound to the wards in Nicole's collar. It's impossible to remove."
  - Built through `DeviceFactory` with `NoLocks`, `KeyUnlockable` false and `zad_QuestItem`. It
    is sealed: `SealMenu` hides Locks, key, lockpick and repair.
  - Both records weigh nothing, so the ring never adds to the player's carry weight.
- **Device type.** A new keyword `GooBelt_DeviousRing` is the `zad_DeviousDevice` property, not a
  `zad_Devious*` type:
  - A real type would block or swap real devices, because
    `UD_CustomDevice_EquipScript.psc:678` allows one device per keyword.
  - The only side effect is a DD "invalid keyword" log line from `LookupDeviceType`
    (`zadLibs.psc:2809-2870`).
  - The rendered record keeps `zad_QuestItem` and `UnforgivingDevice`, which gives it UD's menu and
    keeps it non-removable. It deliberately no longer carries `zad_Lockable`, so DD/UD and other
    mods do not treat it as a lockable restraint; strip immunity now relies on being slotless and
    on `SexLabNoStrip` rather than on UD's `zad_Lockable` filter (`UDCustomDeviceMain.psc:1657`,
    `1765`).
  - Both the inventory and rendered records carry the engine Quest Item flag (`0x400`), so the
    vanilla jail does not move the ring into the evidence chest.
- **No body slot.** Both the ARMO and the ARMA have empty biped flags:
  - Vanilla's ring slot is 36 and its amulet slot 35.
  - Every modder slot is claimed somewhere. Notably 47 by Creation Club Backpacks; 60 by Left Hand
    Rings, Dual Sheath Redux, Ecotone, Visible Favorited Gear and 3BBB; 52 by SOS and underwear
    mods; 54 by UD's invisible hobble.
  - "Unlimited Rings and Amulets Collection" relies on slotless rings equipping.
- **Visual (optional).** A constant-effect ability that attaches a vanilla ring model to a finger
  as an art object, as Jewelry Limiter 3.0 does. If that proves impractical, the ring stays
  invisible when worn; its inventory model is the vanilla gold ring either way. Batch B4 builds only
  the invisible ring: the ARMA has no model, and the inventory and rendered ARMOs use the gold ring's
  world model `Armor\AmuletsandRings\GoldRingGO.nif` (`JewelryRingGold`, `Skyrim.esm` MOD2).
- **Lock.** On the player after the post-wedding greeting, or after the Elope greeting.
  `RequestRingLock()` registers the quest script's single update; `OnUpdate` then locks the ring through
  `GooBelt_Utils.FitDeviceAndWait` (up to three attempts) and, once it is worn, re-hires Nicole (see "Re-hiring after the wedding").
  The request stays pending until the ring is worn, and a game load starts it again.
- **Removal.** Only on divorce, through our authorized removal (`GooBelt_RemovalAuthorized`),
  with the item destroyed: `GooBelt_NicoleMarriageScript.RemoveRing()` calls
  `GooBelt_Utils.RemoveDeviceWithRetries(..., abDestroy True, ..., abAuthorize True)`.
- **The Special menu.** The rendered script extends `GooBelt_DeviceRenderScript` and reuses the
  Warded Special-menu plumbing: `UD_SpecialMenuInteraction`/`WH` from `DeviceFactory.cs:321-329`,
  `onDeviceMenuInitPost`/`WH` (`GooBelt_DeviceRenderScript.psc:166-209`); the ring overrides `_specialMenu`/`_specialMenuWH` itself.
  - The device menu's Special button appears once the ring conversation below has happened (the quest script's `ControlsUnlocked`
    flag, an Auto property so the topic can test it): `GooBelt_RingRenderScript` sets `currentDeviceMenu_allowSpecialMenu` only then.
  - Pressing it opens the device controls main menu directly. The ring overrides UD's `_specialMenu`/`_specialMenuWH`
    (`GooBelt_RingRenderScript.psc:34-40`) and shows `GooBelt_ControlsMainMsg` (`000A8A`) with `Message.Show` through
    `GooBelt_NicoleMarriageScript.ShowDeviceControls()`, which hands the pressed button to `OpenDeviceControls(aiFirstPick)` as the first
    pick of the menu loop. UD's own special-menu box (`UD_SpecialMenuInteraction` through UDNative) is not used: it crashed on a stale
    retired MESG in the save. The ring's own `GooBelt_RingSpecialMsg` (`000A80`, "Nicole's devices" and "(Back)") is retired; its FormID is
    never reused. `OpenDeviceControls` returns True, which closes UD's device menu.

## "I really love the ring"

Player topic in `GooBelt_NicoleMarriage`, shown while the state is "married" (3) or "eloped" (4), the ring is worn, and
the conversation has not happened yet.

- **Conditions.** The ring is "worn" when the player has the rendered ring in their inventory (`GetItemCount` of
  `GooBelt_NicoleRing_Rendered` is at least 1), which is exactly while it is locked on (`GooBelt_Utils.IsDeviceWorn` counts the same way). Decision for batch B4:
  `GetEquipped` on the rendered ring was not used, because whether a slotless device registers as equipped is itself unverified (see "Unverified until
  play-tested"); `WornHasKeyword GooBelt_DeviousRing` does not apply because the keyword is not on the armor. The conversation has not
  happened when the quest script's `ControlsUnlocked` is false (`GetGlobalValue GooBelt_NicoleRingControls == 0`).

- **"I really love the ring."**
  1. (warm) "I'm glad. It isn't just jewelry, though."
  2. (warm) "It's bound to the ward in my collar. While you wear it, the collar can't be removed. Not by me, not by anyone."
  3. (warm) "And everything else I wear is yours to decide. The belts, the cuffs, the suit. All of it."
  4. (warm) "It's how I'm telling you I trust you completely. I know you'll keep me safe."
  - Fragment: sets the "controls unlocked" flag.

## Device controls

### The menu

The menu is a chain of MESG message boxes:
- a main menu of eight buttons: Belt, Bra, Cuffs, Suit, Color, Wards, Bondage and Done. Belt, Bra, Cuffs, Suit and Color
  open a submenu; Wards and Bondage flip on one click;
- one message box per submenu;
- a notification after each change (a MESG cannot show the current value or gray a button), such as "Gloves: off." or
  "Color: White.". A toggle flips on one click and its menu stays open.

| Menu | Buttons |
| --- | --- |
| Main | Belt >, Bra >, Cuffs >, Suit >, Color >, Wards (toggle), Bondage (toggle), Done |
| Belt | Warded, Goo-Steel, Soul-Goo, None, (Back) |
| Bra | Warded, Goo-Steel, None, (Back) |
| Cuffs | Both, Arms only, Legs only, None, (Back) (sets the arm and leg cuffs' two stored choices) |
| Suit | Catsuit (toggle), Gloves (toggle), Boots (toggle), Hood >, (Back) |
| Hood | On, Off, Nicole chooses, (Back) |
| Color | Black, Red, White, (Back) |

The Wards toggle is the protection watcher's flag only (the collar stays on) and keeps its two barks. There is no
collar button and no collar bark: the Warded collar is not a choice.

### What the choices do

- **The collar.** The Warded collar is not in the menu and always stays on.
- **Groups.** The slot groups are mutually exclusive because the pieces share slots: belt 49, bra
  56, catsuit 32/34/38, gloves 33, boots 37.
- **Color.** One choice (Black, Red or White) for the catsuit, gloves, boots and hood, and later for the bondage
  restraints and gag. It is stored as `GooBelt_RingCtl_Color` (1 Black, 2 Red, 3 White). The default is Red once
  The Pure Goo Suit has reached stage 70 (`IsRedOutfitDue`), else Black. A save from before Color migrates on the
  first read: with the key unset and any old catsuit, gloves or boots value stored, Color becomes Red if any of them
  was Red (else Black) and the three become plain on/off.
- **Catsuit, Gloves and Boots** are on/off (`GooBelt_RingCtl_Catsuit`, `_Gloves`, `_Boots`: 1 on, 0 off; any value
  above 1 from an older build reads as on). They default to on.
- **Armored pieces.** Every suit choice wears the **Light armored** Soul-Goo pieces of the chosen Color, as
  Nicole-only copies. The Light Red catsuit, gloves and boots are the existing `NicoleRed*` pieces; the Black and
  White catsuit, gloves, boots and hood and the Red hood are new. The old unarmored Black Soul-Goo Nicole pieces are
  never worn once the controls are unlocked: the chosen set takes them off, and every other color's pieces, in each
  slot group. The stage-based set (before the controls unlock, and after a divorce) is unchanged and takes off every
  piece only the chosen set wears (`RemoveNicoleChosenOnlySuit`).
- **Hood.** The hood is the chosen Color's armored hood. "Nicole chooses" keeps today's behavior: on in combat and
  during a companion adventure (`IsHoodDue`, `SetNicoleInCombat`). "On" and "off" override it.
- **Storage.** Choices are stored as StorageUtil ints on Nicole (`GooBelt_RingCtl_<Group>`), not
  script arrays. Defaults when the controls unlock are her current set, with Color stored first (belt: Warded from the Warded stage on, Goo-Steel from Goo Protection stage 70 before that, else none; bra: none in the Soul-Goo and Red outfits, Warded in the Warded stage, Goo-Steel from stage 70 before that, else none).
- **Applying them.** `GooBelt_QuestController.EquipNicoleSet` reads the stored choices once the
  controls are unlocked, instead of the stage-based set. A future quest may override the choices;
  it must say so in its own spec.
- **When she is away.** The menu works from anywhere: a choice is stored at once and applied now if
  Nicole's 3D is loaded, otherwise on her next `OnLoad`, which already runs `EquipNicoleSet`.
- **One piece at a time.** Changes are queued and applied through `WearNicolePiece` (lock via
  `FitDeviceAndWait`, removal via `RemoveDeviceWithRetries`). The busy guard is
  `GooBelt_NicoleScript.IsUdBusy`.
- **Removed pieces are destroyed**, never left in her inventory. NFF's follower refresh equips
  anything wearable in her inventory and would put them back on.
- **Catsuit off.** Her outfit stays empty, as it already is from Pure Goo stage 60. The engine and
  NFF's refresh then equip her best armor from her own inventory.
- **New Nicole-only copies**, alongside the thirteen in `Records/Items/NicoleDevices.cs`, with the
  same flags (`NicoleOnly`, `NoLocks`, `zad_QuestItem`, no Warded lockout):
  - `SoulGooBelt`, a copy of the Black Soul-Goo belt. It is cosmetic on her: no monitor or magic
    absorption. `SoulGooBeltRed` and `SoulGooBeltWhite` (`0x000ADC-0x000ADF`) are copies of the player's Red and White Soul-Goo belts: the
    Soul-Goo belt choice is worn in her Color (Black, Red or White), and the other belts come off first.
  - `GooSteelBra`, a copy of `GooBelt_GooSteelBra`.
  - Nine Light armored Soul-Goo copies at `0x000AC2-0x000AD3`: `LightBlackCatsuit`, `LightBlackGloves`,
    `LightBlackBoots`, `LightBlackHood`, `LightWhiteCatsuit`, `LightWhiteGloves`, `LightWhiteBoots`,
    `LightWhiteHood` and `LightRedHood`.

### Bondage

The Bondage toggle (`GooBelt_RingCtl_Bondage`, 0 off by default, 1 on; notification "Bondage: on." or "Bondage: off.") puts Nicole in
her own bondage mode. It behaves like [the player's](../devices/bondage-mode.md), with these differences: there is no potion feature
(the player has none either); no manual "for an hour" removal (the shared menu is the player's); her arm restraints and her gag come off in
combat; she stays a follower throughout. It is applied on Done like every other choice, and it
is not a stage-based set: a divorce clears it.

- **The gag.** The same **large ball gag** records the player wears ([bondage mode](../devices/bondage-mode.md#soul-goo-large-ball-gag-bondage-mode-part-1)):
  the three pairs at `0x000AD6-0x000ADB` (`BlackGag`, `RedGag`, `WhiteGag`; `GooBelt_BondageGags`), built from DD Expansion's
  `zadx_GagEboniteHarnessBallBig` (Black inventory `047C07`, rendered `047C06`; Red `001D9A`/`001D9B`; White `001DAC`/`001DAD`).
  Before 0.3.170 they were Nicole-only copies with their own script; now they are the shared, restraint-like records
  (`GooBelt_BondageGagRenderScript`, `RequiresBondageMode`, destroy-on-remove, no key route, obeys a Warded lockout, never starts one),
  and the player's bondage monitor and Warded monitor ignore them on another wearer, as they do the restraints. She wears the gag in her
  Color; the other colors' gags come off first. Its lock is authorized like her restraints: the lock sets her
  `GooBelt_BondageEquipAuthorized` around the call (`WearNicolePiece(..., True, GooBelt_Utils.BondageEquipAuthorizedKey())`), because the equip gate
  refuses any equip without it. The gag script's expression for a wearer who is not the player gives her the gagged mouth.
- **One-time refit.** A copy of her gag from before 0.3.170 still carries the old Nicole-only script. The first `ApplyNicoleBondage` with
  Bondage on and the StorageUtil int `GooBelt_NicoleGagRefit` unset on her removes all three gags, wears hers fresh, and sets the flag. The flag
  is cleared nowhere else.
- **The arms.** Out of combat she wears an arm restraint in her Color: the invisible binding while her Cuffs choice has the arm
  cuffs on, else a random one of the armbinder, boxbinder and butterfly binder. The restraints are **the player's own records**
  (`GooBelt_Utils.BondageRestraintInventory`/`Rendered`, kinds 0-3, colors Black, Red, White; the binding has no color), not Nicole-only
  copies: nothing on the player's side reacts to them on another wearer (the bondage monitor, the Soul-Goo monitor and the Warded monitor
  act only on the player's own events; the restraints' release menu button needs the player as wearer; the protection watcher skips quest
  items), and her removal is authorized through the same `GooBelt_Utils.RemoveDeviceWithRetries` path. The inventory script refuses an equip
  unless the wearer's `GooBelt_BondageEquipAuthorized` is 1, so the lock sets it on Nicole around the call (`FitDeviceAndWait`'s flag key, as the
  player's monitor does).
- **The remembered kind.** The kind is picked once and remembered on her (`GooBelt_NicoleBondageKind` and `GooBelt_NicoleBondageColor`), so a
  re-apply never swaps kinds. It is picked again only when the Color or the Cuffs choice changes, and after Bondage is turned off and on again.
  A Color change swaps the colors of the gag and the restraint.
- **Combat.** `SetNicoleInCombat` removes her arm restraint at once when combat starts, then her gag (`ReleaseNicoleBondageForCombat`), through
  `SetNicoleHood`, which holds the controller's guards and recovery counter, so the hood, the arms and the gag change in one pass. When combat ends,
  the controller's single `OnUpdate` timer (`CombatHoodLingerSeconds`, 10 s) fires and fits the gag first, then binds the arms, if Bondage is still on. One flag per purpose
  (`_nicoleCombatHood`, `_nicoleCombatArms`) shares the timer. The apply waits for UD to be idle (`IsUdBusy`) and is held off while `EquipNicoleSet` or
  `SetNicoleHood` runs (`IsNicoleSetBusy`); a combat that begins during an equip is applied by that run's final `SetNicoleHood`.
- **Theft recovery.** While Bondage is on, `IsNicoleSetPiece` (through `IsChosenNicolePiece`) counts her gag in her Color and the restraint she
  wears now, but neither the gag nor the restraint while her bondage is off for combat, so the combat removal is not "recovered".
- **Off and divorce.** Bondage off removes the gags and every restraint and forgets the kind. A divorce clears the Bondage key, the kind and the
  Color (`ClearNicoleChoices`), and all three stage-based branches of `EquipNicoleSet` call `RemoveNicoleBondage`, which takes off every gag and restraint.
- **Gagged talk.** While any gag is worn, talking to her plays a muffled greeting with only Follow me, Follow me. I need your help., Wait here.,
  the trade and Never mind choices (`GooBelt_NicoleGaggedTalkBranch`; [the-pure-goo-suit.md](the-pure-goo-suit.md#follower)). The branch is gated on the worn gag keyword, so during a fight,
  while her gag is off, she talks normally, and the muffled greeting returns when the gag does.
- **Follower.** Nothing dismisses her or changes her packages. DD may restrict a bound follower's combat (reasoned, unverified); her arms and mouth are free in
  combat anyway.
- **Voice.** The gagged talk adds six muffled lines (see above).

### Barks

Nicole says these with `Say` after a change applies, from topics in `GooBelt_NicoleMarriage`:

| When | Nicole |
| --- | --- |
| applying changes | (clinical) "Hold on. One piece at a time." |
| a change is requested while UD is busy | (wry) "I'm still being fitted. Give me a moment." |
| belt or catsuit off | (playful) "I'll find something else to wear. Or not." |
| wards off | (curious) "The wards are down. Other people's toys can reach me now. Be sure that's what you want." |
| wards on | (clinical) "Wards restored. Nothing gets locked on me unless you say so." |
| hood set to "Nicole chooses" | (wry) "I'll decide when I need the hood. I usually do." |

The menu has no collar entry, so there is no collar bark ("Not the collar. Never the collar." was removed).

## Foreign devices on Nicole

A device the player puts on Nicole (any non-GooBelt DD or UD device: chastity belt, bra, gag, armbinder, plugs) stays on. The one rule:
her set only ever adds or removes pieces of ours, and never competes with a foreign device for a slot.

- **The Soul-Goo monitor skips her** (`GooBelt_SoulGooMonitorScript.IsNicole`: the actor carries `GooBelt_NicoleScript`), in both its UD and DD
  event handlers. The push-off stays for the player and followers.
- **Her set skips an occupied slot.** `GooBelt_QuestController.WearNicolePiece` (every wear goes through it: set, hood, gag, arm restraint)
  looks up the worn device on the piece's DD keyword (`zadNativeFunctions.GetWornDevice(Nicole, GetDeviceKeyword(piece))`). A worn device that
  is not ours holds the slot: no lock is tried, `Nicole's set skips ... ; ... holds its slot` is traced once per piece
  (StorageUtil `GooBelt_NicoleSlotSkipped` + item on Nicole), and the stamp is cleared once the slot is free. Nothing retries: the next refresh
  (load, combat end, ring) fits the piece into the gap after the player removes the foreign device.
- **Removals are ours only.** `WearNicolePiece(..., False)`, `RemoveNicoleRestraints`/`RemoveNicoleBondage` and `ReleaseNicoleArmsForCombat` name only
  the GooBelt inventory/rendered records, so a foreign armbinder is not taken off for combat (her own restraint is simply not fitted over it)
  and a foreign gag is not swapped when the bondage color changes.
- **Same-keyword cases.** A foreign belt or bra blocks her Warded/Soul-Goo belt or bra; a foreign heavy bondage device blocks her arm
  restraint (her combat release then has nothing to release); a foreign gag blocks her large ball gag; a foreign hood blocks her hood. A foreign
  blindfold has another keyword: DD allows it under her hood, so both are worn.
- **Body slot (reasoned, unverified):** a foreign device without the catsuit's DD keyword that shares its mesh slot is not detected by the
  keyword test; the lock goes ahead and DD/UD's own conflict check decides. A refused lock is bounded (`MaxRemoveAttempts` passes of
  `DeviceTimeoutSeconds` each per refresh), and is retried on the next refresh.
- **The protection watcher below is separate:** it rejects only devices that did not arrive through the container menu (stamp under
  60 s) while her Wards are on; a device the player hands her is kept.

## Protection watcher

Neither DD nor UD records who locked a device:
- `UDEvent_DeviceLocked`'s source is always the literal `"UD_Events"` (`UD_Events.psc:24`);
- no locker is stored anywhere.

The watcher therefore keys on how the device arrived. It runs on Nicole's alias from the moment the
quests first put her Warded collar on her (`IsWardedSetDue` or any later set), so it protects her
before the marriage too. The menu's "Wards" toggle is the only way to switch it off; the collar
itself stays on either way.

- **Wards off.** The watcher ignores new locks. Turning the wards back on does not sweep: devices
  other mods locked on her meanwhile stay on, and only new locks are rejected.
- **Divorce** turns the wards back on (see "NFF paths").

- **Arrival stamp.** `GooBelt_NicoleScript.OnItemAdded` stamps an item that comes from the player's
  inventory while the ContainerMenu is open: StorageUtil `GooBelt_PlayerGiven` on Nicole, keyed by the
  item, set to the real time. Both DD's and UD's trade paths lock only then (`zadEquipScript.psc:401-420`,
  `UD_CustomDevice_EquipScript.psc:57`, `1025-1048`). A script lock adds the item from nowhere, so
  `akSourceContainer` is None. The alias is deliberately unfiltered: the same `OnItemRemoved` serves
  the set recovery below, so the device keyword is checked after the cheap source test instead.
- **Events.** It listens for `UDEvent_DeviceLocked` (wearer == Nicole) and `DDI_DeviceEquipped`
  (non-UD devices).
- **Ignore** devices with `zad_QuestItem`, which includes all of ours. Also ignore events while the
  controller is equipping her set.
- **Allow** a device whose stamp is under 60 real seconds old. The stamp is not consumed: both DD
  and UD can send an event for one device, and `SweepStamps` drops it once it expires. UD's lock
  event can arrive only after the menu closes (`UD_CustomDevice_RenderScript.psc:915-918`).
- **Reject** everything else, off the event thread through a short `RegisterForSingleUpdate`
  queue:
  1. Wait until `IsUdBusy` is false, with a timeout.
  2. Remove the device:
     - UD devices: `unlockRestrain(False, True, False)`; the third argument stays False so UD's
       unlock event and rewards still run normally.
     - Plain DD devices: `zadLibs.UnlockDevice(Nicole, inv, rd, kw, destroyDevice = true)`.
  3. If the rendered device is still there, leave the inventory copy alone and re-queue for another
     pass, up to three attempts; a device that cannot be removed is traced rather than destroyed.
  4. Once it is gone, remove and destroy any leftover inventory copy (with UD's ignore-unequip flag,
     so DD does not re-equip it) and notify "Nicole's devices reject the <name>." The name comes from
     `getDeviceName()`, falling back to the inventory item's name. Nicole says nothing.
- **Set recovery.** A stolen set piece is not pulled back on the removal event thread (`Utility.Wait`
  there would suspend its stack); `OnItemRemoved` queues the item, destination and count and the same
  `OnUpdate` re-checks `IsUdBusy` and the recovery counter before moving it back, or notes that UD
  already returned it. An entry whose destination no longer holds it is left alone (recreating it
  would duplicate it).
- **Stamp cleanup.** Stale stamps are cleared on load and by the watcher's sweep.
- **Accepted misses:** a console `additem`, UD's debug equip option, and a mod that moves a device
  from the player's inventory before locking it.

This covers Devious Curses' follower bondage curses, which pick any player teammate and have no
actor exclusion hook. No other mod's settings are changed.

## NFF paths

- **Elope.** NFF's Elope (dialogue on any unique NPC when its option is on, or its Command
  Followers power) marries her without our proposal. NFF has no faction or keyword we can use to
  exclude her.
  - The quest script detects it: Nicole in `PlayerMarriedFaction` while our state is not
    "married". It sets state "eloped".
  - A forcegreet package on our Nicole alias (copying vanilla `MarriageLoveInterestPostWeddingForcegreet`
    `07D3A8`: MustComplete, OncePerDay) runs our topic:
    1. (curious) "That was rather sudden. I'm not complaining."
    2. (clinical) "But I still want what I asked for. Give me your hand."
    3. (warm) "This one is just for us."
    4. (warm) "There. It's sealed now. There's no clasp to look for."
  - Then the ring is locked and the state becomes "married". The lines are chained one per INFO
    because a force-greet plays only the first line: line 1 is the force-greeted INFO's, lines 2 to 4
    are chained InvisibleContinue INFOs in topics of ours, and the fragment that sets the state and
    requests the ring lock runs at the end of the last INFO, after the speech.
  - The detection runs on every hourly tick, game load and location change (`OnLocationChange` on the
    Player alias). It is not gated on NFF (the faction test is cheap), and runs only from the states
    none and declined: our own wedding adds her to the faction at its stage 100 while the state is still
    engaged, before the greeting sets "married". If she leaves the faction before the forcegreet ran,
    the state returns to "none". An Elope while the state is "engaged" counts too when the wedding
    quest is neither running nor at its stage 100 (not our ceremony window): the state becomes "eloped".
  - The Elope force-greet is MustComplete and OncePerDay (copied from vanilla), so an interrupted
    greeting retries the next day while the state stays "eloped".
  - Whether NFF's Elope gives Lover's Comfort is NFF's behavior (its notes say it does).
- **Divorce.** The quest script detects Nicole leaving `PlayerMarriedFaction` while the state is
  "married". The check runs on load, location change and the hourly tick, and only while NFF is
  installed (`Game.GetModByName("nwsFollowerFramework.esp") != 255`). Her two lines are two one-line
  topics said with `Say`, a few seconds apart; a failed ring removal leaves the state "married" and is
  retried at the next check.
  1. She says (warm) "Then it's over. Hold out your hand." and (clinical) "The ring comes off. My
     collar stays, and so do my decisions about everything else."
  2. The ring is removed with authorization and destroyed.
  3. The control choices and flags are cleared, the wards are turned back on, and the state returns
     to "none".
  4. `EquipNicoleSet` restores her stage-based set: the Red pieces with the Warded belt, collar
     and cuffs. The 14-day timer keeps its value.
- **NFF outfits.** The player docs say not to give Nicole an NFF outfit, because it would fight
  her devices.

## Implementation

- **Quest.** `GooBelt_NicoleMarriage`:
  - start-game enabled, not run-once, no journal or objectives;
  - aliases: Player, and Nicole (forced to `GooBelt_NicoleRef`, carrying the Elope forcegreet
    package);
  - stage logic lives in script functions, like the other quests.
  - State: an int with 0 none, 1 declined, 2 engaged, 3 married, 4 eloped, 5 spurned. Flags for
    "followed before wedding" and "controls unlocked". The timer float.
- **Records**, with FormIDs allocated in `tools/GooBelt.Records/Data/FormIds.cs` (next free =
  highest + 1):
  - the quest and its aliases;
  - the forcegreet package;
  - `GooBelt_DeviousRing`;
  - the ring pair and its ARMA;
  - the optional ring-visual ability, magic effect and art object;
  - the eleven new Nicole piece pairs;
  - the menu MESGs;
  - our topics and INFOs;
  - the overrides of the vanilla and HearthFires topics listed above, each holding only our INFOs
    (copied topic responses cleared).
- **Masters.** Add `HearthFires.esm` between `Dawnguard.esm` and `Dragonborn.esm`. Mutagen lists a master only once a record references it, so the batch must reference a `HearthFires.esm` form (it does: the topic overrides); the SEQ high byte (the master count, 9) must match the written master list.
- **Voice.** About 60 new lines, entered in `tools/voice/nicole-moods.tsv` with the moods above.
  - Our own INFOs' files go under `Sound/Voice/GooBelt.esp/GooBelt_NicoleVoice/`.
  - Files for INFOs added to vanilla topics follow the owning plugin of the INFO record (ours); the
    vow file goes under `Skyrim.esm` because it voices a vanilla INFO.
- **Verifier.** A new `Verify/NicoleMarriageVerifier.cs`:
  - the quest flags and aliases;
  - every added INFO conditioned on `GetIsID` Nicole;
  - no INFO without a response;
  - line lengths;
  - our NPC record not in `PotentialMarriageFaction` or `JobMiscFaction` (both are runtime only);
  - the ring has no biped flags, its keywords, and `zad_DeviousDevice` = `GooBelt_DeviousRing`;
  - the topic overrides hold only our INFOs;
  - the master list;
  - the voice manifest covers every new line.

## Unverified until play-tested

- A UD device with no body slot equips, renders its menu, survives a save reload and is not
  stripped. (*Reasoned* from UD's slot checks finding nothing.)
- The finger visual can be attached as an art object. Not built in B4: the ring is invisible when worn.
- The `GetItemCount` of the rendered ring is 1 exactly while it is locked on (the topic's "worn" test).
- The vow scene advances with her voice file. *Reasoned:* an unconditioned scene line advances
  as a timed subtitle even without audio. Probed: the phase waits only on the line's action and has no timer, so the voice file stays mandatory if it stalls.
- Nicole's "farmhouse for now" fragment setting FIN stage 10 without `MoveSpouse` leaves FIN in a
  usable state: Lover's Comfort works, and a later move still works.
- NFF's Wait keeps her a player teammate, so the timer counts.
- NFF's home system versus the FIN city-house packages when she is dismissed after moving in.
- NFF resets her outfit on dismiss, and the re-run of `EquipNicoleSet` recovers it.
- The break-up quest starts when wedding stage 200 sets rank -2 and fills its alias for Nicole. Probed in the records (external alias, no conditions); not seen in game.
- A DD gag and arm restraint on an NPC work with our scripts: the lock with the authorization flag, UD registering the devices, her speech
  (DD's gag effect on a gagged NPC is not probed) and a bound follower still following. The restraint-free combat and the re-bind after it.
- The arrival stamp catches every player trade path, including UD's equip prompt inside the
  container menu.
- Our "How are the kids?" topic in `BYOHRelationshipAdoption` appears under its own branch the way
  Kallax's does (Kallax's branch, conditions and SharedInfo are probed; in-game appearance is not).

A play-test checklist (TESTPLAN NR1-NRn) is written with the build.
