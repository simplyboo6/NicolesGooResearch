Scriptname GooBelt_BondageMonitorScript extends Quest
{Bondage mode monitor: owns the Soul-Goo panel gag's plug and the arm restraints for the player. Bondage mode is engaged from a Warded piece's Special menu and keeps the gag and an arm restraint on the player: the Warded arm cuffs' tie-up (an invisible binding) when the cuffs are worn, otherwise a random Soul-Goo armbinder, boxbinder or butterfly. The goo frees the arms and pulls the plug when combat starts and puts both back once combat has ended; arms or a plug the wearer released by hand come back an hour later, but only once combat has also ended. One loop runs while bondage mode is on or the gag is worn; every lock and removal happens on its tick.}

Armor Property GagRendered Auto
Armor Property GagInventory Auto

; Real seconds between checks.
Float Property TickSeconds = 1.0 AutoReadOnly
; Real seconds the player must be out of combat before the plug goes back in and the arms are bound again.
Float Property CombatEndDelaySeconds = 5.0 AutoReadOnly
; Game hours before a plug or arms the wearer released by hand are put back.
Float Property PlugReturnHours = 1.0 AutoReadOnly
Float Property ArmsReturnHours = 1.0 AutoReadOnly

; State is StorageUtil on the player (no script-level arrays: they cannot be created on an old save's instance).
; PlugOutKey: 0 none, 1 the wearer removed it by hand, 2 the goo removed it for combat. PlugReturnAtKey: game days.
String Property PlugOutKey = "GooBelt_GagPlugOut" AutoReadOnly
String Property PlugReturnAtKey = "GooBelt_GagPlugReturnAt" AutoReadOnly
Int Property PlugOutNone = 0 AutoReadOnly
Int Property PlugOutManual = 1 AutoReadOnly
Int Property PlugOutCombat = 2 AutoReadOnly
; Bondage mode is on. The literal must match GooBelt_Utils.IsBondageActive.
String Property ActiveKey = "GooBelt_BondageActive" AutoReadOnly
; Set by ReleaseBondage; the tick removes the devices and then ends bondage mode.
String Property ReleasePendingKey = "GooBelt_BondageReleasePending" AutoReadOnly
; ArmsOutKey: 0 the arms are (or are to be) bound, 1 the wearer released them by hand, 2 the goo freed them for combat.
; ArmsReturnAtKey: game days, for a manual release.
String Property ArmsOutKey = "GooBelt_BondageArmsOut" AutoReadOnly
String Property ArmsReturnAtKey = "GooBelt_BondageArmsReturnAt" AutoReadOnly
Int Property ArmsBound = 0 AutoReadOnly
Int Property ArmsOutManual = 1 AutoReadOnly
Int Property ArmsOutCombat = 2 AutoReadOnly
; Set around the monitor's own LockDevice calls; GooBelt_EquipScript refuses the bondage items without it. Must match
; GooBelt_EquipScript.BondageEquipAuthorizedKey.
String Property EquipAuthorizedKey = "GooBelt_BondageEquipAuthorized" AutoReadOnly
; Set around the monitor's own removals; read by GooBelt_DeviceRenderScript.IsScriptedRemoval and the Warded monitor.
String Property RemovalAuthorizedKey = "GooBelt_RemovalAuthorized" AutoReadOnly

; Rendered devices UD has finished setting up (UDEvent_DeviceLocked) on the player. A StorageUtil form list on this quest.
String Property LockedDevicesKey = "GooBelt_BondageUDLocked" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
; Oldest entries are dropped past this, as events for devices this quest never waits on also arrive.
Int Property MaxTrackedDevices = 16 AutoReadOnly
; How long to wait for a device to appear or vanish before carrying on, in real seconds.
Float Property DeviceTimeoutSeconds = 15.0 AutoReadOnly
Float Property DevicePollSeconds = 0.5 AutoReadOnly
; Pause after a removal: DD can re-equip a device that an earlier removal unequipped as a side effect.
Float Property RemoveSettleSeconds = 1.0 AutoReadOnly
Int Property MaxRemoveAttempts = 3 AutoReadOnly

String Property EngageMessage = "The goo thickens around you and takes hold." AutoReadOnly
String Property RefuseArmsMessage = "The goo cannot take hold while another restraint binds your arms." AutoReadOnly
String Property RefuseGagMessage = "The goo cannot take hold while another gag fills your mouth." AutoReadOnly
String Property ReleaseMessage = "The goo loosens its hold and falls away." AutoReadOnly
String Property SealedMessage = "The wards hold the goo fast until the lockout ends." AutoReadOnly
String Property WardsGoneMessage = "With the wards gone, the goo falls away." AutoReadOnly
String Property ArmsReleasedMessage = "The goo lets go of your arms. It will take hold again in an hour." AutoReadOnly
String Property ArmsFreedMessage = "The goo lets go of your arms so you can fight." AutoReadOnly
String Property ArmsBoundMessage = "The goo closes around your arms again." AutoReadOnly

; True while a tick is scheduled, so a second start does not stack a second loop.
Bool _running = False
; True while a tick runs. Everything that locks or removes a device runs on the tick, so this only guards against a
; second loop; Setup clears it, since a save made mid-tick keeps it.
Bool _busy = False
; Real time the player was last seen in combat; Utility.GetCurrentRealTime restarts with every game session.
Float _lastCombatAt = 0.0

; Runs at startup and on every game load (from the alias).
Function Setup()
    Actor loc_player = Game.GetPlayer()
    if _busy
        ; A thread lost to the load may have been mid-removal.
        StorageUtil.SetIntValue(loc_player, RemovalAuthorizedKey, 0)
    endif
    _busy = False
    _running = False
    StorageUtil.SetIntValue(loc_player, EquipAuthorizedKey, 0)
    ; A load is not a fight just ended: do not make the plug or arms wait for a stopwatch that was not running.
    _lastCombatAt = Utility.GetCurrentRealTime() - CombatEndDelaySeconds
    ; Mod event registrations are not saved.
    RegisterForModEvent(LockedEventName, "OnUDDeviceLocked")
    Wake()
EndFunction

; Idempotent: starts the loop while bondage mode is on or the player wears the gag, otherwise stops it and forgets the
; plug state. Called when the gag locks, when it is removed, when bondage mode starts and on load.
Function Wake()
    if !GooBelt_Utils.IsBondageActive(Game.GetPlayer()) && !WearsGag()
        _running = False
        UnregisterForUpdate()
        ClearPlugState()
        return
    endif
    if _running
        return
    endif
    _running = True
    RegisterForSingleUpdate(TickSeconds)
EndFunction

Bool Function WearsGag()
    return GagRendered && Game.GetPlayer().GetItemCount(GagRendered) > 0
EndFunction

; UD sends this once a device is fully initialised, just before InitPostPost.
Event OnUDDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    if akWearer != Game.GetPlayer() || !akRendered
        return
    endif
    if StorageUtil.FormListCount(self, LockedDevicesKey) >= MaxTrackedDevices
        StorageUtil.FormListShift(self, LockedDevicesKey)
    endif
    StorageUtil.FormListAdd(self, LockedDevicesKey, akRendered, False)
EndEvent

; Called by the gag when the wearer takes the plug out through the menu: it returns an hour from now.
Function RecordManualRemoval()
    StorageUtil.SetIntValue(Game.GetPlayer(), PlugOutKey, PlugOutManual)
    StorageUtil.SetFloatValue(Game.GetPlayer(), PlugReturnAtKey, Utility.GetCurrentGameTime() + PlugReturnHours / 24.0)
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
    if !GooBelt_Utils.IsBondageActive(loc_player) || StorageUtil.GetIntValue(loc_player, ArmsOutKey, ArmsBound) != ArmsOutManual
        return 0.0
    endif
    return StorageUtil.GetFloatValue(loc_player, ArmsReturnAtKey, 0.0)
EndFunction

; Turns bondage mode on for the player, after refusing while another mod's heavy bondage or gag is worn. The devices
; are fitted by the next tick, once combat is over. True when it is on.
Bool Function EngageBondage(Actor akActor)
    Actor loc_player = Game.GetPlayer()
    if akActor != loc_player
        return False
    endif
    if GooBelt_Utils.IsBondageActive(loc_player)
        return True
    endif

    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs
        Debug.Trace("GooBelt: bondage mode not engaged: zadLibs unavailable")
        return False
    endif
    ; Our own restraint or gag left from an earlier session does not count: only another mod's does.
    if loc_player.WornHasKeyword(loc_libs.zad_DeviousHeavyBondage) && GooBelt_Utils.WornArmRestraintKind(loc_player) < 0
        Debug.Notification(RefuseArmsMessage)
        return False
    endif
    if loc_player.WornHasKeyword(loc_libs.zad_DeviousGag) && !WearsGag()
        Debug.Notification(RefuseGagMessage)
        return False
    endif

    StorageUtil.SetIntValue(loc_player, ActiveKey, 1)
    StorageUtil.SetIntValue(loc_player, ReleasePendingKey, 0)
    StorageUtil.SetIntValue(loc_player, ArmsOutKey, ArmsBound)
    Debug.Notification(EngageMessage)
    Wake()
    return True
EndFunction

; Ends bondage mode: the next tick removes the gag and the arm restraint. Refused during a Warded lockout unless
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

; The wearer released their arms from a restraint's menu or the cuffs' menu: they are freed on the next tick and bound
; again an hour from now, once combat is also over. Allowed during a Warded lockout.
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

Event OnUpdate()
    if _busy
        RegisterForSingleUpdate(TickSeconds)
        return
    endif
    _busy = True
    Tick()
    _busy = False

    if GooBelt_Utils.IsBondageActive(Game.GetPlayer()) || WearsGag()
        RegisterForSingleUpdate(TickSeconds)
    else
        ; Removed (or never worn) and bondage mode is off: stop until one of them starts again.
        _running = False
        ClearPlugState()
    endif
EndEvent

Function Tick()
    Actor loc_player = Game.GetPlayer()
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    Bool loc_active = GooBelt_Utils.IsBondageActive(loc_player)

    if loc_active && StorageUtil.GetIntValue(loc_player, ReleasePendingKey, 0) == 1
        EndBondage(loc_player, loc_libs, ReleaseMessage)
        return
    endif
    if loc_active
        GooBelt_WardedMonitorScript loc_warded = GooBelt_Utils.WardedMonitor()
        if loc_warded && !loc_warded.IsWarded()
            ; The last Warded piece came off; even a lockout cannot still be running.
            EndBondage(loc_player, loc_libs, WardsGoneMessage)
            return
        endif
    endif

    Bool loc_inCombat = loc_player.IsInCombat()
    Float loc_realNow = Utility.GetCurrentRealTime()
    if loc_inCombat
        _lastCombatAt = loc_realNow
    endif
    Bool loc_combatOver = !loc_inCombat && loc_realNow - _lastCombatAt >= CombatEndDelaySeconds

    ; The plug first: it is quick, and pulling it for a fight must not wait behind a removal.
    if WearsGag()
        TickPlug(loc_player, loc_libs, loc_inCombat, loc_combatOver)
    endif
    if !loc_active || !loc_libs
        return
    endif

    ; The gag before the arms, as on engaging; both only out of combat.
    if loc_combatOver && !WearsGag() && GagInventory
        FitDevice(loc_player, loc_libs, GagInventory, GagRendered)
    endif
    TickArms(loc_player, loc_libs, loc_inCombat, loc_combatOver)
EndFunction

; The plug's combat and timer handling, only while the gag is worn.
Function TickPlug(Actor akPlayer, zadLibs akLibs, Bool abInCombat, Bool abCombatOver)
    Bool loc_plugged = GooBelt_Utils.GagPlugged(akPlayer)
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
        ; Sleeping or waiting past the hour puts it back on the first tick after.
        if abCombatOver && (loc_state == PlugOutCombat || loc_hourPassed)
            akLibs.PlugPanelgag(akPlayer)
            ClearPlugState()
        endif
    endif
EndFunction

; The arm restraint's combat and timer handling, mirroring the plug: combat frees the arms at once; they are bound again
; after combat, or, when the wearer released them by hand, once the hour has passed and combat is over.
Function TickArms(Actor akPlayer, zadLibs akLibs, Bool abInCombat, Bool abCombatOver)
    Int loc_state = StorageUtil.GetIntValue(akPlayer, ArmsOutKey, ArmsBound)
    Int loc_worn = GooBelt_Utils.WornArmRestraintKind(akPlayer)

    if abInCombat && loc_state == ArmsBound
        ; A manual release keeps its own timer.
        loc_state = ArmsOutCombat
        StorageUtil.SetIntValue(akPlayer, ArmsOutKey, loc_state)
    endif

    if loc_state != ArmsBound
        if loc_worn >= 0
            RemoveArmRestraints(akPlayer, akLibs)
            if loc_state == ArmsOutCombat
                Debug.Notification(ArmsFreedMessage)
            endif
            loc_worn = -1
        endif
        if !abCombatOver
            return
        endif
        if loc_state == ArmsOutManual && Utility.GetCurrentGameTime() < StorageUtil.GetFloatValue(akPlayer, ArmsReturnAtKey, 0.0)
            return
        endif
        StorageUtil.SetIntValue(akPlayer, ArmsOutKey, ArmsBound)
    endif

    if !abCombatOver
        return
    endif
    Bool loc_cuffs = GooBelt_Utils.WearsWardedArmCuffs(akPlayer)
    if loc_worn == GooBelt_Utils.BondageBindingKind() && !loc_cuffs
        ; The cuffs that tied the arms came off: the goo takes over with a restraint of its own.
        RemoveArmRestraints(akPlayer, akLibs)
        loc_worn = -1
    endif
    if loc_worn < 0
        BindArms(akPlayer, akLibs, loc_cuffs)
        Debug.Notification(ArmsBoundMessage)
    endif
EndFunction

; The cuffs' tie-up while the Warded arm cuffs are worn, otherwise one of the three restraints at random.
Function BindArms(Actor akPlayer, zadLibs akLibs, Bool abCuffs)
    Int loc_kind = GooBelt_Utils.BondageBindingKind()
    if !abCuffs
        loc_kind = Utility.RandomInt(0, GooBelt_Utils.BondageBindingKind() - 1)
    endif
    FitDevice(akPlayer, akLibs, GooBelt_Utils.BondageRestraintInventory(loc_kind), GooBelt_Utils.BondageRestraintRendered(loc_kind))
EndFunction

; Takes bondage mode away for good: both devices go and the state is forgotten.
Function EndBondage(Actor akPlayer, zadLibs akLibs, String asMessage)
    RemoveArmRestraints(akPlayer, akLibs)
    if WearsGag() && GagInventory
        RemoveDevice(akPlayer, akLibs, GagInventory, GagRendered)
    endif
    StorageUtil.UnsetIntValue(akPlayer, ActiveKey)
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
    while loc_kind < GooBelt_Utils.BondageRestraintCount()
        Armor loc_rendered = GooBelt_Utils.BondageRestraintRendered(loc_kind)
        if loc_rendered && akPlayer.GetItemCount(loc_rendered) > 0
            RemoveDevice(akPlayer, akLibs, GooBelt_Utils.BondageRestraintInventory(loc_kind), loc_rendered)
        endif
        loc_kind += 1
    endwhile
    if akLibs && !akPlayer.WornHasKeyword(akLibs.zad_DeviousHeavyBondage)
        akLibs.StopBoundEffects(akPlayer)
    endif
EndFunction

; Locks a device through DD with the equip authorization set, and waits until UD reports it set up. The same sequence as
; GooBelt_EvolutionQuestScript.FitDevice and WaitForDevice, which are bound to that quest's event registration, so they
; are not shared.
Function FitDevice(Actor akPlayer, zadLibs akLibs, Armor akInventory, Armor akRendered)
    if !akInventory || !akRendered || !akLibs
        Debug.Trace("GooBelt: bondage mode cannot fit a device (inventory item, rendered device or zadLibs missing)")
        return
    endif
    if akPlayer.GetItemCount(akRendered) > 0
        return
    endif

    ; Cleared before the call that triggers the event, never between that call and its wait, so a stale event cannot
    ; satisfy a new wait.
    StorageUtil.FormListClear(self, LockedDevicesKey)
    StorageUtil.SetIntValue(akPlayer, EquipAuthorizedKey, 1)
    akLibs.LockDevice(akPlayer, akInventory)

    Float loc_waited = 0.0
    while StorageUtil.FormListFind(self, LockedDevicesKey, akRendered) < 0 && loc_waited < DeviceTimeoutSeconds
        Utility.Wait(DevicePollSeconds)
        loc_waited += DevicePollSeconds
    endwhile
    ; Cleared only now: the equip event that the lock triggers arrives after LockDevice returns.
    StorageUtil.SetIntValue(akPlayer, EquipAuthorizedKey, 0)

    if StorageUtil.FormListFind(self, LockedDevicesKey, akRendered) >= 0
        StorageUtil.FormListRemove(self, LockedDevicesKey, akRendered, True)
        Debug.Trace("GooBelt: bondage mode fitted " + akInventory + " (UD finished setting it up)")
    elseif akPlayer.GetItemCount(akRendered) > 0
        Debug.Trace("GooBelt: bondage mode got no UD " + LockedEventName + " event for " + akInventory + "; it is worn")
    else
        Debug.Trace("GooBelt: bondage mode timed out fitting " + akInventory)
    endif
EndFunction

; True while the device is still on the player: rendered devices are in the inventory exactly while they are locked, and
; a destroyed device leaves no inventory item either.
Bool Function IsDevicePresent(Actor akPlayer, Armor akInventory, Armor akRendered)
    return akPlayer.GetItemCount(akRendered) > 0 || akPlayer.GetItemCount(akInventory) > 0
EndFunction

; Unlocks a worn device through UD, destroying it (so the render script runs its own removal), and waits until it is gone;
; retries as GooBelt_EvolutionQuestScript.RemoveDevice and EnsureRemoved do, which are not shared for the same reason as
; FitDevice. The evolution flag tells UD to skip the device's unlock rewards.
Function RemoveDevice(Actor akPlayer, zadLibs akLibs, Armor akInventory, Armor akRendered)
    if !akInventory || !akRendered || !IsDevicePresent(akPlayer, akInventory, akRendered)
        return
    endif

    StorageUtil.SetIntValue(akPlayer, RemovalAuthorizedKey, 1)
    Int loc_attempt = 0
    while loc_attempt < MaxRemoveAttempts && IsDevicePresent(akPlayer, akInventory, akRendered)
        loc_attempt += 1
        RemoveDeviceOnce(akPlayer, akInventory, akRendered)
    endwhile
    StorageUtil.SetIntValue(akPlayer, RemovalAuthorizedKey, 0)

    if IsDevicePresent(akPlayer, akInventory, akRendered)
        Debug.Trace("GooBelt: bondage mode could not remove " + akInventory + " after " + MaxRemoveAttempts + " attempts")
    endif
EndFunction

Function RemoveDeviceOnce(Actor akPlayer, Armor akInventory, Armor akRendered)
    UDCustomDeviceMain loc_main = GooBelt_Utils.UdMain()
    UD_CustomDevice_RenderScript loc_device = None
    if akPlayer.GetItemCount(akRendered) > 0
        if loc_main
            loc_device = loc_main.getDeviceByInventory(akPlayer, akInventory)
        endif
        if loc_device
            loc_device.unlockRestrain(True, True, True)
        else
            ; No DD fallback: every device passed here is ours and carries zad_QuestItem, which DD refuses.
            Debug.Trace("GooBelt: bondage mode found no UD script for " + akInventory + "; cannot remove it")
        endif
    else
        ; Not worn, but the inventory item is left over.
        Int loc_left = akPlayer.GetItemCount(akInventory)
        Debug.Trace("GooBelt: bondage mode removing " + loc_left + " leftover " + akInventory + " from the inventory")
        akPlayer.RemoveItem(akInventory, loc_left, True)
    endif

    Float loc_waited = 0.0
    while IsDevicePresent(akPlayer, akInventory, akRendered) && loc_waited < DeviceTimeoutSeconds
        Utility.Wait(DevicePollSeconds)
        loc_waited += DevicePollSeconds
    endwhile

    ; DD can re-equip a device straight after a removal.
    Utility.Wait(RemoveSettleSeconds)
    if loc_device && !IsDevicePresent(akPlayer, akInventory, akRendered)
        FinishUDRemoval(akPlayer, loc_main, loc_device)
    endif
EndFunction

; UD often never runs removeDevice after these scripted removals, leaving an entry marked unlocked that a later re-lock
; sits behind (getDeviceByInventory returns the first match). Finish UD's cleanup here. No-op when UD already finished.
Function FinishUDRemoval(Actor akPlayer, UDCustomDeviceMain akMain, UD_CustomDevice_RenderScript akDevice)
    if !akMain || !akDevice.IsUnlocked || akDevice._isRemoved
        return
    endif

    ; UD's removeDevice may already be running; give it a moment before unregistering the entry.
    Float loc_waited = 0.0
    while akDevice._removeDeviceCalled && !akDevice._isRemoved && loc_waited < 2.0
        Utility.Wait(0.1)
        loc_waited += 0.1
    endwhile

    Debug.Trace("GooBelt: bondage mode finishing UD's cleanup of " + akDevice.deviceInventory)
    akDevice.removeDevice(akPlayer)
    if akMain.isRegistered(akPlayer)
        akMain.getNPCSlot(akPlayer).unregisterDevice(akDevice)
    endif
EndFunction
