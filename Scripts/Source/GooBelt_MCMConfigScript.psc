Scriptname GooBelt_MCMConfigScript extends SKI_ConfigBase
{MCM for Nicole's Goo Research: implant tuning, quest wait/threshold tunables, and debug install/stop/ring actions. Settings are
 per save in StorageUtil on the player. Defaults preserve the mod's documented behavior.}

GlobalVariable Property EvolutionThresholdOverride Auto
GlobalVariable Property PureGooThresholdOverride Auto
GooBelt_InitScript Property InitQuest Auto
Armor Property ImplantRendered Auto
GooBelt_NicoleMarriageScript Property Marriage Auto
Message Property ConfirmRemoveRing Auto
Message Property ConfirmInstallRing Auto

Int _oidDefaultStrength
Int _oidSound
Int _oidReliefThreshold
Int _oidReliefResume
Int _oidReliefCooldown
Int _oidShockThreshold
Int _oidShockProgress
Int _oidShockInterval
Int _oidDenialEdge
Int _oidDenialResume
Int _oidDenialCooldown
Int _oidLockoutMin
Int _oidLockoutMax
Int _oidLockoutCap
Int _oidNicoleReturn
Int _oidResearchDays
Int _oidEvolutionOverride
Int _oidEvolutionValue
Int _oidPureOverride
Int _oidPureValue
Int _oidDebugInstall
Int _oidDebugStop
Int _oidDebugRemoveRing
Int _oidDebugInstallRing
Int _oidDebugRemoveImplant
Int _oidAbadonRemoveBelt
Int _oidAbadonRemoveBra
Int _oidAbadonRemoveCollar
Int _oidAbadonRemoveArmCuffs
Int _oidAbadonRemoveLegCuffs
Int _oidAbadonRemoveGenital
Int _oidAbadonRemoveNipples
Int _oidAbadonRemovePlugVaginal
Int _oidAbadonRemovePlugAnal
Int _oidAbadonLinger
Int _oidAbadonStatus
Int _oidAbadonRelease
Int _oidAbadonEnd
Int _oidAbadonComplete

Event OnConfigInit()
    ModName = "Nicole's Goo Research"
    InitPages()
    CurrentVersion = GetVersion()
EndEvent

; SkyUI only runs OnConfigInit once and persists the page list in the save. A save made before the Abadon Master page
; needs the version bump to rebuild Pages.
Int Function GetVersion()
    return 1
EndFunction

Event OnVersionUpdate(Int a_version)
    if a_version > CurrentVersion
        InitPages()
        CurrentVersion = a_version
        ForcePageReset()
    endif
EndEvent

Function InitPages()
    Pages = new String[4]
    Pages[0] = "Implant"
    Pages[1] = "Abadon Master"
    Pages[2] = "Quests"
    Pages[3] = "Debug"
EndFunction

Event OnPageReset(String a_page)
    SetCursorFillMode(TOP_TO_BOTTOM)
    SetCursorPosition(0)

    if a_page == "Implant"
        AddHeaderOption("Vibration")
        _oidDefaultStrength = AddMenuOption("Default strength", StrengthLabel(GooBelt_Utils.ConfigInt("ImplantDefaultStrength", 3)))
        _oidSound = AddToggleOption("Vibration sound", GooBelt_Utils.ConfigBool("ImplantSound", True))

        AddHeaderOption("Auto relief")
        _oidReliefThreshold = AddSliderOption("Arousal threshold", GooBelt_Utils.ConfigFloat("ImplantReliefThreshold", 50.0), "{0}")
        _oidReliefResume = AddSliderOption("Resume below", GooBelt_Utils.ConfigFloat("ImplantReliefResume", 40.0), "{0}")
        _oidReliefCooldown = AddSliderOption("Cooldown", GooBelt_Utils.ConfigFloat("ImplantReliefCooldownSeconds", 30.0), "{0} s")

        AddHeaderOption("Auto shock")
        _oidShockThreshold = AddSliderOption("Arousal threshold", GooBelt_Utils.ConfigFloat("ImplantShockThreshold", 30.0), "{0}")
        _oidShockProgress = AddSliderOption("Orgasm progress", GooBelt_Utils.ConfigFloat("ImplantShockOrgasmProgress", 0.30) * 100.0, "{0}%")
        _oidShockInterval = AddSliderOption("Visible shock interval", GooBelt_Utils.ConfigFloat("ImplantShockVisibleSeconds", 3.0), "{0} s")

        AddHeaderOption("Denial")
        _oidDenialEdge = AddSliderOption("Edge progress", GooBelt_Utils.ConfigFloat("ImplantDenialEdgeProgress", 0.90) * 100.0, "{0}%")
        _oidDenialResume = AddSliderOption("Resume below", GooBelt_Utils.ConfigFloat("ImplantDenialResumeProgress", 0.50) * 100.0, "{0}%")
        _oidDenialCooldown = AddSliderOption("Cooldown", GooBelt_Utils.ConfigFloat("ImplantDenialCooldownSeconds", 3.0), "{0} s")
    elseif a_page == "Abadon Master"
        GooBelt_AbadonMasterScript loc_ab = Abadon()
        AddHeaderOption("Pet")
        _oidAbadonLinger = AddSliderOption("Pet failure linger", GooBelt_Utils.ConfigFloat("AbadonPetLingerMinutes", 3.0), "{0} min")
        AddHeaderOption("Contract")
        _oidAbadonStatus = AddTextOption("Status", "View")
        _oidAbadonRelease = -1
        _oidAbadonRemoveBelt = -1
        if loc_ab && loc_ab.CanShowEarlyReleaseEntry()
            _oidAbadonRelease = AddTextOption("Release contract (early)", "Release")
        endif
        AddHeaderOption("Debug")
        _oidAbadonEnd = -1
        _oidAbadonComplete = -1
        if loc_ab && loc_ab.IsActive()
            _oidAbadonEnd = AddTextOption("End contract (debug)", "End")
            _oidAbadonComplete = AddTextOption("Complete contract (debug)", "Complete")
        endif
    elseif a_page == "Quests"
        AddHeaderOption("Warded lockout")
        _oidLockoutMin = AddSliderOption("Min days per device", GooBelt_Utils.ConfigFloat("WardedLockoutMinDays", 1.0), "{0} d")
        _oidLockoutMax = AddSliderOption("Max days per device", GooBelt_Utils.ConfigFloat("WardedLockoutMaxDays", 3.5), "{0} d")
        _oidLockoutCap = AddSliderOption("Total cap", GooBelt_Utils.ConfigFloat("WardedLockoutCapDays", 30.0), "{0} d")

        AddHeaderOption("Nicole waits")
        _oidNicoleReturn = AddSliderOption("Goo Protection return", GooBelt_Utils.NicoleReturnDays(), "{0} d")
        _oidResearchDays = AddSliderOption("Pure Goo Suit research", GooBelt_Utils.PureGooResearchDays(), "{0} d")

        AddHeaderOption("Goo Evolution threshold")
        if GooBelt_Utils.ConfigBool("McmEvolutionOverride", False) \
            && EvolutionThresholdOverride && EvolutionThresholdOverride.GetValueInt() == 0
            EvolutionThresholdOverride.SetValueInt(EvolutionValue() as Int)
        endif
        _oidEvolutionOverride = AddToggleOption("Override default", GooBelt_Utils.ConfigBool("McmEvolutionOverride", False))
        Int loc_evoFlags = 0
        if !GooBelt_Utils.ConfigBool("McmEvolutionOverride", False)
            loc_evoFlags = OPTION_FLAG_DISABLED
        endif
        _oidEvolutionValue = AddSliderOption("Exposure threshold", ClampMax(EvolutionValue(), 2000.0), "{0}", loc_evoFlags)

        AddHeaderOption("Pure Goo Belt threshold")
        if GooBelt_Utils.ConfigBool("McmPureGooOverride", False) \
            && PureGooThresholdOverride && PureGooThresholdOverride.GetValueInt() == 0
            PureGooThresholdOverride.SetValueInt(PureGooValue() as Int)
        endif
        _oidPureOverride = AddToggleOption("Override default", GooBelt_Utils.ConfigBool("McmPureGooOverride", False))
        Int loc_pureFlags = 0
        if !GooBelt_Utils.ConfigBool("McmPureGooOverride", False)
            loc_pureFlags = OPTION_FLAG_DISABLED
        endif
        _oidPureValue = AddSliderOption("Exposure threshold", ClampMax(PureGooValue(), 4000.0), "{0}", loc_pureFlags)
    elseif a_page == "Debug"
        AddHeaderOption("Dwemer Implant")
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        _oidDebugInstall = AddTextOption("Install Dwemer Implant", ImplantActionText(loc_implant, "Install", "Installed"))
        _oidDebugStop = AddTextOption("Stop Dwemer Implant", ImplantActionText(loc_implant, "Not installed", "Stop"))
        _oidDebugRemoveImplant = AddTextOption("Remove Dwemer Implant", ImplantActionText(loc_implant, "Not installed", "Remove"))
        AddHeaderOption("Nicole's Ring")
        _oidDebugRemoveRing = AddTextOption("Remove Nicole's Ring", "Remove")
        _oidDebugInstallRing = AddTextOption("Install Nicole's Ring", "Install")
        AddHeaderOption("Abadon Master's Gear")
        _oidAbadonRemoveBelt = AddTextOption("Remove Abadon Master's belt", "Remove")
        _oidAbadonRemoveBra = AddTextOption("Remove Abadon Master's bra", "Remove")
        _oidAbadonRemoveCollar = AddTextOption("Remove Abadon Master's collar", "Remove")
        _oidAbadonRemoveArmCuffs = AddTextOption("Remove Abadon Master's arm cuffs", "Remove")
        _oidAbadonRemoveLegCuffs = AddTextOption("Remove Abadon Master's leg cuffs", "Remove")
        _oidAbadonRemoveGenital = AddTextOption("Remove Abadon Master's genital piercing", "Remove")
        _oidAbadonRemoveNipples = AddTextOption("Remove Abadon Master's nipple piercings", "Remove")
        _oidAbadonRemovePlugVaginal = AddTextOption("Remove Abadon Master's vaginal plug", "Remove")
        _oidAbadonRemovePlugAnal = AddTextOption("Remove Abadon Master's anal plug", "Remove")
    endif
EndEvent

Event OnOptionSelect(Int a_option)
    if a_option == _oidSound
        Bool loc_value = !GooBelt_Utils.ConfigBool("ImplantSound", True)
        GooBelt_Utils.SetConfigBool("ImplantSound", loc_value)
        SetToggleOptionValue(_oidSound, loc_value)
    elseif a_option == _oidEvolutionOverride
        Bool loc_value = !GooBelt_Utils.ConfigBool("McmEvolutionOverride", False)
        GooBelt_Utils.SetConfigBool("McmEvolutionOverride", loc_value)
        ApplyEvolutionOverride(loc_value)
        ForcePageReset()
    elseif a_option == _oidPureOverride
        Bool loc_value = !GooBelt_Utils.ConfigBool("McmPureGooOverride", False)
        GooBelt_Utils.SetConfigBool("McmPureGooOverride", loc_value)
        ApplyPureGooOverride(loc_value)
        ForcePageReset()
    elseif a_option == _oidAbadonStatus
        GooBelt_AbadonMasterScript loc_ab = Abadon()
        if loc_ab
            Debug.MessageBox(loc_ab.StatusText())
        endif
    elseif a_option == _oidAbadonRelease
        GooBelt_AbadonMasterScript loc_ab = Abadon()
        if loc_ab
            loc_ab.OpenStatus()
        endif
        ForcePageReset()
    elseif a_option == _oidAbadonRemoveBelt
        RemoveAbadonGear("belt", GooBelt_AbadonMasterScript.AbadonBeltInventory(), GooBelt_AbadonMasterScript.AbadonBeltRendered())
    elseif a_option == _oidAbadonRemoveBra
        RemoveAbadonGear("bra", GooBelt_AbadonMasterScript.AbadonBraInventory(), GooBelt_AbadonMasterScript.AbadonBraRendered())
    elseif a_option == _oidAbadonRemoveCollar
        RemoveAbadonGear("collar", GooBelt_AbadonMasterScript.AbadonCollarInventory(), GooBelt_AbadonMasterScript.AbadonCollarRendered())
    elseif a_option == _oidAbadonRemoveArmCuffs
        RemoveAbadonGear("arm cuffs", GooBelt_AbadonMasterScript.AbadonArmCuffsInventory(), GooBelt_AbadonMasterScript.AbadonArmCuffsRendered())
    elseif a_option == _oidAbadonRemoveLegCuffs
        RemoveAbadonGear("leg cuffs", GooBelt_AbadonMasterScript.AbadonLegCuffsInventory(), GooBelt_AbadonMasterScript.AbadonLegCuffsRendered())
    elseif a_option == _oidAbadonRemoveGenital
        RemoveAbadonGear("genital piercing", GooBelt_AbadonMasterScript.AbadonGenitalPiercingInventory(), GooBelt_AbadonMasterScript.AbadonGenitalPiercingRendered())
    elseif a_option == _oidAbadonRemoveNipples
        RemoveAbadonGear("nipple piercings", GooBelt_AbadonMasterScript.AbadonNipplePiercingInventory(), GooBelt_AbadonMasterScript.AbadonNipplePiercingRendered())
    elseif a_option == _oidAbadonRemovePlugVaginal
        RemoveAbadonGear("vaginal plug", GooBelt_AbadonMasterScript.AbadonPlugVaginalInventory(), GooBelt_AbadonMasterScript.AbadonPlugVaginalRendered())
    elseif a_option == _oidAbadonRemovePlugAnal
        RemoveAbadonGear("anal plug", GooBelt_AbadonMasterScript.AbadonPlugAnalInventory(), GooBelt_AbadonMasterScript.AbadonPlugAnalRendered())
    elseif a_option == _oidAbadonEnd
        GooBelt_AbadonMasterScript loc_ab = Abadon()
        if loc_ab
            loc_ab.EndDebug()
        endif
        ForcePageReset()
    elseif a_option == _oidAbadonComplete
        GooBelt_AbadonMasterScript loc_ab = Abadon()
        if loc_ab
            loc_ab.CompleteDebug()
        endif
        ForcePageReset()
    elseif a_option == _oidDebugInstall
        SetTextOptionValue(_oidDebugInstall, "Installing...")
        if InitQuest
            InitQuest.InstallImplant()
        endif
        SetTextOptionValue(_oidDebugInstall, ImplantActionText(WornImplant(), "Install", "Installed"))
    elseif a_option == _oidDebugRemoveImplant
        RemoveImplant()
    elseif a_option == _oidDebugStop
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.SafeStop()
            SetTextOptionValue(_oidDebugStop, "Stopped")
        else
            Debug.Notification("The Dwemer Implant is not worn.")
        endif
    elseif a_option == _oidDebugRemoveRing
        RemoveRing()
    elseif a_option == _oidDebugInstallRing
        InstallRing()
    endif
EndEvent

Event OnOptionDefault(Int a_option)
    if a_option == _oidDefaultStrength
        GooBelt_Utils.SetConfigInt("ImplantDefaultStrength", 3)
        SetMenuOptionValue(_oidDefaultStrength, StrengthLabel(3))
    elseif a_option == _oidSound
        GooBelt_Utils.SetConfigBool("ImplantSound", True)
        SetToggleOptionValue(_oidSound, True)
    elseif a_option == _oidReliefThreshold
        SetSliderDefault(_oidReliefThreshold, "ImplantReliefThreshold", 50.0, "{0}")
    elseif a_option == _oidReliefResume
        SetSliderDefault(_oidReliefResume, "ImplantReliefResume", 40.0, "{0}")
    elseif a_option == _oidReliefCooldown
        SetSliderDefault(_oidReliefCooldown, "ImplantReliefCooldownSeconds", 30.0, "{0} s")
    elseif a_option == _oidShockThreshold
        SetSliderDefault(_oidShockThreshold, "ImplantShockThreshold", 30.0, "{0}")
    elseif a_option == _oidShockProgress
        SetSliderDefault(_oidShockProgress, "ImplantShockOrgasmProgress", 0.30, "{0}%", 100.0)
    elseif a_option == _oidShockInterval
        SetSliderDefault(_oidShockInterval, "ImplantShockVisibleSeconds", 3.0, "{0} s")
    elseif a_option == _oidDenialEdge
        SetSliderDefault(_oidDenialEdge, "ImplantDenialEdgeProgress", 0.90, "{0}%", 100.0)
    elseif a_option == _oidDenialResume
        SetSliderDefault(_oidDenialResume, "ImplantDenialResumeProgress", 0.50, "{0}%", 100.0)
    elseif a_option == _oidDenialCooldown
        SetSliderDefault(_oidDenialCooldown, "ImplantDenialCooldownSeconds", 3.0, "{0} s")
    elseif a_option == _oidLockoutMin
        SetSliderDefault(_oidLockoutMin, "WardedLockoutMinDays", 1.0, "{0} d")
    elseif a_option == _oidLockoutMax
        SetSliderDefault(_oidLockoutMax, "WardedLockoutMaxDays", 3.5, "{0} d")
    elseif a_option == _oidLockoutCap
        SetSliderDefault(_oidLockoutCap, "WardedLockoutCapDays", 30.0, "{0} d")
    elseif a_option == _oidNicoleReturn
        SetSliderDefault(_oidNicoleReturn, "NicoleReturnDays", 3.0, "{0} d")
    elseif a_option == _oidResearchDays
        SetSliderDefault(_oidResearchDays, "PureGooResearchDays", 4.0, "{0} d")
    elseif a_option == _oidAbadonLinger
        SetSliderDefault(_oidAbadonLinger, "AbadonPetLingerMinutes", 3.0, "{0} min")
    elseif a_option == _oidEvolutionOverride
        GooBelt_Utils.SetConfigBool("McmEvolutionOverride", False)
        ApplyEvolutionOverride(False)
        ForcePageReset()
    elseif a_option == _oidEvolutionValue
        SetSliderDefault(_oidEvolutionValue, "McmEvolutionThreshold", DefaultEvolution(), "{0}")
        if GooBelt_Utils.ConfigBool("McmEvolutionOverride", False)
            EvolutionThresholdOverride.SetValueInt(EvolutionValue() as Int)
        endif
    elseif a_option == _oidPureOverride
        GooBelt_Utils.SetConfigBool("McmPureGooOverride", False)
        ApplyPureGooOverride(False)
        ForcePageReset()
    elseif a_option == _oidPureValue
        SetSliderDefault(_oidPureValue, "McmPureGooThreshold", DefaultPureGoo(), "{0}")
        if GooBelt_Utils.ConfigBool("McmPureGooOverride", False)
            PureGooThresholdOverride.SetValueInt(PureGooValue() as Int)
        endif
    endif
EndEvent

Event OnOptionSliderOpen(Int a_option)
    if a_option == _oidReliefThreshold
        SetSliderDialog(_oidReliefThreshold, GooBelt_Utils.ConfigFloat("ImplantReliefThreshold", 50.0), 50.0, 10.0, 100.0, 5.0)
    elseif a_option == _oidReliefResume
        SetSliderDialog(_oidReliefResume, GooBelt_Utils.ConfigFloat("ImplantReliefResume", 40.0), 40.0, 0.0, 90.0, 5.0)
    elseif a_option == _oidReliefCooldown
        SetSliderDialog(_oidReliefCooldown, GooBelt_Utils.ConfigFloat("ImplantReliefCooldownSeconds", 30.0), 30.0, 0.0, 120.0, 5.0)
    elseif a_option == _oidShockThreshold
        SetSliderDialog(_oidShockThreshold, GooBelt_Utils.ConfigFloat("ImplantShockThreshold", 30.0), 30.0, 0.0, 100.0, 5.0)
    elseif a_option == _oidShockProgress
        SetSliderDialog(_oidShockProgress, GooBelt_Utils.ConfigFloat("ImplantShockOrgasmProgress", 0.30) * 100.0, 30.0, 5.0, 100.0, 5.0)
    elseif a_option == _oidShockInterval
        SetSliderDialog(_oidShockInterval, GooBelt_Utils.ConfigFloat("ImplantShockVisibleSeconds", 3.0), 3.0, 1.0, 10.0, 1.0)
    elseif a_option == _oidDenialEdge
        SetSliderDialog(_oidDenialEdge, GooBelt_Utils.ConfigFloat("ImplantDenialEdgeProgress", 0.90) * 100.0, 90.0, 50.0, 100.0, 5.0)
    elseif a_option == _oidDenialResume
        SetSliderDialog(_oidDenialResume, GooBelt_Utils.ConfigFloat("ImplantDenialResumeProgress", 0.50) * 100.0, 50.0, 10.0, 90.0, 5.0)
    elseif a_option == _oidDenialCooldown
        SetSliderDialog(_oidDenialCooldown, GooBelt_Utils.ConfigFloat("ImplantDenialCooldownSeconds", 3.0), 3.0, 1.0, 10.0, 1.0)
    elseif a_option == _oidLockoutMin
        SetSliderDialog(_oidLockoutMin, GooBelt_Utils.ConfigFloat("WardedLockoutMinDays", 1.0), 1.0, 0.0, 7.0, 0.5)
    elseif a_option == _oidLockoutMax
        SetSliderDialog(_oidLockoutMax, GooBelt_Utils.ConfigFloat("WardedLockoutMaxDays", 3.5), 3.5, 0.0, 14.0, 0.5)
    elseif a_option == _oidLockoutCap
        SetSliderDialog(_oidLockoutCap, GooBelt_Utils.ConfigFloat("WardedLockoutCapDays", 30.0), 30.0, 1.0, 60.0, 1.0)
    elseif a_option == _oidNicoleReturn
        SetSliderDialog(_oidNicoleReturn, GooBelt_Utils.NicoleReturnDays(), 3.0, 1.0, 14.0, 1.0)
    elseif a_option == _oidResearchDays
        SetSliderDialog(_oidResearchDays, GooBelt_Utils.PureGooResearchDays(), 4.0, 1.0, 14.0, 1.0)
    elseif a_option == _oidAbadonLinger
        SetSliderDialog(_oidAbadonLinger, GooBelt_Utils.ConfigFloat("AbadonPetLingerMinutes", 3.0), 3.0, 0.0, 10.0, 0.5)
    elseif a_option == _oidEvolutionValue
        SetSliderDialog(_oidEvolutionValue, ClampMax(EvolutionValue(), 2000.0), ClampMax(DefaultEvolution(), 2000.0), 100.0, 2000.0, 25.0)
    elseif a_option == _oidPureValue
        SetSliderDialog(_oidPureValue, ClampMax(PureGooValue(), 4000.0), ClampMax(DefaultPureGoo(), 4000.0), 100.0, 4000.0, 25.0)
    endif
EndEvent

Event OnOptionSliderAccept(Int a_option, Float a_value)
    if a_option == _oidReliefThreshold
        GooBelt_Utils.SetConfigFloat("ImplantReliefThreshold", a_value)
        SetSliderOptionValue(a_option, a_value, "{0}")
    elseif a_option == _oidReliefResume
        GooBelt_Utils.SetConfigFloat("ImplantReliefResume", a_value)
        SetSliderOptionValue(a_option, a_value, "{0}")
    elseif a_option == _oidReliefCooldown
        GooBelt_Utils.SetConfigFloat("ImplantReliefCooldownSeconds", a_value)
        SetSliderOptionValue(a_option, a_value, "{0} s")
    elseif a_option == _oidShockThreshold
        GooBelt_Utils.SetConfigFloat("ImplantShockThreshold", a_value)
        SetSliderOptionValue(a_option, a_value, "{0}")
    elseif a_option == _oidShockProgress
        GooBelt_Utils.SetConfigFloat("ImplantShockOrgasmProgress", a_value / 100.0)
        SetSliderOptionValue(a_option, a_value, "{0}%")
    elseif a_option == _oidShockInterval
        GooBelt_Utils.SetConfigFloat("ImplantShockVisibleSeconds", a_value)
        SetSliderOptionValue(a_option, a_value, "{0} s")
    elseif a_option == _oidDenialEdge
        GooBelt_Utils.SetConfigFloat("ImplantDenialEdgeProgress", a_value / 100.0)
        if a_value < GooBelt_Utils.ConfigFloat("ImplantDenialResumeProgress", 0.50) * 100.0
            GooBelt_Utils.SetConfigFloat("ImplantDenialResumeProgress", a_value / 100.0)
            ForcePageReset()
            return
        endif
        SetSliderOptionValue(a_option, a_value, "{0}%")
    elseif a_option == _oidDenialResume
        GooBelt_Utils.SetConfigFloat("ImplantDenialResumeProgress", a_value / 100.0)
        SetSliderOptionValue(a_option, a_value, "{0}%")
    elseif a_option == _oidDenialCooldown
        GooBelt_Utils.SetConfigFloat("ImplantDenialCooldownSeconds", a_value)
        SetSliderOptionValue(a_option, a_value, "{0} s")
    elseif a_option == _oidLockoutMin
        GooBelt_Utils.SetConfigFloat("WardedLockoutMinDays", a_value)
        if a_value > GooBelt_Utils.ConfigFloat("WardedLockoutMaxDays", 3.5)
            GooBelt_Utils.SetConfigFloat("WardedLockoutMaxDays", a_value)
            ForcePageReset()
        else
            SetSliderOptionValue(a_option, a_value, "{0} d")
        endif
    elseif a_option == _oidLockoutMax
        GooBelt_Utils.SetConfigFloat("WardedLockoutMaxDays", a_value)
        if a_value < GooBelt_Utils.ConfigFloat("WardedLockoutMinDays", 1.0)
            GooBelt_Utils.SetConfigFloat("WardedLockoutMinDays", a_value)
            ForcePageReset()
        else
            SetSliderOptionValue(a_option, a_value, "{0} d")
        endif
    elseif a_option == _oidLockoutCap
        GooBelt_Utils.SetConfigFloat("WardedLockoutCapDays", a_value)
        SetSliderOptionValue(a_option, a_value, "{0} d")
    elseif a_option == _oidNicoleReturn
        GooBelt_Utils.SetConfigFloat("NicoleReturnDays", a_value)
        SetSliderOptionValue(a_option, a_value, "{0} d")
    elseif a_option == _oidResearchDays
        GooBelt_Utils.SetConfigFloat("PureGooResearchDays", a_value)
        SetSliderOptionValue(a_option, a_value, "{0} d")
    elseif a_option == _oidAbadonLinger
        GooBelt_Utils.SetConfigFloat("AbadonPetLingerMinutes", a_value)
        SetSliderOptionValue(a_option, a_value, "{0} min")
    elseif a_option == _oidEvolutionValue
        GooBelt_Utils.SetConfigFloat("McmEvolutionThreshold", a_value)
        if GooBelt_Utils.ConfigBool("McmEvolutionOverride", False)
            EvolutionThresholdOverride.SetValueInt(a_value as Int)
        endif
        SetSliderOptionValue(a_option, a_value, "{0}")
    elseif a_option == _oidPureValue
        GooBelt_Utils.SetConfigFloat("McmPureGooThreshold", a_value)
        if GooBelt_Utils.ConfigBool("McmPureGooOverride", False)
            PureGooThresholdOverride.SetValueInt(a_value as Int)
        endif
        SetSliderOptionValue(a_option, a_value, "{0}")
    endif
EndEvent

Event OnOptionMenuOpen(Int a_option)
    if a_option == _oidDefaultStrength
        SetMenuDialogStartIndex(GooBelt_Utils.ConfigInt("ImplantDefaultStrength", 3) - 1)
        SetMenuDialogDefaultIndex(2)
        SetMenuDialogOptions(StrengthOptions())
    endif
EndEvent

Event OnOptionMenuAccept(Int a_option, Int a_index)
    if a_option == _oidDefaultStrength
        Int loc_value = a_index + 1
        if loc_value < 1
            loc_value = 1
        elseif loc_value > 5
            loc_value = 5
        endif
        GooBelt_Utils.SetConfigInt("ImplantDefaultStrength", loc_value)
        SetMenuOptionValue(_oidDefaultStrength, StrengthLabel(loc_value))
    endif
EndEvent

Function SetSliderDialog(Int a_option, Float a_value, Float a_default, Float a_min, Float a_max, Float a_step)
    SetSliderDialogStartValue(a_value)
    SetSliderDialogDefaultValue(a_default)
    SetSliderDialogRange(a_min, a_max)
    SetSliderDialogInterval(a_step)
EndFunction

Function SetSliderDefault(Int a_option, String asKey, Float a_default, String asFormat, Float afScale = 1.0)
    GooBelt_Utils.SetConfigFloat(asKey, a_default)
    SetSliderOptionValue(a_option, a_default * afScale, asFormat)
EndFunction

; The stored threshold, or the level-based default when the slider has never been set.
Float Function EvolutionValue()
    Float loc_value = GooBelt_Utils.ConfigFloat("McmEvolutionThreshold", 0.0)
    if loc_value > 0.0
        return loc_value
    endif
    return DefaultEvolution()
EndFunction

Float Function PureGooValue()
    Float loc_value = GooBelt_Utils.ConfigFloat("McmPureGooThreshold", 0.0)
    if loc_value > 0.0
        return loc_value
    endif
    return DefaultPureGoo()
EndFunction

Float Function DefaultEvolution()
    return GooBelt_Utils.ExposureThreshold(Game.GetPlayer().GetLevel())
EndFunction

Float Function ClampMax(Float afValue, Float afMax)
    if afValue > afMax
        return afMax
    endif
    return afValue
EndFunction

Float Function DefaultPureGoo()
    return 2.0 * DefaultEvolution()
EndFunction

Function ApplyEvolutionOverride(Bool abEnabled)
    if abEnabled
        EvolutionThresholdOverride.SetValueInt(EvolutionValue() as Int)
    else
        EvolutionThresholdOverride.SetValueInt(0)
    endif
EndFunction

Function ApplyPureGooOverride(Bool abEnabled)
    if abEnabled
        PureGooThresholdOverride.SetValueInt(PureGooValue() as Int)
    else
        PureGooThresholdOverride.SetValueInt(0)
    endif
EndFunction

String[] Function StrengthOptions()
    String[] loc_options = new String[5]
    loc_options[0] = "Very weak"
    loc_options[1] = "Weak"
    loc_options[2] = "Vibrating"
    loc_options[3] = "Strong"
    loc_options[4] = "Very strong"
    return loc_options
EndFunction

String Function StrengthLabel(Int aiValue)
    if aiValue <= 1
        return "Very weak"
    elseif aiValue == 2
        return "Weak"
    elseif aiValue == 3
        return "Vibrating"
    elseif aiValue == 4
        return "Strong"
    endif
    return "Very strong"
EndFunction

GooBelt_AbadonMasterScript Function Abadon()
    return GooBelt_Utils.AbadonMaster()
EndFunction

GooBelt_ImplantRenderScript Function WornImplant()
    UDCustomDeviceMain loc_main = GooBelt_Utils.UdMain()
    if !loc_main || !ImplantRendered
        return None
    endif
    if Game.GetPlayer().GetItemCount(ImplantRendered) == 0
        return None
    endif
    return loc_main.getDeviceByRender(Game.GetPlayer(), ImplantRendered) as GooBelt_ImplantRenderScript
EndFunction

String Function ImplantActionText(GooBelt_ImplantRenderScript akImplant, String asAbsent, String asPresent)
    if akImplant
        return asPresent
    endif
    return asAbsent
EndFunction

Function RemoveAbadonGear(String asName, Armor akInventory, Armor akRendered)
    if !akInventory || !akRendered
        return
    endif
    Message loc_msg = Game.GetFormFromFile(GooBelt_FormIds.McmRemoveAbadonGearMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
    if loc_msg && loc_msg.Show() != 0
        return
    endif
    GooBelt_AbadonMasterScript loc_ab = Abadon()
    if loc_ab && loc_ab.IsActive()
        Debug.Notification("The contract must end before the Master's gear can be removed.")
        return
    endif
    EnqueueRemoval(akInventory, akRendered, 1, "The Master's " + asName)
EndFunction

Function RemoveImplant()
    Armor loc_inventory = Game.GetFormFromFile(GooBelt_FormIds.ImplantInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
    if !ImplantRendered || !loc_inventory || Game.GetPlayer().GetItemCount(ImplantRendered) == 0
        Debug.Notification("The Dwemer Implant is not worn.")
        return
    endif
    GooBelt_AbadonMasterScript loc_ab = Abadon()
    if loc_ab && loc_ab.IsActive()
        Debug.Notification("End the Abadon Master contract before removing the implant.")
        return
    endif
    Message loc_msg = Game.GetFormFromFile(GooBelt_FormIds.McmRemoveImplantMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
    if loc_msg && loc_msg.Show() != 0
        return
    endif
    EnqueueRemoval(loc_inventory, ImplantRendered, 0, "Dwemer Implant")
EndFunction

Function EnqueueRemoval(Form akInventory, Form akRendered, Int aiKind, String asLabel)
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !akInventory || !akRendered
        return
    endif
    StorageUtil.SetFormValue(loc_player, "GooBelt_MCM_RemovalInventory", akInventory)
    StorageUtil.SetFormValue(loc_player, "GooBelt_MCM_RemovalRendered", akRendered)
    StorageUtil.SetIntValue(loc_player, "GooBelt_MCM_RemovalKind", aiKind)
    StorageUtil.SetStringValue(loc_player, "GooBelt_MCM_RemovalLabel", asLabel)
    Debug.Notification("The removal will run when the menu closes.")
EndFunction

Function ClearPendingRemoval(Actor akPlayer)
    StorageUtil.UnsetFormValue(akPlayer, "GooBelt_MCM_RemovalInventory")
    StorageUtil.UnsetFormValue(akPlayer, "GooBelt_MCM_RemovalRendered")
    StorageUtil.UnsetIntValue(akPlayer, "GooBelt_MCM_RemovalKind")
    StorageUtil.UnsetStringValue(akPlayer, "GooBelt_MCM_RemovalLabel")
EndFunction

Function ProcessPendingRemovals()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || Utility.IsInMenuMode()
        return
    endif
    Form loc_inventory = StorageUtil.GetFormValue(loc_player, "GooBelt_MCM_RemovalInventory", None)
    Form loc_rendered = StorageUtil.GetFormValue(loc_player, "GooBelt_MCM_RemovalRendered", None)
    if !loc_inventory || !loc_rendered
        return
    endif
    Int loc_kind = StorageUtil.GetIntValue(loc_player, "GooBelt_MCM_RemovalKind", 0)
    String loc_label = StorageUtil.GetStringValue(loc_player, "GooBelt_MCM_RemovalLabel", "the device")
    ClearPendingRemoval(loc_player)

    if loc_kind == 1
        GooBelt_AbadonMasterScript loc_ab = Abadon()
        if loc_ab && loc_ab.IsActive()
            Debug.Notification("The contract must end before the Master's gear can be removed.")
            return
        endif
        if loc_ab
            loc_ab.RemoveAbadonGear(loc_inventory as Armor, loc_rendered as Armor, loc_label)
        endif
    else
        GooBelt_AbadonMasterScript loc_ab2 = Abadon()
        if loc_ab2 && loc_ab2.IsActive()
            Debug.Notification("End the Abadon Master contract before removing the implant.")
            return
        endif
        RemoveImplantNow(loc_inventory as Armor)
    endif
    ForcePageReset()
EndFunction

Function RemoveImplantNow(Armor akInventory)
    if !akInventory || !ImplantRendered
        return
    endif
    GooBelt_ImplantRenderScript loc_implant = WornImplant()
    if loc_implant
        loc_implant.SafeStop()
    endif
    if GooBelt_Utils.RemoveDeviceWithRetries(Game.GetPlayer(), GooBelt_Utils.UdMain(), akInventory, ImplantRendered, \
        None, True, True, GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), \
        GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), "Dwemer Implant removal", True)
        Debug.Notification("The Dwemer Implant is removed.")
    else
        Debug.Notification("The Dwemer Implant would not come out.")
    endif
EndFunction

Function RemoveRing()
    if !Marriage
        Debug.Notification("Nicole's Ring is not available.")
        return
    endif
    if Game.GetPlayer().GetItemCount(Marriage.RingRendered) == 0 \
        && Game.GetPlayer().GetItemCount(Marriage.RingInventory) == 0
        Debug.Notification("Nicole's Ring is not worn.")
        return
    endif
    if ConfirmRemoveRing && ConfirmRemoveRing.Show() != 0
        return
    endif
    if Marriage.RemoveRing()
        Debug.Notification("Nicole's Ring was removed.")
    else
        Debug.Notification("Nicole's Ring could not be removed.")
    endif
EndFunction

Function InstallRing()
    if !Marriage
        Debug.Notification("Nicole's Ring is not available.")
        return
    endif
    if Game.GetPlayer().GetItemCount(Marriage.RingRendered) > 0
        Debug.Notification("Nicole's Ring is already worn.")
        return
    endif
    if ConfirmInstallRing && ConfirmInstallRing.Show() != 0
        return
    endif
    Marriage.LockRing()
    Debug.Notification("Nicole's Ring installation requested.")
EndFunction
