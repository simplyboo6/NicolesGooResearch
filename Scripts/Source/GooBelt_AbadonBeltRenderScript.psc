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

String Function VibeKey() Global
    return "GooBelt.Abadon.BeltVibe"
EndFunction

Int _vibSoundId = -1

Function InitPostPost()
    parent.InitPostPost()
    Actor loc_wearer = GetWearer()
    if loc_wearer && loc_wearer == Game.GetPlayer()
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vaginal", True)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal", True)
    endif
EndFunction

; The contract chooses the strength. The belt applies UD's rate formulas and DD's matching vibration sound, then
; shows the same strength in UD's own widget slots/colors.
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

    OrgasmSystem.RemoveOrgasmChange(loc_wearer, VibeKey())
    if aiStrength <= 0
        StopVibSound()
        return
    endif
    Float loc_arousal = aiStrength * UDCDmain.UD_ArousalMultiplier
    Float loc_orgasm = aiStrength * UDCDmain.UD_VibrationMultiplier
    OrgasmSystem.AddOrgasmChange(loc_wearer, VibeKey(), 0, 0x200, loc_orgasm, 0.0, 1.0)
    OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, VibeKey(), 9, loc_arousal, 1)
    StartVibSound(aiStrength)
EndFunction

Sound Function VibrationSoundForStrength(Int aiStrength)
    if !libs
        return None
    endif
    if aiStrength >= 80
        return libs.VibrateVeryStrongSound
    elseif aiStrength >= 60
        return libs.VibrateStrongSound
    elseif aiStrength >= 40
        return libs.VibrateStandardSound
    elseif aiStrength >= 20
        return libs.VibrateWeakSound
    endif
    return libs.VibrateVeryWeakSound
EndFunction

; Keep one continuous sound while the belt is teasing; only restart it when it has been stopped.
Function StartVibSound(Int aiStrength)
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !libs || !loc_wearer.Is3DLoaded() || _vibSoundId != -1
        return
    endif
    Sound loc_sound = VibrationSoundForStrength(aiStrength)
    if !loc_sound
        return
    endif
    _vibSoundId = loc_sound.Play(loc_wearer)
    if _vibSoundId != -1
        Sound.SetInstanceVolume(_vibSoundId, libs.Config.VolumeVibrator)
    endif
EndFunction

Function StopVibSound()
    if _vibSoundId != -1
        Sound.StopInstance(_vibSoundId)
        _vibSoundId = -1
    endif
EndFunction

Function StopPlugVibration()
    Actor loc_wearer = GetWearer()
    if !loc_wearer
        return
    endif
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, VibeKey())
    StopVibSound()
    if loc_wearer == Game.GetPlayer()
        UDmain.UDWC.StatusEffect_SetMagnitude("dd-plug-vaginal", 0)
        UDmain.UDWC.StatusEffect_SetMagnitude("dd-plug-anal", 0)
        UDmain.UDWC.StatusEffect_SetBlink("dd-plug-vaginal", False)
        UDmain.UDWC.StatusEffect_SetBlink("dd-plug-anal", False)
    endif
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
    else
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 1, -2.0, 1)
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 7, 0.0, 1)
    endif
    OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 9, -(35.0 / 8.0), 1)
EndFunction

; Stops only the ongoing vibration/inflation. A discipline shock has its own timed key and is left alone.
Function StopPlugVibrationAndInflation()
    Actor loc_wearer = GetWearer()
    if !loc_wearer
        return
    endif
    StopPlugVibration()
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, MoveKey())
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, VagKey())
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, AnalKey())
    if loc_wearer == Game.GetPlayer()
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vag-inflation", False)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal-inflation", False)
        if libs
            libs.zadInflatablePlugStateVaginal.SetValueInt(0)
            libs.zadInflatablePlugStateAnal.SetValueInt(0)
            libs.SendInflationEvent(loc_wearer, True, True, 0)
        endif
    endif
EndFunction

Function StopPlugEffects()
    Actor loc_wearer = GetWearer()
    if !loc_wearer
        return
    endif
    StopPlugVibrationAndInflation()
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, ShockKey())
    if loc_wearer == Game.GetPlayer()
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vaginal", False)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal", False)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-vag-inflation", False)
        UDmain.UDWC.StatusEffect_SetVisible("dd-plug-anal-inflation", False)
        UDmain.UDWC.StatusEffect_SetBlink("dd-plug-vaginal", False)
        UDmain.UDWC.StatusEffect_SetBlink("dd-plug-anal", False)
    endif
EndFunction

Function onRemoveDevicePost(Actor akActor)
    StopPlugEffects()
    parent.onRemoveDevicePost(akActor)
EndFunction
