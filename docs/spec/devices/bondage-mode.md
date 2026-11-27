# Bondage mode

## Black Soul-Goo Panel Gag (bondage mode, part 1)

A sixth Black Soul-Goo piece: a black ebonite harness panel gag, for any gender. It exists in black only, whatever the
catsuit color (DD's red and white panel gags have no armature to render; [bondage mode, "Colors"](#colors)). The rendered record
links DD Expansion's ArmorAddon `0116DE` (enchantment `00DFD3`), the same mesh as UD's Abadon panel
gag, in slot 44 (`0x4000`), so it needs no copied files. It comes only from bondage mode
([bondage mode](#bondage-mode-part-2)): it refuses every manual equip (`RequiresBondageMode`), so console `additem` plus equip is
refused too.

| Item | Inventory / rendered EditorID |
| --- | --- |
| **Black Soul-Goo Panel Gag** | `GooBelt_SoulGooGag_Inventory` / `_Rendered` |

- **Keywords.** DD's gag (`7EB8`), panel (`1F306`) and lockable (`3894`) keywords plus our Soul-Goo
  keywords. It is destroy-on-remove (DD `DestroyOnRemove` true on the inventory script).
- **Waits out a jail strip.** The monitor fits, rebinds, regags, recolors and ends nothing while a jail strip is recent or the
  Warded repair is pending ([Repair of lost rendered copies](warded.md#repair-of-lost-rendered-copies)); the repair's wake ends the
  wait. If the worn suit's rendered copy is gone but its inventory item is on the lock record, the arm restraint takes that suit's
  color (not black). A restraint already fitted keeps its color until it is next bound.

- **No key route.** `GooBelt_SoulGooGagRenderScript` sets `KeyUnlockable` false ([Record and script contract](../quests/goo-protection.md#record-and-script-contract), the shared base): the Soul Key, lockpick and repair entries are hidden, the lock minigame is
  refused and key unlocks do nothing. Only our own scripted removals (`GooBelt_RemovalAuthorized`)
  and UD's `UD_blockSlotUpdate` maintenance pass remove it. It obeys a Warded lockout
  (`ObeysWardedLockout` only; it never starts or extends one).
- **Plug menu.** UD's panel-gag Special menu (UD MESG `15289C`) offers Insert plug and Remove plug.
  Either needs free hands: the wearer's, where bondage mittens count as no hands, or a helper's in the
  helper menu. Removing the plug is allowed during a Warded lockout. The plug state is DD's panel
  faction rank (`GooBelt_Utils.GagPlugged`).
- **Drool** like UD's gags (`OnUpdateHourPost`, 34 percent).
- **Hood.** The Soul-Goo hood does not conflict: `CheckConflict` refuses only another mod's gag, the
  Soul-Goo monitor exempts our keyword, and the slots differ (hood `0x1002`, gag `0x4000`). The hood's
  `zad_PermitOral` is reasoned (unverified) to let a gag through DD's own equip-time check; that
  code is only stubs in `tools/deps` (`PLAN.md`, Active known-unknowns).

### Bondage monitor

Quest `GooBelt_BondageMonitor`, player only, with `GooBelt_BondagePlayerAlias` restarting
it on load:

- Event-driven, with no polling loop. It is awake only while the gag is worn or bondage
  mode is on ([bondage mode](#bondage-mode-part-2)): the gag's `InitPostPost` and `onRemoveDevicePost` wake it (`Wake`), and the
  alias restarts it on load (`Setup`). Every lock and removal happens in one `Reconcile` pass
  (busy/dirty: an event arriving mid-pass makes it run once more, passes never stack), woken by:
  the combat ability (below); inventory changes of the player (forwarded by
  `GooBelt_WardedPlayerAlias`, compared by identity against the cached gag, restraint, binding and
  Warded forms) and UD's `UDEvent_DeviceUnlocked`, 0.1 real seconds later; one real-time wake (the
  5 s after-combat delay, the soon-reconcile after a menu action, backoff retries; a sooner wake is
  never pushed later); and one game-time wake at the earliest manual return, which also fires after
  waiting or sleeping (reasoned, unverified).
- **Combat detection.** While awake, the hidden ability `GooBelt_BondageCombatAbility` (a
  constant self ability, MGEF `GooBelt_BondageCombatEffect` with script
  `GooBelt_BondageCombatEffect`) is on the player. Its one effect carries the condition
  `IsInCombat == 1` on the subject, so the effect starts and finishes with combat and reports to the
  monitor (`OnCombatChanged`). It is removed again when the monitor goes idle. Reasoned, unverified:
  that the engine re-evaluates the condition about once a second and fires `OnEffectStart` /
  `OnEffectFinish` on the transitions for the player (PLAN.md Active known-unknowns). A finish that never arrives is covered:
  while in combat the monitor rechecks every 5 real seconds (the pass re-reads `IsInCombat`), which costs nothing
  outside combat; a start that never arrives is noticed only at the next event or wake. `IsInCombat` is also read
  once when the monitor wakes and at the start of every pass. A pass that holds the monitor busy for over 150 real
  seconds (a lost thread) is treated as stale and reset, and events are ignored until `Setup` has run after a load.
  Skyrim resumes the Papyrus stacks saved in a save file, so a pass in progress when the save was made resumes on load:
  `Setup` clears the monitor's flags and a generation counter makes the resumed pass stop at its next check
  (the trace "bondage monitor pass from before the load stopped").
- **Failures back off.** A failed push-off, fit or release is not repeated at once (not within 5
  real seconds, whatever events arrive) and is retried after 60 real seconds, doubling to 600, reset
  by a clean pass, as well as on the next relevant event. A foreign device that cannot be removed at
  all (quest or generic-blocked) is waited out by events only, with no timer.
- **Combat.** Entering combat pulls the plug at once (state "combat"), unless the goo is mid-way
  through fitting or removing a device, in which case right after (up to about 15 to 45 real seconds);
  it goes back after 5 real seconds out of combat. The goo puts the plug back quietly: DD's
  `PlugPanelGag` takes the plug item from the inventory with a visible "removed" notice
  (`zadLibs.psc:2502-2510`, DD NG `f521932`), so the monitor does DD's three steps itself (the
  `GagPanelStateChange` mod event, a silent `RemoveItem` of `zad_gagPanelPlug`, panel faction rank 1).
  Inserting the plug from the gag's menu still uses DD's call.
- **Manual removal.** A plug the wearer removes returns after 1 game hour, but only once combat has
  also ended (a manual removal keeps its timer through a fight). A plug removed by anything else is
  treated as a manual removal (noticed at the next reconcile, not instantly). Waiting or sleeping past the hour re-plugs right after (the game-time wake).
- Opening the gag's menu with the plug out and a timer running shows "The goo will seal your gag
  again in about N minutes." top-left.

## Bondage mode (part 2)

Bondage mode keeps the Soul-Goo panel gag and an arm restraint on the player. It is player-only and
is run by `GooBelt_BondageMonitor` ([panel gag](#black-soul-goo-panel-gag-bondage-mode-part-1)). State is StorageUtil on the player (no script-level
arrays): `GooBelt_BondageActive`, the release
and arms-out states and the return time in game days.

| Item | Inventory / rendered EditorID | Used |
| --- | --- | --- |
| **Black Soul-Goo Armbinder** | `GooBelt_SoulGooArmbinder_Inventory` / `_Rendered` | random pick |
| **Black Soul-Goo Boxbinder** | `GooBelt_SoulGooBoxbinder_Inventory` / `_Rendered` | random pick |
| **Black Soul-Goo Butterfly Binder** | `GooBelt_SoulGooButterfly_Inventory` / `_Rendered` | random pick |
| **Soul-Goo Binding** (nameless) | `GooBelt_SoulGooBinding_Inventory` / `_Rendered` | the Warded arm cuffs' tie-up |
| `GooBelt_BondageSpecialMsg` | the restraints' Special menu |
| `GooBelt_BondageCombatAbility` / `GooBelt_BondageCombatEffect` | combat detection ([panel gag](#black-soul-goo-panel-gag-bondage-mode-part-1)) |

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
  switches on, and the reconcile deals with the device. Another mod's gag is pushed off before the goo's gag is fitted; another
  mod's heavy bondage is waited out, re-checked every 5 real seconds (`ForeignRecheckSeconds`) and whenever DD sends
  `DDI_DeviceRemoved`, and the arms are bound once it is gone. See [Engaged by Nicole](#engaged-by-nicole) for the removal rules
  and notices.
- Engaging only sets the state; the next reconcile (0.1 real seconds later) fits the gag and then the arms, and only once
  combat is over (the same rule as every later re-bind).

#### Engaged by Nicole

- Nicole's Trapped in Wards release reply ends by engaging bondage mode for the player, during the
  lockout she has just released ([Trapped in Wards quest](../quests/trapped-in-wards.md#trapped-in-wards-quest)).
  It is not refused by another mod's devices: before fitting its gag, the goo removes another
  mod's gag (`zad_DeviousGag`, not our panel gag). Another mod's arm restraint
  (`zad_DeviousHeavyBondage`, not our restraints or binding) is never removed: the goo waits for it to
  come off and binds the arms then. The Warded arm cuffs and any other mod's arm cuffs stay on (they are not heavy bondage).
- The gag's removal follows the push-off rule of "Another mod's restraint" ([The restraints](#the-restraints)):
  through the Soul-Goo monitor's blocking removal, destroy-on-remove devices are destroyed and others
  go back to the inventory. It runs in the reconcile after the dialogue, out of combat.
- A quest or generic-blocked gag is never removed. Bondage mode is engaged anyway and the goo waits
  for that device to come off (its inventory or unlock event wakes the monitor), then fits the gag. The
  foreign-gag wait has its own one-time "The goo cannot reach your mouth through that." notice; the
  foreign arm restraint wait (any kind, quest or not) keeps "The goo cannot reach your arms through that."
- The same rules apply to every engage, manual or by Nicole. Once bondage mode is on, however engaged, the goo pushes off
  another mod's gag whenever it needs to fit its own (for example a removable gag the wearer puts on after taking the goo's
  gag off), by the same rule; another mod's heavy bondage is always waited out.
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
- **Release your arms for an hour.** Offered on each restraint's own Special menu
  (`GooBelt_BondageSpecialMsg`, button "Release your arms for an hour", "(Back)"), which also works
  in UD's inventory-disabled mode, where UD opens the heavy-bondage device's menu directly. It is
  also on the Warded arm cuffs' Special menu, but only while the cuffs tie the arms (a Soul-Goo
  restraint is the one worn). It is allowed during a Warded lockout. Releasing destroys a Soul-Goo
  restraint or unties the cuffs (removes the binding); the cuffs stay on. The notification "The goo
  lets go of your arms. It will take hold again in an hour." shows. The menus of the cuffs and the
  restraints show "The goo will bind your arms again in about N minutes." while the hour runs.
- **Re-bind.** After 1 game hour a new random restraint (the cuffs' tie-up whenever the Warded cuffs
  are worn) is fitted, once combat is also over. Waiting or sleeping past the hour re-binds right
  after.
- **Another mod's restraint.** Whenever the goo needs to bind the arms (the first fit after engaging,
  a re-bind, the cuffs' tie-up) and another mod's heavy bondage is worn, it never removes it: the goo
  waits, with no fit attempt and no failure backoff, until it comes off (its inventory or unlock event wakes
  the monitor) and binds then. "The goo cannot reach your arms through that."
  shows once per such device (the same for quest and removable ones). Another mod's gag is different: the goo still
  pushes it off through the Soul-Goo monitor's blocking removal ([panel gag](#black-soul-goo-panel-gag-bondage-mode-part-1)): destroy-on-remove devices are destroyed, others stay in the inventory.
  If the Soul-Goo monitor is already removing that device itself (the wearer also has the catsuit on), the push-off
  defers with the trace "Soul-Goo is already removing <gag>; push-off deferred" and retries on the next pass.
  The goo's arm restraint is then re-tied at the next free moment. The notice above shows once per device, and "The goo closes around your arms again." only when the
  restraint is actually worn and only on a re-bind (after a combat or manual release, or when the
  goo replaces the cuffs' tie-up); the first fit after engaging shows only the engage message.
- **Combat.** Entering combat frees the arms at once (and pulls the plug), unless the goo is mid-way
  through fitting or removing a device, in which case right after; about 5 real seconds
  after combat the arms are bound again. A manual release keeps its own hour through a fight.
- **Cuffs mid-mode.** Warded cuffs removed while they tie the arms: the goo swaps to a random
  Soul-Goo restraint at the next reconcile out of combat. Cuffs put on while a Soul-Goo restraint is
  worn: the restraint stays until the next re-bind, which then uses the cuffs' tie-up.

### Colors

Bondage mode locks its devices in the color of the worn Soul-Goo catsuit: Red catsuits (Heavy or Light Red) give red
restraints, White give white, and the original Black catsuit, the Heavy and Light Black ones and no catsuit at all give
black. The color is read when the goo locks a restraint (the first bind, every re-bind and the swap after the Warded
cuffs come off); a restraint already on keeps its color until it is next bound. The reconcile does not swap a worn
restraint, since a swap means a removal and a lock, so changing the catsuit while bound shows at the next re-bind.
The monitor reads the color from two form lists, `GooBelt_SoulGooRedCatsuitsRendered` and
`GooBelt_SoulGooWhiteCatsuitsRendered` (Heavy then Light catsuit of that color); `GooBelt_BondageRestraints`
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

**Missing color: the panel gag.** DD's red and white panel gags (`zadx_RDEGagEbHarnPanelInventory` `011130`,
`zadx_WTEGagEbHarnPanelInventory` `00F054`) exist, but their rendered records (`01112E`, `00F052`) have no armature
at all, so there is nothing to render when worn. The gag stays black in every color. The invisible binding has no model
and no color.

### Releasing

- "Release bondage mode" is on every Warded piece's Special menu while bondage mode is on, and only
  while no Warded lockout runs (`GooBelt_WardedMonitorScript.IsSealed`); a press during a lockout
  is refused with "The wards hold the goo fast until the lockout ends." It destroys the gag and the
  arm restraint on the next reconcile.
- When the last Warded piece is removed, bondage mode ends the same way (a lockout cannot still be
  running then) with "With the wards gone, the goo falls away."
- A companion using the helper menu may do each action the wearer could (engage, release bondage
  mode, release the arms, extend the lockout).

### Monitor details

- The monitor is awake while bondage mode is on or the gag is worn; every lock and removal happens
  in its reconcile pass ([panel gag](#black-soul-goo-panel-gag-bondage-mode-part-1)). Its forms (zadLibs, UD main, the monitors, the gag, restraints and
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
