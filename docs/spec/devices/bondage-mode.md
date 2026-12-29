# Bondage mode

## Soul-Goo Large Ball Gag (bondage mode, part 1)

A large ball gag on a harness (DD Expansion's `zadx_GagEboniteHarnessBallBig`), in the color of the worn Soul-Goo suit
(Black, Red or White; [bondage mode, "Colors"](#colors)), for any gender. The rendered record is slot 44 (`0x4000`) and links DD's
own ArmorAddons, so it needs no copied files. It comes only from bondage mode ([bondage mode](#bondage-mode-part-2)) and, for
Nicole, from her Bondage toggle ([Nicole's Ring](../quests/nicoles-ring.md#bondage)): it refuses every manual equip
(`RequiresBondageMode`), so console `additem` plus equip is refused too. The player and Nicole wear the same records.

| Item | Inventory / rendered EditorID | DD source (inventory / rendered) |
| --- | --- | --- |
| **Black Soul-Goo Large Ball Gag** | `GooBelt_SoulGooBlackGag_Inventory` / `_Rendered` | `047C07` / `047C06` |
| **Red Soul-Goo Large Ball Gag** | `GooBelt_SoulGooRedGag_Inventory` / `_Rendered` | `001D9A` / `001D9B` |
| **White Soul-Goo Large Ball Gag** | `GooBelt_SoulGooWhiteGag_Inventory` / `_Rendered` | `001DAC` / `001DAD` |

The six records are at `0x000AD6-0x000ADB` (Black pair, Red pair, White pair; inventory then rendered; they were Nicole's
own gag copies before 0.3.170 and keep their FormIDs). The FormList `GooBelt_BondageGags` (`0x000AF0`) holds
them in that order, and `GooBelt_FormIds.BondageGag(color, rendered)` returns one (color 0 Black, 1 Red, 2 White), like
`BondageRestraint`. The description is "A large ball gag on a harness, shaped from soul-charged {black|red|white} goo. The goo
draws it out when a fight breaks out and seals it back once the danger has passed, or an hour after the wearer asks it to let
go." The rendered record carries the DD source's armatures (Black also the Argonian, Khajiit, Orc and Elf ones `200007`, `20002F`,
`20010A`, `2000D0`; Red `001D97`; White `001D9E`) and `zad_enchGag` (Integration `02B078`). The gags are never sold, crafted or
in a leveled list.

- **Keywords.** `zad_DeviousGag` (`7EB8`), `zad_DialGagHard` (`07C51F`), `zad_DeviousGagLarge` (`0840F7`), `zad_Lockable` (`3894`),
  `zad_QuestItem` and our Soul-Goo and UD device keywords. No panel keyword and no `zad_NoHide` (DD NG would stop drawing it on
  a bound NPC). It is destroy-on-remove (`DestroyOnRemove` true on the inventory script).
- **Script.** `GooBelt_BondageGagRenderScript` (UD device type "Gag"), one script for both wearers. It wakes the bondage
  monitor on `InitPostPost` and `onRemoveDevicePost` when the wearer is the player. On a wearer who is not the player it sets
  DD's gag expression (`InitPostPost`, `OnUpdatePost`). DD shows a gag's mouth on an NPC only from its native update
  (`UpdateManager::UpdateCharacter` → `UpdateGagExpressionTimed` when `GagExpression.bNPCsEnabled` is true, finding the
  worn slot-44 armor with `zad_DeviousGag`); Nicole's gag records carry that keyword, `zad_DeviousGagLarge` and
  `zad_enchGag`, and `GooBelt_SoulGooRenderScript.ApplyNicoleGagExpression` calls `libs.ApplyGagEffect` there because
  the legacy quest script only holds properties. DD does not stop NPC speech, and lip-sync overrides the mouth while
  she talks.
- **Waits out a jail strip.** The monitor fits, rebinds, regags, recolors and ends nothing while a jail strip is recent or the
  Warded repair is pending ([Repair of lost rendered copies](warded.md#repair-of-lost-rendered-copies)); the repair's wake ends the
  wait. If the worn suit's rendered copy is gone but its inventory item is on the lock record, the gag and the arm restraint take
  that suit's color (not black). A device already fitted keeps its color until it is next fitted.
- **No key route.** The gag's script sets `KeyUnlockable` false ([Record and script contract](../quests/goo-protection.md#record-and-script-contract), the shared base): the Soul Key, lockpick and repair entries are hidden, the lock minigame is
  refused and key unlocks do nothing. Only our own scripted removals (`GooBelt_RemovalAuthorized`)
  and UD's `UD_blockSlotUpdate` maintenance pass remove it. It obeys a Warded lockout
  (`ObeysWardedLockout` only; it never starts or extends one).
- **Special menu.** The shared bondage menu ([The Special menu](#the-special-menu)): "Remove gag for an hour" and, while the
  arm restraint is worn, "Release arm bindings for an hour". It needs no free hands.
- **Drool** like UD's gags (`OnUpdateHourPost`, 34 percent).
- **Hood.** The Soul-Goo hood does not conflict: `CheckConflict` refuses only another mod's gag, the
  Soul-Goo monitor exempts our keyword, and the slots differ (hood `0x1002`, gag `0x4000`). The hood's
  `zad_PermitOral` is reasoned (unverified) to let a gag through DD's own equip-time check; that
  code is only stubs in `tools/deps`. The gag is a ball gag in slot 44, so it sits under
  the hood's open mouth (TESTPLAN SM9b).
- **No panel gag.** The Black Soul-Goo Panel Gag of 0.3.94-0.3.169 is gone: its records (`GooBelt_SoulGooGag_Inventory` /
  `_Rendered`, `0x0008AB` / `0x0008AC`) and script are deleted, with no migration. A save from before 0.3.170 with a panel gag
  worn is not supported.

### The Special menu

The gag and the arm restraints share one Special menu, `GooBelt_BondageSpecialMsg` (UD's Special entry of each device),
which also works in UD's inventory-disabled mode, where UD opens the device's menu directly. Buttons by index:

| Index | Button | UD switch | Shown while |
| --- | --- | --- | --- |
| 0 | "Remove gag for an hour" | `switch2` | the gag is worn and its state is on |
| 1 | "Release arm bindings for an hour" | `switch1` | an arm restraint is worn and the arm state is bound |
| 2 | "(Back)" | | always |

- It is offered only when the wearer is the player and bondage mode is active, from either kind of device (the gag, the
  armbinder, boxbinder and butterfly binder, the binding). It needs no free hands, is allowed during a Warded lockout, and a
  helper may use it (`proccesSpecialMenuWH`).
- Opening it while a manual timer runs shows "The goo will gag you again in about N minutes." and/or "The goo will bind your
  arms again in about N minutes." (`GooBelt_Utils.NotifyMinutesLeft`).
- The scripts share it through `GooBelt_DeviceRenderScript`: `SetBondageMenuSwitches` sets UD's `currentDeviceMenu_switch1`,
  `switch2` and `allowSpecialMenu` from the monitor's state, and `HandleBondageMenuChoice` calls the monitor's
  `RemoveGagManually` (button 0) or `ReleaseArmsManually` (button 1); `GooBelt_BondageGagRenderScript` and
  `GooBelt_BondageRenderScript` both use them. Since 0.3.173 the Warded pieces' own menu offers the same two buttons again, on
  all five pieces, with the same predicates and handler
  ([Warded Special menu](warded.md#warded-special-menu-start-or-extend-the-lockout)); the Warded arm cuffs' tie-up (the binding,
  which has no inventory entry) is therefore released from any Warded piece's menu as well as from this one.

### Bondage monitor

Quest `GooBelt_BondageMonitor`, player only, with `GooBelt_BondagePlayerAlias` restarting
it on load:

- Event-driven, with no polling loop. It is awake only while a gag is worn or bondage
  mode is on ([bondage mode](#bondage-mode-part-2)): the gag's `InitPostPost` and `onRemoveDevicePost` wake it (`Wake`), and the
  alias restarts it on load (`Setup`). Every lock and removal happens in one `Reconcile` pass
  (busy/dirty: an event arriving mid-pass makes it run once more, passes never stack), woken by:
  the combat ability (below, which only schedules a pass on the monitor's own update); inventory changes of the player (forwarded by
  `GooBelt_WardedPlayerAlias`, compared by identity against the cached gag (all three colors), restraint, binding and
  Warded forms) and UD's `UDEvent_DeviceUnlocked`, 0.1 real seconds later; one real-time wake (the
  5 s after-combat delay, the soon-reconcile after a menu action, backoff retries; a sooner wake is
  never pushed later); and one game-time wake at the earliest manual return of the gag or the arms, which also fires after
  waiting or sleeping (reasoned, unverified).
- **State** is StorageUtil on the player (no script-level arrays): the gag's `GooBelt_BondageGagOut` (0 on, 1 manual, 2 combat)
  and `GooBelt_BondageGagReturnAt` (game days; `GagReturnAt()` returns 0 when no manual timer runs), next to the arm
  restraint's own keys. `Setup` unsets the old plug keys `GooBelt_GagPlugOut` and `GooBelt_GagPlugReturnAt`.
- **Combat detection.** While awake, the hidden ability `GooBelt_BondageCombatAbility` (a
  constant self ability, MGEF `GooBelt_BondageCombatEffect` with script
  `GooBelt_BondageCombatEffect`) is on the player. Its one effect carries the condition
  `IsInCombat == 1` on the subject, so the effect starts and finishes with combat and reports to the
  monitor (`OnCombatChanged`, which only records the new state, logs it and schedules a real-time wake `SoonSeconds` (0.1 real seconds) later:
  the pass runs on the monitor's own `OnUpdate`, never on the effect's thread, because the effect instance is deleted when combat
  ends, possibly mid-pass). It is removed again when the monitor goes idle. Reasoned, unverified:
  that the engine re-evaluates the condition about once a second and fires `OnEffectStart` /
  `OnEffectFinish` on the transitions for the player (see `AGENTS.md` known caveats). A finish that never arrives is covered:
  while in combat the monitor rechecks every 5 real seconds (the pass re-reads `IsInCombat`), which costs nothing
  outside combat; a start that never arrives is noticed only at the next event or wake. `IsInCombat` is also read
  once when the monitor wakes and at the start of every pass. A pass that holds the monitor busy for over 150 real
  seconds (a lost thread) is treated as stale and reset, and events are ignored until `Setup` has run after a load.
  Skyrim resumes the Papyrus stacks saved in a save file, so a pass in progress when the save was made resumes on load:
  `Setup` clears the monitor's flags and a generation counter makes the resumed pass stop at its next check
  (the trace "bondage monitor pass from before the load stopped").
- **Failures back off.** A failed fit or release is not repeated at once (not within 5
  real seconds, whatever events arrive) and is retried after 60 real seconds, doubling to 600, reset
  by a clean pass, as well as on the next relevant event. Another mod's heavy bondage or gag is never
  removed: it is waited out by events (and the `ForeignRecheckSeconds` recheck), with no attempt and no backoff.
  If the worn keyword cannot be tied to any inventory device (a keyword left behind after another mod removed its
  device), the wait is bounded to `ForeignUnnamedTimeoutSeconds` (10 s); the fit is then tried and, if the keyword really
  is still a worn device, retried with the usual backoff.
- **Combat.** Entering combat takes the gag off at once (state "combat"), after the arm restraint (a combat pass runs the arms
  first, then the gag), unless the goo is mid-way through fitting or removing a device, in which case right after (up to about
  15 to 45 real seconds). About 5 real seconds out of combat the goo fits the gag first, then the arms (a pass outside combat runs the
  gag before the arms). The notice "The goo releases your mouth." shows when the gag comes off for combat, and "The goo fills
  your mouth again." when it goes back after a combat release or a manual removal (not on the first fit after engaging).
- **Manual removal.** "Remove gag for an hour" ([Special menu](#the-special-menu)) takes the gag off ("The goo lets go of your
  mouth. It will take hold again in an hour."). It returns after 1 game hour, but only once combat has also ended (a manual
  removal keeps its timer through a fight). Waiting or sleeping past the hour re-gags at the next pass (the game-time wake is
  the earlier of the gag's and the arms' return).
- **Combat ending mid-removal.** If combat ends while the goo is still removing the arms or the gag, the pass finishes, and when
  the gag or arms are still "out for combat" and combat is over, it always leaves a real-time wake pending (at the combat end plus
  `SoonSeconds`, or `SoonSeconds` if that time has passed), so the gag and arms come back about 5 real seconds after combat.
- **Traces.** Each line starts "GooBelt: bondage monitor": the combat change (`OnCombatChanged` with the new value); the pass start
  (generation, in combat, combat over, gag and arms state, worn gag color, worn arm restraint kind); the pass end, listing every
  wake it scheduled with its delay (retry, after-combat, foreign recheck, combat safety net, due return) or "no real-time wake"; a
  `ScheduleReal` that keeps an earlier wake (old and requested times); and a call that returns because a pass is busy (seconds
  busy; once per pass).

## Bondage mode (part 2)

Bondage mode keeps a Soul-Goo large ball gag and an arm restraint on the player. It is player-only and
is run by `GooBelt_BondageMonitor` ([large ball gag](#soul-goo-large-ball-gag-bondage-mode-part-1)). State is StorageUtil on the player (no script-level
arrays): `GooBelt_BondageActive`, the gag's and the arms' release states and their return times in game days.

| Item | Inventory / rendered EditorID | Used |
| --- | --- | --- |
| **Black Soul-Goo Armbinder** | `GooBelt_SoulGooArmbinder_Inventory` / `_Rendered` | random pick |
| **Black Soul-Goo Boxbinder** | `GooBelt_SoulGooBoxbinder_Inventory` / `_Rendered` | random pick |
| **Black Soul-Goo Butterfly Binder** | `GooBelt_SoulGooButterfly_Inventory` / `_Rendered` | random pick |
| **Soul-Goo Binding** (nameless) | `GooBelt_SoulGooBinding_Inventory` / `_Rendered` | the Warded arm cuffs' tie-up |
| **Soul-Goo Large Ball Gags** (Black, Red, White) | `GooBelt_SoulGoo{Black,Red,White}Gag_Inventory` / `_Rendered` | every fit ([large ball gag](#soul-goo-large-ball-gag-bondage-mode-part-1), color of the worn Soul-Goo suit) |
| `GooBelt_BondageGags` | FormList of the six gag records (inventory then rendered, Black, Red, White); the monitor wakes on any of them |
| `GooBelt_BondageSpecialMsg` | the shared Special menu of the gag and the restraints ([Special menu](#the-special-menu)) |
| `GooBelt_BondageCombatAbility` / `GooBelt_BondageCombatEffect` | combat detection ([large ball gag](#soul-goo-large-ball-gag-bondage-mode-part-1)) |

### Engaging

- Unavailable until Nicole has released the first held lockout (Trapped in Wards at stage 20 or later,
  [Trapped in Wards quest](../quests/trapped-in-wards.md#trapped-in-wards-quest)), the same gate as
  "Extend / Start a ward lockout"; she engages it herself at that point ([Engaged by Nicole](#engaged-by-nicole)).
  Before then the "Engage bondage mode" button is hidden and `EngageBondage` refuses (so there is no
  way in before Goo Evolution either).
- From then on it is also engaged from the Special menu of any of the five Warded pieces, the "intelligent" pieces: "Engage
  bondage mode" ([Removal lockout](warded.md#removal-lockout)). Only the player can engage it (a companion's helper-menu press on the
  player's piece counts, since the wearer is the player).
- Another mod's heavy bondage (`zad_DeviousHeavyBondage`) or gag (`zad_DeviousGag`) does not stop an engage: bondage mode
  switches on, and the reconcile deals with the device. Another mod's gag and heavy bondage are never removed: the goo waits for
  them, re-checked every 5 real seconds (`ForeignRecheckSeconds`) and whenever DD sends
  `DDI_DeviceRemoved`, and its gag is fitted and the arms are bound once the device is gone. See [Engaged by Nicole](#engaged-by-nicole) for the removal rules
  and notices.
- Engaging only sets the state; the next reconcile (0.1 real seconds later) fits the gag and then the arms, and only once
  combat is over (the same rule as every later re-bind).

#### Engaged by Nicole

- Nicole's Trapped in Wards release reply ends by engaging bondage mode for the player, during the
  lockout she has just released ([Trapped in Wards quest](../quests/trapped-in-wards.md#trapped-in-wards-quest)).
  It is not refused by another mod's devices, and it removes none of them. Another mod's gag
  (`zad_DeviousGag`, not our large ball gags) and arm restraint (`zad_DeviousHeavyBondage`, not our
  restraints or binding) are never removed: the goo waits for each to come off and fits its gag or binds the
  arms then. The Warded arm cuffs and any other mod's arm cuffs stay on (they are not heavy bondage).
- Another mod's gag, quest or removable, is waited out like its heavy bondage: bondage mode is engaged anyway, and
  the goo makes no fit attempt and no failure backoff until that device comes off (its inventory, UD unlock or DD
  `DDI_DeviceRemoved` event wakes the monitor, plus the `ForeignRecheckSeconds` recheck), then fits the gag.
  The gag wait has its own one-time-per-device notice "The goo cannot reach your mouth through that."; the
  arm restraint wait keeps "The goo cannot reach your arms through that."
- The same rules apply to every engage, manual or by Nicole. Once bondage mode is on, however engaged, the goo waits
  for another mod's gag whenever it needs to fit its own (for example a removable gag the wearer puts on after taking the goo's
  gag off), the same way; another mod's heavy bondage is waited out too.
- If bondage mode is already on, nothing changes.

### The restraints

- **Which.** While the Warded arm cuffs are worn, the arms are tied by the cuffs' tie-up: the
  nameless Soul-Goo Binding (an invisible heavy bondage, UD's own invisible armbinder `156EEB`
  pattern: no model, no name). Otherwise a random Soul-Goo armbinder, boxbinder or butterfly binder
  (DD Expansion's black ebonite models, no copied files). Every re-bind rolls again.
- **Real UD devices.** The four records are heavy bondage (DD keywords, the quest item and UD
  device keywords) on `GooBelt_BondageRenderScript`, so UD's menus and its heavy-bondage lookup
  (`getHeavyBondageDevice`) find them. The binding's rendered record does not carry `zad_InventoryDevice` (Devious Interests re-locks a removed item with it alone). Rendered and inventory records of the binding have empty
  names, which keeps it out of the inventory list; the render script reports its own device name
  to UD's menus.
- **Not removable by hand.** No key route (`KeyUnlockable` false: Soul Key, lockpick, struggle and
  cut never remove them) and `RequiresBondageMode` on their inventory scripts refuses any equip not
  made by the monitor (also the gag). All of them are destroy-on-remove, obey a Warded lockout
  (`ObeysWardedLockout` only) and are never sold or crafted.
- **Release arm bindings for an hour.** Button 1 of the shared Special menu ([Special menu](#the-special-menu)), offered on each
  restraint's own device menu and on the gag's, also in UD's inventory-disabled mode (UD then opens the heavy-bondage device's
  menu directly). The Warded pieces' Special menu has the same button again (since 0.3.173), so while the Warded cuffs tie the arms (the binding
  is the device worn) the tie-up is released from any Warded piece's menu, the gag's menu or the binding in UD's device list. It is allowed
  during a Warded lockout. Releasing destroys a Soul-Goo restraint or unties the cuffs (removes the binding); the cuffs stay
  on. The notification "The goo lets go of your arms. It will take hold again in an hour." shows. The menus of the gag and the
  restraints show "The goo will bind your arms again in about N minutes." while the hour runs.
- **Re-bind.** After 1 game hour a new random restraint (the cuffs' tie-up whenever the Warded cuffs
  are worn) is fitted, once combat is also over. Waiting or sleeping past the hour re-binds right
  after.
- **Another mod's restraint.** Whenever the goo needs to bind the arms (the first fit after engaging,
  a re-bind, the cuffs' tie-up) and another mod's heavy bondage is worn, it never removes it: the goo
  waits, with no fit attempt and no failure backoff, until it comes off (its inventory or unlock event wakes
  the monitor) and binds then. "The goo cannot reach your arms through that."
  shows once per such device (the same for quest and removable ones). Another mod's gag is waited out the same way
  ([large ball gag](#soul-goo-large-ball-gag-bondage-mode-part-1)) with "The goo cannot reach your mouth through that." once per
  such device, whenever the goo needs to fit its own gag (first fit, refit after combat or after a manual removal).
  A worn keyword that no inventory device can be named for (left behind after another mod removed its device) stops
  blocking the fit after 10 s, so a stale keyword cannot leave the arms or the mouth empty forever. The jail repair
  also leaves a gag or arm restraint to the monitor while a named foreign device of the same kind is worn, rather than
  fitting over it.
  The goo's arm restraint is then re-tied at the next free moment. The notice above shows once per device, and "The goo closes around your arms again." only when the
  restraint is actually worn and only on a re-bind (after a combat or manual release, or when the
  goo replaces the cuffs' tie-up); the first fit after engaging shows only the engage message.
- **Combat.** Entering combat frees the arms at once and then takes the gag off ([large ball gag](#soul-goo-large-ball-gag-bondage-mode-part-1)), unless the goo is mid-way
  through fitting or removing a device, in which case right after; about 5 real seconds
  after combat the gag is fitted again, then the arms are bound. A manual release keeps its own hour through a fight.
- **Cuffs mid-mode.** Warded cuffs removed while they tie the arms: the goo swaps to a random
  Soul-Goo restraint at the next reconcile out of combat. Cuffs put on while a Soul-Goo restraint is
  worn: the restraint stays until the next re-bind, which then uses the cuffs' tie-up.

### Colors

Bondage mode locks its devices in the color of the first worn Soul-Goo piece, checking the **catsuit, then boots, then
gloves, then hood** (each piece read Red before White). Black pieces and absent pieces fall through to the next kind;
with no colored piece the devices are black, as they are for the original Black catsuit, the Heavy and Light Black
ones, and no catsuit. The color is read when the goo locks a restraint (the first bind, every re-bind and the swap after
the Warded cuffs come off); a restraint already on keeps its color until it is next bound. The reconcile does not swap a
worn restraint, since a swap means a removal and a lock, so changing pieces while bound shows at the next re-bind.
The monitor reads the color from eight red/white form lists — `GooBelt_SoulGoo{Red,White}{Catsuits,Boots,Gloves,Hoods}Rendered`
(Heavy then Light of that color) — and uses the same priority against the locked-device records when a jail strip left
only the inventory item. `GooBelt_BondageRestraints`
holds every arm restraint of every color and the binding (inventory then rendered; the monitor wakes on any of
them). Red and White restraints are the Black one with another DD source and armature, and are otherwise identical
(keywords, scripts, properties, enchantment, `RequiresBondageMode`, `DestroyOnRemove`, no `zad_InventoryDevice` on the
rendered record):

| Restraint (the armbinders are DD NG's "(New)" ebonite ones) | DD source inventory | DD armature | Inventory / rendered |
| --- | --- | --- | --- |
| Black Soul-Goo Armbinder / Boxbinder / Butterfly Binder | `A00001` (`zadNG_BLEArmbinderNewInventory`) / `A2006E` / `A1009D` | `A00013` / `A20071` / `A1009F` | `GooBelt_SoulGooArmbinder_*` / `GooBelt_SoulGooBoxbinder_*` / `GooBelt_SoulGooButterfly_*` |
| Red Soul-Goo Armbinder | `zadNG_RDEArmbinderNewInventory` `A0001C` | `A00022` | `GooBelt_SoulGooRedArmbinder_Inventory` / `_Rendered` |
| Red Soul-Goo Boxbinder | `zadNG_BoxbinderEboniteRed_ID` `A20074` | `A20072` | `GooBelt_SoulGooRedBoxbinder_Inventory` / `_Rendered` |
| Red Soul-Goo Butterfly Binder | `zadNG_ButterflyRedEbonite_ID` `A100A5` | `A100A3` | `GooBelt_SoulGooRedButterfly_Inventory` / `_Rendered` |
| White Soul-Goo Armbinder | `zadNG_WTEArmbinderNewInventory` `A00016` | `A00018` | `GooBelt_SoulGooWhiteArmbinder_Inventory` / `_Rendered` |
| White Soul-Goo Boxbinder | `zadNG_BoxbinderEboniteWhite_ID` `A20076` | `A20073` | `GooBelt_SoulGooWhiteBoxbinder_Inventory` / `_Rendered` |
| White Soul-Goo Butterfly Binder | `zadNG_ButterflyWhiteEbonite_ID` `A100A7` | `A100A4` | `GooBelt_SoulGooWhiteButterfly_Inventory` / `_Rendered` |

The large ball gag is colored the same way, from `GooBelt_BondageGags` (inventory then rendered for Black, Red, White) through
`GooBelt_Utils.BondageGagInventory`/`BondageGagRendered` (the priority color of the worn suit; `WornBondageGagColor` reads a worn
gag's color) and the monitor's `CatsuitColor`. The gag is fitted in the color of the catsuit at its own fit time, so after a
manual removal or a combat release it can come back in a new color if the catsuit changed meanwhile:

| Gag | DD source inventory / rendered | Inventory / rendered |
| --- | --- | --- |
| Black Soul-Goo Large Ball Gag | `047C07` / `047C06` | `GooBelt_SoulGooBlackGag_*` |
| Red Soul-Goo Large Ball Gag | `001D9A` / `001D9B` | `GooBelt_SoulGooRedGag_*` |
| White Soul-Goo Large Ball Gag | `001DAC` / `001DAD` | `GooBelt_SoulGooWhiteGag_*` |

The old panel gag stayed black because DD's red and white panel gags (`zadx_RDEGagEbHarnPanelInventory` `011130`,
`zadx_WTEGagEbHarnPanelInventory` `00F054`) have rendered records (`01112E`, `00F052`) with no armature; the ball gag has all three
colors, so the panel gag was retired. The invisible binding has no model and no color.

### Releasing

- "Release bondage mode" is on every Warded piece's Special menu while bondage mode is on, and only
  while no Warded lockout runs (`GooBelt_WardedMonitorScript.IsSealed`); a press during a lockout
  is refused with "The wards hold the goo fast until the lockout ends." It destroys the gag and the
  arm restraint on the next reconcile. The gag and the arms are released
  for an hour through [the gag's and the restraints' menu](#the-special-menu) or the same two buttons on the Warded pieces' menu.
- When the last Warded piece is removed, bondage mode ends the same way (a lockout cannot still be
  running then) with "With the wards gone, the goo falls away."
- A companion using the helper menu may do each action the wearer could (engage, release bondage
  mode, extend the lockout, and from the gag's or restraint's menu remove the gag or release the arms).

### Monitor details

- The monitor is awake while bondage mode is on or a gag is worn; every lock and removal happens
  in its reconcile pass ([large ball gag](#soul-goo-large-ball-gag-bondage-mode-part-1)). Its forms (zadLibs, UD main, the monitors, the gag, restraints and
  binding) are resolved once in `Setup`. A device is fitted by DD `LockDevice` with the `GooBelt_BondageEquipAuthorized` flag set and
  the monitor waits for UD's `UDEvent_DeviceLocked`; removal is UD `unlockRestrain` with
  `GooBelt_RemovalAuthorized` set, retried up to three times, then UD's cleanup is finished
  (`FinishUDRemoval`). Waits time out at 15 real seconds.
- State survives save/load (the alias's `Setup` re-registers the mod events and wakes the monitor; a
  load is not treated as a fight just ended).
- The monitor's lock/removal sequence is shared with Goo Evolution through `GooBelt_Utils`
  (`LockDeviceAndWait`, `RemoveDeviceOnce`, `FinishUDRemoval`); each quest keeps its own
  `UDEvent_DeviceLocked` registration. `GooBelt_RemovalAuthorized` is a count (`AuthorizeRemoval`,
  `RevokeRemoval`). If a gag or restraint will not come off, bondage mode stays on with the release
  pending and the reconcile retries after a backoff or the next device event.
