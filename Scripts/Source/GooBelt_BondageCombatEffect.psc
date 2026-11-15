Scriptname GooBelt_BondageCombatEffect extends ActiveMagicEffect
{Reports the player's combat starting and ending to the bondage monitor. Its ability's one effect has the condition
 IsInCombat == 1, so the effect starts when combat starts and finishes when it ends; the monitor adds the ability only
 while bondage mode is on or the gag is worn.}

Event OnEffectStart(Actor akTarget, Actor akCaster)
    Debug.Trace("GooBelt: bondage combat effect started")
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if loc_monitor
        loc_monitor.OnCombatChanged(True)
    endif
EndEvent

Event OnEffectFinish(Actor akTarget, Actor akCaster)
    Debug.Trace("GooBelt: bondage combat effect finished")
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if loc_monitor
        loc_monitor.OnCombatChanged(False)
    endif
EndEvent
