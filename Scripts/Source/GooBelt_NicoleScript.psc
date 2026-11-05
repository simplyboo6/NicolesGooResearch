Scriptname GooBelt_NicoleScript extends Actor

Quest Property GooProtection Auto
Armor Property GooBeltInventory Auto
Armor Property GooBeltRendered Auto

Event OnItemRemoved(Form akBaseItem, int aiItemCount, ObjectReference akItemReference, ObjectReference akDestContainer)
    if !GooProtection || GooProtection.GetStage() < 70
        return
    endif

    if akBaseItem != GooBeltInventory && akBaseItem != GooBeltRendered
        return
    endif

    if akDestContainer == Self
        return
    endif

    if StorageUtil.GetIntValue(Self, "GooBelt_NicoleBeltRecovery") == 1
        return
    endif

    ; Pull the stolen belt back before re-equipping it. The guard stops the
    ; RemoveItem/AddItem calls below from triggering another recovery.
    StorageUtil.SetIntValue(Self, "GooBelt_NicoleBeltRecovery", 1)

    if akDestContainer
        akDestContainer.RemoveItem(akBaseItem, aiItemCount, true, Self)
    else
        Self.AddItem(akBaseItem, aiItemCount, true)
    endif

    GooBelt_QuestController controller = GooProtection as GooBelt_QuestController
    if controller
        controller.EquipNicoleBelt()
    endif

    StorageUtil.SetIntValue(Self, "GooBelt_NicoleBeltRecovery", 0)
    Debug.Trace("GooBelt: recovered Nicole's belt after it was removed")
EndEvent
