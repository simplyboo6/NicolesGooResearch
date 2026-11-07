Scriptname GooBelt_WardedPlayerAlias extends ReferenceAlias
{Forwards the player's Warded-piece and charm inventory events to the monitor quest.}

GooBelt_WardedMonitorScript Function GetMonitor()
    return GetOwningQuest() as GooBelt_WardedMonitorScript
EndFunction

Event OnInit()
    Setup()
EndEvent

Event OnPlayerLoadGame()
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if loc_monitor
        loc_monitor.ResetTransientState()
    endif
    Setup()
EndEvent

; Filters are not guaranteed to survive a load, and the charm form can change with the load order.
Function Setup()
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if !loc_monitor
        return
    endif

    ResetFilter(loc_monitor.WardedBeltRendered)
    ResetFilter(loc_monitor.WardedBraRendered)
    ResetFilter(loc_monitor.WardedCollarRendered)
    ResetFilter(loc_monitor.GetCharm())
    loc_monitor.Refresh()
    loc_monitor.ResumePending()
EndFunction

Function ResetFilter(Form akItem)
    if akItem
        RemoveInventoryEventFilter(akItem)
        AddInventoryEventFilter(akItem)
    endif
EndFunction

Event OnItemAdded(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akSourceContainer)
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if loc_monitor && loc_monitor.IsWardedRendered(akBaseItem)
        loc_monitor.Refresh()
    endif
EndEvent

Event OnItemRemoved(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akDestContainer)
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if !loc_monitor
        return
    endif

    if loc_monitor.IsWardedRendered(akBaseItem)
        loc_monitor.Refresh()
    elseif akBaseItem == loc_monitor.GetCharm()
        loc_monitor.OnCharmRemoved(akItemReference, akDestContainer)
    endif
EndEvent
