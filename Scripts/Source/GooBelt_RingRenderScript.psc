Scriptname GooBelt_RingRenderScript extends GooBelt_DeviceRenderScript
{Nicole's ring: a sealed, slotless device whose Special menu opens the control menu of Nicole's devices once the player has had the "I really love the ring" talk.}

; The marriage quest, which holds the controls-unlocked flag and the control menu.
GooBelt_NicoleMarriageScript Property Marriage Auto

; Button index of the Special menu (GooBelt_RingSpecialMsg). Message.Show returns the absolute index, hidden buttons included, so this
; follows the MESG button order. The button is shown by UDCDmain.currentDeviceMenu_switch1 (its MESG condition).
Int Property MenuNicolesDevices = 0 AutoReadOnly

; UD resets the switches before the menu init hooks run, so the button is enabled here. Only the player's own ring offers it.
Function AddRingMenu()
    if !Marriage || GetWearer() != Game.GetPlayer() || !Marriage.AreControlsUnlocked()
        return
    endif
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

; Returns True to close UD's device menu.
Bool Function proccesSpecialMenu(Int msgChoice)
    if msgChoice == MenuNicolesDevices
        return Marriage && Marriage.OpenDeviceControls()
    endif
    return parent.proccesSpecialMenu(msgChoice)
EndFunction

Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    if msgChoice == MenuNicolesDevices
        return Marriage && Marriage.OpenDeviceControls()
    endif
    return parent.proccesSpecialMenuWH(akSource, msgChoice)
EndFunction
