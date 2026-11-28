Scriptname GooBelt_BondageGagRenderScript extends GooBelt_DeviceRenderScript
; The large ball gag of bondage mode, in the color of the worn Soul-Goo catsuit: the player's (GooBelt_BondageMonitorScript fits it,
; takes it off for combat and puts it back) and Nicole's, which is the same record. A real UD device, so UD's menus and gag lookups
; find it. Its Special menu is the one the arm restraints share (GooBelt_BondageSpecialMsg, the shared helpers in
; GooBelt_DeviceRenderScript): its gag button takes the gag off for an hour, and is allowed during a Warded lockout.

; Chance in percent that the gag makes the wearer drool each game hour, as UD's gags do.
Int Property DroolChance = 34 AutoReadOnly

Function InitPost()
    parent.InitPost()
    UD_DeviceType = "Gag"
EndFunction

; The monitor must run whenever the gag is locked on the player. InitPostPost is UD's last step after a device is fully
; locked (UD_CustomDevice_RenderScript.psc:1044). Another wearer than the player (Nicole) also gets the gag's expression.
Function InitPostPost()
    parent.InitPostPost()
    WakeMonitor()
    ApplyGagExpression()
EndFunction

; UD calls this once a removal has finished, so the monitor can stop when nothing is left to do.
Function onRemoveDevicePost(Actor akActor)
    parent.onRemoveDevicePost(akActor)
    WakeMonitor()
EndFunction

Function OnUpdatePost(Float timePassed)
    parent.OnUpdatePost(timePassed)
    ApplyGagExpression()
EndFunction

Function WakeMonitor()
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if loc_monitor && GetWearer() == Game.GetPlayer()
        loc_monitor.Wake()
    endif
EndFunction

; Nicole's gag: DD NG shows an NPC's gag expression only from its native update, which sets the mouth once every iNPCUpdateTime frames
; (DeviousDevices.ini [GagExpression], default 120) and only while GagExpression.bNPCsEnabled is on (DeviousDevicesNG src/UpdateManager.cpp:92-95,
; src/Expression.cpp:392-424). So the expression is also set here when the gag finishes locking (UD_CustomDevice_RenderScript.psc:1044) and on every
; UD update of the device, the same zadLibs.ApplyGagEffect call DD makes (zadexpressionlibs.psc:266-275). Only for a wearer other than the player,
; whose gag DD updates every 500 ms.
Function ApplyGagExpression()
    Actor loc_wearer = GetWearer()
    if UD_DeviceType == "Gag" && loc_wearer && loc_wearer != Game.GetPlayer()
        libs.ApplyGagEffect(loc_wearer)
    endif
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    SetBondageMenuSwitches()
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    SetBondageMenuSwitches()
EndFunction

Bool Function proccesSpecialMenu(Int msgChoice)
    if msgChoice == MenuBondageGag || msgChoice == MenuBondageArms
        return HandleBondageMenuChoice(msgChoice)
    endif
    return parent.proccesSpecialMenu(msgChoice)
EndFunction

; A companion helping the wearer may use the same buttons.
Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    if msgChoice == MenuBondageGag || msgChoice == MenuBondageArms
        return HandleBondageMenuChoice(msgChoice)
    endif
    return parent.proccesSpecialMenuWH(akSource, msgChoice)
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
