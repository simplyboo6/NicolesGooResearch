Scriptname GooBelt_BondagePlayerAlias extends ReferenceAlias
{Sets up the bondage monitor on every game load, and for a new game.}

Event OnInit()
    Setup()
EndEvent

Event OnPlayerLoadGame()
    ; The monitor ignores events until Setup has run in this session; its timers are not restored reliably across a
    ; load, so it is restarted.
    GooBelt_BondageMonitorScript loc_monitor = GetOwningQuest() as GooBelt_BondageMonitorScript
    if loc_monitor
        loc_monitor.MarkUnloaded()
    endif
    Setup()
EndEvent

Function Setup()
    GooBelt_BondageMonitorScript loc_monitor = GetOwningQuest() as GooBelt_BondageMonitorScript
    if loc_monitor
        loc_monitor.Setup()
    endif
EndFunction
