Scriptname GooBelt_AbadonBeltRenderScript extends GooBelt_DeviceRenderScript
{The Abadon Master's optional belt: a real DD belt with built-in invisible plugs. The contract calls its plug
 functions; the belt itself never runs vibration, inflation or modifiers autonomously.}

String Function VagKey() Global
    return "GooBelt.Abadon.InflateVag"
EndFunction

String Function AnalKey() Global
    return "GooBelt.Abadon.InflateAnal"
EndFunction

String Function MoveKey() Global
    return "GooBelt.Abadon.InflateMov"
EndFunction

String Function ShockKey() Global
    return "GooBelt.Abadon.BeltShock"
EndFunction

Function InitPostPost()
    parent.InitPostPost()
    Actor loc_wearer = GetWearer()
    if loc_wearer && loc_wearer == Game.GetPlayer()
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vaginal", True)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal", True)
    endif
EndFunction

; The contract chooses the strength. UD's own widget slots and colors are used, so no custom UI is needed.
Function SetPlugVibration(Int aiStrength)
    Actor loc_wearer = GetWearer()
    if !loc_wearer || loc_wearer != Game.GetPlayer()
        return
    endif
    if aiStrength < 0
        aiStrength = 0
    elseif aiStrength > 100
        aiStrength = 100
    endif
    UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vaginal", True)
    UDmain.UDWC.StatusEffect_SetMagnitude("dd-plug-vaginal", aiStrength)
    UDmain.UDWC.StatusEffect_SetBlink("dd-plug-vaginal", aiStrength > 0)
    UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal", True)
    UDmain.UDWC.StatusEffect_SetMagnitude("dd-plug-anal", aiStrength)
    UDmain.UDWC.StatusEffect_SetBlink("dd-plug-anal", aiStrength > 0)
EndFunction

; UD's inflatable-plug model: level 0-5, movement-rate change plus the timed vaginal or anal change, the DD globals and
; the DD inflation event. Fixed keys keep repeated calls from stacking.
Function SetPlugInflation(Int aiLevel)
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !libs || loc_wearer != Game.GetPlayer()
        return
    endif
    if aiLevel < 0
        aiLevel = 0
    elseif aiLevel > 5
        aiLevel = 5
    endif
    UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vag-inflation", aiLevel > 0)
    UDmain.UDWC.StatusEffect_SetMagnitude("dd-plug-vag-inflation", aiLevel * 20)
    UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal-inflation", aiLevel > 0)
    UDmain.UDWC.StatusEffect_SetMagnitude("dd-plug-anal-inflation", aiLevel * 20)

    OrgasmSystem.RemoveOrgasmChange(loc_wearer, MoveKey())
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, VagKey())
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, AnalKey())
    if aiLevel > 0
        OrgasmSystem.AddOrgasmChange(loc_wearer, MoveKey(), 0, 0x200, 0.0, 0.0, 0.0)
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, MoveKey(), 1, 0.25 * aiLevel, 2)
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, MoveKey(), 9, 0.25 * aiLevel, 2)
        OrgasmSystem.AddOrgasmChange(loc_wearer, VagKey(), 0x6000C, 0x0003, 13.5 * aiLevel, 0.0, 0.5)
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, VagKey(), 9, 6.0 * aiLevel, 1)
        OrgasmSystem.AddOrgasmChange(loc_wearer, AnalKey(), 0x6000C, 0x0180, 7.5 * aiLevel, 0.0, 0.5)
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, AnalKey(), 9, 3.0 * aiLevel, 1)
    endif

    libs.zadInflatablePlugStateVaginal.SetValueInt(aiLevel)
    libs.zadInflatablePlugStateAnal.SetValueInt(aiLevel)
    libs.LastInflationAdjustmentVaginal = Utility.GetCurrentGameTime()
    libs.SendInflationEvent(loc_wearer, True, True, aiLevel)
EndFunction

Function PlugShock()
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !libs
        return
    endif
    libs.shockeffect.RemoteCast(loc_wearer, loc_wearer, loc_wearer)
    if !OrgasmSystem.HaveOrgasmChange(loc_wearer, ShockKey())
        OrgasmSystem.AddOrgasmChange(loc_wearer, ShockKey(), 0x80004, 0x200, -2.0)
    endif
    OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 9, -(35.0 / 8.0), 1)
EndFunction

Function StopPlugEffects()
    Actor loc_wearer = GetWearer()
    if !loc_wearer
        return
    endif
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, MoveKey())
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, VagKey())
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, AnalKey())
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, ShockKey())
    if loc_wearer == Game.GetPlayer()
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vaginal", False)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal", False)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vag-inflation", False)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal-inflation", False)
        UDmain.UDWC.StatusEffect_SetBlink("dd-plug-vaginal", False)
        UDmain.UDWC.StatusEffect_SetBlink("dd-plug-anal", False)
        if libs
            libs.zadInflatablePlugStateVaginal.SetValueInt(0)
            libs.zadInflatablePlugStateAnal.SetValueInt(0)
            libs.SendInflationEvent(loc_wearer, True, True, 0)
        endif
    endif
EndFunction

Function onRemoveDevicePost(Actor akActor)
    StopPlugEffects()
    parent.onRemoveDevicePost(akActor)
EndFunction
