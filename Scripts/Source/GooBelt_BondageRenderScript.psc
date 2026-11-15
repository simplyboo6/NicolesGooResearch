Scriptname GooBelt_BondageRenderScript extends GooBelt_DeviceRenderScript
; The arm restraints of bondage mode: the Soul-Goo armbinder, boxbinder, butterfly binder and the invisible binding the
; goo uses while the Warded arm cuffs are worn. They are real UD devices, so UD's menu and heavy bondage lookups find
; them (UD_CustomDevice_NPCSlot.getHeavyBondageDevice). All four share this script; the record's BondageType and
; DisplayName tell them apart. Their one Special menu button releases the arms for an hour (GooBelt_BondageMonitorScript
; binds them again), and is allowed during a Warded lockout.

; The device type UD reports: Armbinder, Boxbinder, Butterfly binder or Binding. An explicit property rather than a
; keyword test, so a record cannot be misread when keywords are shared between the kinds.
String Property BondageType = "Armbinder" Auto
; Set only on the nameless binding: UD's menus and messages read the device name from the inventory item, which is
; empty there.
String Property DisplayName = "" Auto

; Button index of GooBelt_BondageSpecialMsg. Shown by UDCDmain.currentDeviceMenu_switch1.
Int Property MenuRestraintRelease = 0 AutoReadOnly

Function InitPost()
    parent.InitPost()
    UD_DeviceType = BondageType
    ; UD's own hand restraints refresh the player controls here (UD_CustomHeavyBondage_RenderScript.InitPost).
    UD_Native.ForceUpdateControls()
EndFunction

; Like UD's hand restraints, so the restraint is the device UD opens first.
Int Function GetAiPriority()
    return parent.GetAiPriority() + 50
EndFunction

String Function getDeviceName()
    if DisplayName != ""
        return DisplayName
    endif
    return parent.getDeviceName()
EndFunction

Function SetReleaseSwitch()
    if GetWearer() != Game.GetPlayer() || !GooBelt_Utils.IsBondageActive(GetWearer())
        return
    endif
    UDCDmain.currentDeviceMenu_switch1 = True
    UDCDmain.currentDeviceMenu_allowSpecialMenu = True
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    SetReleaseSwitch()
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    SetReleaseSwitch()
EndFunction

; Releasing takes the restraint off on the monitor's next tick, not here: this runs inside the restraint's own menu.
; True
; closes the menu.
Bool Function ReleaseArms()
    GooBelt_BondageMonitorScript loc_monitor = GooBelt_Utils.BondageMonitor()
    if !loc_monitor || GetWearer() != Game.GetPlayer()
        return False
    endif
    loc_monitor.ReleaseArmsManually()
    return True
EndFunction

Bool Function proccesSpecialMenu(Int msgChoice)
    if msgChoice == MenuRestraintRelease
        return ReleaseArms()
    endif
    return parent.proccesSpecialMenu(msgChoice)
EndFunction

; A companion helping the wearer may release the arms too.
Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    if msgChoice == MenuRestraintRelease
        return ReleaseArms()
    endif
    return parent.proccesSpecialMenuWH(akSource, msgChoice)
EndFunction
