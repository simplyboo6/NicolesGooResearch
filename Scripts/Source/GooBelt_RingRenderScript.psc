Scriptname GooBelt_RingRenderScript extends GooBelt_DeviceRenderScript
{Nicole's ring: a sealed, slotless device whose Special button opens the control menu of Nicole's devices once the player has had the "I really love the ring" talk.}

; The marriage quest, which holds the controls-unlocked flag and the control menu.
GooBelt_NicoleMarriageScript Property Marriage Auto

; The device menu's Special button shows UD_SpecialMenuInteraction, which is the controls main menu itself (GooBelt_ControlsMainMsg): UD shows
; it (UD_CustomDevice_RenderScript._specialMenu) and passes the pressed button's absolute index to proccesSpecialMenu, which hands it to the
; controls loop as its first pick. The button is shown by UDCDmain.currentDeviceMenu_allowSpecialMenu.

; UD resets the switches before the menu init hooks run, so the button is enabled here. Only the player's own ring offers it.
Function AddRingMenu()
    if !Marriage || GetWearer() != Game.GetPlayer() || !Marriage.AreControlsUnlocked()
        return
    endif
    ; UDCDmain.CheckAndDisableSpecialMenu clears allowSpecialMenu unless one of switch1-switch6 is set, so switch1 must be set too.
    UDCDmain.currentDeviceMenu_switch1 = True
    UDCDmain.currentDeviceMenu_allowSpecialMenu = True
EndFunction

; UD shows the body text it is given over the MESG's own, so the controls menu's title is returned here.
String Function _GetSpecialActionsMenuText()
    return "Nicole's devices. What should she wear?"
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    AddRingMenu()
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    AddRingMenu()
EndFunction

; Returns True to close UD's device menu.
Bool Function proccesSpecialMenu(Int msgChoice)
    return Marriage && Marriage.OpenDeviceControls(msgChoice)
EndFunction

Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    return Marriage && Marriage.OpenDeviceControls(msgChoice)
EndFunction
