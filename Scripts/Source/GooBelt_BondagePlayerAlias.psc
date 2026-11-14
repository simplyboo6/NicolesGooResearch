Scriptname GooBelt_BondagePlayerAlias extends ReferenceAlias
{Resumes the bondage monitor's plug loop on every game load, and starts it for a new game.}

Event OnInit()
    Setup()
EndEvent

Event OnPlayerLoadGame()
    ; The loop is not restored reliably across a load, so it is restarted.
    Setup()
EndEvent

Function Setup()
    GooBelt_BondageMonitorScript loc_monitor = GetOwningQuest() as GooBelt_BondageMonitorScript
    if loc_monitor
        loc_monitor.Setup()
    endif
EndFunction
