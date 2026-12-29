Scriptname GooBelt_ImplantRenderScript extends GooBelt_DeviceRenderScript
{A slotless, permanent Dwemer Implant; only the MCM Debug removal or an authorized script takes it off. Manual mode vibrates; Auto
relief forces a climax only when arousal is high; Auto shock punishes arousal and orgasm progress; Denial keeps the wearer
at the edge and prevents every orgasm. A worn chastity belt seals its controls; the current mode keeps running.}

import UD_Native

Message Property StrengthMenu Auto

; Mode 0 is off, 1 manual, 2 auto relief, 3 auto shock, 4 denial.
Int Property ModeOff = 0 AutoReadOnly
Int Property ModeManual = 1 AutoReadOnly
Int Property ModeAutoRelief = 2 AutoReadOnly
Int Property ModeAutoShock = 3 AutoReadOnly
Int Property ModeDenial = 4 AutoReadOnly

; Absolute MESG button indices (GooBelt.Records/Records/ImplantMenu.cs): keep this order.
Int Property MenuOff = 0 AutoReadOnly
Int Property MenuManual = 1 AutoReadOnly
Int Property MenuAutoRelief = 2 AutoReadOnly
Int Property MenuAutoShock = 3 AutoReadOnly
Int Property MenuDenial = 4 AutoReadOnly
Int Property MenuStrength = 5 AutoReadOnly

; The implant is permanent, so the Autonomous Master entry sits after Set strength and Back follows it.
Int Property MenuAutonomousIndex = 6 AutoReadOnly
Int Property MenuBackIndex = 7 AutoReadOnly

Int Property StrengthCount = 5 AutoReadOnly
Float Property ReliefThreshold = 50.0 AutoReadOnly
Float Property ReliefResume = 40.0 AutoReadOnly
Float Property ReliefCooldownSeconds = 30.0 AutoReadOnly
Float Property ShockThreshold = 30.0 AutoReadOnly
Float Property ShockOrgasmProgress = 0.30 AutoReadOnly
Float Property ShockVisibleSeconds = 3.0 AutoReadOnly
Float Property DenialEdgeProgress = 0.90 AutoReadOnly
Float Property DenialResumeProgress = 0.50 AutoReadOnly
Float Property DenialCooldownSeconds = 3.0 AutoReadOnly
Float Property ShockArousalDrop = 35.0 AutoReadOnly

; Multipliers matching UD's own vibrator base (UD_CustomVibratorBase_RenderScript), where the default rates are
; mappedStrength * 0.05 arousal and mappedStrength * 0.10 orgasm.
Float Property UD_ArousalMult = 1.0 Auto
Float Property UD_OrgasmMult = 1.0 Auto
; Deliberate tuning: the Dwemer Implant is stronger than a standard UD genital piercing at the same strength.
Float Property ImplantOrgasmBoost = 2.0 AutoReadOnly

Int _mode = 0
Int _strength = 3
Bool _shockBandNotified = False
Bool _configured = False
Int _vibSoundId = -1
Float _nextShockAt = 0.0
Float _lastRealTime = 0.0

; Auto relief.
Bool _reliefArmed = True
Bool _reliefActive = False
Float _reliefBlockedUntil = 0.0
Int _reliefOrgasmCount = 0

; Denial.
Bool _denied = False
Float _denyResumeAt = 0.0
Bool _preventOwned = False

String Function VibeKey()
    return "GooBelt.Implant.Vibe"
EndFunction

String Function ShockKey()
    return "GooBelt.Implant.Shock"
EndFunction

Function InitPost()
    parent.InitPost()
    UD_DeviceType = "Vibrator"
    UD_ActiveEffectName = "Implant"
    if !_configured
        _strength = GooBelt_Utils.ConfigInt("ImplantDefaultStrength", 3)
        _strength = iRange(_strength, 1, StrengthCount)
        _configured = True
    endif
EndFunction

Function InitPostPost()
    parent.InitPostPost()
    Actor loc_wearer = GetWearer()
    if !loc_wearer
        return
    endif
    if _mode == ModeManual
        ApplyVibe()
    elseif _mode == ModeAutoRelief && _reliefActive
        _reliefOrgasmCount = OrgasmSystem.GetOrgasmingCount(loc_wearer)
        StartRelief()
    elseif _mode == ModeDenial
        SetPreventOrgasm()
        if !_denied
            ApplyVibe()
        endif
    elseif _mode == ModeAutoShock
        SetPreventOrgasm()
    endif
    ; The three constant wellness abilities follow the worn device. Runtime lookups keep old implant instances working;
    ; the one-second ticker re-adds them if a dispel or a missed init removes them.
    GooBelt_Utils.EnsureDwemerImplantWellness(loc_wearer)
EndFunction

Event OnEquipped(Actor akActor)
    GooBelt_Utils.EnsureDwemerImplantWellness(akActor)
EndEvent

; The rendered armor can leave the actor without an unequip event we see (removal, transfer, a jail strip). Remove the
; abilities from the old wearer; a transfer's new actor gets them from its own init.
Event OnContainerChanged(ObjectReference akNewContainer, ObjectReference akOldContainer)
    parent.OnContainerChanged(akNewContainer, akOldContainer)
    Actor loc_old = akOldContainer as Actor
    Actor loc_new = akNewContainer as Actor
    if loc_old && loc_old != loc_new
        GooBelt_Utils.RemoveDwemerImplantWellness(loc_old)
    endif
EndEvent

Bool Function IsBeltWorn(Actor akActor)
    return akActor && libs && akActor.WornHasKeyword(libs.zad_DeviousBelt)
EndFunction

; The contract controller is looked up at runtime so no new property is needed on an existing implant instance.
GooBelt_AutonomousMasterScript Function AutonomousMaster()
    return GooBelt_Utils.AutonomousMaster()
EndFunction

Bool Function IsAutonomousActive()
    GooBelt_AutonomousMasterScript loc_ab = AutonomousMaster()
    return loc_ab && loc_ab.IsActive()
EndFunction

; The entry is always available when the Master exists, belt or not: it starts a contract (BeginContractFlow refuses with a
; notice when a foreign belt is worn) or opens the status and gear menu of an active one. A belt still seals the implant's
; own mode and strength buttons.
Bool Function ShowsAutonomousEntry(Actor akWearer)
    return AutonomousMaster() && akWearer
EndFunction

; The Autonomous Master owns the implant's vibration, shock and orgasm lock while its contract runs. These wrappers use the
; same keys and formulas as the implant's own modes, but the contract picks the strength; the normal mode buttons are
; hidden meanwhile.
Function AutonomousVibrate(Int aiStrength)
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !UDCDmain
        return
    endif
    RemoveVibe()
    Float loc_arousal = aiStrength * UDCDmain.UD_ArousalMultiplier * UD_ArousalMult
    Float loc_orgasm = aiStrength * UDCDmain.UD_VibrationMultiplier * UD_OrgasmMult * ImplantOrgasmBoost
    OrgasmSystem.AddOrgasmChange(loc_wearer, VibeKey(), 0, 0x200, loc_orgasm, 0.0, 1.0)
    OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, VibeKey(), 9, loc_arousal, 1)
    StartVibSoundForStrength(aiStrength)
EndFunction

Function AutonomousStopVibration()
    RemoveVibe()
EndFunction

Function AutonomousShock()
    ApplyShock()
EndFunction

Function AutonomousClearPreventOrgasm()
    ClearPreventOrgasm()
EndFunction

; The 1-5 menu strength on UD's own vibrator scale, so strength 3 matches a standard vibrating genital piercing.
Int Function MappedVibStrength()
    if _strength <= 1
        return 10
    elseif _strength == 2
        return 25
    elseif _strength == 3
        return 40
    elseif _strength == 4
        return 65
    endif
    return 85
EndFunction

; Display helpers (StrengthName, ModeName, ModeState): every returned literal starts with a space and the
; caller writes its label without a trailing space, so no literal can equal a script identifier. Papyrus
; interns strings case-insensitively across scripts (AGENTS.md).
String Function StrengthName()
    Int loc_strength = MappedVibStrength()
    if loc_strength >= 80
        return " Very strong"
    elseif loc_strength >= 60
        return " Strong"
    elseif loc_strength >= 40
        return " Vibrating"
    elseif loc_strength >= 20
        return " Weak"
    endif
    return " Very weak"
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

Function StartVibSoundForStrength(Int aiStrength)
    if !GooBelt_Utils.ConfigBool("ImplantSound", True)
        StopVibSound()
        return
    endif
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
        if loc_wearer == Game.GetPlayer()
            Sound.SetInstanceVolume(_vibSoundId, libs.Config.VolumeVibrator)
        else
            Sound.SetInstanceVolume(_vibSoundId, libs.Config.VolumeVibrator * 0.5)
        endif
    endif
EndFunction

Function StartVibSound()
    StartVibSoundForStrength(MappedVibStrength())
EndFunction

Function StopVibSound()
    if _vibSoundId != -1
        Sound.StopInstance(_vibSoundId)
        _vibSoundId = -1
    endif
EndFunction

; Manual and Denial: both arousal and orgasm rate at the selected strength.
Function ApplyVibe()
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !UDCDmain
        return
    endif
    RemoveVibe()

    Int loc_strength = MappedVibStrength()
    Float loc_arousal = loc_strength * UDCDmain.UD_ArousalMultiplier * UD_ArousalMult
    Float loc_orgasm = loc_strength * UDCDmain.UD_VibrationMultiplier * UD_OrgasmMult * ImplantOrgasmBoost

    OrgasmSystem.AddOrgasmChange(loc_wearer, VibeKey(), 0, 0x200, loc_orgasm, 0.0, 1.0)
    OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, VibeKey(), 9, loc_arousal, 1)
    StartVibSound()
EndFunction

; Auto relief: maximum strength, orgasm rate only, so it does not make the wearer more aroused.
Function StartRelief()
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !UDCDmain
        return
    endif
    RemoveVibe()

    Float loc_orgasm = 85.0 * UDCDmain.UD_VibrationMultiplier * UD_OrgasmMult * ImplantOrgasmBoost
    OrgasmSystem.AddOrgasmChange(loc_wearer, VibeKey(), 0, 0x200, loc_orgasm, 0.0, 1.0)
    _reliefActive = True
    _reliefOrgasmCount = OrgasmSystem.GetOrgasmingCount(loc_wearer)
    StartVibSoundForStrength(85)
    if loc_wearer == Game.GetPlayer()
        Debug.Notification("The implant surges to relieve you.")
    endif
EndFunction

Function StopRelief()
    _reliefActive = False
    RemoveVibe()
EndFunction

Function RemoveVibe()
    Actor loc_wearer = GetWearer()
    StopVibSound()
    if !loc_wearer
        return
    endif
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, VibeKey())
EndFunction

; The same ShockEffect the existing shock devices use. The timed negative-arousal change uses one fixed key (refreshed, never
; stacked) and no health damage; no per-update notification, unlike UD's ShockWearer. It lowers arousal and orgasm progress.
Function ApplyShock()
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !libs
        return
    endif
    libs.shockeffect.RemoteCast(loc_wearer, loc_wearer, loc_wearer)

    if !OrgasmSystem.HaveOrgasmChange(loc_wearer, ShockKey())
        ; 0x80000 is the 8 second duration and 0x04 makes it timed; no 0x20 (mMakeKey), so the key is reused.
        OrgasmSystem.AddOrgasmChange(loc_wearer, ShockKey(), 0x80004, 0x200, -2.0)
    else
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 1, -2.0, 1)
        OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 7, 0.0, 1)
    endif
    OrgasmSystem.UpdateOrgasmChangeVar(loc_wearer, ShockKey(), 9, -(ShockArousalDrop / 8.0), 1)
EndFunction

Function SetPreventOrgasm()
    Actor loc_wearer = GetWearer()
    if !loc_wearer
        return
    endif
    Int loc_flags = OrgasmSystem.GetOrgasmFlags(loc_wearer)
    if Math.LogicalAnd(loc_flags, 0x1) == 0
        OrgasmSystem.SetOrgasmFlags(loc_wearer, Math.LogicalOr(loc_flags, 0x1))
        _preventOwned = True
    endif
EndFunction

Function ClearPreventOrgasm()
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !_preventOwned
        _preventOwned = False
        return
    endif
    Int loc_flags = OrgasmSystem.GetOrgasmFlags(loc_wearer)
    OrgasmSystem.SetOrgasmFlags(loc_wearer, Math.LogicalAnd(loc_flags, Math.LogicalNot(0x1)))
    _preventOwned = False
EndFunction

; MCM safe word: stop every effect and switch Off, leaving the device worn even under a belt.
Function SafeStop()
    _mode = ModeOff
    StopVibeAndShock()
    Debug.Notification("The implant falls silent.")
EndFunction

Bool Function IsStopped()
    return _mode == ModeOff
EndFunction

Function StopVibeAndShock()
    Actor loc_wearer = GetWearer()
    RemoveVibe()
    ClearPreventOrgasm()
    _reliefActive = False
    _denied = False
    if !loc_wearer
        return
    endif
    OrgasmSystem.RemoveOrgasmChange(loc_wearer, ShockKey())
EndFunction

String Function ModeName()
    if _mode == ModeManual
        return " Manual"
    elseif _mode == ModeAutoRelief
        return " Auto relief"
    elseif _mode == ModeAutoShock
        return " Auto shock"
    elseif _mode == ModeDenial
        return " Denial"
    endif
    return " Off"
EndFunction

String Function ModeState()
    if _mode == ModeManual
        return " Vibrating"
    elseif _mode == ModeAutoRelief
        if _reliefActive
            return " Relieving at maximum"
        elseif _reliefArmed
            return " Armed: fires at arousal " + Round(GooBelt_Utils.ConfigFloat("ImplantReliefThreshold", ReliefThreshold))
        endif
        return " Cooling down"
    elseif _mode == ModeAutoShock
        return " Watching: arousal > " + Round(GooBelt_Utils.ConfigFloat("ImplantShockThreshold", ShockThreshold)) \
            + " or progress > " + Round(GooBelt_Utils.ConfigFloat("ImplantShockOrgasmProgress", ShockOrgasmProgress) * 100.0) + "%"
    elseif _mode == ModeDenial
        if _denied
            return " Denied; orgasm prevented; resumes below " \
                + Round(GooBelt_Utils.ConfigFloat("ImplantDenialResumeProgress", DenialResumeProgress) * 100.0) + "%"
        endif
        return " Vibrating; orgasm prevented"
    endif
    return " Inactive"
EndFunction

String Function _GetSpecialActionsMenuText()
    Actor loc_wearer = GetWearer()
    String loc_res = ""
    loc_res += UDMTF.Header("Dwemer Implant", UDMTF.FontSize + 4)
    loc_res += UDMTF.FontBegin(aiFontSize = UDMTF.FontSize, asColor = UDMTF.TextColorDefault)
    loc_res += UDMTF.ParagraphBegin(asAlign = "center")
    loc_res += UDMTF.LineGap()
    if IsAutonomousActive()
        GooBelt_AutonomousMasterScript loc_ab = AutonomousMaster()
        if loc_ab
            String loc_short = loc_ab.ShortStatus()
            if loc_short != ""
                loc_res += UDMTF.Text(loc_short)
                loc_res += UDMTF.LineBreak()
                loc_res += UDMTF.LineGap()
            endif
        endif
    endif
    loc_res += UDMTF.Text("Mode:" + ModeName())
    loc_res += UDMTF.LineBreak()
    loc_res += UDMTF.Text("State:" + ModeState())
    loc_res += UDMTF.LineBreak()
    loc_res += UDMTF.Text("Strength:" + StrengthName())
    if loc_wearer
        loc_res += UDMTF.LineBreak()
        loc_res += UDMTF.Text("Arousal: " + Round(WornArousal(loc_wearer)) \
            + "   Orgasm progress: " + Round(OrgasmSystem.GetOrgasmProgress(loc_wearer, 1) * 100.0) + "%")
    endif
    if IsBeltWorn(loc_wearer)
        loc_res += UDMTF.LineBreak()
        loc_res += UDMTF.Text("Sealed by belt", asColor = "#FF4444")
    endif
    loc_res += UDMTF.ParagraphEnd()
    loc_res += UDMTF.FontEnd()
    return loc_res
EndFunction

; True once the button has been handled; the unconditional buttons still resolve by absolute index.
Bool Function ProcessImplantChoice(Int msgChoice)
    Actor loc_wearer = GetWearer()
    if loc_wearer != Game.GetPlayer()
        return False
    endif
    if IsBeltWorn(loc_wearer)
        if msgChoice == MenuAutonomousIndex
            if OpenAutonomous()
                return True
            endif
            return RunSpecialMenuLoop()
        endif
        return False
    endif

    if msgChoice == MenuAutonomousIndex
        if OpenAutonomous()
            return True
        endif
        return RunSpecialMenuLoop()
    elseif msgChoice == MenuBackIndex
        return False
    elseif IsAutonomousActive()
        ; The Master owns the implant and picks its strength while the contract runs; no mode or strength entry applies.
        return False
    elseif msgChoice == MenuOff
        _mode = ModeOff
        StopVibeAndShock()
        Debug.Notification("The implant falls silent.")
    elseif msgChoice == MenuManual
        _mode = ModeManual
        StopVibeAndShock()
        ApplyVibe()
        Debug.Notification("The implant hums to life.")
    elseif msgChoice == MenuAutoRelief
        ; The cooldown and armed state are deliberately preserved: re-selecting the mode must not bypass them.
        _mode = ModeAutoRelief
        StopVibeAndShock()
        Debug.Notification("The implant will relieve your arousal above " + Round(GooBelt_Utils.ConfigFloat("ImplantReliefThreshold", ReliefThreshold)) + ".")
    elseif msgChoice == MenuAutoShock
        _mode = ModeAutoShock
        StopVibeAndShock()
        SetPreventOrgasm()
        _shockBandNotified = False
        _nextShockAt = 0.0
        Debug.Notification("The implant waits to shock your arousal down.")
    elseif msgChoice == MenuDenial
        _mode = ModeDenial
        StopVibeAndShock()
        _denied = False
        _denyResumeAt = 0.0
        SetPreventOrgasm()
        ApplyVibe()
        Debug.Notification("The implant holds you at the edge; orgasm is prevented.")
    elseif msgChoice == MenuStrength
        if StrengthMenu
            Int loc_pick = StrengthMenu.Show()
            if loc_pick >= 0 && loc_pick < StrengthCount
                _strength = loc_pick + 1
                if _mode == ModeManual || _mode == ModeDenial
                    ApplyVibe()
                endif
                Debug.Notification("The implant's vibration level is now" + StrengthName() + ".")
            endif
        endif
    else
        return False
    endif

    return True
EndFunction

Bool Function OpenAutonomous()
    GooBelt_AutonomousMasterScript loc_ab = AutonomousMaster()
    if !loc_ab
        Debug.Notification("The Autonomous Master is not ready.")
    elseif loc_ab.IsActive()
        return loc_ab.OpenStatus()
    else
        loc_ab.BeginContractFlow()
    endif
    return True
EndFunction

; The active-contract status offers Manage gear. Back from that status returns to this Special menu, not the main UD menu.
Bool Function RunSpecialMenuLoop()
    while True
        String loc_text = _GetSpecialActionsMenuText()
        Int loc_choice = UDMain.UDMMM.ShowMessageBoxMenu(UD_SpecialMenuInteraction, UDMain.UDMMM.NoValues, \
            loc_text, UDMain.UDMMM.NoButtons, UDMTF.HasHtmlMarkup(), False)
        if loc_choice == MenuBackIndex
            return False
        endif
        if loc_choice == MenuAutonomousIndex
            if OpenAutonomous()
                return True
            endif
        elseif ProcessImplantChoice(loc_choice)
            return True
        endif
    endwhile
EndFunction

Bool Function proccesSpecialMenu(Int msgChoice)
    Actor loc_wearer = GetWearer()
    if loc_wearer == Game.GetPlayer()
        return ProcessImplantChoice(msgChoice)
    endif
    return parent.proccesSpecialMenu(msgChoice)
EndFunction

Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    Actor loc_wearer = GetWearer()
    if loc_wearer == Game.GetPlayer()
        return ProcessImplantChoice(msgChoice)
    endif
    return parent.proccesSpecialMenuWH(akSource, msgChoice)
EndFunction

Function UpdateImplantMenu()
    Actor loc_wearer = GetWearer()
    if loc_wearer != Game.GetPlayer()
        return
    endif

    Bool loc_belt = IsBeltWorn(loc_wearer)
    Bool loc_abEntry = ShowsAutonomousEntry(loc_wearer)
    Bool loc_abActive = IsAutonomousActive()

    if loc_belt
        UDCDmain.currentDeviceMenu_switch1 = False
        UDCDmain.currentDeviceMenu_switch2 = False
        UDCDmain.currentDeviceMenu_switch3 = False
        UDCDmain.currentDeviceMenu_switch4 = False
        UDCDmain.currentDeviceMenu_switch5 = False
        UDCDmain.currentDeviceMenu_switch6 = loc_abEntry
        UDCDmain.currentDeviceMenu_allowSpecialMenu = loc_abEntry
        UDCDmain.currentDeviceMenu_allowLockMenu = False
        UDCDmain.currentDeviceMenu_allowkey = False
        UDCDmain.currentDeviceMenu_allowlockpick = False
        UDCDmain.currentDeviceMenu_allowlockrepair = False
        UDCDmain.currentDeviceMenu_allowstruggling = False
        UDCDmain.currentDeviceMenu_allowUselessStruggling = False
        UDCDmain.currentDeviceMenu_allowcutting = False
        UDCDmain.currentDeviceMenu_allowEscape = False
        return
    endif

    ; During a contract the Master owns the modes and the strength; only the Autonomous Master entry and Back stay.
    UDCDmain.currentDeviceMenu_switch1 = !loc_abActive && _mode != ModeOff
    UDCDmain.currentDeviceMenu_switch2 = !loc_abActive && _mode != ModeManual
    UDCDmain.currentDeviceMenu_switch3 = !loc_abActive && _mode != ModeAutoRelief
    UDCDmain.currentDeviceMenu_switch4 = !loc_abActive && _mode != ModeAutoShock
    UDCDmain.currentDeviceMenu_switch5 = !loc_abActive && _mode != ModeDenial
    UDCDmain.currentDeviceMenu_switch6 = loc_abEntry
    UDCDmain.currentDeviceMenu_allowSpecialMenu = True
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    UpdateImplantMenu()
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    UpdateImplantMenu()
EndFunction

Function onRemoveDevicePost(Actor akActor)
    StopVibeAndShock()
    parent.onRemoveDevicePost(akActor)
EndFunction

Function OnUpdatePost(Float timePassed)
    parent.OnUpdatePost(timePassed)

    Actor loc_wearer = GetWearer()
    if !loc_wearer || !libs
        return
    endif

    FastTick()
EndFunction

; UD's OrgasmSystem caches its arousal and only refreshes it when UD itself pushes a change. OSL/SLA and other mods
; move the live value without going through UD, so the shock and relief thresholds must read the framework's arousal.
Float Function WornArousal(Actor akActor)
    if !akActor
        return 0.0
    endif
    if !OrgasmSystem.UseArousalFallback() && libs && libs.aroused
        Float loc_arousal = libs.aroused.GetActorArousal(akActor) as Float
        if loc_arousal >= 0.0
            return loc_arousal
        endif
    endif
    return OrgasmSystem.GetOrgasmVariable(akActor, 8)
EndFunction

; Runs from UD's device update and from the one-second ticker alias, so the 3 s shock and denial timers are real even
; though UD's default device update is 5 s. The Autonomous Master is driven by the ticker alias alone; this function must
; not call its Tick(), or the contract's Pet fit and completion waits can be re-entered.
Function FastTick()
    Actor loc_wearer = GetWearer()
    if !loc_wearer || !libs
        return
    endif
    GooBelt_Utils.EnsureDwemerImplantWellness(loc_wearer)

    Float loc_now = Utility.GetCurrentRealTime()
    if loc_now < _lastRealTime
        ResetAfterLoad(loc_now)
    endif
    _lastRealTime = loc_now

    if _mode == ModeOff
        return
    endif
    if UDCDmain && UDCDmain.actorInMinigame(loc_wearer)
        return
    endif

    Float loc_arousal = WornArousal(loc_wearer)
    Float loc_progress = OrgasmSystem.GetOrgasmProgress(loc_wearer, 1)

    if _mode == ModeManual
        StartVibSound()
    elseif _mode == ModeAutoRelief
        UpdateAutoRelief(loc_wearer, loc_arousal, loc_now)
    elseif _mode == ModeAutoShock
        SetPreventOrgasm()
        Float loc_threshold = GooBelt_Utils.ConfigFloat("ImplantShockThreshold", ShockThreshold)
        Float loc_progressThreshold = GooBelt_Utils.ConfigFloat("ImplantShockOrgasmProgress", ShockOrgasmProgress)
        Float loc_interval = GooBelt_Utils.ConfigFloat("ImplantShockVisibleSeconds", ShockVisibleSeconds)
        if loc_arousal > loc_threshold || loc_progress > loc_progressThreshold
            if loc_now >= _nextShockAt
                ApplyShock()
                _nextShockAt = loc_now + loc_interval
            endif
            if !_shockBandNotified
                Debug.Notification("The implant jolts you, forcing your arousal down.")
                _shockBandNotified = True
            endif
        else
            _shockBandNotified = False
            _nextShockAt = 0.0
        endif
    elseif _mode == ModeDenial
        UpdateDenial(loc_wearer, loc_progress, loc_now)
    endif
EndFunction

; Real time restarts at zero in a new game process. Saved deadlines and the saved sound instance would otherwise stay
; in the future / stale, leaving Auto relief, Auto shock or Denial stuck and the vibration silent.
Function ResetAfterLoad(Float afNow)
    _nextShockAt = 0.0
    _reliefBlockedUntil = 0.0
    _denyResumeAt = 0.0
    _vibSoundId = -1
    Actor loc_wearer = GetWearer()
    if !loc_wearer
        return
    endif
    _reliefOrgasmCount = OrgasmSystem.GetOrgasmingCount(loc_wearer)
    if _mode == ModeManual
        ApplyVibe()
    elseif _mode == ModeAutoRelief && _reliefActive
        StartRelief()
    elseif _mode == ModeDenial
        SetPreventOrgasm()
        if !_denied
            ApplyVibe()
        endif
    elseif _mode == ModeAutoShock
        SetPreventOrgasm()
    endif
EndFunction

Function UpdateAutoRelief(Actor akWearer, Float afArousal, Float afNow)
    Float loc_threshold = GooBelt_Utils.ConfigFloat("ImplantReliefThreshold", ReliefThreshold)
    Float loc_resume = GooBelt_Utils.ConfigFloat("ImplantReliefResume", ReliefResume)
    Float loc_cooldown = GooBelt_Utils.ConfigFloat("ImplantReliefCooldownSeconds", ReliefCooldownSeconds)
    if _reliefActive
        if OrgasmSystem.IsOrgasming(akWearer) || OrgasmSystem.GetOrgasmingCount(akWearer) > _reliefOrgasmCount
            StopRelief()
            _reliefArmed = False
            _reliefBlockedUntil = afNow + loc_cooldown
            if akWearer == Game.GetPlayer()
                Debug.Notification("The implant releases you.")
            endif
            return
        endif
        StartVibSoundForStrength(85)
        return
    endif

    if !_reliefArmed
        if afArousal < loc_resume && afNow >= _reliefBlockedUntil
            _reliefArmed = True
        endif
        return
    endif

    if afArousal > loc_threshold && afNow >= _reliefBlockedUntil && !OrgasmSystem.IsOrgasming(akWearer)
        StartRelief()
    endif
EndFunction

Function UpdateDenial(Actor akWearer, Float afProgress, Float afNow)
    SetPreventOrgasm()
    Float loc_edge = GooBelt_Utils.ConfigFloat("ImplantDenialEdgeProgress", DenialEdgeProgress)
    Float loc_resume = GooBelt_Utils.ConfigFloat("ImplantDenialResumeProgress", DenialResumeProgress)
    Float loc_cooldown = GooBelt_Utils.ConfigFloat("ImplantDenialCooldownSeconds", DenialCooldownSeconds)

    if _denied
        if afProgress < loc_resume && afNow >= _denyResumeAt
            _denied = False
            OrgasmSystem.RemoveOrgasmChange(akWearer, ShockKey())
            ApplyVibe()
        endif
        return
    endif

    if afProgress >= loc_edge
        _denied = True
        _denyResumeAt = afNow + loc_cooldown
        RemoveVibe()
        ApplyShock()
    else
        StartVibSound()
    endif
EndFunction
