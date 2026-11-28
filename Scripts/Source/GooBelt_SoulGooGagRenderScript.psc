Scriptname GooBelt_SoulGooGagRenderScript extends GooBelt_DeviceRenderScript
; LEGACY: the Soul-Goo panel gag bondage mode fitted before the large ball gags (GooBelt_BondageGagRenderScript). It is kept only so a
; worn copy in an old save can be removed: the bondage monitor takes it off at its next pass out of combat and fits a large ball gag
; instead. The gag has no plug handling and no Special menu buttons any more (UD's panel gag menu is still its Special menu, with every
; conditional button hidden).

; Chance in percent that the gag makes the wearer drool each game hour, as UD's gags do.
Int Property DroolChance = 34 AutoReadOnly

Function InitPost()
    parent.InitPost()
    UD_DeviceType = "Gag"
EndFunction

; The monitor must run whenever the gag is locked on the player, so it can remove it. InitPostPost is UD's last step after a device
; is fully locked (UD_CustomDevice_RenderScript.psc:1044).
Function InitPostPost()
    parent.InitPostPost()
    WakeMonitor()
EndFunction

; UD calls this once a removal has finished, so the monitor can stop when nothing is left to do.
Function onRemoveDevicePost(Actor akActor)
    parent.onRemoveDevicePost(akActor)
    WakeMonitor()
EndFunction

Function WakeMonitor()
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if loc_monitor && GetWearer() == Game.GetPlayer()
        loc_monitor.Wake()
    endif
EndFunction

; UD's gag parent makes the wearer drool now and then (UD_CustomGag_RenderScript.psc:19-29).
Bool Function OnUpdateHourPost()
    if Utility.RandomInt(1, 99) <= DroolChance
        UDCDmain.ApplyDroolEffect(GetWearer())
        if WearerIsPlayer()
            UDmain.Print("Gag is making you drool uncontrollably.", 3)
        elseif UDCDmain.AllowNPCMessage(GetWearer())
            UDmain.Print("Gag is making " + getWearerName() + " drool uncontrollably.", 3)
        endif
    endif
    return parent.OnUpdateHourPost()
EndFunction
