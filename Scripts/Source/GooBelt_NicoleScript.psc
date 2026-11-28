Scriptname GooBelt_NicoleScript extends Actor

Quest Property GooProtection Auto

Event OnItemRemoved(Form akBaseItem, int aiItemCount, ObjectReference akItemReference, ObjectReference akDestContainer)
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    ; Only the pieces of the set she should be wearing now are pulled back; a swapped-out piece is not.
    if !loc_controller || !loc_controller.IsNicoleSetPiece(akBaseItem)
        return
    endif

    if akDestContainer == Self
        return
    endif

    ; A removal by UD or by the controller's own equip is not theft.
    if IsUdBusy(akBaseItem, akDestContainer) \
        || StorageUtil.GetIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey()) > 0
        Debug.Trace("GooBelt: ignored removal of Nicole's set piece " + akBaseItem + ", UD or an equip is handling it")
        return
    endif

    ; UD's trade handler returns the item a moment later, and an equip or recovery may be running. A Utility.Wait here
    ; would suspend this event's stack while more inventory events queue behind it (and would not count menu time), so
    ; the look is deferred to OnUpdate with the destination and count for the recovery. Self is the sentinel for no
    ; destination, because a FormList cannot reliably hold None.
    ; Duplicates are allowed in all four lists so they stay index-aligned: destination, count and attempt repeat across
    ; different pieces (two pieces taken to the same actor both have dest=actor, count=1, attempt=0). Deduping them would
    ; drop entries and shift the later shifts onto the wrong piece.
    StorageUtil.FormListAdd(Self, RecoveryQueueKey, akBaseItem, True)
    if akDestContainer
        StorageUtil.FormListAdd(Self, RecoveryDestKey, akDestContainer, True)
    else
        StorageUtil.FormListAdd(Self, RecoveryDestKey, Self, True)
    endif
    StorageUtil.IntListAdd(Self, RecoveryCountKey, aiItemCount, True)
    StorageUtil.IntListAdd(Self, RecoveryAttemptKey, 0, True)
    UnregisterForUpdate()
    RegisterForSingleUpdate(RecoveryDelaySeconds)
EndEvent

; The delayed half of OnItemRemoved: re-checks the UD/equip guards and moves the stolen piece back (or notes that UD
; already returned it). True when the set should be re-applied after the whole queue is drained. The pull and the set
; re-apply are separate on purpose: re-equipping after each piece would fill the other stolen pieces' slots with fresh
; copies before they are pulled back. A retry is re-queued by the caller.
Bool Function RecoverStolenPiece(Armor akBaseItem, ObjectReference akDestContainer, Int aiItemCount, Int aiAttempt)
    if !akBaseItem || !GooProtection || GooProtection.GetStage() < 70
        return False
    endif
    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if !loc_controller || !loc_controller.IsNicoleSetPiece(akBaseItem)
        return False
    endif
    ; The sentinel for a removal with no destination (a script removal or a consume); never a real container.
    ObjectReference loc_dest = akDestContainer
    if loc_dest == Self
        loc_dest = None
    endif

    ; The guards are re-read after the delay: an equip, a trade or a recovery can have started meanwhile.
    if IsUdBusy(akBaseItem, loc_dest) || StorageUtil.GetIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey()) > 0
        if aiAttempt + 1 < MaxRecoveryAttempts
            Debug.Trace("GooBelt: Nicole's set piece " + akBaseItem + " recovery deferred; UD or an equip is busy")
            StorageUtil.FormListAdd(Self, RecoveryQueueKey, akBaseItem, True)
            StorageUtil.FormListAdd(Self, RecoveryDestKey, akDestContainer, True)
            StorageUtil.IntListAdd(Self, RecoveryCountKey, aiItemCount, True)
            StorageUtil.IntListAdd(Self, RecoveryAttemptKey, aiAttempt + 1, True)
        else
            Debug.Trace("GooBelt: Nicole's set piece " + akBaseItem + " recovery gave up after " + (aiAttempt + 1) \
                + " attempts; UD or an equip stayed busy")
        endif
        return False
    endif
    if Self.GetItemCount(akBaseItem) > 0
        Debug.Trace("GooBelt: Nicole's set piece " + akBaseItem + " was already returned")
        return True
    endif
    if loc_dest && loc_dest.GetItemCount(akBaseItem) <= 0
        ; Someone moved it on; recreating it would duplicate it, and her set re-apply uses what she has.
        Debug.Trace("GooBelt: Nicole's set piece " + akBaseItem + " is no longer in the recorded container; not recovered")
        return True
    endif

    ; Pull the stolen piece back; every queued piece is pulled before the set is re-applied once (see OnUpdate). The count
    ; stops the RemoveItem/AddItem calls below from triggering another recovery.
    StorageUtil.AdjustIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey(), 1)
    if loc_dest
        loc_dest.RemoveItem(akBaseItem, aiItemCount, True, Self)
    else
        Self.AddItem(akBaseItem, aiItemCount, True)
    endif
    StorageUtil.AdjustIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey(), -1)
    Debug.Trace("GooBelt: recovered Nicole's set piece " + akBaseItem + " after it was removed")
    return True
EndFunction

; True while UD is moving or locking or unlocking her devices. UDLockOperations is the count UD's zadLibs patch keeps on an actor
; across every DD lock and unlock call (zadlibs_UDPatch.psc), UD_blockSlotUpdate is set around its "Unlock all" and the event
; container is where UD parks a device during a trade (UD_CustomDevice_EquipScript.psc). UD is already a hard dependency of
; every device script, so reading its main script adds no new one.
Bool Function IsUdBusy(Form akBaseItem, ObjectReference akDestContainer)
    if StorageUtil.GetIntValue(Self, "UDLockOperations", 0) > 0 || StorageUtil.GetIntValue(Self, GooBelt_Utils.UdBlockSlotUpdateKey(), 0) == 1
        return True
    endif
    ; UD sets UD_ignoreEvent<item> on both actors of a trade (UD_CustomDevice_EquipScript.psc:125-140) while it moves the
    ; item back to the wearer.
    if StorageUtil.GetIntValue(Self, "UD_ignoreEvent" + akBaseItem, 0) != 0
        return True
    endif
    if akDestContainer && StorageUtil.GetIntValue(akDestContainer, "UD_ignoreEvent" + akBaseItem, 0) != 0
        return True
    endif
    UDCustomDeviceMain loc_ud = GooBelt_Utils.UdMain()
    return loc_ud && akDestContainer && akDestContainer == loc_ud.EventContainer_ObjRef
EndFunction

; Re-applies her set whenever she loads in, so a save made before the Warded swap came due, or a
; change by another mod, is corrected the next time she is seen.
Event OnLoad()
    ; A combat-end event missed while she was unloaded would leave the flag set and drop every later combat start.
    _inCombat = IsInCombat()
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if loc_controller
        loc_controller.ResetNicoleCombatHood()
        ; OnCombatStateChanged only fires on a change, so combat that began while she was unloaded never reached the
        ; controller. Set its combat state before the set is applied, or she is bound during the fight.
        if _inCombat && !loc_controller.IsNicoleCombatFreed()
            loc_controller.SetNicoleInCombat(True)
        endif
        loc_controller.EquipNicoleSet()
    endif
EndEvent

; Her Soul-Goo hood goes on in combat and comes off a few seconds after it ends (GooBelt_QuestController.SetNicoleInCombat).
Event OnCombatStateChanged(Actor akTarget, Int aeCombatState)
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    ; Only a start (0 to fighting) and an end (back to 0) matter; searching (2) keeps the state as it was.
    if aeCombatState == 2
        return
    endif
    Bool loc_inCombat = aeCombatState != 0
    ; A repeated start is skipped; an end always goes through, so a start this script missed (a save loaded mid-fight)
    ; cannot leave her arms free after the fight.
    if loc_inCombat && _inCombat
        return
    endif
    _inCombat = loc_inCombat

    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if loc_controller
        loc_controller.SetNicoleInCombat(loc_inCombat)
    endif
EndEvent

; ---- Protection watcher -------------------------------------------------------------------------------------------------
; Rejects devices other mods lock on Nicole (Devious Curses' follower curses, console scripts) while the quests have her Warded
; collar on her and her "Wards" flag is on; a device the player hands her through the container menu is kept. Neither DD nor UD
; records who locked a device, so the watcher keys on how the device arrived (docs/spec/quests/nicoles-ring.md "Protection
; watcher"). It lives on this script because its listeners need their own OnUpdate: the controller's only one is the hood timer,
; and the marriage quest the spec names does not exist yet.

; Per-device stamp on Nicole (this key plus the item): the real seconds at which the player's inventory handed it over. The list
; holds the stamped items so the stamps can be cleared (real time restarts at every load).
String Property PlayerGivenKey = "GooBelt_PlayerGiven" AutoReadOnly
String Property PlayerGivenItemsKey = "GooBelt_PlayerGivenItems" AutoReadOnly
; Inventory devices waiting to be removed.
String Property RejectQueueKey = "GooBelt_NicoleRejectQueue" AutoReadOnly
; Failed rejections are retried; this holds them for the rest of the current drain, so they are not retried in the same loop.
String Property RejectRetryKey = "GooBelt_NicoleRejectRetry" AutoReadOnly
; Per-device count of failed rejection passes, so a device that can never be removed is not retried forever.
String Property RejectAttemptKey = "GooBelt_NicoleRejectAttempts" AutoReadOnly
; Stolen set pieces waiting for the delayed recovery, with the destination and count from the removal.
String Property RecoveryQueueKey = "GooBelt_NicoleRecoveryQueue" AutoReadOnly
String Property RecoveryDestKey = "GooBelt_NicoleRecoveryDest" AutoReadOnly
String Property RecoveryCountKey = "GooBelt_NicoleRecoveryCount" AutoReadOnly
String Property RecoveryAttemptKey = "GooBelt_NicoleRecoveryAttempts" AutoReadOnly
; Set while a pulled piece still needs the set re-applied. It survives updates (and a save), so a deferred piece that later
; gives up does not strand the earlier pulled piece unequipped.
String Property RecoveryRestoreKey = "GooBelt_NicoleRecoveryRestore" AutoReadOnly
Int Property MaxRecoveryAttempts = 10 AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
String Property EquippedEventName = "DDI_DeviceEquipped" AutoReadOnly

; A stamp older than this no longer vouches for a device. UD can send its lock event only after the menu closes
; (UD_CustomDevice_RenderScript.psc:915-918).
Float Property GivenStampSeconds = 60.0 AutoReadOnly
Float Property RejectDelaySeconds = 0.5 AutoReadOnly
Float Property RecoveryDelaySeconds = 1.0 AutoReadOnly
Int Property MaxRejectAttempts = 3 AutoReadOnly

; True while OnUpdate works through the queue, so the next update does not start a second pass over it.
Bool _rejecting = False
; Whether the last combat state change put her in combat; searching (2) is neither a start nor an end.
Bool _inCombat = False

Event OnInit()
    RegisterWatcherEvents()
EndEvent

; Mod event registrations are not saved: this runs on init and, through GooBelt_QuestController.NicoleWatcherLoaded, on every
; game load. UDEvent_DeviceLocked is UD's (UD_Events.psc:22-30: source "UD_Events", wearer, inventory, rendered).
; DDI_DeviceEquipped is DD's (zadLibs.psc:1390-1397, sent from zadEquipScript.psc:267): inventory device, device keyword,
; wearer. A UD device sends both.
Function RegisterWatcherEvents()
    RegisterForModEvent(LockedEventName, "OnWatcherDeviceLocked")
    RegisterForModEvent(EquippedEventName, "OnWatcherDeviceEquipped")
EndFunction

; Real time restarts at every load, so a stamp from the last session would look recent or future-dated: all are dropped.
; Queued rejections survive in StorageUtil and are resumed.
Function WatcherLoaded()
    RegisterWatcherEvents()
    Form loc_item = StorageUtil.FormListShift(Self, PlayerGivenItemsKey)
    while loc_item
        StorageUtil.UnsetFloatValue(Self, PlayerGivenKey + loc_item)
        loc_item = StorageUtil.FormListShift(Self, PlayerGivenItemsKey)
    endwhile
    _rejecting = False
    UnregisterForUpdate()
    if StorageUtil.FormListCount(Self, RecoveryQueueKey) > 0 \
        || StorageUtil.GetIntValue(Self, RecoveryRestoreKey, 0) == 1
        RegisterForSingleUpdate(RecoveryDelaySeconds)
    elseif StorageUtil.FormListCount(Self, RejectQueueKey) > 0
        RegisterForSingleUpdate(RejectDelaySeconds)
    endif
EndFunction

; Drops stamps that have run out (or lie in the future, from before a load) so the list stays short.
Function SweepStamps()
    Float loc_now = Utility.GetCurrentRealTime()
    Int loc_index = StorageUtil.FormListCount(Self, PlayerGivenItemsKey)
    while loc_index > 0
        loc_index -= 1
        Form loc_item = StorageUtil.FormListGet(Self, PlayerGivenItemsKey, loc_index)
        Float loc_age = loc_now - StorageUtil.GetFloatValue(Self, PlayerGivenKey + loc_item, -1000.0)
        if loc_age < 0.0 || loc_age >= GivenStampSeconds
            StorageUtil.UnsetFloatValue(Self, PlayerGivenKey + loc_item)
            StorageUtil.FormListRemoveAt(Self, PlayerGivenItemsKey, loc_index)
        endif
    endwhile
EndFunction

; Stamps a device the player hands her through the container menu: both DD's and UD's trade paths lock only then
; (zadEquipScript.psc:401-420, UD_CustomDevice_EquipScript.psc:57, 1025-1048). A script lock adds the item from nowhere, so its
; source container is None. There is no inventory event filter: it would also narrow OnItemRemoved, which her set recovery needs
; unfiltered, so the keyword is checked here after the cheap source test.
Event OnItemAdded(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akSourceContainer)
    if !akSourceContainer || akSourceContainer != Game.GetPlayer() || !UI.IsMenuOpen("ContainerMenu")
        return
    endif
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !loc_libs || !akBaseItem.HasKeyword(loc_libs.zad_InventoryDevice)
        return
    endif
    SweepStamps()
    StorageUtil.SetFloatValue(Self, PlayerGivenKey + akBaseItem, Utility.GetCurrentRealTime())
    StorageUtil.FormListAdd(Self, PlayerGivenItemsKey, akBaseItem, False)
    Debug.Trace("GooBelt: stamped " + akBaseItem + " as given to Nicole by the player")
EndEvent

Event OnWatcherDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    if akWearer == Self
        JudgeDevice(akInventory as Armor, akRendered as Armor, "UD lock")
    endif
EndEvent

Event OnWatcherDeviceEquipped(Form akInventory, Form akKeyword, Form akWearer)
    if akWearer == Self
        JudgeDevice(akInventory as Armor, None, "DD equip")
    endif
EndEvent

; Decides on the event thread and does nothing slow: a rejected device only joins the queue. Both events can arrive for one UD
; device, so an allowed stamp is not consumed here (SweepStamps drops it once it runs out) and a queued device is listed once.
Function JudgeDevice(Armor akInventory, Armor akRendered, String asSource)
    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !akInventory || !loc_controller || !loc_libs
        return
    endif
    ; Inactive: the collar is not on her yet, or her wards are switched off.
    if !loc_controller.IsNicoleCollarDue() || StorageUtil.GetIntValue(Self, GooBelt_Utils.NicoleWardsKey(), 1) == 0
        return
    endif
    ; Her own set going on, and the recovery from a theft, lock devices of ours.
    if loc_controller.IsNicoleSetBusy() || StorageUtil.GetIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey(), 0) > 0
        return
    endif
    Armor loc_rendered = akRendered
    if !loc_rendered
        loc_rendered = loc_libs.GetRenderedDevice(akInventory)
    endif
    ; Every device of ours is a quest item; so are other mods' own quest devices, which only their mod removes.
    if akInventory.HasKeyword(loc_libs.zad_QuestItem) || (loc_rendered && loc_rendered.HasKeyword(loc_libs.zad_QuestItem))
        return
    endif

    Float loc_age = Utility.GetCurrentRealTime() - StorageUtil.GetFloatValue(Self, PlayerGivenKey + akInventory, -1000.0)
    if loc_age >= 0.0 && loc_age < GivenStampSeconds
        Debug.Trace("GooBelt: allowed " + akInventory + " on Nicole (" + asSource + "), given by the player " + loc_age + " s ago")
        return
    endif

    Debug.Trace("GooBelt: rejecting " + akInventory + " on Nicole (" + asSource + "), not given by the player")
    StorageUtil.FormListAdd(Self, RejectQueueKey, akInventory, False)
    RegisterForSingleUpdate(RejectDelaySeconds)
EndFunction

Event OnUpdate()
    if _rejecting
        return
    endif
    _rejecting = True

    ; Theft recoveries first: they may re-equip her set before the rejection pass judges devices. The counts are
    ; snapshots, so an entry re-queued by a deferral is left for the next update rather than retried in this loop.
    Bool loc_restore = StorageUtil.GetIntValue(Self, RecoveryRestoreKey, 0) == 1
    Int loc_recoveries = StorageUtil.FormListCount(Self, RecoveryQueueKey)
    while loc_recoveries > 0
        loc_recoveries -= 1
        Form loc_piece = StorageUtil.FormListShift(Self, RecoveryQueueKey)
        Form loc_dest = StorageUtil.FormListShift(Self, RecoveryDestKey)
        Int loc_count = StorageUtil.IntListShift(Self, RecoveryCountKey)
        Int loc_attempt = StorageUtil.IntListShift(Self, RecoveryAttemptKey)
        if loc_piece && RecoverStolenPiece(loc_piece as Armor, loc_dest as ObjectReference, loc_count, loc_attempt)
            loc_restore = True
            StorageUtil.SetIntValue(Self, RecoveryRestoreKey, 1)
        endif
    endwhile
    ; Pull every stolen piece before re-applying the set once; a deferred entry waits for the next update, and the key
    ; keeps the obligation alive across that wait (including a give-up and a save).
    if loc_restore && StorageUtil.FormListCount(Self, RecoveryQueueKey) == 0
        GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
        if loc_controller
            ; Clear the obligation only after the re-apply: a save between the two lines then re-applies again on load.
            loc_controller.EquipNicoleSet()
            StorageUtil.UnsetIntValue(Self, RecoveryRestoreKey)
        else
            StorageUtil.UnsetIntValue(Self, RecoveryRestoreKey)
            Debug.Trace("GooBelt: recovery re-apply skipped; Goo Protection controller missing")
        endif
    endif

    StorageUtil.FormListClear(Self, RejectRetryKey)
    Int loc_rejects = StorageUtil.FormListCount(Self, RejectQueueKey)
    while loc_rejects > 0
        loc_rejects -= 1
        Form loc_item = StorageUtil.FormListShift(Self, RejectQueueKey)
        if loc_item && RejectDevice(loc_item as Armor)
            StorageUtil.FormListAdd(Self, RejectRetryKey, loc_item, False)
        endif
    endwhile
    while StorageUtil.FormListCount(Self, RejectRetryKey) > 0
        StorageUtil.FormListAdd(Self, RejectQueueKey, StorageUtil.FormListShift(Self, RejectRetryKey), False)
    endwhile

    SweepStamps()
    _rejecting = False
    UnregisterForUpdate()
    ; An entry queued after the last look above is not lost; a re-apply owed across updates stays armed too.
    if StorageUtil.FormListCount(Self, RecoveryQueueKey) > 0 \
        || StorageUtil.GetIntValue(Self, RecoveryRestoreKey, 0) == 1
        RegisterForSingleUpdate(RecoveryDelaySeconds)
    elseif StorageUtil.FormListCount(Self, RejectQueueKey) > 0
        RegisterForSingleUpdate(RejectDelaySeconds)
    endif
EndEvent

; Takes one rejected device off her once UD is done with her, then tells the player. UD's own unlock runs its removal and
; events normally: the third argument stays False because the evolution flag would skip the unlock event
; (UD_CustomDevice_RenderScript.psc:1422-1430). A plain DD device has no UD script, so DD's own unlock removes it
; (zadLibs.psc:406); both refuse a quest item, which JudgeDevice has already excluded. Our removal authorization is not needed:
; it only covers devices of ours.
Bool Function RejectDevice(Armor akInventory)
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !akInventory || !loc_libs
        return False
    endif
    Armor loc_rendered = loc_libs.GetRenderedDevice(akInventory)
    UDCustomDeviceMain loc_ud = GooBelt_Utils.UdMain()

    Float loc_waited = 0.0
    while IsUdBusy(akInventory, None) && loc_waited < GooBelt_Utils.DeviceTimeoutSeconds()
        Utility.Wait(GooBelt_Utils.DevicePollSeconds())
        loc_waited += GooBelt_Utils.DevicePollSeconds()
    endwhile
    if loc_waited >= GooBelt_Utils.DeviceTimeoutSeconds()
        Debug.Trace("GooBelt: UD was still busy with Nicole after " + loc_waited + " s; removing " + akInventory + " anyway")
    endif

    ; Gone already (the other mod took it off again, or a second event for it was handled first).
    if !GooBelt_Utils.IsDevicePresent(Self, akInventory, loc_rendered, None, True)
        Debug.Trace("GooBelt: " + akInventory + " is no longer on Nicole; nothing to reject")
        StorageUtil.UnsetIntValue(Self, RejectAttemptKey + akInventory)
        return False
    endif

    String loc_name = akInventory.GetName()
    UD_CustomDevice_RenderScript loc_device = GooBelt_Utils.FindUdDevice(Self, loc_ud, akInventory, loc_rendered)
    if loc_device
        loc_name = loc_device.getDeviceName()
        loc_device.unlockRestrain(False, True, False)
    else
        loc_libs.UnlockDevice(Self, akInventory, loc_rendered, None, True)
    endif

    loc_waited = 0.0
    while GooBelt_Utils.IsDevicePresent(Self, akInventory, loc_rendered, None, True) \
        && loc_waited < GooBelt_Utils.DeviceTimeoutSeconds()
        Utility.Wait(GooBelt_Utils.DevicePollSeconds())
        loc_waited += GooBelt_Utils.DevicePollSeconds()
    endwhile
    if loc_device
        GooBelt_Utils.FinishUDRemoval(Self, loc_ud, loc_device, "Nicole's watcher")
    endif

    if GooBelt_Utils.IsDevicePresent(Self, akInventory, loc_rendered, None, True)
        ; The rendered device is still there (a sealed foreign device, or UD still busy): do not destroy the inventory
        ; copy, re-queue for another pass, and tell the player only on success or when giving up.
        Int loc_attempts = StorageUtil.GetIntValue(Self, RejectAttemptKey + akInventory, 0) + 1
        StorageUtil.SetIntValue(Self, RejectAttemptKey + akInventory, loc_attempts)
        if loc_attempts < MaxRejectAttempts
            Debug.Trace("GooBelt: Nicole's watcher could not remove " + akInventory + " (attempt " + loc_attempts \
                + "/" + MaxRejectAttempts + "); retrying")
            return True
        endif
        Debug.Trace("GooBelt: Nicole's watcher gave up removing " + akInventory + " after " + loc_attempts + " attempts")
        StorageUtil.UnsetIntValue(Self, RejectAttemptKey + akInventory)
        return False
    endif

    StorageUtil.UnsetIntValue(Self, RejectAttemptKey + akInventory)
    ; UD's unlock keeps the inventory item unless the device asks to be destroyed: it must not stay in her inventory.
    ; The ignore flag stops DD re-equipping the quest item while the leftover goes.
    Int loc_left = Self.GetItemCount(akInventory)
    if loc_left > 0
        GooBelt_Utils.SetIgnoreUnequip(Self, akInventory)
        Self.RemoveItem(akInventory, loc_left, True)
        Utility.Wait(GooBelt_Utils.RemoveSettleSeconds())
        GooBelt_Utils.ClearIgnoreUnequip(Self, akInventory)
    endif
    Debug.Trace("GooBelt: Nicole's watcher removed " + akInventory)
    Debug.Notification("Nicole's devices reject the " + loc_name + ".")
    return False
EndFunction
