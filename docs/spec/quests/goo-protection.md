# "Goo Protection" Quest

## Locked decisions

| Decision | Value |
| --- | --- |
| Court wizard | **Wylandriah**, Riften |
| Researcher | **Nicole**, essential, female, vanilla mage robes |
| Farmhouse | Snowy `Farmhouse01Snow` exterior northwest of **Yngol Barrow**, Tamriel grid 37,10 |
| Interior | `GooBeltNicoleHouseInterior` (**Nicole's House**), based on the Loreius Farm layout |
| Placement | Manual source `assets/ck/GooBelt.esp`: exterior cell override, interior cell, doors, and placed refs; editable in Creation Kit |
| Ownership | `GooBelt_NicoleHouseFaction` (code-owned, `Can Be Owner`) with Nicole's rank-0 membership; the player joins at rank 0 when Nicole returns at stage 50. `GooBelt_NicoleHouseLocation` is source-owned (manual FormID); both cells link it, and `GooBelt_NicoleHouseMapMarker` is its fast-travel marker |
| House contents | Smelter, forge, enchanting table, desk, journal, bookshelf, dresser, bed, candles/lighting, then clutter |
| Guard prompt | Generic guards only, never named guards |
| Visibility | Devices visible to NPCs; clothing-hidden devices do not count |
| Journal access | The journal can be read before the guard or Wylandriah; reading it starts the quest and skips to stage 30 |
| Alternate entry | Wylandriah can be spoken to before a guard; she starts the quest at stage 20 |
| Belt recipe | Unlocked by reading Nicole's journal |
| Nicole return | **3 game days** after the belt is equipped (tunable on the MCM Quests page, 1–14 days) |
| Goo test | Nicole offers **"Okay (eat goo)"** or **"Maybe later"**. **Okay** force-feeds one exact `UD_ConcentratedBlackGoo` (`1553DF:UnforgivingDevices.esp`) via `EquipItem`; **Maybe later** leaves the quest at stage 50 and can be retried. |
| Nicole after test | Nothing changes visibly: Nicole's Goo-Steel belt and bra sit under her robes (hidden by DD NG's hider); her dialogue still refers to the belt |
| Key source | Nicole sells the actual Soul Key item for 1 filled Black Soul Gem + 500 septims |
| Key purchase limit | Repeatable, no cap |
| Bra unlock | Stage-70+ Nicole dialogue; not journal-gated |
| Bra recipe | 1 Steel Chastity Bra (Padded) + 1 Concentrated Black Goo at a forge, gated by `GooBelt_BraRecipeUnlocked` |
| Bra blocking | Other chastity bras and nipple piercings only; plugs and genital piercings remain belt-only |
| Bra mechanics | Female-only, inescapable, reusable Soul Key |
| Devious Curses | Soft dependency preferred; hard dependency only if the soft route cannot work |

## Quest entry and guard prompt

The main quest is hidden until the player hears a guard comment, speaks to Wylandriah, or reads
Nicole's journal.

There are three entry paths:

1. **Guard entry:** a generic guard offers the player topic
   **"I hate the traps in these damned ruins."**
   The guard replies:
   **"I hear Wylandriah in Riften does research into a lot of strange things. Perhaps she can help."**
   This starts `Goo Protection` at stage 10 through `TIF_GooBelt_GuardComment`.
2. **Wylandriah entry:** the player can speak to Wylandriah before ever talking to a guard. Her
   topic is available at stage 0 and starts `GooProtection` at stage 20, skipping stage 10. If
   the guard already started the quest, the same topic advances stage 10 → 20.
3. **Journal entry:** reading `GooBelt_Journal` before stage 20 starts `GooProtection` directly
   at stage 30, completing/skipping objectives 10 and 20. This can be done before speaking to a
   guard or Wylandriah.

The main quest can therefore start at:

- **stage 10** from the guard;
- **stage 20** from Wylandriah;
- **stage 30** from the journal.

Guard and Wylandriah topics are removed as soon as their stage window closes:
the guard topic is gone at stage 10+, and the Wylandriah topic is gone at stage 20+.

Guard topic conditions:

- the speaker is in `GuardDialogueFaction` (`0002BE3B`);
- `GooBelt_VisibleDD` is 1;
- `GooProtection` has not reached stage 10 (so the topic disappears after the quest starts,
  including when Wylandriah or the journal sets a later stage);
- the speaker is not in combat.

The guard question is a player-chosen topic, not a greeting: nothing force-greets the player. The guard response points the
player to Wylandriah and starts the quest.

The guard and pre-guard Wylandriah topics must be hosted by a running Start Game Enabled quest.
The Goo Protection quest uses `GooBelt_GuardMonitor` for visibility sampling and both entry topics; keep it.

## Visibility detection

Preferred path when Devious Curses is loaded:

```papyrus
DCursesLib.NumDevicesVisible(player) > 0
```

This is the reference definition of "devices visible to NPCs", including devices hidden by
clothing.

Fallback when Devious Curses is absent or its native call cannot be used:

- check DD-rendered devices in exposed categories: belt, collar, gag, heavy bondage, armbinder,
  yoke, straitjacket, suit, boots, and gloves;
- do not false-positive for plugs or piercings, which are treated as hidden by default;
- accept that the fallback may false-positive when clothing hides an exposed-category device;
  this is a degraded path only.

The monitor samples visibility on a short timer (approximately every 2 seconds), stores the
result in `GooBelt_VisibleDD` (0/1). The guard topic is only offered when the guard is not in
combat ([Quest entry and guard prompt](#quest-entry-and-guard-prompt)). Equip/unequip events are optional; the timer is sufficient.

## Quest stages and objectives

`GooProtection` is a non-Start-Game-Enabled **Side Quest** named **Goo Protection**. It can start
at stage 10 from the guard, stage 20 from Wylandriah, or stage 30 from the journal shortcut.

| Stage | Entry | Objective | Marker | Side effects |
| --- | --- | --- | --- | --- |
| 10 | Guard comment | Talk to Wylandriah in Riften | Wylandriah | Main quest appears in the journal |
| 20 | Wylandriah dialogue, from guard or direct entry | Find Nicole's farmhouse in the wilderness near Yngol Barrow | `GooBelt_JournalRef` | Nicole remains disabled; direct Wylandriah entry skips stage 10 |
| 30 | Journal read at the farmhouse | Craft and wear the Goo-Steel Chastity Belt | None | Belt recipe unlocked; journal shortcut starts here |
| 40 | Belt equipped after stage 30 | Return to Nicole's farmhouse in a few days | **None** | Three-game-day Nicole return timer starts |
| 50 | Return timer expires | Talk to Nicole | Nicole | Nicole is enabled; the "put on the belt" conversation and the goo-test choices are available |
| 60 | Player chooses "Okay (eat goo)" | Eat the Concentrated Black Goo | Nicole | Nicole force-feeds exactly one `UD_ConcentratedBlackGoo`; the quest advances automatically to stage 65 |
| 65 | Goo test result | Talk to Nicole about the goo test | Nicole | The stage-65 result conversation plays Nicole's success lines and advances to stage 70 |
| 70 | Stage-65 result conversation completes | Ask Nicole for a Soul Key | Nicole | Key purchase, the three top-level topics, and the bra-unlock topic become available; Nicole wears the Goo-Steel belt and bra under her robes |
| 100 | First successful key purchase | None | None | Quest completes; repeat purchases remain available |

Rules:

- Stage 100 is set immediately after the first successful key purchase.
- The stage-40 objective has no alias target and no visible marker.
- Nicole enables only after `Utility.GetCurrentGameTime()` reaches the stored return time
  (`GooBelt_NicoleReturnTime`), three game days after the belt is equipped; stage 50 is set at
  that point.
- Stage 50 adds the player to `GooBelt_NicoleHouseFaction` at rank 0 so Nicole's house is no
  longer trespass; do not grant membership before Nicole returns.
- If the player is already wearing the belt when stage 30 is set, advance directly to stage 40.
- Reading the journal at any stage below 20 starts `GooProtection` at stage 30 (or advances an
  already-running quest to 30), completes/skips objectives 10 and 20, and displays objective 30.
  It must not require the guard or Wylandriah conversation first.
- Reading the journal at stage 20 advances normally to stage 30.
- Reading the journal at stage 30 or later only ensures the recipe is unlocked; it must not
  reset objectives or the return timer.
- The stage-20 objective targets the placed journal reference; there is no separate visible
  marker ref.
- The guard topic must be removed once `GooProtection` reaches stage 10. Wylandriah's topic must
  be available only at stage 0 or 10 and removed once the quest reaches stage 20. Do not leave
  either option available after its relevant stage.
- The stage-50 prompt and both goo-test choices must be removed after stage 50.
- **"Maybe later"** closes the conversation without changing stage; the player can speak to
  Nicole again and retry.
- **"Okay (eat goo)"** adds and immediately consumes one exact `UD_ConcentratedBlackGoo` through
  `EquipItem`. No inventory handoff, manual eating, or event-based consumption detection is
  required. The item is not left in the player's inventory.
- Stage 60 is transient: it is set when the forced feed starts, then stage 65 is set so the
  player can talk to Nicole about the result. The goo effect finishes equipping its devices
  before that next conversation.

Quest description:

> A reclusive researcher near Yngol Barrow may know more about the goo. Read her journal, craft
> her belt, and earn her help.

## Dialogue style and line lengths

Skyrim's dialogue editor has hard limits and vanilla dialogue is written in short spoken lines:

- A **response** is limited to 150 characters in the Creation Kit; keep each response to one or
  two short sentences (roughly 15–30 words).
- A **player topic** is limited to 80 characters by default; keep it to one short sentence.
- An Info may contain several responses, but they are sequential spoken lines, not a paragraph.
  Split long exposition into multiple short responses, or put it in the journal.
- Do not use a single wall of text for Wylandriah, Nicole, or any other NPC. Split the supplied
  lore into the short lines listed below.
- The player dialogue topics in this spec are all within the 80-character limit.
- Player lines are in **bold**.
- All text uses American spelling.
- There is no comma-avoidance rule and no 100-character sentence rule.

Sources: [Bethesda Tutorial: Dialogue](https://ck.uesp.net/wiki/Bethesda_Tutorial_Dialogue)
(150-character response limit), [Topic Info](https://skyrimck.uesp.net/wiki/Topic_Info)
(multiple responses per Info), and the [extended dialogue length tutorial](https://www.nexusmods.com/skyrim/mods/30423)
(80-character player-topic limit).

## Journal and belt recipe

- New book `GooBelt_Journal`, displayed name **Nicole's Journal**, placed on the desk.
- The journal uses a vanilla book model and custom text; no custom meshes or textures.
- The journal is readable as soon as the farmhouse is present, including before the guard or
  Wylandriah conversation.
- On read:
  - unlock the belt recipe (`GooBelt_BeltRecipeUnlocked = 1`);
  - if the quest is below stage 20, start or advance it to stage 30, complete/skip objectives
    10 and 20, and display objective 30;
  - if the quest is at stage 20, advance normally to stage 30;
  - if the player already wears the Goo-Steel Chastity Belt, immediately advance to stage 40 and start the
    three-game-day timer (MCM-tunable, default 3 days; see [MCM](../mcm.md));
  - show `Nicole's notes have unlocked the Goo-Steel Chastity Belt recipe.`
- Reading at stage 30 or later must be idempotent: unlock the recipe if needed, do not reset the
  quest stage, objectives, or return timer.
- The belt `ConstructibleObject` has a condition requiring `GooBelt_BeltRecipeUnlocked == 1`.
- Do not set the Nicole return timer from the journal read unless the belt is already equipped;
  the authoritative timer starts when the belt is equipped.

### Journal text

The journal dates are deliberately **pre-game**: Skyrim begins on 17th Last Seed, 4E 201, so
the expedition is set in 4E 199. There is a deliberate grieving gap between the 20th and 27th.

> **17th of Last Seed, 4E 199**
>
> Me and Amelia have arrived at the ruins. It's perfect for our research, near Winterhold for
> supplies and next to Yngol Barrow for a reliable source of goo. We'll start delving tomorrow.
>
> **18th of Last Seed, 4E 199**
>
> Our first delve went well and we've cleared out the Draugr for now. Those bastards always come
> back. We've located the goo traps and we now need to work on a vessel to safely transport it out
> of the ruins.
>
> **19th of Last Seed, 4E 199**
>
> I don't even know what just happened. I've just managed to get out of the arm restraints. My
> body's still wrapped in restraints and I can feel unwelcome intruders inside of me and see dried
> blood on the catsuit locked onto me, Amelia's blood.
>
> **20th of Last Seed, 4E 199**
>
> Yesterday is still fresh and raw in my mind. I've been in a daze while escaping the rest of the
> restraints but I'm finally free. They destroy themselves when removed. Good. I never want to see
> them again.
>
> **27th of Last Seed, 4E 199**
>
> Today I went back in to fetch Amelia's lifeless body. The beautiful person I once knew is gone
> from my life forever, all because of the goo. The containment vessel broke as it fell from her
> shocked hands, splashing the dark substance all over both of our bodies, leaving us both
> restrained and helpless as the Draugr moved toward us. We'd be too slow to escape with our legs
> bound. Amelia looked at me pleading and gesturing as she could for me to go. She died so that I
> could live.
>
> **28th of Last Seed, 4E 199**
>
> I've decided to continue with the research. I want to focus on making sure this doesn't happen
> to anyone again. I feel like the goo is the key. I'm going to work on merging it into metal as a
> first step to see the results. It feels right to try and merge it into a chastity belt first, it
> will offer the most protection against the goo's violation.
>
> **18th of Hearthfire, 4E 199**
>
> I've done it! I've figured out how to work the goo into a goo-steel alloy. Heating both together
> and pouring the hot goo onto the hot metal caused the metal to have an almost rubbery texture to
> it while still being as hard as steel. The goo-steel also forms a skin-tight layer that I think
> should block any additional goo from entering.
>
> **19th of Hearthfire, 4E 199**
>
> I'm off to gather more resources before I can test further. I should be back in a few days.

## Key sale

Nicole sells the actual `GooBelt_SoulKey` item for:

- 1 × `SoulGemBlackFilled` (`Skyrim.esm` `0002E504`);
- 500 × `Gold001` (`Skyrim.esm` `0000000F`; the price is `GooBelt_QuestController.KeyPrice` and the refusal text reads from it).

The transaction is atomic:

1. Check both counts.
2. Remove both.
3. Add one `GooBelt_SoulKey` to the player.
4. If the quest is at stage 70, complete objective 70 and set stage 100.

On success the player sees "Nicole hands you a Soul Key."; if either item is missing, no items
are removed, no stage changes, and the notification "Nicole needs one filled Black Soul Gem and
500 septims." is shown. Repeat purchases after
completion are allowed and do not change the quest stage.

The goo test itself is not a purchase. When the player chooses **"Okay (eat goo)"** at stage 50,
the controller adds one exact **`UD_ConcentratedBlackGoo`** ingredient
(`1553DF:UnforgivingDevices.esp`) and immediately calls `EquipItem` on the player, matching the
forced-feed pattern used by Unforgiving Skyrim's Urah quests. This is specifically Unforgiving
Devices' **Concentrated Black Goo**, not `UD_BlackGoo` and not a generic "black goo". No manual
inventory consumption or event-based detection is required; **"Maybe later"** leaves the quest at
stage 50 so the choice can be retried.

## Record and script contract

All GooBelt FormIDs are fixed in `tools/GooBelt.Records/Data/FormIds.cs`; the rules are in
[Record and FormID conventions](../conventions.md#record-and-formid-conventions). Topic EditorIDs:

- `GooBelt_GuardQuestionTopic`
- `GooBelt_WylandriahTopic`
- `GooBelt_NicoleBeltTopic` (stage 50, "I, err... put on the belt in your journal.")
- `GooBelt_NicoleEatGooTopic` (stage 50, "Okay (eat goo)")
- `GooBelt_NicoleLaterTopic` (stage 50, "Maybe later")
- `GooBelt_NicoleGooDoneTopic` (stage 65, Blocking: Nicole speaks first, no player prompt; [Blocking quest lines](../conventions.md#blocking-quest-lines))
- `GooBelt_NicoleKeyTopic` (stage 70+, key sale)
- `GooBelt_NicoleCheckInTopic` ("How are you doing? It must be lonely out here."; retired once The Pure Goo Suit reaches stage 100)
- `GooBelt_NicoleResearchTopic` ("Where will your research go from here?"; after The Pure Goo Suit it also carries the Dwemer Control research INFO)
- `GooBelt_NicoleKeyLoreTopic` ("Why does the key need a soul gem?")
- `GooBelt_NicoleBraTopic` (stage 70+, "Do you know how to make a goo-steel chastity bra to block piercings?")


Topic priority: quest-progress topics (guard, Wylandriah and the stage-driven Nicole topics) use
DIAL priority 70 so they sit at the top of the dialogue list; the lore and bra topics use 50.

Scripts (in `Scripts/Source`, flat):

Goo-Steel belt and shared device scripts:

- `GooBelt_InitScript` (Quest): registers the private removal token with Unforgiving Devices'
  quest keywords at init and on demand.
- `GooBelt_DeviceRenderScript` (`UD_CustomDevice_RenderScript`): the shared base of all device
  render scripts (belt, bra, collar, cuffs, Soul-Goo): inescapability, the authorized-removal gate
  ([Inescapability and removal](../devices/goo-steel.md#inescapability-and-removal)) and the Warded seal. Our devices are inert to UD activation (`UD_ActiveEffectName` "none",
  `canBeActivated` false, `activateDevice` a no-op): the belt does not pass a Share activation
  or modifier outcome on to a worn plug, nor the bra to nipple piercings. The property
  `KeyUnlockable` (default True) is False only on the Soul-Goo large ball gags and arm restraints ([large ball gag](../devices/bondage-mode.md#soul-goo-large-ball-gag-bondage-mode-part-1)): its Soul Key,
  lockpick and repair menu entries are hidden, `LockMinigameAllowed` returns 0 and key unlocks are
  refused. The authorized-removal check (`StorageUtil` `GooBelt_RemovalAuthorized`) is in the base
  for every device. It also carries the Warded Special menu's bondage buttons
  ([Removal lockout](../devices/warded.md#removal-lockout), [bondage mode](../devices/bondage-mode.md#bondage-mode-part-2)): `ProcessWardedChoice`, which the wearer's and the helper's menu paths share, and the shared bondage menu of the
  gag and the restraints (`SetBondageMenuSwitches`, `HandleBondageMenuChoice`; [Special menu](../devices/bondage-mode.md#the-special-menu)).
- `GooBelt_Utils` (no parent, global functions): the shared device helpers
  (`TrackLockedDevice`, `WaitForLockedEvent`, `LockDeviceAndWait`, `IsDevicePresent`,
  `RemoveDeviceOnce`, `FinishUDRemoval`), the removal-authorization count (`AuthorizeRemoval`,
  `RevokeRemoval`, `ResetRemoval`, `IsRemovalAuthorized`) and `NotifyMinutesLeft`. DD/UD/own form lookups, rendered form IDs,
  `BlockableKeywords` and `HasAnyKeyword`, used by both monitors, `GooBelt_EquipScript` and
  `GooBelt_InitScript`. `BondageMonitor()` finds the monitor quest; Bondage mode ([bondage mode](../devices/bondage-mode.md#bondage-mode-part-2)):
  `IsBondageActive`, the arm restraints' inventory and rendered records by kind (0 armbinder, 1
  boxbinder, 2 butterfly, 3 the binding), `WornArmRestraintKind` (-1 when none), the large ball gags' records by color (`BondageGagInventory`, `BondageGagRendered`,
  `WornBondageGagColor`, -1 when none, `IsBondageGagForm`) and
  `WearsWardedArmCuffs`.
- `GooBelt_BeltRenderScript` (`GooBelt_DeviceRenderScript`): adds the Goo Evolution scripted
  removal, spell exposure and stale-unlock recovery.
- `GooBelt_EquipScript` (`UD_CustomDevice_EquipScript`): notifies the controller when the player
  equips the belt (the bra reuses it without the quest property) and counts lockouts for Warded
  pieces. The property `RequiresBondageMode` (set on the large ball gags and the arm restraints) makes
  `OnEquippedFilter` return 2 (refuse and unequip) unless the bondage monitor has set the
  `GooBelt_BondageEquipAuthorized` flag around its own lock; a refusal shows "The goo answers only
  to the wards." ([bondage mode](../devices/bondage-mode.md#bondage-mode-part-2)).
- `GooBelt_SoulGooRenderScript` (`GooBelt_DeviceRenderScript`): the Soul-Goo pieces' device type
  (by keyword), inescapability and seal.
- `GooBelt_BraRenderScript` (`GooBelt_DeviceRenderScript`): the bra's Soul Key/token removal
  gate.
- `GooBelt_BondageGagRenderScript` (`GooBelt_DeviceRenderScript`): the Soul-Goo large ball gags
  ([large ball gag](../devices/bondage-mode.md#soul-goo-large-ball-gag-bondage-mode-part-1)), worn by the player and by Nicole: no key route, the shared bondage Special menu, drool,
  the gag expression on a wearer who is not the player and the monitor wake-up.
- `GooBelt_BondageRenderScript` (`GooBelt_DeviceRenderScript`): the four arm restraints of bondage
  mode ([bondage mode](../devices/bondage-mode.md#bondage-mode-part-2)): UD device type by property, the shared bondage Special menu ([Special menu](../devices/bondage-mode.md#the-special-menu)) and the AI priority of a hand restraint.
- `GooBelt_BondageMonitorScript` (Quest `GooBelt_BondageMonitor`) and `GooBelt_BondagePlayerAlias`
  (ReferenceAlias on the player; restarts the monitor loop on every game load): the gag and arm
  timers and combat handling ([large ball gag](../devices/bondage-mode.md#soul-goo-large-ball-gag-bondage-mode-part-1)) and bondage mode itself: engaging, releasing, the gag and arm
  restraints ([bondage mode](../devices/bondage-mode.md#bondage-mode-part-2)).

Goo Protection scripts:

- `GooBelt_GuardMonitorScript` (Quest): owns visibility sampling and hosts the guard topic plus
  the pre-guard Wylandriah topic. It starts `GooProtection` at stage 10 from the guard, or stage
  20 from Wylandriah.
- `GooBelt_QuestController` (Quest, on `GooProtection`): handles stages 30-100 (stages 10 and 20
  come from `GooBelt_GuardMonitorScript`), the journal shortcut, recipe unlock, the
  three-game-day Nicole timer, the forced goo test, `NicoleFeedGoo()`, `NicoleLater()`,
  `NicoleTestComplete()`, `TryBuySoulKey()`, `UnlockBraRecipe()` and `EquipNicoleSet()`.
- `GooBelt_JournalScript` (ObjectReference, on the placed journal reference): `OnRead`
  starts/skips the quest, advances stage 20 -> 30, unlocks the recipe, and shows the
  notification.
- `GooBelt_NicoleScript` (Actor): the pickpocket recovery guard for Nicole's belt and Warded set.
- Dialogue fragments: `TIF_GooBelt_GuardComment`, `TIF_GooBelt_Wylandriah`,
  `TIF_GooBelt_Nicole` (key sale), `TIF_GooBelt_NicoleEatGoo` ("Okay (eat goo)"),
  `TIF_GooBelt_NicoleLater` ("Maybe later"), `TIF_GooBelt_NicoleGooDone` (stage-65
  result conversation), `TIF_GooBelt_NicoleBra` (bra recipe unlock), and
  `TIF_GooBelt_DwemerResearch` (starts [Dwemer Control](dwemer-control.md) at stage 10).

Belt evolution scripts:

- `GooBelt_CollarRenderScript` and `GooBelt_CuffsRenderScript` (`GooBelt_DeviceRenderScript`):
  the Warded collar and both cuffs' device type and seal.
- `GooBelt_WardedMonitorScript` (Quest `GooBelt_WardedMonitor`) and `GooBelt_WardedPlayerAlias`
  (ReferenceAlias on the player): the ward charm, removal lockout, Trapped in Wards driving and
  put-back of covered devices ([Warded set](../devices/warded.md#warded-goo-steel-set)).
- `GooBelt_EvolutionQuestScript` (Quest) and `GooBelt_EvolutionPlayerAlias` (ReferenceAlias that
  resumes the quest on game load): the Goo Evolution quest ([Goo Evolution quest](goo-evolution.md#goo-evolution-quest)).
- Dialogue fragments: `TIF_GooBelt_EvolutionStart` (the "Okay" start), `TIF_GooBelt_EvolutionBriefing`,
  `TIF_GooBelt_EvolutionAnalyse` ("Something weird happened..."), `TIF_GooBelt_EvolutionResult`
  (Blocking, stage 50, no prompt), `TIF_GooBelt_TrappedRelease` and `TIF_GooBelt_TrappedHowLong` ([Trapped in Wards quest](trapped-in-wards.md#trapped-in-wards-quest)).

Rules:

- The two stage-50 choice topics must be linked from the stage-50 response so they appear
  immediately as player options. They are not top-level topics.
- No `GooBelt_GooConsumed` global or player-alias consumption detection is required.
- All scripts use `GooBelt:` trace prefixes and fail closed with a trace when required forms or
  properties are missing.

Quest aliases:

| ID | Name | Flags / target |
| --- | --- | --- |
| 0 | Player | optional, unique player |
| 1 | Wylandriah | required, forced ref, `AllowDisabled \| AllowReserved` |
| 2 | Nicole | optional, `AllowDisabled`, forced to placed Nicole ref |
| 3 | Journal | optional, forced to placed journal ref |
| 4 | HouseObjective | optional, `AllowReuseInQuest`, forced to placed journal ref |

Masters: keep the Goo-Steel belt master order. Devious Curses is **not** a master on the soft path. The
plugin should carry `Skyrim.esm`, `Dawnguard.esm`, `Dragonborn.esm`, `SexLab.esm`, `Devious Devices - Assets.esm`,
`Devious Devices - Integration.esm`, and `UnforgivingDevices.esp` as required by the Goo-Steel belt
records.

Dialogue records must carry valid `SNAM` subtype names (`CUST`/`HIT_` as appropriate). All
`QUST` `QuestFormVersion` fields stay `0` for this plugin.

## Persistence and edge cases

- Save/reload at every stage.
- Quest already running, completed, or reset.
- Guard comment delivered twice; stage and quest checks prevent duplicates.
- Player reads the journal before meeting Wylandriah: start at stage 30 and skip objectives
  10/20.
- Player reads the journal before hearing the guard comment: same shortcut; guard and
  Wylandriah topics must remain unavailable.
- Player equips the belt before reading the journal.
- Player chooses "Maybe later", leaves, and returns to retry.
- Player chooses "Okay (eat goo)" repeatedly through console/reload paths; exactly one goo is
  force-fed per completed choice.
- Player has no filled Black Soul Gem or not enough septims.
- Player buys a key repeatedly.
- Nicole disabled/enabled across save/reload.
- Nicole wears the Goo-Steel belt and bra under her robes (not drawn over them), across save/reload.
- Console `SetStage` jumps.
- No key recipe is available at any forge.
- Belt recipe is unavailable before the journal is read and available afterward.
- The guard and Wylandriah topics are gone once the quest leaves their stage windows.
- Clothing-hidden devices do not trigger the guard prompt.
- Bra recipe is unavailable before the stage-70 dialogue and available afterward.
- The bra topic disappears after it unlocks the recipe and cannot appear before stage 70.
- The bra blocks a second bra and nipple piercings, but not plugs or genital piercings.
- The bra remains removable with the reused Soul Key after stage 100.
- The bra and its recipe unlock persist across save/reload.

## Automated verification

`tools/GooBelt.Records` must generate and re-read the plugin, and its verifier must assert:

- one `wilderness cell 37,10` cell override with the farmhouse and merged CK data;
- the journal and Nicole by EditorID; functional structural checks cover the interior cell,
  navmesh, doors, and ownership, while the forge/smelter/enchanting table/desk are CK-owned scene
  content rather than verifier-required;
- the code-owned `GooBelt_NicoleHouseFaction` with `Can Be Owner` and one rank;
- no runtime spawner quest or script;
- the belt recipe has the unlock condition;
- quest stages 10, 20, 30, 40, 50, 60, 65, 70, and 100, objectives, aliases, scripts, and
  properties;
- guard, Wylandriah, and Nicole dialogue conditions and fragments;
- guard topic removed by stage 10; Wylandriah topic available at stage 0/10 and removed at
  stage 20; stage-50 response and both choice topics removed after stage 50;
- the journal has the eight dated entries and no one-day text;
- journal shortcut sets stage 30 from below stage 20 and does not reset later stages;
- Nicole's essential flag, outfit, template, initially-disabled state, PC-level scaling, and
  belt equip behavior, including the pickpocket recovery guard;
- Nicole's class/combat style/perks and spell list use Alteration, Conjuration and Restoration only, with no Destruction;
- the "Okay (eat goo)" topic has an OnEnd fragment, and `GooBelt_QuestController` has the exact
  `UD_ConcentratedBlackGoo` (`1553DF`) as its `ConcentratedGoo` property (not the TIF fragment); the stage-65 result topic exists with the three success lines; "Maybe
  later" is a goodbye choice; no player-alias consumption detection or consumed-state global is
  present;
- four top-level Nicole lore topics (three stage-70+ topics plus the post-evolution "other ideas" topic) and no generic lore topics;
- the stage-70+ bra topic, its exact prompt/response, conditions, fragment, and view branch;
- the bra inventory/rendered records, `zad_DeviousBra`, Soul Lock/token properties, custom
  TS/ARMA, and ground NIF;
- the bra recipe uses one Steel Chastity Bra (Padded) + one Concentrated Black Goo and is gated
  by `GooBelt_BraRecipeUnlocked`;
- the bra has no plug or genital-piercing keywords; the belt still has them;
- globals, fixed texture/ArmorAddon FormIDs, and the absence of a key recipe;
- generated SEQ entries for Start Game Enabled quests.

Papyrus scripts must compile, and the package build must succeed.

## Manual acceptance

- Guard comments only with visible DD; clothing-hidden devices do not trigger it.
- The quest is absent from the journal before the guard comment unless the journal shortcut is
  used.
- Reading the journal before the guard/Wylandriah starts the quest at stage 30, unlocks the
  recipe, and skips objectives 10/20.
- Speaking to Wylandriah before a guard starts the quest at stage 20 and skips stage 10.
- Wylandriah directs the player to Nicole's farmhouse and her topic disappears afterward.
- The guard topic disappears after the quest starts.
- The house contains the smelter, forge, enchanting table, desk, journal, bookshelf, dresser,
  bed, and candle lighting inside.
- Clutter is present only after the structural furniture and lighting are checked.
- The journal shows the dated entries and unlocks the belt recipe; the key recipe is unavailable
  at a forge.
- Equipping the belt advances to the return stage with no visible marker.
- Nicole appears after three game days, is essential, wears mage robes, and levels with the
  player.
- Nicole uses Alteration, Conjuration and Restoration spells in combat, with no Destruction
  loadout.
- The stage-50 "I, err... put on the belt in your journal." conversation offers
  "Okay (eat goo)" and "Maybe later"; "Maybe later" leaves the quest at stage 50 and can be
  retried.
- Choosing "Okay (eat goo)" force-feeds exactly one Unforgiving Devices
  `UD_ConcentratedBlackGoo` and advances through stage 60 to stage 65; no manual inventory
  eating is required. The stage-65 Blocking conversation ([Blocking quest lines](../conventions.md#blocking-quest-lines))
  plays on its own when the player talks to Nicole (no prompt): the three success lines, then it advances to stage 70
  and unlocks the key purchase.
- The stage-50 response and both choices disappear after stage 50; the stage-65 result topic
  disappears after stage 70.
- The key purchase and all three top-level topics are available at stage 70.
- Nicole wears the Goo-Steel belt and bra after the test (under her robes) and keeps them across save/reload.
- The key sale removes exactly one filled Black Soul Gem and 500 septims, adds one key, and is repeatable.
- Missing ingredients remove nothing and change no stage.
- Save/reload works at every stage.
- Fuz Ro D-oh (required) supplies the silent voice for these lines.
- Nicole's exported face renders correctly (no dark/gray face or tint mismatch), she moves at
  normal speed, and the house map marker starts undiscovered and supports fast travel once discovered; all survive save/reload.
