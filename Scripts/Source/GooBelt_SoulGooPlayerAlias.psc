Scriptname GooBelt_SoulGooPlayerAlias extends ReferenceAlias
{Re-registers the Soul-Goo monitor's mod events on every game load and sweeps the player's covered devices.}

Event OnInit()
    Setup()
EndEvent

Event OnPlayerLoadGame()
    ; Mod event registrations are not saved, so they are redone on every load.
    Setup()
EndEvent

; Marks a device the player equips by hand, which the Soul-Goo blocking then allows.
Event OnObjectEquipped(Form akBaseObject, ObjectReference akReference)
    GooBelt_SoulGooMonitorScript loc_monitor = GetOwningQuest() as GooBelt_SoulGooMonitorScript
    if loc_monitor
        loc_monitor.NoteEquip(akBaseObject)
    endif
EndEvent

Function Setup()
    GooBelt_SoulGooMonitorScript loc_monitor = GetOwningQuest() as GooBelt_SoulGooMonitorScript
    if loc_monitor
        loc_monitor.Setup()
    endif
EndFunction
