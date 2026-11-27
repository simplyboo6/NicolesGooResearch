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

; Whether GooBeltNative.dll is loaded, looked up once per game load (Setup). Plain scalars, never arrays: a new script-level
; array cannot be created on an existing save's instance.
Bool _nativeChecked = False
Bool _nativeAvailable = False
; One pass at a time: a trigger arriving mid-pass sets _syncDirty and the running pass goes round again. A pass resumed
; from a save never finishes, so Setup clears both on every load.
Bool _syncBusy = False
Bool _syncDirty = False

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
    endif
EndEvent

Function Setup()
    _syncBusy = False
    _syncDirty = False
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
    RegisterForSingleUpdate(afDelay)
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
    GooBelt_WardedMonitorScript loc_warded = GooBelt_Utils.WardedMonitor()
    if loc_warded && loc_warded.IsRepairPending(Game.GetPlayer())
        ; The repair removes and re-equips the same devices; this pass waits for it.
        RegisterForSingleUpdate(RetrySeconds)
        return
    endif
    if _syncBusy
        _syncDirty = True
        return
    endif
    _syncBusy = True
    Quest loc_quest = GetOwningQuest()
    Bool loc_again = True
    while loc_again
        _syncDirty = False
        while StorageUtil.FormListCount(loc_quest, TemperPendingKey) > 0
            Actor loc_actor = StorageUtil.FormListGet(loc_quest, TemperPendingKey, 0) as Actor
            StorageUtil.FormListRemoveAt(loc_quest, TemperPendingKey, 0)
            if loc_actor
                SyncTemper(loc_actor)
            endif
        endwhile
        loc_again = _syncDirty
    endwhile
    _syncBusy = False
EndEvent

; For each armored Soul-Goo piece the actor wears: copies the inventory item's temper onto the rendered copy and, when it
; changed, quietly re-equips the copy so the engine counts it (CopyWornTemper never equips). The unequip is made quiet with
; UD's ignore-unequip guard on the inventory device, as the Warded repair does, so DD does not re-equip it first.
Function SyncTemper(Actor akActor)
    if !akActor.Is3DLoaded()
        Debug.Trace("GooBelt: temper sync skipped for " + akActor + ": 3D not loaded")
        return
    endif
    Int loc_index = GooBelt_FormIds.ArmouredSoulGooCount()
    while loc_index > 0
        loc_index -= 1
        Armor loc_inventory = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.ArmouredSoulGooInventory(loc_index))
        if loc_inventory && akActor.GetItemCount(loc_inventory) > 0
            Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
            if loc_rendered && akActor.GetItemCount(loc_rendered) > 0 && GooBeltNative.CopyWornTemper(akActor, loc_inventory, loc_rendered)
                GooBelt_Utils.SetIgnoreUnequip(akActor, loc_inventory)
                akActor.UnequipItemEx(loc_rendered, 0, False)
                akActor.EquipItemEx(loc_rendered, 0, True, False)
                Utility.Wait(GooBelt_Utils.RemoveSettleSeconds())
                GooBelt_Utils.ClearIgnoreUnequip(akActor, loc_inventory)
                Debug.Trace("GooBelt: temper synced " + loc_rendered + " on " + akActor + " to " \
                    + GooBeltNative.GetWornTemper(akActor, loc_rendered))
            endif
        endif
    endwhile
EndFunction
