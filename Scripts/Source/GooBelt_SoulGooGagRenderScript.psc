Scriptname GooBelt_SoulGooGagRenderScript extends GooBelt_DeviceRenderScript
; The Soul-Goo panel gag (bondage mode). Reproduces UD's panel gag plug insert and remove (UD_CustomPanelGag_RenderScript)
; on our inescapable base, without its remove-plug minigame, AI priority or activation. The plug's timer and combat
; handling live in GooBelt_BondageMonitorScript; this script only reports manual plug changes to it. Removing the plug
; is deliberately allowed during a Warded lockout.

; Button indices of UD's panel gag Special menu (UD_DefaultCustomPanelGag_SpecialInteractionMsg). Message.Show returns
; the absolute index, hidden buttons included.
Int Property MenuInsertPlug = 0 AutoReadOnly
Int Property MenuRemovePlug = 1 AutoReadOnly
; Chance in percent that the gag makes the wearer drool each game hour, as UD's gags do.
Int Property DroolChance = 34 AutoReadOnly

Function InitPost()
    parent.InitPost()
    UD_DeviceType = "Gag"
EndFunction

; The monitor must run whenever the gag is locked on the player. InitPostPost is UD's last step after a device is
; fully locked (UD_CustomDevice_RenderScript.psc:1044).
Function InitPostPost()
    parent.InitPostPost()
    WakeMonitor()
EndFunction

; UD calls this once a removal has finished, so the monitor can stop and forget its plug state.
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

; The same test as UD's panel gag.
Bool Function isPlugged()
    return GooBelt_Utils.GagPlugged(GetWearer())
EndFunction

; Free hands for inserting or removing the plug. Mittens count as no hands; a helper's hands count only in the
; helper menu.
Bool Function HandsFree(Bool abAllowHelper)
    return wearerFreeHands(True) || (abAllowHelper && helperFreeHands(True))
EndFunction

Function SetPlugSwitches(Bool abAllowHelper)
    Bool loc_plugged = isPlugged()
    Bool loc_hands = HandsFree(abAllowHelper)
    if loc_hands && !loc_plugged
        UDCDmain.currentDeviceMenu_switch1 = True
    endif
    if loc_hands && loc_plugged
        UDCDmain.currentDeviceMenu_switch2 = True
    endif
    if loc_hands
        UDCDmain.currentDeviceMenu_allowSpecialMenu = True
    endif
    ShowReturnNotice(loc_plugged)
EndFunction

; A plug the wearer took out comes back by itself; the menu says when.
Function ShowReturnNotice(Bool abPlugged)
    if abPlugged || GetWearer() != Game.GetPlayer()
        return
    endif
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if !loc_monitor
        return
    endif
    Float loc_remaining = loc_monitor.PlugReturnAt() - Utility.GetCurrentGameTime()
    if loc_remaining > 0.0
        Int loc_minutes = Math.Ceiling(loc_remaining * 24.0 * 60.0)
        Debug.Notification("The goo will seal your gag again in about " + loc_minutes + " minutes.")
    endif
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    SetPlugSwitches(False)
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    SetPlugSwitches(True)
EndFunction

; Insert keeps the menu open, as UD's does; remove closes it.
Bool Function HandleSpecialMenu(Int aiChoice, Bool abAllowHelper)
    if aiChoice == MenuInsertPlug
        if HandsFree(abAllowHelper) && !isPlugged()
            plugGag()
        endif
        return False
    elseif aiChoice == MenuRemovePlug
        if HandsFree(abAllowHelper) && isPlugged()
            unplugGag()
            return True
        endif
        return False
    endif
    return False
EndFunction

Bool Function proccesSpecialMenu(Int msgChoice)
    if msgChoice == MenuInsertPlug || msgChoice == MenuRemovePlug
        return HandleSpecialMenu(msgChoice, False)
    endif
    return parent.proccesSpecialMenu(msgChoice)
EndFunction

Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    if msgChoice == MenuInsertPlug || msgChoice == MenuRemovePlug
        return HandleSpecialMenu(msgChoice, True)
    endif
    return parent.proccesSpecialMenuWH(akSource, msgChoice)
EndFunction

Function plugGag()
    libs.PlugPanelgag(GetWearer())
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if loc_monitor && GetWearer() == Game.GetPlayer()
        loc_monitor.ClearPlugState()
    endif
    if WearerIsPlayer()
        if haveHelper()
            UDmain.Print(getHelperName() + " inserted the plug into your " + getDeviceName() + "!", 1)
        else
            UDmain.Print("You insert the plug into the panel gag.", 1)
        endif
    endif
EndFunction

Function unplugGag()
    libs.UnPlugPanelGag(GetWearer())
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if loc_monitor && GetWearer() == Game.GetPlayer()
        loc_monitor.RecordManualRemoval()
    endif
    if WearerIsPlayer()
        if haveHelper()
            UDmain.Print("With " + getHelperName() + "'s help you managed to remove the plug from the panel gag.", 1)
        else
            UDmain.Print("You removed the plug from the " + getDeviceName() + ".", 1)
        endif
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
