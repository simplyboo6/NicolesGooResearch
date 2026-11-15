Scriptname GooBelt_NicoleScript extends Actor

Quest Property GooProtection Auto

Event OnItemRemoved(Form akBaseItem, int aiItemCount, ObjectReference akItemReference, ObjectReference akDestContainer)
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    GooBelt_QuestController controller = GooProtection as GooBelt_QuestController
    ; Only the pieces of the set she should be wearing now are pulled back; a swapped-out belt is not.
    if !controller || !controller.IsNicoleSetPiece(akBaseItem)
        return
    endif

    if akDestContainer == Self
        return
    endif

    ; A counter shared with GooBelt_QuestController.EquipNicoleSet: above zero means a recovery or
    ; an equip is in progress on some thread.
    if StorageUtil.GetIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey()) > 0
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

    controller.EquipNicoleSet()

    StorageUtil.AdjustIntValue(Self, GooBelt_Utils.NicoleBeltRecoveryKey(), -1)
    Debug.Trace("GooBelt: recovered Nicole's set piece " + akBaseItem + " after it was removed")
EndEvent

; Re-applies her set whenever she loads in, so a save made before the Warded swap came due, or a
; change by another mod, is corrected the next time she is seen.
Event OnLoad()
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    GooBelt_QuestController controller = GooProtection as GooBelt_QuestController
    if controller
        controller.EquipNicoleSet()
    endif
EndEvent
