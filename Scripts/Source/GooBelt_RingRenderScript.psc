Scriptname GooBelt_RingRenderScript extends GooBelt_DeviceRenderScript
{Nicole's ring: a sealed, slotless device whose Special button opens the control menu of Nicole's devices once the player has had the "I really love the ring" talk.}

; The marriage quest, which holds the controls-unlocked flag and the control menu.
GooBelt_NicoleMarriageScript Property Marriage Auto

; The device menu's Special button is overridden here: _specialMenu/_specialMenuWH show the controls main menu (GooBelt_ControlsMainMsg) with
; Message.Show through the marriage script and run the controls loop from the pressed button, instead of UD showing UD_SpecialMenuInteraction through
; UDNative's message box. The button is shown by UDCDmain.currentDeviceMenu_allowSpecialMenu.

; UD resets the switches before the menu init hooks run, so the button is enabled here. Only the player's own ring offers it.
Function AddRingMenu()
    if !Marriage || GetWearer() != Game.GetPlayer() || !Marriage.AreControlsUnlocked()
        return
    endif
    ; UDCDmain.CheckAndDisableSpecialMenu clears allowSpecialMenu unless one of switch1-switch6 is set, so switch1 must be set too.
    UDCDmain.currentDeviceMenu_switch1 = True
    UDCDmain.currentDeviceMenu_allowSpecialMenu = True
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    AddRingMenu()
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    AddRingMenu()
EndFunction

; UD's _specialMenu shows UD_SpecialMenuInteraction through UDNative's message box. A ring locked before 0.3.139 keeps the retired MESG 0xA80 in
; that property in the save, and UDNative crashed on it, so the ring shows the controls menu itself with Message.Show instead.
; Returns True to close UD's device menu.
Bool Function _specialMenu()
    return !Marriage || Marriage.ShowDeviceControls()
EndFunction

Bool Function _specialMenuWH(Actor akSource)
    return !Marriage || Marriage.ShowDeviceControls()
EndFunction
