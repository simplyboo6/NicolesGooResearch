Scriptname GooBelt_BondageMonitorScript extends Quest
{Bondage mode monitor: owns the large ball gag and the arm restraints for the player. Bondage mode is engaged
 from a Warded piece's Special menu and keeps a gag and an arm restraint on the player, both in the color of the worn Soul-Goo
 suit (catsuit first, then boots, gloves and hood): the gag, and the Warded arm cuffs' tie-up (an invisible binding) when the
 cuffs are worn, otherwise a random Soul-Goo armbinder, boxbinder or butterfly. The goo frees the arms and takes the gag off when combat starts and puts both back once
 combat has ended (the gag first); a gag or arms the wearer released by hand come back an hour later, but only once combat has
 also ended. Event-driven, with no polling loop: while bondage mode is on or a gag is worn, a hidden ability reports combat
 starting and ending, inventory and UD events report device changes, and two timers (game time for the hour, real time for the
 after-combat delay and for backoff retries) wake the one Reconcile pass that does every lock and removal.}

; The gag and the arm restraints take the color of the first worn Soul-Goo piece in the order catsuit, boots, gloves,
; hood (black unless one of these lists has a worn piece), picked when bondage mode locks them; a device already on keeps
; its color until it is next fitted (reconcile does not swap it).
FormList Property RedCatsuitList Auto
FormList Property WhiteCatsuitList Auto
FormList Property RedBootsList Auto
FormList Property WhiteBootsList Auto
FormList Property RedGlovesList Auto
FormList Property WhiteGlovesList Auto
FormList Property RedHoodList Auto
FormList Property WhiteHoodList Auto
; Every arm restraint of every color, inventory and rendered, and the invisible binding.
FormList Property RestraintList Auto

; Real seconds after a change event or a menu action before the reconcile runs, so menus never wait on a lock or
; removal.
Float Property SoonSeconds = 0.1 AutoReadOnly
; Failed locks and removals are retried after this many real seconds, doubling up to the cap; any clean pass resets it.
Float Property BackoffStartSeconds = 60.0 AutoReadOnly
Float Property BackoffMaxSeconds = 600.0 AutoReadOnly
; After a failed lock or removal the same step is not retried for this many real seconds, whatever events arrive: the
; failed attempt's own inventory events must not start another attempt at once.
Float Property FailureHoldSeconds = 5.0 AutoReadOnly
; Real seconds the player must be out of combat before the gag is fitted and the arms are bound again.
Float Property CombatEndDelaySeconds = 5.0 AutoReadOnly
; While in combat (or without the combat ability) the monitor looks again this often, in case the ability's finish event
; is never delivered; only then does anything run on a timer for combat.
Float Property CombatRecheckSeconds = 5.0 AutoReadOnly
; Game hours before a gag or arms the wearer released by hand are put back.
Float Property GagReturnHours = 1.0 AutoReadOnly
Float Property ArmsReturnHours = 1.0 AutoReadOnly

; State is StorageUtil on the player, with no script-level arrays: an array cannot be created on an existing save's quest
; instance.
; GagOutKey: 0 the gag is (or is to be) on, 1 the wearer took it off by hand, 2 the goo took it off for combat. GagReturnAtKey: game
; days, for a manual removal.
String Property GagOutKey = "GooBelt_BondageGagOut" AutoReadOnly
String Property GagReturnAtKey = "GooBelt_BondageGagReturnAt" AutoReadOnly
Int Property GagOn = 0 AutoReadOnly
Int Property GagOutManual = 1 AutoReadOnly
Int Property GagOutCombat = 2 AutoReadOnly
; Set by ReleaseBondage; the next reconcile removes the devices and then ends bondage mode.
String Property ReleasePendingKey = "GooBelt_BondageReleasePending" AutoReadOnly
; Set once EndBondage has told the wearer a device would not come off, so the retries stay quiet.
String Property RemoveFailedShownKey = "GooBelt_BondageRemoveFailedShown" AutoReadOnly
; ArmsOutKey: 0 the arms are (or are to be) bound, 1 the wearer released them by hand, 2 the goo freed them for combat.
; ArmsReturnAtKey: game days, for a manual release.
String Property ArmsOutKey = "GooBelt_BondageArmsOut" AutoReadOnly
String Property ArmsReturnAtKey = "GooBelt_BondageArmsReturnAt" AutoReadOnly
Int Property ArmsBound = 0 AutoReadOnly
Int Property ArmsOutManual = 1 AutoReadOnly
Int Property ArmsOutCombat = 2 AutoReadOnly
; For another mod's heavy bondage: the inventory form the wearer was last told about; each device is told once.
; ClearForeignDevice forgets it as soon as no device with that kind's keyword is worn.
String Property ForeignNotifiedKey = "GooBelt_BondageForeignNotified" AutoReadOnly
; The same for another mod's gag.
String Property ForeignGagNotifiedKey = "GooBelt_BondageForeignGagNotified" AutoReadOnly
; Real seconds a worn heavy-bondage or gag keyword that cannot be tied to any inventory device is waited on. Another mod can
; leave its keyword behind after its device is removed; waiting forever would stop the goo from binding or gagging.
Float Property ForeignUnnamedTimeoutSeconds = 10.0 AutoReadOnly
String Property ForeignUnnamedAtKey = "GooBelt_BondageForeignUnnamedAt" AutoReadOnly
String Property ForeignGagUnnamedAtKey = "GooBelt_BondageForeignGagUnnamedAt" AutoReadOnly

; Rendered devices UD has finished setting up (UDEvent_DeviceLocked) on the player. A StorageUtil form list on this
; quest.
String Property LockedDevicesKey = "GooBelt_BondageUDLocked" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
String Property UnlockedEventName = "UDEvent_DeviceUnlocked" AutoReadOnly
; DD's own removal event (zadLibs.SendDeviceRemovedEventVerbose; the arguments are the inventory item, its device keyword and
; the wearer). It also fires for devices UD never unlocks, such as another mod's restraint taken off by hand.
String Property DeviceRemovedEventName = "DDI_DeviceRemoved" AutoReadOnly
; While the goo waits for another mod's restraint or gag to come off, it looks again this often (real seconds), in case that
; removal sent no event at all.
Float Property ForeignRecheckSeconds = 5.0 AutoReadOnly
; Oldest entries are dropped past this, as events for devices this quest never waits on also arrive.
Int Property MaxTrackedDevices = 16 AutoReadOnly
; A pass that has held _busy this long (real seconds) is taken to have lost its thread. The longest pass is EndBondage
; removing two devices (a gag and an arm restraint), each up to GooBelt_Utils.MaxRemoveAttempts() attempts of
; GooBelt_Utils.DeviceTimeoutSeconds() plus GooBelt_Utils.RemoveSettleSeconds(): 2 * 3 * (15 + 1) = 96 s. The first pass
; after Nicole engages is shorter: fitting the gag and the arms waits at most GooBelt_Utils.DeviceTimeoutSeconds()
; each: 2 * 5 + 2 * 15 = 40 s. 150 s leaves margin so a slow pass is not mistaken for a dead one.
Float Property StaleBusySeconds = 150.0 AutoReadOnly

String Property EngageMessage = "The goo thickens around you and takes hold." AutoReadOnly
String Property ReleaseMessage = "The goo loosens its hold and falls away." AutoReadOnly
String Property SealedMessage = "The wards hold the goo fast until the lockout ends." AutoReadOnly
String Property RemoveFailedMessage = "The goo clings on; it will keep trying to let go." AutoReadOnly
String Property WardsGoneMessage = "With the wards gone, the goo falls away." AutoReadOnly
String Property GagReleasedMessage = "The goo lets go of your mouth. It will take hold again in an hour." AutoReadOnly
String Property GagFreedMessage = "The goo releases your mouth." AutoReadOnly
String Property GagBoundMessage = "The goo fills your mouth again." AutoReadOnly
String Property ArmsReleasedMessage = "The goo lets go of your arms. It will take hold again in an hour." AutoReadOnly
String Property ArmsFreedMessage = "The goo lets go of your arms so you can fight." AutoReadOnly
String Property ArmsBoundMessage = "The goo closes around your arms again." AutoReadOnly
String Property ForeignArmsMessage = "The goo cannot reach your arms through that." AutoReadOnly
String Property ForeignGagMessage = "The goo cannot reach your mouth through that." AutoReadOnly

; True from Wake until the monitor goes idle (bondage mode off and no gag): the combat ability is on the player and
; change events are acted on. Setup clears it, and so every other flag below: none of them survives a load.
Bool _awake = False
; True while a reconcile pass runs; a second caller only sets _dirty, which makes the running pass go round once more.
; A save can be made mid-pass, and loading it resumes that pass's thread from the save, so a _busy in a save belongs to a
; thread the same save resumes. Setup clears it anyway, since the resumed thread can be stuck on an event that never
; arrives, and bumps _passGeneration so a resumed thread stops instead of touching the flags.
Bool _busy = False
Bool _dirty = False
; Set once the pass-busy trace has been written for the running pass; reset when a pass starts.
Bool _busyTraced = False
; Changes whenever _busy is cleared from outside the pass that holds it (Setup, the stale watchdog); every pass captures
; it when it takes _busy and stops, touching nothing, once it differs. A plain Int, never an array.
Int _passGeneration = 0
; Real time the running pass started (set before every pass, so chained passes each get the full allowance); see
; StaleBusySeconds. Utility.GetCurrentRealTime restarts with every game session, and Setup clears _busy on load.
Float _busySince = 0.0
; True once Setup has run in this game session: the alias clears it on every load (MarkUnloaded) before Setup, so combat
; and inventory events that reach the saved _awake state ahead of Setup are ignored.
Bool _ready = False
; The player is in combat. Kept up to date by the combat ability's start and finish events (OnCombatChanged), and
; re-read with IsInCombat at the start of every pass; read once when the monitor wakes.
Bool _inCombat = False
; Real time when the after-combat delay is over. Utility.GetCurrentRealTime restarts with every game session.
Float _combatEndAt = 0.0
; Real time the single real-time wake is due, or 0 when none is pending (see ScheduleReal), and the game time (days) of
; the single game-time wake.
Float _realWakeAt = 0.0
Float _gameWakeAt = 0.0
; Failure backoff. _failed: a step failed in this pass; _pending: a step was skipped because it failed a moment ago.
Bool _failed = False
Bool _pending = False
Float _backoff = 0.0
Float _retryAt = 0.0
Float _holdUntil = 0.0
; True while the player wears another mod's heavy bondage that keeps the arms from being bound; the foreign device's own
; inventory and unlock events are then relevant. Setup and GoIdle clear both waiting flags.
Bool _waitingForeign = False
; The same for another mod's gag that keeps the goo's gag from being fitted.
Bool _waitingForeignGag = False

; Resolved once (EnsureForms) rather than on every pass.
zadLibs _libs = None
UDCustomDeviceMain _udMain = None
GooBelt_WardedMonitorScript _wardedMonitor = None
Spell _combatAbility = None

Function EnsureForms()
    if !_libs
        _libs = GooBelt_Utils.DdLibs()
    endif
    if !_udMain
        _udMain = GooBelt_Utils.UdMain()
    endif
    if !_wardedMonitor
        _wardedMonitor = GooBelt_Utils.WardedMonitor()
    endif
    if !_combatAbility
        _combatAbility = GooBelt_Utils.BondageCombatAbility()
    endif
EndFunction

; The color one piece kind gives the wearer: Red before White, or -1 when no piece of that kind is worn. Black pieces
; and an absent piece leave the next lower-priority kind to decide.
Int Function PieceColor(Actor akPlayer, FormList akRedList, FormList akWhiteList)
    if GooBelt_Utils.WearsAnyOf(akPlayer, akRedList)
        return 1
    endif
    if GooBelt_Utils.WearsAnyOf(akPlayer, akWhiteList)
        return 2
    endif
    return -1
EndFunction

; The same lookup against the lock record for the jail-strip case: the rendered copy is gone, the inventory item remains.
Int Function LockedPieceColor(Actor akPlayer, FormList akRedList, FormList akWhiteList)
    String loc_key = GooBelt_Utils.LockedDevicesKey()
    Int loc_index = StorageUtil.FormListCount(akPlayer, loc_key)
    while loc_index > 0
        loc_index -= 1
        Armor loc_inventory = StorageUtil.FormListGet(akPlayer, loc_key, loc_index) as Armor
        if loc_inventory && akPlayer.GetItemCount(loc_inventory) > 0
            Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
            if loc_rendered && akRedList && akRedList.HasForm(loc_rendered)
                return 1
            endif
            if loc_rendered && akWhiteList && akWhiteList.HasForm(loc_rendered)
                return 2
            endif
        endif
    endwhile
    return -1
EndFunction

; The color bondage mode locks its devices in: the first worn piece in priority order catsuit, then boots, gloves and
; hood (each read Red before White); black when none is colored. 0 black, 1 red, 2 white, as in
; GooBelt_Utils.BondageRestraintRendered.
Int Function CatsuitColor(Actor akPlayer)
    Int loc_color = PieceColor(akPlayer, RedCatsuitList, WhiteCatsuitList)
    if loc_color >= 0
        return loc_color
    endif
    loc_color = PieceColor(akPlayer, RedBootsList, WhiteBootsList)
    if loc_color >= 0
        return loc_color
    endif
    loc_color = PieceColor(akPlayer, RedGlovesList, WhiteGlovesList)
    if loc_color >= 0
        return loc_color
    endif
    loc_color = PieceColor(akPlayer, RedHoodList, WhiteHoodList)
    if loc_color >= 0
        return loc_color
    endif
    ; A jail strip took the rendered pieces away but the lock record still holds their inventory items: read the same
    ; priority order from the records so the repair can bring the right color back.
    loc_color = LockedPieceColor(akPlayer, RedCatsuitList, WhiteCatsuitList)
    if loc_color >= 0
        return loc_color
    endif
    loc_color = LockedPieceColor(akPlayer, RedBootsList, WhiteBootsList)
    if loc_color >= 0
        return loc_color
    endif
    loc_color = LockedPieceColor(akPlayer, RedGlovesList, WhiteGlovesList)
    if loc_color >= 0
        return loc_color
    endif
    loc_color = LockedPieceColor(akPlayer, RedHoodList, WhiteHoodList)
    if loc_color >= 0
        return loc_color
    endif
    return 0
EndFunction

Bool Function WearsCuffs(Actor akPlayer)
    return _wardedMonitor && _wardedMonitor.WardedArmCuffsRendered \
        && akPlayer.GetItemCount(_wardedMonitor.WardedArmCuffsRendered) > 0
EndFunction

; Called by the alias at the start of every load, before Setup, so nothing is acted on from the previous session's
; state.
Function MarkUnloaded()
    _ready = False
EndFunction

; Runs at startup and on every game load (from the alias).
Function Setup()
    Actor loc_player = Game.GetPlayer()
    _ready = False
    if _busy
        ; A thread the load resumed may have been mid-removal, and may never finish: its authorization is dropped and the
        ; generation bump makes it stop at its next check.
        GooBelt_Utils.ResetRemoval(loc_player)
        _passGeneration += 1
    endif
    _busy = False
    _dirty = False
    _awake = False
    _inCombat = False
    ; A load is not a fight just ended: do not make the gag or arms wait for a stopwatch that was not running.
    _combatEndAt = 0.0
    _realWakeAt = 0.0
    _gameWakeAt = 0.0
    _failed = False
    _pending = False
    _backoff = 0.0
    _retryAt = 0.0
    _holdUntil = 0.0
    _waitingForeign = False
    _waitingForeignGag = False
    ; Real time restarts with the game session, so an unnameable-device stamp from the previous one is meaningless.
    StorageUtil.UnsetFloatValue(loc_player, ForeignUnnamedAtKey)
    StorageUtil.UnsetFloatValue(loc_player, ForeignGagUnnamedAtKey)
    StorageUtil.SetIntValue(loc_player, GooBelt_Utils.BondageEquipAuthorizedKey(), 0)
    UnregisterForUpdate()
    UnregisterForUpdateGameTime()
    EnsureForms()
    ; Mod event registrations are not saved.
    RegisterForModEvent(LockedEventName, "OnUDDeviceLocked")
    RegisterForModEvent(UnlockedEventName, "OnUDDeviceUnlocked")
    RegisterForModEvent(DeviceRemovedEventName, "OnDDDeviceRemoved")
    _ready = True
    Wake()
EndFunction

Bool Function ShouldRun()
    return GooBelt_Utils.IsBondageActive(Game.GetPlayer()) || HasGagRendered()
EndFunction

; Idempotent: while bondage mode is on or the player wears a gag, starts (once) and schedules a reconcile soon;
; otherwise goes idle and forgets the gag state. Called when the gag locks, when it is removed, when bondage mode
; starts or ends and on load.
Function Wake()
    if !ShouldRun()
        GoIdle()
        return
    endif
    if !_awake
        GoActive()
    endif
    ScheduleReal(SoonSeconds)
EndFunction

; Puts the hidden combat ability on the player, which reports combat starting and ending. Costs nothing while idle.
; Whether the engine re-evaluates the ability's IsInCombat condition about once a second and fires
; OnEffectStart/OnEffectFinish on each change for the player is reasoned, unverified (PLAN.md Active known-unknowns); a
; missed finish is caught by the safety net in FinishReconcile, a missed start only at the next event.
Function GoActive()
    Actor loc_player = Game.GetPlayer()
    EnsureForms()
    _awake = True
    if _combatAbility && !loc_player.HasSpell(_combatAbility)
        loc_player.AddSpell(_combatAbility, False)
    endif
    _inCombat = loc_player.IsInCombat()
    Debug.Trace("GooBelt: bondage monitor awake, combat=" + _inCombat + " ability=" + _combatAbility)
EndFunction

Function GoIdle()
    Actor loc_player = Game.GetPlayer()
    _awake = False
    UnregisterForUpdate()
    UnregisterForUpdateGameTime()
    _realWakeAt = 0.0
    _gameWakeAt = 0.0
    _retryAt = 0.0
    _backoff = 0.0
    _waitingForeign = False
    _waitingForeignGag = False
    if _combatAbility && loc_player.HasSpell(_combatAbility)
        loc_player.RemoveSpell(_combatAbility)
    endif
    ClearGagState()
    ; An EngageBondage or gag lock that landed while this ran saw _awake still True and only scheduled a wake that was
    ; just unregistered, so look again now that _awake is False.
    if ShouldRun()
        Wake()
    endif
EndFunction

; A large ball gag is worn: its rendered copy is equipped. A rendered copy that is only in the inventory is a loose leftover (a
; repair or jail strip removed the inventory item), which must not pass for a worn gag.
Bool Function WearsGag()
    Actor loc_player = Game.GetPlayer()
    Int loc_color = 0
    while loc_color < GooBelt_FormIds.BondageColourCount()
        Armor loc_rendered = GooBelt_Utils.BondageGagRendered(loc_color)
        if loc_rendered && loc_player.IsEquipped(loc_rendered)
            return True
        endif
        loc_color += 1
    endwhile
    return False
EndFunction

; Any rendered gag copy in the inventory (a large ball gag of any color), worn or not. Kept count-based
; where a freshly locked gag must count before DD has equipped it (ShouldRun, so the monitor does not go idle in that moment) and
; where a loose copy must be removed too (EndBondage).
Bool Function HasGagRendered()
    return GooBelt_Utils.WornBondageGagColor(Game.GetPlayer()) >= 0
EndFunction

; UD sends this once a device is fully initialized, just before InitPostPost.
Event OnUDDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    GooBelt_Utils.TrackLockedDevice(self, LockedDevicesKey, akWearer, akRendered, MaxTrackedDevices)
EndEvent

; A device UD unlocked on the player: acted on when it is one of ours, or when the other mod's restraint or gag the goo
; is waiting on may be the one that came off.
Event OnUDDeviceUnlocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    if !_ready || !_awake || akWearer != Game.GetPlayer()
        return
    endif
    if _waitingForeign || _waitingForeignGag || IsRelevantForm(akRendered) || IsRelevantForm(akInventory)
        ScheduleReal(SoonSeconds)
    endif
EndEvent

; DD sends this for every device taken off any actor. Only the wait on another mod's restraint or gag cares: the reconcile
; then sees whether it is gone. The signature follows zadLibs, which sends (Form inventory, Form keyword, Form actor); the
; recheck in FinishReconcile covers a miss.
Event OnDDDeviceRemoved(Form akInventory, Form akKeyword, Form akActor)
    if !_ready || !_awake || akActor != Game.GetPlayer()
        return
    endif
    if _waitingForeign || _waitingForeignGag
        ScheduleReal(SoonSeconds)
    endif
EndEvent

; The hidden combat ability's effect script reports here (GooBelt_BondageCombatEffect). Only the combat flag is recorded and a
; pass is scheduled a moment later: the pass runs on the monitor's own OnUpdate, never on the effect's thread, because the
; effect instance is deleted when combat ends, which could cut a pass running on its thread short. Combat ending then waits
; out the after-combat delay.
Function OnCombatChanged(Bool abInCombat)
    if !_ready || !_awake
        ; The effect also finishes when the monitor removes the ability on going idle, and the saved _awake can be True
        ; for a moment after a load, before Setup has run.
        return
    endif
    Debug.Trace("GooBelt: bondage monitor combat changed to " + abInCombat)
    SetCombat(abInCombat)
    ScheduleReal(SoonSeconds)
EndFunction

Function SetCombat(Bool abInCombat)
    if abInCombat == _inCombat
        return
    endif
    _inCombat = abInCombat
    if !abInCombat
        _combatEndAt = Utility.GetCurrentRealTime() + CombatEndDelaySeconds
    endif
EndFunction

; True for the items that equip only while bondage mode authorizes it (GooBelt_EquipScript.RequiresBondageMode): the large ball gags,
; and the arm restraints, as inventory or rendered forms.
Bool Function IsBondageModeItem(Form akItem)
    if !akItem
        return False
    endif
    return GooBelt_Utils.IsBondageGagForm(akItem) \
        || (RestraintList && RestraintList.HasForm(akItem))
EndFunction

; True for the forms whose appearing or vanishing on the player can change what the monitor must do: the gags and every color of
; arm restraint (and a Warded piece).

Bool Function IsRelevantForm(Form akItem)
    if !akItem
        return False
    endif
    if IsBondageModeItem(akItem)
        return True
    endif
    return _wardedMonitor && _wardedMonitor.IsWardedRendered(akItem)
EndFunction

; Called by GooBelt_WardedPlayerAlias for every inventory change of the player. Cheap: it only compares identities, and
; only schedules a reconcile for a relevant form; any other form is looked at (keyword) only while the monitor waits on
; another mod's restraint or gag.
Function NotifyItemChanged(Form akItem)
    if !_ready || !_awake || !akItem
        return
    endif
    if IsRelevantForm(akItem)
        ScheduleReal(SoonSeconds)
    elseif _waitingForeign && _libs && akItem.HasKeyword(_libs.zad_DeviousHeavyBondage)
        ScheduleReal(SoonSeconds)
    elseif _waitingForeignGag && _libs && akItem.HasKeyword(_libs.zad_DeviousGag)
        ScheduleReal(SoonSeconds)
    endif
EndFunction

; Schedules the real-time wake afSeconds from now unless an earlier one is already pending: the one registration must
; never push a sooner wake later. The wakes a reconcile still needs are planned again at the end of every pass.
Function ScheduleReal(Float afSeconds)
    Float loc_now = Utility.GetCurrentRealTime()
    Float loc_at = loc_now + afSeconds
    if _realWakeAt > loc_now && _realWakeAt <= loc_at
        Debug.Trace("GooBelt: bondage monitor keeps its wake in " + (_realWakeAt - loc_now) + " s (requested " + afSeconds + " s)")
        return
    endif
    _realWakeAt = loc_at
    RegisterForSingleUpdate(afSeconds)
    ; Another thread may have recorded a sooner wake between the check and the registration above, which this
    ; registration then pushed later: register that one again. The race left is benign: a wake that is a little early or
    ; late only moves a reconcile by a fraction of a second, and every pass plans the wakes it still needs again.
    Float loc_recorded = _realWakeAt
    if loc_recorded > loc_now && loc_recorded < loc_at
        RegisterForSingleUpdate(loc_recorded - loc_now)
    endif
EndFunction

; The wearer took the gag off from the Special menu: it comes off on the next reconcile and goes back on an hour from now, once
; combat is also over. Allowed during a Warded lockout.
Function RemoveGagManually()
    Actor loc_player = Game.GetPlayer()
    if !GooBelt_Utils.IsBondageActive(loc_player)
        return
    endif
    StorageUtil.SetIntValue(loc_player, GagOutKey, GagOutManual)
    StorageUtil.SetFloatValue(loc_player, GagReturnAtKey, Utility.GetCurrentGameTime() + GagReturnHours / 24.0)
    Debug.Notification(GagReleasedMessage)
    Wake()
EndFunction

Function ClearGagState()
    StorageUtil.UnsetIntValue(Game.GetPlayer(), GagOutKey)
    StorageUtil.UnsetFloatValue(Game.GetPlayer(), GagReturnAtKey)
EndFunction

; Game days when a gag the wearer took off by hand goes back on, or 0 when none is waiting on a timer.
Float Function GagReturnAt()
    Actor loc_player = Game.GetPlayer()
    if !GooBelt_Utils.IsBondageActive(loc_player) || StorageUtil.GetIntValue(loc_player, GagOutKey, GagOn) != GagOutManual
        return 0.0
    endif
    return StorageUtil.GetFloatValue(loc_player, GagReturnAtKey, 0.0)
EndFunction

; True while the goo's gag is on and neither released by hand nor taken off for combat: the Special menu then offers to remove it.
Bool Function CanRemoveGag()
    Actor loc_player = Game.GetPlayer()
    return GooBelt_Utils.IsBondageActive(loc_player) && StorageUtil.GetIntValue(loc_player, GagOutKey, GagOn) == GagOn \
        && GooBelt_Utils.WornBondageGagColor(loc_player) >= 0
EndFunction

; The same for the arm restraint: the Special menu then offers to release the arms.
Bool Function CanReleaseArms()
    Actor loc_player = Game.GetPlayer()
    return GooBelt_Utils.IsBondageActive(loc_player) && StorageUtil.GetIntValue(loc_player, ArmsOutKey, ArmsBound) == ArmsBound \
        && GooBelt_Utils.WornArmRestraintKind(loc_player) >= 0
EndFunction

; Game days when arms the wearer released by hand are bound again, or 0 when none is waiting on a timer.
Float Function ArmsReturnAt()
    Actor loc_player = Game.GetPlayer()
    if !GooBelt_Utils.IsBondageActive(loc_player) || StorageUtil.GetIntValue(loc_player, ArmsOutKey, ArmsBound) \
        != ArmsOutManual
        return 0.0
    endif
    return StorageUtil.GetFloatValue(loc_player, ArmsReturnAtKey, 0.0)
EndFunction

; Turns bondage mode on for the player. It is refused (silently, with a trace) until Nicole has released the first
; lockout (Trapped in Wards stage 20), so only her release reply and, afterward, the Special menu engage it. Another mod's
; heavy bondage or gag being worn does not refuse it: the reconcile waits out both (ClearForeignDevice).
; The devices are fitted by the next tick, once combat is over. True when it is on.
Bool Function EngageBondage(Actor akActor, Bool abByNicole = False)
    Actor loc_player = Game.GetPlayer()
    if akActor != loc_player
        return False
    endif
    if GooBelt_Utils.IsBondageActive(loc_player)
        return True
    endif

    GooBelt_WardedMonitorScript loc_warded = GooBelt_Utils.WardedMonitor()
    if !loc_warded || !loc_warded.NicoleReleasedFirstLockout()
        Debug.Trace("GooBelt: bondage mode not engaged: Nicole has not released the first lockout")
        return False
    endif

    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs
        Debug.Trace("GooBelt: bondage mode not engaged: zadLibs unavailable")
        return False
    endif
    StorageUtil.SetIntValue(loc_player, GooBelt_Utils.BondageActiveKey(), 1)
    StorageUtil.SetIntValue(loc_player, ReleasePendingKey, 0)
    StorageUtil.SetIntValue(loc_player, ArmsOutKey, ArmsBound)
    StorageUtil.SetIntValue(loc_player, GagOutKey, GagOn)
    Debug.Notification(EngageMessage)
    Debug.Trace("GooBelt: bondage mode engaged (by Nicole=" + abByNicole + ", foreign arms=" \
        + loc_player.WornHasKeyword(loc_libs.zad_DeviousHeavyBondage) + ", foreign gag=" + loc_player.WornHasKeyword(loc_libs.zad_DeviousGag) + ")")
    Wake()
    return True
EndFunction

; Ends bondage mode: the next reconcile removes the gags and the arm restraint. Refused during a Warded lockout unless
; forced (the last Warded piece coming off). True when it was accepted.
Bool Function ReleaseBondage(Actor akActor, Bool abForce = False)
    Actor loc_player = Game.GetPlayer()
    if akActor != loc_player || !GooBelt_Utils.IsBondageActive(loc_player)
        return False
    endif
    if !abForce && GooBelt_WardedMonitorScript.IsSealed(loc_player)
        Debug.Notification(SealedMessage)
        return False
    endif
    StorageUtil.SetIntValue(loc_player, ReleasePendingKey, 1)
    Wake()
    return True
EndFunction

; The wearer released their arms from the Special menu: they are freed on the next reconcile and bound again an hour from now,
; once combat is also over. Allowed during a Warded lockout.
Function ReleaseArmsManually()
    Actor loc_player = Game.GetPlayer()
    if !GooBelt_Utils.IsBondageActive(loc_player)
        return
    endif
    StorageUtil.SetIntValue(loc_player, ArmsOutKey, ArmsOutManual)
    StorageUtil.SetFloatValue(loc_player, ArmsReturnAtKey, Utility.GetCurrentGameTime() + ArmsReturnHours / 24.0)
    Debug.Notification(ArmsReleasedMessage)
    Wake()
EndFunction

; The real-time wake: the soon-reconcile after a change or menu action, the end of the after-combat delay, or a backoff
; retry.
Event OnUpdate()
    _realWakeAt = 0.0
    Reconcile()
EndEvent

; The game-time wake for a gag or arms the wearer released by hand. Also fires after waiting or sleeping past the hour
; (reasoned, unverified: documented for RegisterForSingleUpdateGameTime, to be seen in game).
Event OnUpdateGameTime()
    _gameWakeAt = 0.0
    Reconcile()
EndEvent

; Idempotent. Concurrent callers only ask the running pass to go round again, so passes never stack.
Function Reconcile()
    _dirty = True
    if _busy
        Float loc_busyFor = Utility.GetCurrentRealTime() - _busySince
        if loc_busyFor <= StaleBusySeconds
            ; Once per pass, so a burst of events cannot flood the log.
            if !_busyTraced
                _busyTraced = True
                Debug.Trace("GooBelt: bondage monitor call returned, a pass has been busy for " + loc_busyFor + " s")
            endif
            return
        endif
        ; The thread that held _busy is stuck or died: clear it and carry on. The generation bump stops that thread should it
        ; ever resume.
        Debug.Trace("GooBelt: bondage monitor pass stale for over " + StaleBusySeconds + " s; resetting")
        GooBelt_Utils.ResetRemoval(Game.GetPlayer())
        _passGeneration += 1
        _busy = False
    endif

    _busy = True
    Int loc_generation = _passGeneration
    while True
        while _dirty
            _dirty = False
            _busySince = Utility.GetCurrentRealTime()
            ReconcileOnce()
            if IsStalePass(loc_generation)
                return
            endif
        endwhile
        if IsStalePass(loc_generation)
            return
        endif
        FinishReconcile()
        if IsStalePass(loc_generation)
            return
        endif
        _busy = False
        ; A caller that arrived after the last check saw _busy and returned, so look again before leaving.
        if !_dirty
            return
        endif
        if IsStalePass(loc_generation)
            return
        endif
        _busy = True
    endwhile
EndFunction

; True when Setup or the stale watchdog cleared _busy since this pass took it: the pass then belongs to a thread from
; before the load (or a lost one) and must leave _busy, _dirty and the removal authorization alone.
Bool Function IsStalePass(Int aiGeneration)
    if aiGeneration == _passGeneration
        return False
    endif
    Debug.Trace("GooBelt: bondage monitor pass from before the load stopped")
    return True
EndFunction

; One pass, with the failure bookkeeping around it: a failed step backs off (BackoffStartSeconds, doubling up to
; BackoffMaxSeconds, reset by a clean pass) and is not retried for FailureHoldSeconds whatever events arrive.
Function ReconcileOnce()
    _failed = False
    _pending = False
    _busyTraced = False
    Actor loc_player = Game.GetPlayer()
    Debug.Trace("GooBelt: bondage monitor pass start, generation=" + _passGeneration + " inCombat=" + _inCombat \
        + " combatOver=" + (!_inCombat && Utility.GetCurrentRealTime() >= _combatEndAt) \
        + " gagOut=" + StorageUtil.GetIntValue(loc_player, GagOutKey, GagOn) \
        + " armsOut=" + StorageUtil.GetIntValue(loc_player, ArmsOutKey, ArmsBound) \
        + " gagColor=" + GooBelt_Utils.WornBondageGagColor(loc_player) \
        + " armKind=" + GooBelt_Utils.WornArmRestraintKind(loc_player))
    ReconcileSteps()
    Float loc_now = Utility.GetCurrentRealTime()
    if _failed
        _holdUntil = loc_now + FailureHoldSeconds
        if _backoff <= 0.0
            _backoff = BackoffStartSeconds
        else
            _backoff = _backoff * 2.0
            if _backoff > BackoffMaxSeconds
                _backoff = BackoffMaxSeconds
            endif
        endif
        _retryAt = loc_now + _backoff
    elseif _pending
        if _retryAt <= loc_now
            _retryAt = _holdUntil
        endif
    else
        _backoff = 0.0
        _retryAt = 0.0
    endif
EndFunction

; After the last pass: goes idle when nothing is left to do, otherwise plans the wakes a pending step needs.
Function FinishReconcile()
    if !ShouldRun()
        Debug.Trace("GooBelt: bondage monitor pass end, going idle")
        GoIdle()
        return
    endif

    Float loc_now = Utility.GetCurrentRealTime()
    ; Every real-time wake planned below, for the pass-end trace.
    String loc_wakes = ""
    if _retryAt > loc_now
        ScheduleReal(_retryAt - loc_now)
        loc_wakes += " retry=" + (_retryAt - loc_now)
    endif
    if !_inCombat && _combatEndAt > loc_now
        ScheduleReal(_combatEndAt - loc_now + SoonSeconds)
        loc_wakes += " afterCombat=" + (_combatEndAt - loc_now + SoonSeconds)
    endif
    ; Another mod's device comes off without any event in some paths, so the wait looks again every few seconds.
    if _waitingForeign || _waitingForeignGag
        ScheduleReal(ForeignRecheckSeconds)
        loc_wakes += " foreignRecheck=" + ForeignRecheckSeconds
    endif
    ; Safety net for a combat finish that never arrives (the engine not re-evaluating the ability as assumed, the effect
    ; dropped over a load, or no ability at all): while in combat, or without the ability, look again in a few seconds;
    ; the pass re-reads IsInCombat. Costs nothing outside combat. A combat start that never arrives is not covered: it
    ; is noticed at the next event or wake.
    if _inCombat || !_combatAbility
        ScheduleReal(CombatRecheckSeconds)
        loc_wakes += " combatRecheck=" + CombatRecheckSeconds
    endif
    ; A gag or arms the goo took off for combat must always have a wake to put them back once combat is over, whatever the
    ; branches above did (seen in game: combat ended mid-pass and no pass ran for two minutes).
    Actor loc_player = Game.GetPlayer()
    if !_inCombat && (StorageUtil.GetIntValue(loc_player, GagOutKey, GagOn) == GagOutCombat \
        || StorageUtil.GetIntValue(loc_player, ArmsOutKey, ArmsBound) == ArmsOutCombat)
        Float loc_combatOutWake = SoonSeconds
        if _combatEndAt > loc_now
            loc_combatOutWake = _combatEndAt - loc_now + SoonSeconds
        endif
        ScheduleReal(loc_combatOutWake)
        loc_wakes += " combatOut=" + loc_combatOutWake
    endif

    ; One game-time wake, for the earliest manual return (gag or arms) still ahead.
    Float loc_gameNow = Utility.GetCurrentGameTime()
    Float loc_gag = GagReturnAt()
    Float loc_arms = ArmsReturnAt()
    ; A return that is already due but was not acted on: game time moved past it after the pass read it, which happens
    ; when the wearer waits or sleeps while a pass is still removing the restraint (seen in game: the arms never came
    ; back). No game-time wake would be registered for it, so run another pass soon. During combat or the after-combat
    ; delay the combat wakes cover it, and a held or backed-off step its retry wake (_retryAt). A failed bind has
    ; already set the state back to bound, so none of this can loop.
    Bool loc_gagDue = loc_gag > 0.0 && loc_gag <= loc_gameNow
    Bool loc_armsDue = loc_arms > 0.0 && loc_arms <= loc_gameNow
    if (loc_gagDue || loc_armsDue) && _libs && !_inCombat && _combatEndAt <= loc_now && _retryAt <= loc_now
        Debug.Trace("GooBelt: bondage monitor return already due (gag=" + loc_gagDue + " arms=" + loc_armsDue \
            + "); reconciling again")
        ScheduleReal(SoonSeconds)
        loc_wakes += " dueReturn=" + SoonSeconds
    endif
    if loc_wakes == ""
        Debug.Trace("GooBelt: bondage monitor pass end, no real-time wake")
    else
        Debug.Trace("GooBelt: bondage monitor pass end, real-time wakes (seconds):" + loc_wakes)
    endif
    Float loc_next = 0.0
    if !loc_gagDue
        loc_next = loc_gag
    endif
    if !loc_armsDue && loc_arms > 0.0 && (loc_next == 0.0 || loc_arms < loc_next)
        loc_next = loc_arms
    endif
    if loc_next > 0.0
        Float loc_hours = (loc_next - loc_gameNow) * 24.0
        if loc_hours < GooBelt_Utils.MinRearmHours()
            loc_hours = GooBelt_Utils.MinRearmHours()
        endif
        Debug.Trace("GooBelt: bondage monitor game-time wake in " + loc_hours + " h")
        if loc_next != _gameWakeAt
            _gameWakeAt = loc_next
            UnregisterForUpdateGameTime()
            RegisterForSingleUpdateGameTime(loc_hours)
        endif
    elseif _gameWakeAt != 0.0
        _gameWakeAt = 0.0
        UnregisterForUpdateGameTime()
    endif
EndFunction

; True when a failed step may be tried again; otherwise the step stays pending until the backoff or a later event.
Bool Function CanTry()
    if Utility.GetCurrentRealTime() < _holdUntil
        _pending = True
        return False
    endif
    return True
EndFunction

Function ReconcileSteps()
    Actor loc_player = Game.GetPlayer()
    EnsureForms()
    zadLibs loc_libs = _libs
    Bool loc_active = GooBelt_Utils.IsBondageActive(loc_player)

    if loc_active && _wardedMonitor && _wardedMonitor.IsRepairPending(loc_player)
        ; A jail strip is being repaired: the devices look missing until it is done, which must not end bondage mode (ending
        ; on a release or on the Warded set looking gone, or rebinding the arms). The repair calls Wake when it finishes.
        _pending = True
        ScheduleReal(_wardedMonitor.RepairRetrySeconds)
        Debug.Trace("GooBelt: bondage monitor waits for the device repair before judging the devices")
        return
    endif

    if loc_active && StorageUtil.GetIntValue(loc_player, ReleasePendingKey, 0) == 1
        EndBondage(loc_player, loc_libs, ReleaseMessage)
        return
    endif
    if loc_active
        if _wardedMonitor && !_wardedMonitor.IsWarded()
            ; The last Warded piece came off; even a lockout cannot still be running.
            EndBondage(loc_player, loc_libs, WardsGoneMessage)
            return
        endif
    endif

    ; The cached flag can lag the ability's events by up to a second, so it is confirmed here.
    SetCombat(loc_player.IsInCombat())
    Bool loc_inCombat = _inCombat
    Bool loc_combatOver = !loc_inCombat && Utility.GetCurrentRealTime() >= _combatEndAt

    ; Our gag being on means no other mod's gag can be in the way; stop waking on gag-keyword events.
    if WearsGag()
        _waitingForeignGag = False
    endif
    if !loc_libs
        return
    endif

    if !loc_active
        return
    endif

    ; Loose rendered gag copies (not equipped, and no inventory item behind them, so no UD device) are removed first, or they would
    ; keep the real gag from being fitted. With the inventory item present it may be a lock in progress.
    if loc_combatOver
        Int loc_gagColor = 0
        while loc_gagColor < GooBelt_FormIds.BondageColourCount()
            RemoveLooseCopies(loc_player, GooBelt_Utils.BondageGagRendered(loc_gagColor), GooBelt_Utils.BondageGagInventory(loc_gagColor))
            loc_gagColor += 1
        endwhile
    endif

    ; Loose rendered arm restraint copies (not equipped, no inventory item behind them) go the same way, ours only.
    if loc_combatOver
        Int loc_kind = 0
        while loc_kind < GooBelt_FormIds.BondageRestraintCount()
            Int loc_color = 0
            while loc_color < GooBelt_FormIds.BondageColourCount()
                RemoveLooseCopies(loc_player, GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_color), \
                    GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_color))
                loc_color = GooBelt_Utils.NextRestraintColor(loc_kind, loc_color)
            endwhile
            loc_kind += 1
        endwhile
    endif

    ; Combat takes the arms off first (a fight needs the hands), then the gag; afterward the gag goes on first, then the arms. Both
    ; only out of combat. A blocked gag only holds the goo's gag back, the arms carry on.
    if loc_inCombat
        ReconcileArms(loc_player, loc_libs, loc_inCombat, loc_combatOver)
        ReconcileGag(loc_player, loc_libs, loc_inCombat, loc_combatOver)
    else
        ReconcileGag(loc_player, loc_libs, loc_inCombat, loc_combatOver)
        ReconcileArms(loc_player, loc_libs, loc_inCombat, loc_combatOver)
    endif
EndFunction

; Removes a rendered copy of ours that sits unequipped in the inventory with no inventory item behind it (a lock that never finished or
; a repair that took the inventory item), so it cannot keep the real device from being fitted.
Function RemoveLooseCopies(Actor akPlayer, Armor akRendered, Armor akInventory)
    if akRendered && akInventory && akPlayer.GetItemCount(akRendered) > 0 && !akPlayer.IsEquipped(akRendered) \
        && akPlayer.GetItemCount(akInventory) == 0
        Int loc_loose = akPlayer.GetItemCount(akRendered)
        akPlayer.RemoveItem(akRendered, loc_loose, True)
        Debug.Trace("GooBelt: bondage mode removed " + loc_loose + " loose unworn copies of " + akRendered)
    endif
EndFunction

; The gag's combat and timer handling, mirroring the arm restraint: combat takes it off at once; it is fitted again after combat,
; or, when the wearer took it off by hand, once the hour has passed and combat is over.
Function ReconcileGag(Actor akPlayer, zadLibs akLibs, Bool abInCombat, Bool abCombatOver)
    Int loc_state = StorageUtil.GetIntValue(akPlayer, GagOutKey, GagOn)
    ; The first fit after engaging bondage mode already got EngageMessage, so only a refit says "again".
    Bool loc_refitting = loc_state != GagOn
    Int loc_worn = GooBelt_Utils.WornBondageGagColor(akPlayer)

    if abInCombat && loc_state == GagOn
        ; A manual removal keeps its own timer.
        loc_state = GagOutCombat
        StorageUtil.SetIntValue(akPlayer, GagOutKey, loc_state)
    endif

    if loc_state != GagOn
        if loc_worn >= 0
            if !CanTry()
                return
            endif
            RemoveGags(akPlayer, akLibs)
            loc_worn = GooBelt_Utils.WornBondageGagColor(akPlayer)
            if loc_worn >= 0
                _failed = True
                return
            endif
            if loc_state == GagOutCombat
                Debug.Notification(GagFreedMessage)
            endif
        endif
        if !abCombatOver
            return
        endif
        if loc_state == GagOutManual && Utility.GetCurrentGameTime() < StorageUtil.GetFloatValue(akPlayer, GagReturnAtKey, 0.0)
            return
        endif
        StorageUtil.SetIntValue(akPlayer, GagOutKey, GagOn)
    endif

    if !abCombatOver || loc_worn >= 0
        return
    endif
    ; Another mod's gag is waited out, never pushed off; while it stays on, the goo's gag is not fitted.
    if !ClearForeignDevice(akPlayer, akLibs, True)
        return
    endif
    if !CanTry()
        return
    endif
    Int loc_color = CatsuitColor(akPlayer)
    if FitDevice(akPlayer, akLibs, GooBelt_Utils.BondageGagInventory(loc_color), GooBelt_Utils.BondageGagRendered(loc_color))
        if loc_refitting
            Debug.Notification(GagBoundMessage)
        endif
    else
        _failed = True
    endif
EndFunction

; The arm restraint's combat and timer handling: combat frees the arms at once; they are bound again
; after combat, or, when the wearer released them by hand, once the hour has passed and combat is over.
Function ReconcileArms(Actor akPlayer, zadLibs akLibs, Bool abInCombat, Bool abCombatOver)
    Int loc_state = StorageUtil.GetIntValue(akPlayer, ArmsOutKey, ArmsBound)
    ; The first fit after engaging bondage mode already got EngageMessage, so only a re-bind says "again".
    Bool loc_rebinding = loc_state != ArmsBound
    Int loc_worn = GooBelt_Utils.WornArmRestraintKind(akPlayer)

    if abInCombat && loc_state == ArmsBound
        ; A manual release keeps its own timer.
        loc_state = ArmsOutCombat
        StorageUtil.SetIntValue(akPlayer, ArmsOutKey, loc_state)
    endif

    if loc_state != ArmsBound
        if loc_worn >= 0
            if !CanTry()
                return
            endif
            RemoveArmRestraints(akPlayer, akLibs)
            loc_worn = GooBelt_Utils.WornArmRestraintKind(akPlayer)
            if loc_worn >= 0
                _failed = True
                return
            endif
            if loc_state == ArmsOutCombat
                Debug.Notification(ArmsFreedMessage)
            endif
        endif
        if !abCombatOver
            return
        endif
        if loc_state == ArmsOutManual && Utility.GetCurrentGameTime() \
            < StorageUtil.GetFloatValue(akPlayer, ArmsReturnAtKey, 0.0)
            return
        endif
        StorageUtil.SetIntValue(akPlayer, ArmsOutKey, ArmsBound)
    endif

    if !abCombatOver
        return
    endif
    Bool loc_cuffs = WearsCuffs(akPlayer)
    if loc_worn == GooBelt_FormIds.BondageBindingKind() && !loc_cuffs
        ; The cuffs that tied the arms came off: the goo takes over with a restraint of its own.
        if !CanTry()
            return
        endif
        RemoveArmRestraints(akPlayer, akLibs)
        loc_worn = GooBelt_Utils.WornArmRestraintKind(akPlayer)
        if loc_worn >= 0
            _failed = True
            return
        endif
        loc_rebinding = True
    endif
    if loc_worn < 0
        ; Another mod's restraint is waited out, never pushed off; while it stays on, the arms are not bound.
        if !ClearForeignDevice(akPlayer, akLibs, False)
            return
        endif
        if !CanTry()
            return
        endif
        if BindArms(akPlayer, akLibs, loc_cuffs)
            if loc_rebinding
                Debug.Notification(ArmsBoundMessage)
            endif
        else
            _failed = True
            Debug.Trace( \
            "GooBelt: bondage mode could not bind the arms; retrying after a backoff or on the next device event")
        endif
    endif
EndFunction

; Waits out another mod's restraint (abGag False: heavy bondage, True: a gag): the goo never removes it, makes no fit attempt
; and sets no failure backoff until it comes off. The device's inventory, UD unlock and DD removal events wake the monitor
; (NotifyItemChanged, OnUDDeviceUnlocked), plus the ForeignRecheckSeconds recheck. True when nothing blocks the fitting.
; The wearer is told once per device, quest or removable.
Bool Function ClearForeignDevice(Actor akPlayer, zadLibs akLibs, Bool abGag)
    Keyword loc_keyword = akLibs.zad_DeviousHeavyBondage
    String loc_notifiedKey = ForeignNotifiedKey
    String loc_unnamedKey = ForeignUnnamedAtKey
    String loc_message = ForeignArmsMessage
    if abGag
        loc_keyword = akLibs.zad_DeviousGag
        loc_notifiedKey = ForeignGagNotifiedKey
        loc_unnamedKey = ForeignGagUnnamedAtKey
        loc_message = ForeignGagMessage
    endif

    if !akPlayer.WornHasKeyword(loc_keyword)
        if StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None)
            If abGag
                Debug.Trace("GooBelt: bondage mode: " + StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None) \
                    + " is gone; fitting the gag")
            Else
                Debug.Trace("GooBelt: bondage mode: " + StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None) \
                    + " is gone; binding the arms")
            EndIf
        endif
        SetWaitingForeign(abGag, False)
        StorageUtil.UnsetFormValue(akPlayer, loc_notifiedKey)
        StorageUtil.UnsetFloatValue(akPlayer, loc_unnamedKey)
        return True
    endif

    ; Until that device is gone, its inventory and unlock events wake the monitor.
    SetWaitingForeign(abGag, True)
    Armor loc_foreign = None
    if abGag
        loc_foreign = zadNativeFunctions.GetWornDevice(akPlayer, akLibs.zad_DeviousGag)
    else
        loc_foreign = GooBelt_Utils.WornHeavyBondageInventory(akPlayer)
    endif
    if !loc_foreign
        ; Nothing can name the worn device. Another mod can leave its keyword behind when its device is removed, so the
        ; wait is bounded: after ForeignUnnamedTimeoutSeconds the fit is tried anyway (and retried with the usual backoff
        ; if the keyword really is still a worn device).
        Float loc_now = Utility.GetCurrentRealTime()
        Float loc_since = StorageUtil.GetFloatValue(akPlayer, loc_unnamedKey, 0.0)
        if loc_since <= 0.0 || loc_now < loc_since
            StorageUtil.SetFloatValue(akPlayer, loc_unnamedKey, loc_now)
            loc_since = loc_now
            if StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None) != loc_keyword
                StorageUtil.SetFormValue(akPlayer, loc_notifiedKey, loc_keyword)
                Debug.Trace("GooBelt: bondage mode cannot name the worn device (keyword " + loc_keyword \
                    + "); waiting up to " + ForeignUnnamedTimeoutSeconds + " s")
            endif
        endif
        if loc_now - loc_since < ForeignUnnamedTimeoutSeconds
            return False
        endif
        StorageUtil.UnsetFloatValue(akPlayer, loc_unnamedKey)
        StorageUtil.UnsetFormValue(akPlayer, loc_notifiedKey)
        SetWaitingForeign(abGag, False)
        Debug.Trace("GooBelt: bondage mode stops waiting for an unnameable device (keyword " + loc_keyword \
            + "); retrying the fit")
        return True
    endif
    StorageUtil.UnsetFloatValue(akPlayer, loc_unnamedKey)
    ; Nothing failed, so there is no backoff: the foreign device's inventory and unlock events wake the monitor.
    if StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None) != loc_foreign
        StorageUtil.SetFormValue(akPlayer, loc_notifiedKey, loc_foreign)
        If abGag
            Debug.Trace("GooBelt: bondage mode waits for " + loc_foreign + " to come off before fitting the gag")
        Else
            Debug.Trace("GooBelt: bondage mode waits for " + loc_foreign + " to come off before binding the arms")
        EndIf
        Debug.Notification(loc_message)
    endif
    return False
EndFunction

Function SetWaitingForeign(Bool abGag, Bool abWaiting)
    if abGag
        _waitingForeignGag = abWaiting
    else
        _waitingForeign = abWaiting
    endif
EndFunction

; The cuffs' tie-up while the Warded arm cuffs are worn, otherwise one of the three restraints at random. True when it
; is worn afterward.
Bool Function BindArms(Actor akPlayer, zadLibs akLibs, Bool abCuffs)
    Int loc_kind = GooBelt_FormIds.BondageBindingKind()
    if !abCuffs
        loc_kind = Utility.RandomInt(0, GooBelt_FormIds.BondageBindingKind() - 1)
    endif
    ; The invisible binding has no color; the other restraints take the catsuit's.
    Int loc_color = CatsuitColor(akPlayer)
    return FitDevice(akPlayer, akLibs, GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_color), \
        GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_color))
EndFunction

; Takes bondage mode away for good: the gag and the arm restraint go and the state is forgotten. When RemoveDevice gave up on one of them
; bondage mode stays on with the release pending, so the next reconcile tries again rather than leaving a gag nothing
; can remove.
Function EndBondage(Actor akPlayer, zadLibs akLibs, String asMessage)
    if !CanTry()
        return
    endif
    RemoveArmRestraints(akPlayer, akLibs)
    RemoveGags(akPlayer, akLibs)
    if HasGagRendered() || GooBelt_Utils.WornArmRestraintKind(akPlayer) >= 0
        _failed = True
        StorageUtil.SetIntValue(akPlayer, ReleasePendingKey, 1)
        Debug.Trace("GooBelt: bondage mode could not take every device off; " \
            + "retrying after a backoff or on the next device event")
        if StorageUtil.GetIntValue(akPlayer, RemoveFailedShownKey, 0) == 0
            StorageUtil.SetIntValue(akPlayer, RemoveFailedShownKey, 1)
            Debug.Notification(RemoveFailedMessage)
        endif
        return
    endif
    StorageUtil.UnsetIntValue(akPlayer, RemoveFailedShownKey)
    StorageUtil.UnsetIntValue(akPlayer, GooBelt_Utils.BondageActiveKey())
    StorageUtil.UnsetIntValue(akPlayer, ReleasePendingKey)
    StorageUtil.UnsetIntValue(akPlayer, ArmsOutKey)
    StorageUtil.UnsetFloatValue(akPlayer, ArmsReturnAtKey)
    ClearGagState()
    Debug.Notification(asMessage)
EndFunction

; Removes every arm restraint of ours the player wears. UD's own invisible armbinder stops the bound idle when no heavy
; bondage remains (UDCustomDeviceMain.RemoveInvisibleArmbinder), and so does this: DD's removal path is not in the
; sources here, so this does not rely on it (reasoned, unverified).
Function RemoveArmRestraints(Actor akPlayer, zadLibs akLibs)
    Int loc_kind = 0
    while loc_kind < GooBelt_FormIds.BondageRestraintCount()
        Int loc_color = 0
        while loc_color < GooBelt_FormIds.BondageColourCount()
            Armor loc_rendered = GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_color)
            if loc_rendered && akPlayer.GetItemCount(loc_rendered) > 0
                RemoveDevice(akPlayer, akLibs, GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_color), \
                    loc_rendered)
            endif
            loc_color = GooBelt_Utils.NextRestraintColor(loc_kind, loc_color)
        endwhile
        loc_kind += 1
    endwhile
    if akLibs && !akPlayer.WornHasKeyword(akLibs.zad_DeviousHeavyBondage)
        akLibs.StopBoundEffects(akPlayer)
    endif
EndFunction

; Removes every gag of ours the player wears: the large ball gag in any color. Foreign gags are never touched.
Function RemoveGags(Actor akPlayer, zadLibs akLibs)
    Int loc_color = 0
    while loc_color < GooBelt_FormIds.BondageColourCount()
        Armor loc_rendered = GooBelt_Utils.BondageGagRendered(loc_color)
        if loc_rendered && akPlayer.GetItemCount(loc_rendered) > 0
            RemoveDevice(akPlayer, akLibs, GooBelt_Utils.BondageGagInventory(loc_color), loc_rendered)
        endif
        loc_color += 1
    endwhile
EndFunction

; Locks a device through DD with the equip authorization set, and waits until UD reports it set up. True when the device
; is worn afterward (a lock DD refuses, for another mod's device of the same type, leaves it off).
Bool Function FitDevice(Actor akPlayer, zadLibs akLibs, Armor akInventory, Armor akRendered)
    if !akInventory || !akRendered || !akLibs
        Debug.Trace("GooBelt: bondage mode cannot fit a device (inventory item, rendered device or zadLibs missing)")
        return False
    endif
    if akPlayer.GetItemCount(akRendered) > 0
        return True
    endif

    return GooBelt_Utils.FitDeviceAndWait(self, LockedDevicesKey, akPlayer, akLibs, akInventory, akRendered, None, \
        GooBelt_Utils.BondageEquipAuthorizedKey(), GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), "bondage mode")
EndFunction

; Unlocks a worn device through UD, destroying it (so the render script runs its own removal), and waits until it is
; gone; retries up to GooBelt_Utils.MaxRemoveAttempts() times.
Function RemoveDevice(Actor akPlayer, zadLibs akLibs, Armor akInventory, Armor akRendered)
    if !akInventory || !akRendered
        return
    endif

    GooBelt_Utils.RemoveDeviceWithRetries(akPlayer, _udMain, akInventory, akRendered, None, True, True, \
        GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), \
        GooBelt_Utils.RemoveSettleSeconds(), "bondage mode", True)
EndFunction
