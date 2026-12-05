Scriptname GooBelt_DwemerControlPlayerAlias extends ReferenceAlias
{Forwards the player's item, load and location events to the Dwemer Control manager.}

Event OnItemAdded(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akSourceContainer)
    GooBelt_DwemerControlMonitorScript loc_monitor = GetOwningQuest() as GooBelt_DwemerControlMonitorScript
    if loc_monitor
        loc_monitor.OnPlayerItemAdded(akBaseItem)
    endif
EndEvent

Event OnPlayerLoadGame()
    GooBelt_DwemerControlMonitorScript loc_monitor = GetOwningQuest() as GooBelt_DwemerControlMonitorScript
    if loc_monitor
        loc_monitor.OnLoadGame()
    endif
EndEvent

Event OnLocationChange(Location akOldLoc, Location akNewLoc)
    GooBelt_DwemerControlMonitorScript loc_monitor = GetOwningQuest() as GooBelt_DwemerControlMonitorScript
    if loc_monitor
        loc_monitor.OnPlayerLocationChange(akNewLoc)
    endif
EndEvent
