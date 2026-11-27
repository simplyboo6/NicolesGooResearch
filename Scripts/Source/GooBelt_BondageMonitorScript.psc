Scriptname GooBelt_BondageMonitorScript extends Quest
{Bondage mode monitor: owns the Soul-Goo panel gag's plug and the arm restraints for the player. Bondage mode is engaged
 from a Warded piece's Special menu and keeps the gag and an arm restraint on the player: the Warded arm cuffs' tie-up
 (an invisible binding) when the cuffs are worn, otherwise a random Soul-Goo armbinder, boxbinder or butterfly. The goo
 frees the arms and pulls the plug when combat starts and puts both back once combat has ended; arms or a plug the
 wearer released by hand come back an hour later, but only once combat has also ended. Event-driven, with no polling
 loop: while bondage mode is on or the gag is worn, a hidden ability reports combat starting and ending, inventory and
 UD events report device changes, and two timers (game time for the hour, real time for the after-combat delay and for
 backoff retries) wake the one Reconcile pass that does every lock and removal.}

; The panel gag exists in black only: DD's red and white panel gags have no armature to render.
Armor Property GagRendered Auto
Armor Property GagInventory Auto
; The arm restraints take the color of the worn Soul-Goo catsuit (black unless one of these lists has a worn piece),
; picked when bondage mode locks them; a restraint already on keeps its color until it is next bound (reconcile does
; not swap it).
FormList Property RedCatsuitList Auto
FormList Property WhiteCatsuitList Auto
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
; Real seconds the player must be out of combat before the plug goes back in and the arms are bound again.
Float Property CombatEndDelaySeconds = 5.0 AutoReadOnly
; While in combat (or without the combat ability) the monitor looks again this often, in case the ability's finish event
; is never delivered; only then does anything run on a timer for combat.
Float Property CombatRecheckSeconds = 5.0 AutoReadOnly
; Game hours before a plug or arms the wearer released by hand are put back.
Float Property PlugReturnHours = 1.0 AutoReadOnly
Float Property ArmsReturnHours = 1.0 AutoReadOnly

; State is StorageUtil on the player, with no script-level arrays: an array cannot be created on an existing save's quest
; instance.
; PlugOutKey: 0 none, 1 the wearer removed it by hand, 2 the goo removed it for combat. PlugReturnAtKey: game days.
String Property PlugOutKey = "GooBelt_GagPlugOut" AutoReadOnly
String Property PlugReturnAtKey = "GooBelt_GagPlugReturnAt" AutoReadOnly
Int Property PlugOutNone = 0 AutoReadOnly
Int Property PlugOutManual = 1 AutoReadOnly
Int Property PlugOutCombat = 2 AutoReadOnly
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
; For another mod's heavy bondage: the inventory form the goo cannot push off (a quest device), and the one the wearer was
; last told about; each is told once per device. ClearForeignDevice forgets both as soon as no device with that kind's
; keyword is worn.
String Property ForeignExemptKey = "GooBelt_BondageForeignExempt" AutoReadOnly
String Property ForeignNotifiedKey = "GooBelt_BondageForeignNotified" AutoReadOnly
; The same pair for another mod's gag.
String Property ForeignGagExemptKey = "GooBelt_BondageForeignGagExempt" AutoReadOnly
String Property ForeignGagNotifiedKey = "GooBelt_BondageForeignGagNotified" AutoReadOnly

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
; removing two devices (the gag and an arm restraint), each up to GooBelt_Utils.MaxRemoveAttempts() attempts of
; GooBelt_Utils.DeviceTimeoutSeconds() plus GooBelt_Utils.RemoveSettleSeconds(): 2 * 3 * (15 + 1) = 96 s. The first pass
; after Nicole engages is shorter: pushing off a foreign gag and a foreign heavy bondage waits at most 5 s each (the
; Soul-Goo monitor's RemoveBlocked), then fitting the gag and the arms waits at most GooBelt_Utils.DeviceTimeoutSeconds()
; each: 2 * 5 + 2 * 15 = 40 s. 150 s leaves margin so a slow pass is not mistaken for a dead one.
Float Property StaleBusySeconds = 150.0 AutoReadOnly

String Property EngageMessage = "The goo thickens around you and takes hold." AutoReadOnly
String Property ReleaseMessage = "The goo loosens its hold and falls away." AutoReadOnly
String Property SealedMessage = "The wards hold the goo fast until the lockout ends." AutoReadOnly
String Property RemoveFailedMessage = "The goo clings on; it will keep trying to let go." AutoReadOnly
String Property WardsGoneMessage = "With the wards gone, the goo falls away." AutoReadOnly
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
GooBelt_SoulGooMonitorScript _soulGooMonitor = None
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
    if !_soulGooMonitor
        _soulGooMonitor = GooBelt_Utils.SoulGooMonitor()
    endif
    if !_combatAbility
        _combatAbility = GooBelt_Utils.BondageCombatAbility()
    endif
EndFunction

; The color bondage mode locks its devices in: that of the worn Soul-Goo catsuit (the original Black one and the Heavy
; and Light Black ones are black), black with no catsuit. 0 black, 1 red, 2 white, as in
; GooBelt_Utils.BondageRestraintRendered.
Int Function CatsuitColor(Actor akPlayer)
    if GooBelt_Utils.WearsAnyOf(akPlayer, RedCatsuitList)
        return 1
    endif
    if GooBelt_Utils.WearsAnyOf(akPlayer, WhiteCatsuitList)
        return 2
    endif
    ; A jail strip took the rendered suit away but the lock record still holds its inventory item: its color, not black
    ; (the repair brings the suit back).
    String loc_key = GooBelt_Utils.LockedDevicesKey()
    Int loc_index = StorageUtil.FormListCount(akPlayer, loc_key)
    while loc_index > 0
        loc_index -= 1
        Armor loc_inventory = StorageUtil.FormListGet(akPlayer, loc_key, loc_index) as Armor
        if loc_inventory && akPlayer.GetItemCount(loc_inventory) > 0
            Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
            if loc_rendered && RedCatsuitList && RedCatsuitList.HasForm(loc_rendered)
                return 1
            endif
            if loc_rendered && WhiteCatsuitList && WhiteCatsuitList.HasForm(loc_rendered)
                return 2
            endif
        endif
    endwhile
    return 0
EndFunction

Bool Function WearsCuffs(Actor akPlayer)
    return _wardedMonitor && _wardedMonitor.WardedArmCuffsRendered \
        && akPlayer.GetItemCount(_wardedMonitor.WardedArmCuffsRendered) > 0
EndFunction

; The panel gag's plug test, the same as UD's isPlugged: a faction rank of 0 means the plug is out.
Bool Function Plugged(Actor akPlayer)
    return _udMain && akPlayer.GetFactionRank(_udMain.zadGagPanelFaction) != 0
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
    ; A load is not a fight just ended: do not make the plug or arms wait for a stopwatch that was not running.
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

; Idempotent: while bondage mode is on or the player wears the gag, starts (once) and schedules a reconcile soon;
; otherwise goes idle and forgets the plug state. Called when the gag locks, when it is removed, when bondage mode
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
    ClearPlugState()
    ; An EngageBondage or gag lock that landed while this ran saw _awake still True and only scheduled a wake that was
    ; just unregistered, so look again now that _awake is False.
    if ShouldRun()
        Wake()
    endif
EndFunction

; The gag is worn: its rendered copy is equipped. A rendered copy that is only in the inventory is a loose leftover (a
; repair or jail strip removed the inventory item), which must not pass for a worn gag.
Bool Function WearsGag()
    return GagRendered && Game.GetPlayer().IsEquipped(GagRendered)
EndFunction

; Any rendered gag copy in the inventory, worn or not. Kept count-based where a freshly locked gag must count before DD has
; equipped it (ShouldRun, so the monitor does not go idle in that moment) and where a loose copy must be removed too
; (EndBondage).
Bool Function HasGagRendered()
    return GagRendered && Game.GetPlayer().GetItemCount(GagRendered) > 0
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

; The hidden combat ability's effect script reports here (GooBelt_BondageCombatEffect). Combat starting is acted on at
; once, on the caller's thread, so the plug and arms come off without waiting for a timer; combat ending waits out the
; delay.
Function OnCombatChanged(Bool abInCombat)
    if !_ready || !_awake
        ; The effect also finishes when the monitor removes the ability on going idle, and the saved _awake can be True
        ; for a moment after a load, before Setup has run.
        return
    endif
    SetCombat(abInCombat)
    Reconcile()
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

; True for the forms whose appearing or vanishing on the player can change what the monitor must do: the gag and every
; color of arm restraint. Identity and list membership tests only, no lookups by FormID.
; True for the items that equip only while bondage mode authorizes it (GooBelt_EquipScript.RequiresBondageMode): the panel
; gag and the arm restraints, as inventory or rendered forms.
Bool Function IsBondageModeItem(Form akItem)
    if !akItem
        return False
    endif
    return akItem == GagRendered || akItem == GagInventory || (RestraintList && RestraintList.HasForm(akItem))
EndFunction

Bool Function IsRelevantForm(Form akItem)
    if !akItem
        return False
    endif
    if akItem == GagRendered || akItem == GagInventory
        return True
    endif
    if RestraintList && RestraintList.HasForm(akItem)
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

; Called by the gag when the wearer takes the plug out through the menu: it returns an hour from now.
Function RecordManualRemoval()
    StorageUtil.SetIntValue(Game.GetPlayer(), PlugOutKey, PlugOutManual)
    StorageUtil.SetFloatValue(Game.GetPlayer(), PlugReturnAtKey, Utility.GetCurrentGameTime() + PlugReturnHours / 24.0)
    ; The reconcile arms the game-time wake for the return.
    if _awake
        ScheduleReal(SoonSeconds)
    endif
EndFunction

Function ClearPlugState()
    StorageUtil.UnsetIntValue(Game.GetPlayer(), PlugOutKey)
    StorageUtil.UnsetFloatValue(Game.GetPlayer(), PlugReturnAtKey)
EndFunction

; Game days when a manually removed plug returns, or 0 when none is waiting on a timer.
Float Function PlugReturnAt()
    Actor loc_player = Game.GetPlayer()
    if StorageUtil.GetIntValue(loc_player, PlugOutKey, PlugOutNone) != PlugOutManual
        return 0.0
    endif
    return StorageUtil.GetFloatValue(loc_player, PlugReturnAtKey, 0.0)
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
; heavy bondage or gag being worn does not refuse it: the reconcile waits out the foreign arm restraint and pushes the gag
; off (ClearForeignDevice). The devices are fitted by the next tick, once combat is over. True when it is on.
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
    Debug.Notification(EngageMessage)
    Debug.Trace("GooBelt: bondage mode engaged (by Nicole=" + abByNicole + ", foreign arms=" \
        + loc_player.WornHasKeyword(loc_libs.zad_DeviousHeavyBondage) + ", foreign gag=" + loc_player.WornHasKeyword(loc_libs.zad_DeviousGag) + ")")
    Wake()
    return True
EndFunction

; Ends bondage mode: the next reconcile removes the gag and the arm restraint. Refused during a Warded lockout unless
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

; The wearer released their arms from a restraint's menu or the cuffs' menu: they are freed on the next reconcile and
; bound again an hour from now, once combat is also over. Allowed during a Warded lockout.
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

; The game-time wake for a plug or arms the wearer released by hand. Also fires after waiting or sleeping past the hour
; (reasoned, unverified: documented for RegisterForSingleUpdateGameTime, to be seen in game).
Event OnUpdateGameTime()
    _gameWakeAt = 0.0
    Reconcile()
EndEvent

; Idempotent. Concurrent callers only ask the running pass to go round again, so passes never stack.
Function Reconcile()
    _dirty = True
    if _busy
        if Utility.GetCurrentRealTime() - _busySince <= StaleBusySeconds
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
        GoIdle()
        return
    endif

    Float loc_now = Utility.GetCurrentRealTime()
    if _retryAt > loc_now
        ScheduleReal(_retryAt - loc_now)
    endif
    if !_inCombat && _combatEndAt > loc_now
        ScheduleReal(_combatEndAt - loc_now + SoonSeconds)
    endif
    ; Another mod's device comes off without any event in some paths, so the wait looks again every few seconds.
    if _waitingForeign || _waitingForeignGag
        ScheduleReal(ForeignRecheckSeconds)
    endif
    ; Safety net for a combat finish that never arrives (the engine not re-evaluating the ability as assumed, the effect
    ; dropped over a load, or no ability at all): while in combat, or without the ability, look again in a few seconds;
    ; the pass re-reads IsInCombat. Costs nothing outside combat. A combat start that never arrives is not covered: it
    ; is noticed at the next event or wake.
    if _inCombat || !_combatAbility
        ScheduleReal(CombatRecheckSeconds)
    endif

    ; One game-time wake, for the earliest manual return still ahead.
    Float loc_gameNow = Utility.GetCurrentGameTime()
    Float loc_plug = PlugReturnAt()
    Float loc_arms = ArmsReturnAt()
    ; A return that is already due but was not acted on: game time moved past it after the pass read it, which happens
    ; when the wearer waits or sleeps while a pass is still removing the restraint (seen in game: the arms never came
    ; back). No game-time wake would be registered for it, so run another pass soon. During combat or the after-combat
    ; delay the combat wakes cover it, and a held or backed-off step its retry wake (_retryAt). A failed bind has
    ; already set the state back to bound, so none of this can loop.
    Bool loc_plugDue = loc_plug > 0.0 && loc_plug <= loc_gameNow
    Bool loc_armsDue = loc_arms > 0.0 && loc_arms <= loc_gameNow
    if (loc_plugDue || loc_armsDue) && _libs && !_inCombat && _combatEndAt <= loc_now && _retryAt <= loc_now
        Debug.Trace("GooBelt: bondage monitor return already due (plug=" + loc_plugDue + " arms=" + loc_armsDue \
            + "); reconciling again")
        ScheduleReal(SoonSeconds)
    endif
    Float loc_next = 0.0
    if !loc_plugDue
        loc_next = loc_plug
    endif
    if !loc_armsDue && loc_arms > 0.0 && (loc_next == 0.0 || loc_arms < loc_next)
        loc_next = loc_arms
    endif
    if loc_next > 0.0
        Debug.Trace("GooBelt: bondage monitor game-time wake in " + ((loc_next - loc_gameNow) * 24.0) + " h")
        if loc_next != _gameWakeAt
            _gameWakeAt = loc_next
            RegisterForSingleUpdateGameTime((loc_next - loc_gameNow) * 24.0)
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

    ; The plug first: it is quick, and pulling it for a fight must not wait behind a removal.
    if WearsGag()
        ; Our gag is on, so no other mod's gag can be in the way; stop waking on gag-keyword events.
        _waitingForeignGag = False
        ReconcilePlug(loc_player, loc_libs, loc_inCombat, loc_combatOver)
    endif
    if !loc_active || !loc_libs
        return
    endif

    ; A rendered gag copy loose in the inventory (not equipped, and no inventory item behind it, so no UD device) is removed
    ; first, or it would keep the real gag from being fitted. With the inventory item present it may be a lock in progress.
    if loc_combatOver && !WearsGag() && HasGagRendered() && GagInventory && loc_player.GetItemCount(GagInventory) == 0
        Int loc_loose = loc_player.GetItemCount(GagRendered)
        loc_player.RemoveItem(GagRendered, loc_loose, True)
        Debug.Trace("GooBelt: bondage mode removed " + loc_loose + " loose unworn gag copies before fitting the gag")
    endif

    ; Loose rendered arm restraint copies (not equipped, no inventory item behind them) go the same way, ours only.
    if loc_combatOver
        Int loc_kind = 0
        while loc_kind < GooBelt_FormIds.BondageRestraintCount()
            Int loc_color = 0
            while loc_color < GooBelt_FormIds.BondageColourCount()
                Armor loc_armRendered = GooBelt_Utils.BondageRestraintRendered(loc_kind, loc_color)
                Armor loc_armInventory = GooBelt_Utils.BondageRestraintInventory(loc_kind, loc_color)
                if loc_armRendered && loc_armInventory && loc_player.GetItemCount(loc_armRendered) > 0 \
                    && !loc_player.IsEquipped(loc_armRendered) && loc_player.GetItemCount(loc_armInventory) == 0
                    Int loc_armLoose = loc_player.GetItemCount(loc_armRendered)
                    loc_player.RemoveItem(loc_armRendered, loc_armLoose, True)
                    Debug.Trace("GooBelt: bondage mode removed " + loc_armLoose + " loose unworn arm restraint copies of " \
                        + loc_armRendered)
                endif
                loc_color = GooBelt_Utils.NextRestraintColor(loc_kind, loc_color)
            endwhile
            loc_kind += 1
        endwhile
    endif

    ; The gag before the arms, as on engaging; both only out of combat.
    ; Another mod's gag is pushed off first; a blocked gag only holds the goo's gag back, the arms carry on.
    if loc_combatOver && !WearsGag() && GagInventory && ClearForeignDevice(loc_player, loc_libs, True) && CanTry()
        if !FitDevice(loc_player, loc_libs, GagInventory, GagRendered)
            _failed = True
        endif
    endif
    ReconcileArms(loc_player, loc_libs, loc_inCombat, loc_combatOver)
EndFunction

; The plug's combat and timer handling, only while the gag is worn.
Function ReconcilePlug(Actor akPlayer, zadLibs akLibs, Bool abInCombat, Bool abCombatOver)
    Bool loc_plugged = Plugged(akPlayer)
    Int loc_state = StorageUtil.GetIntValue(akPlayer, PlugOutKey, PlugOutNone)

    if abInCombat
        if loc_plugged && akLibs
            akLibs.UnPlugPanelGag(akPlayer)
            ; A manual removal keeps its own timer.
            if loc_state != PlugOutManual
                StorageUtil.SetIntValue(akPlayer, PlugOutKey, PlugOutCombat)
            endif
        endif
    elseif loc_plugged
        ; Whatever took the plug out has put it back, so nothing is waiting.
        if loc_state != PlugOutNone
            ClearPlugState()
        endif
    elseif akLibs
        if loc_state == PlugOutNone
            ; Something else took the plug out; treat it like the wearer's own removal.
            RecordManualRemoval()
            loc_state = PlugOutManual
        endif
        Bool loc_hourPassed = Utility.GetCurrentGameTime() >= StorageUtil.GetFloatValue(akPlayer, PlugReturnAtKey, 0.0)
        ; Sleeping or waiting past the hour puts it back on the first reconcile after.
        if abCombatOver && (loc_state == PlugOutCombat || loc_hourPassed)
            ; The silent copy, so the goo putting the plug back shows no "removed" notice.
            GooBelt_Utils.PlugPanelGagQuietly(akLibs, akPlayer)
            ClearPlugState()
        endif
    endif
EndFunction

; The arm restraint's combat and timer handling, mirroring the plug: combat frees the arms at once; they are bound again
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

; Makes room for the goo's gag (abGag True: another mod's gag) by having the Soul-Goo monitor push the foreign device
; off (destroy-on-remove devices are destroyed, others stay in the inventory). Another mod's heavy bondage (abGag False)
; is never pushed off: the goo waits, with no fit attempt and no backoff, until it comes off. True when nothing blocks
; the fitting. A quest device is never removed: it is waited out, and a gag that would not come off is retried after a
; backoff. Either way the wearer is told once per device.
Bool Function ClearForeignDevice(Actor akPlayer, zadLibs akLibs, Bool abGag)
    Keyword loc_keyword = akLibs.zad_DeviousHeavyBondage
    String loc_exemptKey = ForeignExemptKey
    String loc_notifiedKey = ForeignNotifiedKey
    String loc_message = ForeignArmsMessage
    if abGag
        loc_keyword = akLibs.zad_DeviousGag
        loc_exemptKey = ForeignGagExemptKey
        loc_notifiedKey = ForeignGagNotifiedKey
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
        StorageUtil.UnsetFormValue(akPlayer, loc_exemptKey)
        StorageUtil.UnsetFormValue(akPlayer, loc_notifiedKey)
        return True
    endif

    ; Until that device is gone, its inventory and unlock events wake the monitor (NotifyItemChanged,
    ; OnUDDeviceUnlocked).
    SetWaitingForeign(abGag, True)
    GooBelt_SoulGooMonitorScript loc_monitor = _soulGooMonitor
    Armor loc_foreign = None
    if abGag
        loc_foreign = zadNativeFunctions.GetWornDevice(akPlayer, akLibs.zad_DeviousGag)
    else
        loc_foreign = GooBelt_Utils.WornHeavyBondageInventory(akPlayer)
    endif
    if (abGag && !loc_monitor) || !loc_foreign
        ; The keyword stands in for the device nothing could name, so this is traced once too.
        if StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None) != loc_keyword
            StorageUtil.SetFormValue(akPlayer, loc_notifiedKey, loc_keyword)
            Debug.Trace("GooBelt: bondage mode cannot name the worn foreign device (keyword " + loc_keyword \
                + ", monitor " + loc_monitor + "); waiting")
        endif
        return False
    endif
    if !abGag
        ; Nothing failed, so there is no backoff: the foreign device's inventory and unlock events wake the monitor.
        if StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None) != loc_foreign
            StorageUtil.SetFormValue(akPlayer, loc_notifiedKey, loc_foreign)
            Debug.Trace("GooBelt: bondage mode waits for " + loc_foreign + " to come off before binding the arms")
            Debug.Notification(loc_message)
        endif
        return False
    endif
    if StorageUtil.GetFormValue(akPlayer, loc_exemptKey, None) == loc_foreign
        return False
    endif

    if !CanTry()
        return False
    endif
    Int loc_result = loc_monitor.PushOffDevice(loc_foreign)
    if loc_result == loc_monitor.PushOffDone
        SetWaitingForeign(abGag, False)
        StorageUtil.UnsetFormValue(akPlayer, loc_notifiedKey)
        return True
    endif
    if loc_result == loc_monitor.PushOffExempt
        ; Waited out by events only: no backoff for a device that cannot be removed at all.
        StorageUtil.SetFormValue(akPlayer, loc_exemptKey, loc_foreign)
    else
        _failed = True
    endif
    if StorageUtil.GetFormValue(akPlayer, loc_notifiedKey, None) != loc_foreign
        StorageUtil.SetFormValue(akPlayer, loc_notifiedKey, loc_foreign)
        Debug.Trace("GooBelt: bondage mode could not push off " + loc_foreign + " (result " + loc_result + ")")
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

; Takes bondage mode away for good: both devices go and the state is forgotten. When RemoveDevice gave up on one of them
; bondage mode stays on with the release pending, so the next reconcile tries again rather than leaving a gag nothing
; can remove.
Function EndBondage(Actor akPlayer, zadLibs akLibs, String asMessage)
    if !CanTry()
        return
    endif
    RemoveArmRestraints(akPlayer, akLibs)
    if HasGagRendered() && GagInventory
        RemoveDevice(akPlayer, akLibs, GagInventory, GagRendered)
    endif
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
    ClearPlugState()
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
