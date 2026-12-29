Scriptname GooBelt_ImplantTickerScript extends ReferenceAlias
{Runs the worn Dwemer Implant's FastTick every second, so its 3 s shock/denial timers are real even though UD's default device
 update is 5 s. Lives on the MCM quest's player alias, which is start-game enabled and re-registers after every load.}

Armor Property ImplantRendered Auto

Event OnInit()
    RegisterForSingleUpdate(1.0)
EndEvent

Event OnPlayerLoadGame()
    GooBelt_AutonomousMasterScript loc_ab = GooBelt_Utils.AutonomousMaster()
    if loc_ab
        loc_ab.OnLoadReset()
    endif
    ; The Dwemer Control manager is start-game enabled; start it on saves made before it existed.
    GooBelt_DwemerControlMonitorScript loc_dwemer = GooBelt_Utils.DwemerControlMonitor()
    if loc_dwemer && !loc_dwemer.IsRunning()
        loc_dwemer.Start()
    endif
    RegisterForSingleUpdate(1.0)
EndEvent

Event OnUpdate()
    ; The Autonomous Master owns this one driver even when the implant has just been forced off; it can then end the
    ; contract and lift the Warded/belt holds.
    GooBelt_AutonomousMasterScript loc_ab = GooBelt_Utils.AutonomousMaster()
    if loc_ab
        loc_ab.Tick()
    endif

    GooBelt_MCMConfigScript loc_mcm = GetOwningQuest() as GooBelt_MCMConfigScript
    if loc_mcm
        loc_mcm.ProcessPendingRemovals()
        loc_mcm.ProcessPendingActions()
    endif

    UDCustomDeviceMain loc_main = GooBelt_Utils.UdMain()
    Actor loc_actor = GetActorRef()
    if loc_main && loc_actor && ImplantRendered && loc_actor.GetItemCount(ImplantRendered) > 0
        GooBelt_ImplantRenderScript loc_implant = \
            GooBelt_Utils.RegisteredDevice(loc_main, loc_actor, ImplantRendered) as GooBelt_ImplantRenderScript
        if loc_implant
            loc_implant.FastTick()
        endif
    endif
    ; The wellness abilities follow the rendered item being equipped. The render script adds them on equip and on every
    ; FastTick; this is the safety net that removes them after an unequip or a removal path that skipped the device events.
    if loc_actor && ImplantRendered
        if loc_actor.IsEquipped(ImplantRendered)
            GooBelt_Utils.EnsureDwemerImplantWellness(loc_actor)
        else
            GooBelt_Utils.RemoveDwemerImplantWellness(loc_actor)
        endif
    endif
    RegisterForSingleUpdate(1.0)
EndEvent
