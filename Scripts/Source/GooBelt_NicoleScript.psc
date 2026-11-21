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

    ; UD is working on her (its own unlock or lock operation, its "Unlock all") or moved the item to its event container,
    ; where it waits to return: pulling it back would fight UD. Her devices are sealed, so what is left is theft.
    if IsUdBusy(akBaseItem, akDestContainer)
        Debug.Trace("GooBelt: ignored removal of Nicole's set piece " + akBaseItem + ", UD is handling it")
        return
    endif

    ; A counter shared with GooBelt_QuestController.EquipNicoleSet: above zero means a recovery or
    ; an equip is in progress on some thread.
    if StorageUtil.GetIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey()) > 0
        return
    endif

    ; UD's trade handler (UD_CustomDevice_EquipScript.psc:125-140) moves the item back to its wearer itself a moment after the
    ; removal, so wait briefly and look again before pulling anything back: pulling it too would give her two.
    Utility.Wait(1.0)
    if Self.GetItemCount(akBaseItem) > 0
        loc_controller.EquipNicoleSet()
        Debug.Trace("GooBelt: Nicole's set piece " + akBaseItem + " was already returned; set re-checked")
        return
    endif

    ; Pull the stolen piece back before re-equipping the set. The count stops the
    ; RemoveItem/AddItem calls below from triggering another recovery.
    StorageUtil.AdjustIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey(), 1)

    if akDestContainer
        akDestContainer.RemoveItem(akBaseItem, aiItemCount, true, Self)
    else
        Self.AddItem(akBaseItem, aiItemCount, true)
    endif

    loc_controller.RestoreNicolePiece(akBaseItem)

    StorageUtil.AdjustIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey(), -1)
    Debug.Trace("GooBelt: recovered Nicole's set piece " + akBaseItem + " after it was removed")
EndEvent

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
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if loc_controller
        loc_controller.ResetNicoleCombatHood()
        loc_controller.EquipNicoleSet()
    endif
EndEvent

; Her Soul-Goo hood goes on in combat and comes off a few seconds after it ends (GooBelt_QuestController.SetNicoleInCombat).
Event OnCombatStateChanged(Actor akTarget, Int aeCombatState)
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if loc_controller
        loc_controller.SetNicoleInCombat(aeCombatState != 0)
    endif
EndEvent
