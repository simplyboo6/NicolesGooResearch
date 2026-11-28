Scriptname GooBelt_WardedPlayerAlias extends ReferenceAlias
{Forwards the player's inventory events to the monitor quest: Warded pieces, the charm, and removed covered devices.
 Deliberately unfiltered: the plugs and piercings it watches for are unknown forms. This existing alias is used because
 an alias added to an already-running quest is not guaranteed to exist on existing saves.}

GooBelt_WardedMonitorScript Function GetMonitor()
    return GetOwningQuest() as GooBelt_WardedMonitorScript
EndFunction

Event OnInit()
    Setup()
EndEvent

Event OnPlayerLoadGame()
    ; The saved reference is dropped so it is resolved again after the load.
    _bondage = None
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if loc_monitor
        loc_monitor.ResetTransientState()
        loc_monitor.ResetRelockState()
    endif
    Setup()
EndEvent

Function Setup()
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if !loc_monitor
        return
    endif

    loc_monitor.RegisterUnlockEvent()
    loc_monitor.Refresh()
    loc_monitor.ResumePending()
    loc_monitor.ResetRepairFailures()
    loc_monitor.ScheduleRepair(loc_monitor.RepairLoadDelaySeconds)

    ; Load recovery for the two quests whose own scripts cannot receive OnPlayerLoadGame. This alias is start-game
    ; enabled and forced to the player, so it exists on old saves; a new alias on the guard quest might not fill.
    GooBelt_GuardMonitorScript loc_guard = GooBelt_Utils.GuardMonitor()
    if loc_guard
        loc_guard.Resume()
    endif
    GooBelt_QuestController loc_controller = GooBelt_Utils.QuestController()
    if loc_controller && loc_controller.IsRunning()
        loc_controller.ResumeNicoleReturn()
    endif
EndFunction

; Resolved on first use, not per event, and again after a load.
GooBelt_BondageMonitorScript _bondage = None

; The bondage monitor is told of every change too; it filters for itself, by identity, and does nothing while idle.
Function NotifyBondage(Form akBaseItem)
    if !_bondage
        _bondage = GooBelt_Utils.BondageMonitor()
    endif
    if _bondage
        _bondage.NotifyItemChanged(akBaseItem)
    endif
EndFunction

Event OnItemAdded(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akSourceContainer)
    NotifyBondage(akBaseItem)
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if loc_monitor
        ; A jail release returns the inventory items of our devices.
        loc_monitor.NoteDeviceChange(akBaseItem)
        if loc_monitor.IsWardedRendered(akBaseItem)
            loc_monitor.Refresh()
        endif
    endif
EndEvent

Event OnItemRemoved(Form akBaseItem, Int aiItemCount, ObjectReference akItemReference, ObjectReference akDestContainer)
    NotifyBondage(akBaseItem)
    GooBelt_WardedMonitorScript loc_monitor = GetMonitor()
    if !loc_monitor
        return
    endif

    ; A jail strip removes the rendered copies. Deferred, and a no-op after an authorized unlock (no lock record).
    loc_monitor.NoteDeviceChange(akBaseItem)
    if loc_monitor.IsWardedRendered(akBaseItem)
        loc_monitor.Refresh()
    elseif akBaseItem == loc_monitor.GetCharm()
        loc_monitor.OnCharmRemoved(akItemReference, akDestContainer)
    else
        loc_monitor.OnRestraintRemoved(akBaseItem)
    endif
EndEvent
