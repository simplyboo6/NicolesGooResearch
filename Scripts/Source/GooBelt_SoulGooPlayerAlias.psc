Scriptname GooBelt_SoulGooPlayerAlias extends ReferenceAlias
{Re-registers the Soul-Goo monitor's mod events on every game load and sweeps the player's covered devices. Also runs the
 tempering sync of the armored pieces (docs/spec/devices/soul-goo.md "Tempering (optional)"): the rendered copy of a worn
 armored piece takes the temper of its inventory item, through the optional GooBeltNative.dll.}

; The actors whose armored pieces are to be synced, as a StorageUtil form list on the owning quest.
String Property TemperPendingKey = "GooBelt_TemperSyncActors" AutoReadOnly
; The crafting menu closing is the moment the player has just tempered something.
String Property CraftingMenuName = "Crafting Menu" AutoReadOnly
; Delays in real seconds. After a lock UD and DD are still finishing; after the menu closes the temper is already written;
; after a load UD and DD re-render their devices (the 0.3.161 crash came 2 s after a load).
Float Property AfterLockSeconds = 1.0 AutoReadOnly
Float Property AfterMenuSeconds = 0.5 AutoReadOnly
Float Property AfterLoadSeconds = 5.0 AutoReadOnly
; While the Warded repair runs, or a pass is already running, the next try follows this soon.
Float Property RetrySeconds = 1.0 AutoReadOnly
; Tempers closer than this are the same (float noise).
Float Property TemperEpsilon = 0.001 AutoReadOnly

; Whether GooBeltNative.dll is loaded, looked up once per game load (Setup). Plain scalars, never arrays: a new script-level
; array cannot be created on an existing save's instance.
Bool _nativeChecked = False
Bool _nativeAvailable = False
; One pass at a time: a trigger arriving mid-pass sets _syncDirty and the running pass goes round again. Papyrus resumes a
; pass that was suspended when a save was made, so Setup clears the flags and bumps _passGeneration: a resumed pass sees its
; captured generation is stale and exits without touching the flags, which now belong to the new pass.
Bool _syncBusy = False
Bool _syncDirty = False
Int _passGeneration = 0
; Real time (Utility.GetCurrentRealTime) before which no pass runs. A later trigger with a shorter delay must not shorten the
; wait of an earlier one (RegisterForSingleUpdate replaces the pending update), so every trigger only moves this later.
Float _notBefore = 0.0
; How many times the pass has been put off for a pending Warded repair; capped by MaxRepairWaits.
Int _repairWaits = 0
; The pass stops waiting for the Warded repair after this many retries and runs anyway.
Int Property MaxRepairWaits = 30 AutoReadOnly

Event OnInit()
    Setup()
EndEvent

Event OnPlayerLoadGame()
    ; Mod event and menu registrations are not saved, so they are redone on every load.
    Setup()
    RequestTemperSync(Game.GetPlayer(), AfterLoadSeconds)
EndEvent

; Marks a device the player equips by hand, which the Soul-Goo blocking then allows.
Event OnObjectEquipped(Form akBaseObject, ObjectReference akReference)
    GooBelt_SoulGooMonitorScript loc_monitor = GetOwningQuest() as GooBelt_SoulGooMonitorScript
    if loc_monitor
        loc_monitor.NoteEquip(akBaseObject)
        loc_monitor.NotePlayerGoo(akBaseObject)
    endif
EndEvent

Function Setup()
    _syncBusy = False
    _syncDirty = False
    _passGeneration += 1
    _repairWaits = 0
    _notBefore = Utility.GetCurrentRealTime() + AfterLoadSeconds
    _nativeChecked = False
    RegisterForMenu(CraftingMenuName)
    GooBelt_SoulGooMonitorScript loc_monitor = GetOwningQuest() as GooBelt_SoulGooMonitorScript
    if loc_monitor
        loc_monitor.Setup()
    endif
EndFunction

Event OnMenuClose(String asMenuName)
    if asMenuName == CraftingMenuName
        RequestTemperSync(Game.GetPlayer(), AfterMenuSeconds)
    endif
EndEvent

; The monitor's call after UD locks an armored piece.
Function RequestTemperSyncAfterLock(Actor akActor)
    RequestTemperSync(akActor, AfterLockSeconds)
EndFunction

; Queues the actor and schedules the pass. Without the DLL nothing is queued.
Function RequestTemperSync(Actor akActor, Float afDelay)
    if !akActor || !NativeAvailable()
        return
    endif
    StorageUtil.FormListAdd(GetOwningQuest(), TemperPendingKey, akActor, False)
    Float loc_now = Utility.GetCurrentRealTime()
    if loc_now + afDelay > _notBefore
        _notBefore = loc_now + afDelay
    endif
    RegisterForSingleUpdate(_notBefore - loc_now)
EndFunction

Bool Function NativeAvailable()
    if !_nativeChecked
        _nativeAvailable = SKSE.GetPluginVersion("GooBeltNative") > 0
        _nativeChecked = True
        Debug.Trace("GooBelt: tempering plugin available: " + _nativeAvailable)
    endif
    return _nativeAvailable
EndFunction

Event OnUpdate()
    if !NativeAvailable()
        return
    endif
    Float loc_now = Utility.GetCurrentRealTime()
    if loc_now < _notBefore - 0.05
        ; Called early (an earlier trigger's update); a later trigger moved the time.
        RegisterForSingleUpdate(_notBefore - loc_now)
        return
    endif
    GooBelt_WardedMonitorScript loc_warded = GooBelt_Utils.WardedMonitor()
    if loc_warded && loc_warded.IsRepairPending(Game.GetPlayer())
        _repairWaits += 1
        if _repairWaits <= MaxRepairWaits
            ; The repair removes and re-equips the same devices; this pass waits for it.
            RegisterForSingleUpdate(RetrySeconds)
            return
        endif
        Debug.Trace("GooBelt: temper sync stopped waiting for the Warded repair after " + MaxRepairWaits + " tries")
    endif
    _repairWaits = 0
    if _syncBusy
        _syncDirty = True
        return
    endif
    _syncBusy = True
    Int loc_generation = _passGeneration
    Quest loc_quest = GetOwningQuest()
    Bool loc_again = True
    while loc_again && loc_generation == _passGeneration
        _syncDirty = False
        while loc_generation == _passGeneration && StorageUtil.FormListCount(loc_quest, TemperPendingKey) > 0
            Actor loc_actor = StorageUtil.FormListGet(loc_quest, TemperPendingKey, 0) as Actor
            StorageUtil.FormListRemoveAt(loc_quest, TemperPendingKey, 0)
            if loc_actor
                SyncTemper(loc_actor, loc_generation)
            endif
        endwhile
        loc_again = _syncDirty
    endwhile
    if loc_generation == _passGeneration
        _syncBusy = False
    endif
EndEvent

; For each armored Soul-Goo piece the actor wears:
; 1. Restores the inventory item's worn temper to the best known value: its own, the highest among the actor's copies of it
;    and the actor's record of it (a jail strip makes DD NG's zadEquipScript.OnUnequipped hand the player a new, untempered
;    copy while the tempered one sits in the evidence chest, so the worn copy can come back at 1.0). The record is cleared
;    only by an authorized removal (GooBelt_Utils.RemoveDeviceOnce).
; 2. Copies that temper onto the rendered copy and, when it changed, quietly re-equips the copy so the engine counts it
;    (CopyWornTemper never equips). The rendered base has no UD or DD script, so no ignore-unequip guard is needed.
Function SyncTemper(Actor akActor, Int aiGeneration)
    if !akActor.Is3DLoaded()
        Debug.Trace("GooBelt: temper sync skipped for " + akActor + ": 3D not loaded")
        return
    endif
    Int loc_index = GooBelt_FormIds.ArmoredSoulGooCount()
    while loc_index > 0 && aiGeneration == _passGeneration
        loc_index -= 1
        Armor loc_inventory = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.ArmoredSoulGooInventory(loc_index))
        if loc_inventory && akActor.GetItemCount(loc_inventory) > 0
            RestoreInventoryTemper(akActor, loc_inventory)
            Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
            Int loc_renderedCount = 0
            if loc_rendered
                loc_renderedCount = akActor.GetItemCount(loc_rendered)
            endif
            if loc_renderedCount > 1
                Debug.Trace("GooBelt: temper sync skipped " + loc_rendered + " on " + akActor + ": " + loc_renderedCount \
                    + " rendered copies (the Warded repair removes strays)")
            elseif loc_renderedCount == 1 && GooBeltNative.CopyWornTemper(akActor, loc_inventory, loc_rendered)
                ReequipRendered(akActor, loc_inventory, loc_rendered, aiGeneration)
            endif
        endif
    endwhile
EndFunction

; Raises the worn inventory item's temper to the best known value and records it.
Function RestoreInventoryTemper(Actor akActor, Armor akInventory)
    Float loc_worn = GooBeltNative.GetWornTemper(akActor, akInventory)
    if loc_worn < 0.0
        return
    endif
    String loc_key = GooBelt_Utils.TemperRecordKey(akInventory)
    Float loc_best = loc_worn
    ; Other copies count only around a jail strip or a pending repair (DD's fresh copy beside the tempered one in a chest or the
    ; inventory); otherwise a spare with a higher temper would promote the worn piece.
    Bool loc_strip = GooBelt_Utils.IsJailStripRecent(akActor)
    if !loc_strip
        GooBelt_WardedMonitorScript loc_warded = GooBelt_Utils.WardedMonitor()
        loc_strip = loc_warded && loc_warded.IsRepairPending(akActor)
    endif
    if loc_strip
        Float loc_other = GooBeltNative.GetMaxTemper(akActor, akInventory)
        if loc_other > loc_best
            loc_best = loc_other
        endif
    endif
    Float loc_recorded = StorageUtil.GetFloatValue(akActor, loc_key, 1.0)
    if loc_recorded > loc_best
        loc_best = loc_recorded
    endif
    if loc_best > loc_worn + TemperEpsilon && GooBeltNative.SetWornTemper(akActor, akInventory, loc_best)
        Debug.Trace("GooBelt: restored temper of " + akInventory + " on " + akActor + " from " + loc_worn + " to " + loc_best)
    endif
    if loc_best > 1.0 + TemperEpsilon
        StorageUtil.SetFloatValue(akActor, loc_key, loc_best)
    endif
EndFunction

; Takes the rendered copy off and puts it back on so the engine counts its new temper, and checks that it came back. The
; catsuit can take several seconds (up to ~20 s seen), so the real-time stamps in the trace show where the time goes.
Function ReequipRendered(Actor akActor, Armor akInventory, Armor akRendered, Int aiGeneration)
    ; Devious Interests would strip an armored catsuit in naked time; the keyword is hidden for this equip as for any other.
    GooBelt_SoulGooMonitorScript loc_monitor = GetOwningQuest() as GooBelt_SoulGooMonitorScript
    if loc_monitor
        loc_monitor.HideCuirassForEquip(akInventory, akRendered)
    endif
    Float loc_start = Utility.GetCurrentRealTime()
    Debug.Trace("GooBelt: temper re-equip of " + akRendered + " on " + akActor + " begins at " + loc_start)
    akActor.UnequipItemEx(akRendered, 0, False)
    akActor.EquipItemEx(akRendered, 0, True, False)
    Utility.Wait(GooBelt_Utils.RemoveSettleSeconds())
    Bool loc_worn = WaitEquipped(akActor, akRendered, aiGeneration)
    if !loc_worn
        if aiGeneration != _passGeneration
            Debug.Trace("GooBelt: temper re-equip of " + akRendered + " on " + akActor + " abandoned: the pass is stale")
            return
        endif
        akActor.EquipItemEx(akRendered, 0, True, False)
        loc_worn = WaitEquipped(akActor, akRendered, aiGeneration)
    endif
    Float loc_end = Utility.GetCurrentRealTime()
    if loc_worn
        Debug.Trace("GooBelt: temper synced " + akRendered + " on " + akActor + " to " + GooBeltNative.GetWornTemper(akActor, akRendered) \
            + "; equip confirmed at " + loc_end + " (" + (loc_end - loc_start) + " s)")
    else
        Debug.Trace("GooBelt: temper re-equip failed: " + akRendered + " on " + akActor + " is not worn after " + (loc_end - loc_start) + " s")
        ; Equip/unequip raises no inventory event, so nothing else would schedule the lost-render repair.
        GooBelt_WardedMonitorScript loc_repairMonitor = GooBelt_Utils.WardedMonitor()
        if loc_repairMonitor
            loc_repairMonitor.ScheduleRepair(loc_repairMonitor.RepairDelaySeconds)
        endif
    endif
EndFunction

; Polls until the item is equipped or the device timeout passes.
Bool Function WaitEquipped(Actor akActor, Armor akItem, Int aiGeneration)
    Float loc_waited = 0.0
    while aiGeneration == _passGeneration && !akActor.IsEquipped(akItem) && loc_waited < GooBelt_Utils.DeviceTimeoutSeconds()
        Utility.Wait(GooBelt_Utils.DevicePollSeconds())
        loc_waited += GooBelt_Utils.DevicePollSeconds()
    endwhile
    return akActor.IsEquipped(akItem)
EndFunction
