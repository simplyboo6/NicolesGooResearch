Scriptname GooBelt_EquipScript extends UD_CustomDevice_EquipScript

GooBelt_QuestController Property GooProtectionQuest Auto

Actor _lastUnequipActor = None

Event OnEquipped(Actor akActor)
    parent.OnEquipped(akActor)
    if GooProtectionQuest
        GooProtectionQuest.NotifyBeltEquipped(akActor)
    endif
EndEvent

Event OnUnequipped(Actor akActor)
    _lastUnequipActor = akActor
    parent.OnUnequipped(akActor)
    _lastUnequipActor = None
EndEvent

Function DeviceMenu(Int msgChoice = 0)
    ; UD's DeviceMenu always resolves the player's device. When the same belt is
    ; also worn by an NPC, its OnUnequipped event would otherwise open a second
    ; player menu. Only the player's unequip should open the menu.
    if _lastUnequipActor && _lastUnequipActor != UDmain.Player
        Debug.Trace("GooBelt: suppressed player menu for non-player wearer " + _lastUnequipActor)
        return
    endif

    parent.DeviceMenu(msgChoice)
EndFunction
