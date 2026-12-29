Scriptname GooBelt_MCMConfigScript extends SKI_ConfigBase
{MCM for Nicole's Goo Research: implant tuning, quest wait/threshold tunables, and debug install/stop/ring actions. Settings are
 per save in StorageUtil on the player. Defaults preserve the mod's documented behavior.}

GlobalVariable Property EvolutionThresholdOverride Auto
GlobalVariable Property PureGooThresholdOverride Auto
GooBelt_InitScript Property InitQuest Auto
Armor Property ImplantRendered Auto
Armor Property ImplantInventory Auto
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
Int _oidAutonomousRemoveBelt
Int _oidAutonomousRemoveBra
Int _oidAutonomousRemoveCollar
Int _oidAutonomousRemoveArmCuffs
Int _oidAutonomousRemoveLegCuffs
Int _oidAutonomousRemoveGenital
Int _oidAutonomousRemoveNipples
Int _oidAutonomousRemovePlugVaginal
Int _oidAutonomousRemovePlugAnal
Int _oidAutonomousRemovePetSuit
Int _oidAutonomousLinger
Int _oidAutonomousStatus
Int _oidAutonomousRelease
Int _oidAutonomousEnd
Int _oidAutonomousComplete
Int _oidAutonomousTask
Int _oidAutonomousTriggerTask
Int _oidAutonomousCancelTask

Event OnConfigInit()
    ModName = "Nicole's Goo Research"
    InitPages()
EndEvent

Function InitPages()
    Pages = new String[4]
    Pages[0] = "$GooBelt_Page_Implant"
    Pages[1] = "$GooBelt_Page_AutonomousMaster"
    Pages[2] = "$GooBelt_Page_Quests"
    Pages[3] = "$GooBelt_Page_Debug"
EndFunction

Event OnPageReset(String a_page)
    SetCursorFillMode(TOP_TO_BOTTOM)
    SetCursorPosition(0)

    if a_page == "$GooBelt_Page_Implant"
        AddHeaderOption("$GooBelt_Header_Vibration")
        _oidDefaultStrength = AddMenuOption("$GooBelt_Label_DefaultStrength", StrengthLabel(GooBelt_Utils.ConfigInt("ImplantDefaultStrength", 3)))
        _oidSound = AddToggleOption("$GooBelt_Label_VibrationSound", GooBelt_Utils.ConfigBool("ImplantSound", True))

        AddHeaderOption("$GooBelt_Header_AutoRelief")
        _oidReliefThreshold = AddSliderOption("$GooBelt_Label_ArousalThreshold", GooBelt_Utils.ConfigFloat("ImplantReliefThreshold", 50.0), "${0}")
        _oidReliefResume = AddSliderOption("$GooBelt_Label_ResumeBelow", GooBelt_Utils.ConfigFloat("ImplantReliefResume", 40.0), "${0}")
        _oidReliefCooldown = AddSliderOption("$GooBelt_Label_ReliefCooldown", GooBelt_Utils.ConfigFloat("ImplantReliefCooldownSeconds", 30.0), "${0} s")

        AddHeaderOption("$GooBelt_Header_AutoShock")
        _oidShockThreshold = AddSliderOption("$GooBelt_Label_ArousalThreshold", GooBelt_Utils.ConfigFloat("ImplantShockThreshold", 30.0), "${0}")
        _oidShockProgress = AddSliderOption("$GooBelt_Label_OrgasmProgress", GooBelt_Utils.ConfigFloat("ImplantShockOrgasmProgress", 0.30) * 100.0, "${0}%")
        _oidShockInterval = AddSliderOption("$GooBelt_Label_VisibleShockInterval", GooBelt_Utils.ConfigFloat("ImplantShockVisibleSeconds", 3.0), "${0} s")

        AddHeaderOption("$GooBelt_Header_Denial")
        _oidDenialEdge = AddSliderOption("$GooBelt_Label_EdgeProgress", GooBelt_Utils.ConfigFloat("ImplantDenialEdgeProgress", 0.90) * 100.0, "${0}%")
        _oidDenialResume = AddSliderOption("$GooBelt_Label_ResumeBelow", GooBelt_Utils.ConfigFloat("ImplantDenialResumeProgress", 0.50) * 100.0, "${0}%")
        _oidDenialCooldown = AddSliderOption("$GooBelt_Label_DenialCooldown", GooBelt_Utils.ConfigFloat("ImplantDenialCooldownSeconds", 3.0), "${0} s")
    elseif a_page == "$GooBelt_Page_AutonomousMaster"
        GooBelt_AutonomousMasterScript loc_ab = Autonomous()
        AddHeaderOption("$GooBelt_Header_Pet")
        _oidAutonomousLinger = AddSliderOption("$GooBelt_Label_PetFailureLinger", GooBelt_Utils.ConfigFloat("AutonomousPetLingerMinutes", 3.0), "${0} min")
        AddHeaderOption("$GooBelt_Header_Contract")
        _oidAutonomousStatus = AddTextOption("$GooBelt_Label_Status", "$GooBelt_Value_View")
        _oidAutonomousRelease = -1
        _oidAutonomousRemoveBelt = -1
        if loc_ab && loc_ab.CanShowEarlyReleaseEntry()
            _oidAutonomousRelease = AddTextOption("$GooBelt_Label_ReleaseContractEarly", "$GooBelt_Value_Release")
        endif
        AddHeaderOption("$GooBelt_Header_Debug")
        _oidAutonomousEnd = -1
        _oidAutonomousComplete = -1
        _oidAutonomousTask = -1
        _oidAutonomousTriggerTask = -1
        _oidAutonomousCancelTask = -1
        if loc_ab && loc_ab.IsActive()
            Int loc_pending = GooBelt_AutonomousMasterScript.PendingDebugAction()
            if loc_pending == loc_ab.DebugActionEnd
                _oidAutonomousEnd = AddTextOption("$GooBelt_Label_EndContractDebug", "$GooBelt_Value_InProgress", OPTION_FLAG_DISABLED)
            elseif loc_pending != 0
                _oidAutonomousEnd = AddTextOption("$GooBelt_Label_EndContractDebug", "$GooBelt_Value_End", OPTION_FLAG_DISABLED)
            else
                _oidAutonomousEnd = AddTextOption("$GooBelt_Label_EndContractDebug", "$GooBelt_Value_End")
            endif
            if loc_pending == loc_ab.DebugActionComplete
                _oidAutonomousComplete = AddTextOption("$GooBelt_Label_CompleteContractDebug", "$GooBelt_Value_InProgress", OPTION_FLAG_DISABLED)
            elseif loc_pending != 0
                _oidAutonomousComplete = AddTextOption("$GooBelt_Label_CompleteContractDebug", "$GooBelt_Value_Complete", OPTION_FLAG_DISABLED)
            else
                _oidAutonomousComplete = AddTextOption("$GooBelt_Label_CompleteContractDebug", "$GooBelt_Value_Complete")
            endif
            AddHeaderOption("$GooBelt_Header_TasksDebug")
            Int loc_taskIndex = DebugTaskIndex()
            String[] loc_tasks = TaskOptions()
            _oidAutonomousTask = AddMenuOption("$GooBelt_Label_TaskToTrigger", loc_tasks[loc_taskIndex])
            if loc_pending >= 1 && loc_pending <= 9
                _oidAutonomousTriggerTask = AddTextOption("$GooBelt_Label_TriggerTask", "$GooBelt_Value_InProgress", OPTION_FLAG_DISABLED)
            elseif loc_pending != 0
                _oidAutonomousTriggerTask = AddTextOption("$GooBelt_Label_TriggerTask", "$GooBelt_Value_Trigger", OPTION_FLAG_DISABLED)
            else
                ; An active event stays replaceable from the debug trigger, so an enabled Trigger always reads Trigger.
                _oidAutonomousTriggerTask = AddTextOption("$GooBelt_Label_TriggerTask", "$GooBelt_Value_Trigger")
            endif
            if loc_pending == loc_ab.DebugActionCancel
                _oidAutonomousCancelTask = AddTextOption("$GooBelt_Label_CancelTask", "$GooBelt_Value_InProgress", OPTION_FLAG_DISABLED)
            elseif loc_pending != 0
                _oidAutonomousCancelTask = AddTextOption("$GooBelt_Label_CancelTask", "$GooBelt_Value_Cancel", OPTION_FLAG_DISABLED)
            elseif loc_ab.HasActiveEvent()
                _oidAutonomousCancelTask = AddTextOption("$GooBelt_Label_CancelTask", "$GooBelt_Value_Cancel")
            else
                _oidAutonomousCancelTask = AddTextOption("$GooBelt_Label_CancelTask", "$GooBelt_Value_Cancel", OPTION_FLAG_DISABLED)
            endif
        endif
    elseif a_page == "$GooBelt_Page_Quests"
        AddHeaderOption("$GooBelt_Header_WardedLockout")
        _oidLockoutMin = AddSliderOption("$GooBelt_Label_MinDaysPerDevice", GooBelt_Utils.ConfigFloat("WardedLockoutMinDays", 1.0), "${0} d")
        _oidLockoutMax = AddSliderOption("$GooBelt_Label_MaxDaysPerDevice", GooBelt_Utils.ConfigFloat("WardedLockoutMaxDays", 3.5), "${0} d")
        _oidLockoutCap = AddSliderOption("$GooBelt_Label_TotalCap", GooBelt_Utils.ConfigFloat("WardedLockoutCapDays", 30.0), "${0} d")

        AddHeaderOption("$GooBelt_Header_NicoleWaits")
        _oidNicoleReturn = AddSliderOption("$GooBelt_Label_GooProtectionReturn", GooBelt_Utils.NicoleReturnDays(), "${0} d")
        _oidResearchDays = AddSliderOption("$GooBelt_Label_PureGooSuitResearch", GooBelt_Utils.PureGooResearchDays(), "${0} d")

        AddHeaderOption("$GooBelt_Header_GooEvolutionThreshold")
        if GooBelt_Utils.ConfigBool("McmEvolutionOverride", False) \
            && EvolutionThresholdOverride && EvolutionThresholdOverride.GetValueInt() == 0
            EvolutionThresholdOverride.SetValueInt(EvolutionValue() as Int)
        endif
        _oidEvolutionOverride = AddToggleOption("$GooBelt_Label_OverrideDefault", GooBelt_Utils.ConfigBool("McmEvolutionOverride", False))
        Int loc_evoFlags = 0
        if !GooBelt_Utils.ConfigBool("McmEvolutionOverride", False)
            loc_evoFlags = OPTION_FLAG_DISABLED
        endif
        _oidEvolutionValue = AddSliderOption("$GooBelt_Label_ExposureThreshold", ClampMax(EvolutionValue(), 2000.0), "${0}", loc_evoFlags)

        AddHeaderOption("$GooBelt_Header_PureGooBeltThreshold")
        if GooBelt_Utils.ConfigBool("McmPureGooOverride", False) \
            && PureGooThresholdOverride && PureGooThresholdOverride.GetValueInt() == 0
            PureGooThresholdOverride.SetValueInt(PureGooValue() as Int)
        endif
        _oidPureOverride = AddToggleOption("$GooBelt_Label_OverrideDefault", GooBelt_Utils.ConfigBool("McmPureGooOverride", False))
        Int loc_pureFlags = 0
        if !GooBelt_Utils.ConfigBool("McmPureGooOverride", False)
            loc_pureFlags = OPTION_FLAG_DISABLED
        endif
        _oidPureValue = AddSliderOption("$GooBelt_Label_ExposureThreshold", ClampMax(PureGooValue(), 4000.0), "${0}", loc_pureFlags)
    elseif a_page == "$GooBelt_Page_Debug"
        Actor loc_player = Game.GetPlayer()
        AddHeaderOption("$GooBelt_Header_DwemerImplant")
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if StorageUtil.GetIntValue(loc_player, GooBelt_Utils.McmInstallImplantKey(), 0) == 1
            _oidDebugInstall = AddTextOption("$GooBelt_Label_InstallDwemerImplant", "$GooBelt_Value_InProgress", OPTION_FLAG_DISABLED)
        elseif loc_implant
            _oidDebugInstall = AddTextOption("$GooBelt_Label_InstallDwemerImplant", "$GooBelt_Value_Installed", OPTION_FLAG_DISABLED)
        else
            _oidDebugInstall = AddTextOption("$GooBelt_Label_InstallDwemerImplant", "$GooBelt_Value_Install")
        endif
        if !loc_implant
            _oidDebugStop = AddTextOption("$GooBelt_Label_StopDwemerImplant", "$GooBelt_Value_NotInstalled", OPTION_FLAG_DISABLED)
        elseif loc_implant.IsStopped()
            _oidDebugStop = AddTextOption("$GooBelt_Label_StopDwemerImplant", "$GooBelt_Value_Stopped", OPTION_FLAG_DISABLED)
        else
            _oidDebugStop = AddTextOption("$GooBelt_Label_StopDwemerImplant", "$GooBelt_Value_Stop")
        endif
        _oidDebugRemoveImplant = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveDwemerImplant", ImplantInventory, ImplantRendered, "$GooBelt_Value_NotInstalled")
        AddHeaderOption("$GooBelt_Header_NicolesRing")
        Armor loc_ringInventory = None
        Armor loc_ringRendered = None
        Bool loc_ringPending = StorageUtil.GetIntValue(loc_player, GooBelt_Utils.McmInstallRingKey(), 0) == 1
        if Marriage
            loc_ringInventory = Marriage.RingInventory
            loc_ringRendered = Marriage.RingRendered
            if Marriage.IsRingPending()
                loc_ringPending = True
            endif
        endif
        if loc_ringRendered && loc_player.GetItemCount(loc_ringRendered) > 0
            _oidDebugInstallRing = AddTextOption("$GooBelt_Label_InstallNicolesRing", "$GooBelt_Value_Installed", OPTION_FLAG_DISABLED)
        elseif loc_ringPending
            _oidDebugInstallRing = AddTextOption("$GooBelt_Label_InstallNicolesRing", "$GooBelt_Value_InProgress", OPTION_FLAG_DISABLED)
        else
            _oidDebugInstallRing = AddTextOption("$GooBelt_Label_InstallNicolesRing", "$GooBelt_Value_Install")
        endif
        _oidDebugRemoveRing = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveNicolesRing", loc_ringInventory, loc_ringRendered, "$GooBelt_Value_NotWorn")
        AddHeaderOption("$GooBelt_Header_AutonomousMastersGear")
        _oidAutonomousRemoveBelt = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveBelt", GooBelt_AutonomousMasterScript.AutonomousBeltInventory(), GooBelt_AutonomousMasterScript.AutonomousBeltRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemoveBra = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveSteelBra", GooBelt_AutonomousMasterScript.AutonomousBraInventory(), GooBelt_AutonomousMasterScript.AutonomousBraRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemoveCollar = AddRemovalAction(loc_player, "$GooBelt_Label_RemovePostureCollar", GooBelt_AutonomousMasterScript.AutonomousCollarInventory(), GooBelt_AutonomousMasterScript.AutonomousCollarRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemoveArmCuffs = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveArmCuffs", GooBelt_AutonomousMasterScript.AutonomousArmCuffsInventory(), GooBelt_AutonomousMasterScript.AutonomousArmCuffsRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemoveLegCuffs = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveLegCuffs", GooBelt_AutonomousMasterScript.AutonomousLegCuffsInventory(), GooBelt_AutonomousMasterScript.AutonomousLegCuffsRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemoveGenital = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveGenitalPiercing", GooBelt_AutonomousMasterScript.AutonomousGenitalPiercingInventory(), GooBelt_AutonomousMasterScript.AutonomousGenitalPiercingRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemoveNipples = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveNipplePiercings", GooBelt_AutonomousMasterScript.AutonomousNipplePiercingInventory(), GooBelt_AutonomousMasterScript.AutonomousNipplePiercingRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemovePlugVaginal = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveVaginalPlug", GooBelt_AutonomousMasterScript.AutonomousPlugVaginalInventory(), GooBelt_AutonomousMasterScript.AutonomousPlugVaginalRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemovePlugAnal = AddRemovalAction(loc_player, "$GooBelt_Label_RemoveAnalPlug", GooBelt_AutonomousMasterScript.AutonomousPlugAnalInventory(), GooBelt_AutonomousMasterScript.AutonomousPlugAnalRendered(), "$GooBelt_Value_NotWorn")
        _oidAutonomousRemovePetSuit = AddRemovalAction(loc_player, "$GooBelt_Label_RemovePetSuit", GooBelt_AutonomousMasterScript.AutonomousPetSuitInventory(), GooBelt_AutonomousMasterScript.AutonomousPetSuitRendered(), "$GooBelt_Value_NotWorn")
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
    elseif a_option == _oidAutonomousStatus
        GooBelt_AutonomousMasterScript loc_ab = Autonomous()
        if loc_ab
            Debug.MessageBox(loc_ab.StatusText())
        endif
    elseif a_option == _oidAutonomousRelease
        GooBelt_AutonomousMasterScript loc_ab = Autonomous()
        if loc_ab
            loc_ab.OpenStatus()
        endif
        ForcePageReset()
    elseif a_option == _oidAutonomousRemoveBelt
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousBeltInventory(), GooBelt_AutonomousMasterScript.AutonomousBeltRendered())
            MarkOptionInProgress(_oidAutonomousRemoveBelt)
        endif
    elseif a_option == _oidAutonomousRemoveBra
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousBraInventory(), GooBelt_AutonomousMasterScript.AutonomousBraRendered())
            MarkOptionInProgress(_oidAutonomousRemoveBra)
        endif
    elseif a_option == _oidAutonomousRemoveCollar
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousCollarInventory(), GooBelt_AutonomousMasterScript.AutonomousCollarRendered())
            MarkOptionInProgress(_oidAutonomousRemoveCollar)
        endif
    elseif a_option == _oidAutonomousRemoveArmCuffs
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousArmCuffsInventory(), GooBelt_AutonomousMasterScript.AutonomousArmCuffsRendered())
            MarkOptionInProgress(_oidAutonomousRemoveArmCuffs)
        endif
    elseif a_option == _oidAutonomousRemoveLegCuffs
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousLegCuffsInventory(), GooBelt_AutonomousMasterScript.AutonomousLegCuffsRendered())
            MarkOptionInProgress(_oidAutonomousRemoveLegCuffs)
        endif
    elseif a_option == _oidAutonomousRemoveGenital
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousGenitalPiercingInventory(), GooBelt_AutonomousMasterScript.AutonomousGenitalPiercingRendered())
            MarkOptionInProgress(_oidAutonomousRemoveGenital)
        endif
    elseif a_option == _oidAutonomousRemoveNipples
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousNipplePiercingInventory(), GooBelt_AutonomousMasterScript.AutonomousNipplePiercingRendered())
            MarkOptionInProgress(_oidAutonomousRemoveNipples)
        endif
    elseif a_option == _oidAutonomousRemovePlugVaginal
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousPlugVaginalInventory(), GooBelt_AutonomousMasterScript.AutonomousPlugVaginalRendered())
            MarkOptionInProgress(_oidAutonomousRemovePlugVaginal)
        endif
    elseif a_option == _oidAutonomousRemovePlugAnal
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousPlugAnalInventory(), GooBelt_AutonomousMasterScript.AutonomousPlugAnalRendered())
            MarkOptionInProgress(_oidAutonomousRemovePlugAnal)
        endif
    elseif a_option == _oidAutonomousRemovePetSuit
        if RemoveAutonomousGear(GooBelt_AutonomousMasterScript.AutonomousPetSuitInventory(), GooBelt_AutonomousMasterScript.AutonomousPetSuitRendered())
            MarkOptionInProgress(_oidAutonomousRemovePetSuit)
        endif
    elseif a_option == _oidAutonomousEnd
        GooBelt_AutonomousMasterScript loc_ab = Autonomous()
        if loc_ab && loc_ab.IsActive()
            loc_ab.QueueDebugEnd()
            DisableAutonomousDebugActions()
            MarkOptionInProgress(_oidAutonomousEnd)
        endif
    elseif a_option == _oidAutonomousComplete
        GooBelt_AutonomousMasterScript loc_ab = Autonomous()
        if loc_ab && loc_ab.IsActive()
            loc_ab.QueueDebugComplete()
            DisableAutonomousDebugActions()
            MarkOptionInProgress(_oidAutonomousComplete)
        endif
    elseif a_option == _oidAutonomousTriggerTask
        GooBelt_AutonomousMasterScript loc_ab = Autonomous()
        if loc_ab && loc_ab.IsActive()
            loc_ab.QueueDebugTask(DebugTaskIndex())
            DisableAutonomousDebugActions()
            MarkOptionInProgress(_oidAutonomousTriggerTask)
        endif
    elseif a_option == _oidAutonomousCancelTask
        GooBelt_AutonomousMasterScript loc_ab = Autonomous()
        if loc_ab && loc_ab.IsActive()
            loc_ab.QueueDebugCancel()
            DisableAutonomousDebugActions()
            MarkOptionInProgress(_oidAutonomousCancelTask)
        endif
    elseif a_option == _oidDebugInstall
        if InstallImplant()
            MarkOptionInProgress(_oidDebugInstall)
        endif
    elseif a_option == _oidDebugRemoveImplant
        if RemoveImplant()
            MarkOptionInProgress(_oidDebugRemoveImplant)
        endif
    elseif a_option == _oidDebugStop
        GooBelt_ImplantRenderScript loc_implant = WornImplant()
        if loc_implant
            loc_implant.SafeStop()
            SetTextOptionValue(_oidDebugStop, "$GooBelt_Value_Stopped")
            SetOptionFlags(_oidDebugStop, OPTION_FLAG_DISABLED)
        else
            Debug.Notification("The Dwemer Implant is not worn.")
        endif
    elseif a_option == _oidDebugRemoveRing
        if RemoveRing()
            MarkOptionInProgress(_oidDebugRemoveRing)
        endif
    elseif a_option == _oidDebugInstallRing
        if InstallRing()
            MarkOptionInProgress(_oidDebugInstallRing)
        endif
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
        SetSliderDefault(_oidReliefThreshold, "ImplantReliefThreshold", 50.0, "${0}")
    elseif a_option == _oidReliefResume
        SetSliderDefault(_oidReliefResume, "ImplantReliefResume", 40.0, "${0}")
    elseif a_option == _oidReliefCooldown
        SetSliderDefault(_oidReliefCooldown, "ImplantReliefCooldownSeconds", 30.0, "${0} s")
    elseif a_option == _oidShockThreshold
        SetSliderDefault(_oidShockThreshold, "ImplantShockThreshold", 30.0, "${0}")
    elseif a_option == _oidShockProgress
        SetSliderDefault(_oidShockProgress, "ImplantShockOrgasmProgress", 0.30, "${0}%", 100.0)
    elseif a_option == _oidShockInterval
        SetSliderDefault(_oidShockInterval, "ImplantShockVisibleSeconds", 3.0, "${0} s")
    elseif a_option == _oidDenialEdge
        SetSliderDefault(_oidDenialEdge, "ImplantDenialEdgeProgress", 0.90, "${0}%", 100.0)
    elseif a_option == _oidDenialResume
        SetSliderDefault(_oidDenialResume, "ImplantDenialResumeProgress", 0.50, "${0}%", 100.0)
    elseif a_option == _oidDenialCooldown
        SetSliderDefault(_oidDenialCooldown, "ImplantDenialCooldownSeconds", 3.0, "${0} s")
    elseif a_option == _oidLockoutMin
        SetSliderDefault(_oidLockoutMin, "WardedLockoutMinDays", 1.0, "${0} d")
    elseif a_option == _oidLockoutMax
        SetSliderDefault(_oidLockoutMax, "WardedLockoutMaxDays", 3.5, "${0} d")
    elseif a_option == _oidLockoutCap
        SetSliderDefault(_oidLockoutCap, "WardedLockoutCapDays", 30.0, "${0} d")
    elseif a_option == _oidNicoleReturn
        SetSliderDefault(_oidNicoleReturn, "NicoleReturnDays", 3.0, "${0} d")
    elseif a_option == _oidResearchDays
        SetSliderDefault(_oidResearchDays, "PureGooResearchDays", 4.0, "${0} d")
    elseif a_option == _oidAutonomousLinger
        SetSliderDefault(_oidAutonomousLinger, "AutonomousPetLingerMinutes", 3.0, "${0} min")
    elseif a_option == _oidEvolutionOverride
        GooBelt_Utils.SetConfigBool("McmEvolutionOverride", False)
        ApplyEvolutionOverride(False)
        ForcePageReset()
    elseif a_option == _oidEvolutionValue
        SetSliderDefault(_oidEvolutionValue, "McmEvolutionThreshold", DefaultEvolution(), "${0}")
        if GooBelt_Utils.ConfigBool("McmEvolutionOverride", False)
            EvolutionThresholdOverride.SetValueInt(EvolutionValue() as Int)
        endif
    elseif a_option == _oidPureOverride
        GooBelt_Utils.SetConfigBool("McmPureGooOverride", False)
        ApplyPureGooOverride(False)
        ForcePageReset()
    elseif a_option == _oidPureValue
        SetSliderDefault(_oidPureValue, "McmPureGooThreshold", DefaultPureGoo(), "${0}")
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
    elseif a_option == _oidAutonomousLinger
        SetSliderDialog(_oidAutonomousLinger, GooBelt_Utils.ConfigFloat("AutonomousPetLingerMinutes", 3.0), 3.0, 0.0, 10.0, 0.5)
    elseif a_option == _oidEvolutionValue
        SetSliderDialog(_oidEvolutionValue, ClampMax(EvolutionValue(), 2000.0), ClampMax(DefaultEvolution(), 2000.0), 100.0, 2000.0, 25.0)
    elseif a_option == _oidPureValue
        SetSliderDialog(_oidPureValue, ClampMax(PureGooValue(), 4000.0), ClampMax(DefaultPureGoo(), 4000.0), 100.0, 4000.0, 25.0)
    endif
EndEvent

Event OnOptionSliderAccept(Int a_option, Float a_value)
    if a_option == _oidReliefThreshold
        GooBelt_Utils.SetConfigFloat("ImplantReliefThreshold", a_value)
        SetSliderOptionValue(a_option, a_value, "${0}")
    elseif a_option == _oidReliefResume
        GooBelt_Utils.SetConfigFloat("ImplantReliefResume", a_value)
        SetSliderOptionValue(a_option, a_value, "${0}")
    elseif a_option == _oidReliefCooldown
        GooBelt_Utils.SetConfigFloat("ImplantReliefCooldownSeconds", a_value)
        SetSliderOptionValue(a_option, a_value, "${0} s")
    elseif a_option == _oidShockThreshold
        GooBelt_Utils.SetConfigFloat("ImplantShockThreshold", a_value)
        SetSliderOptionValue(a_option, a_value, "${0}")
    elseif a_option == _oidShockProgress
        GooBelt_Utils.SetConfigFloat("ImplantShockOrgasmProgress", a_value / 100.0)
        SetSliderOptionValue(a_option, a_value, "${0}%")
    elseif a_option == _oidShockInterval
        GooBelt_Utils.SetConfigFloat("ImplantShockVisibleSeconds", a_value)
        SetSliderOptionValue(a_option, a_value, "${0} s")
    elseif a_option == _oidDenialEdge
        GooBelt_Utils.SetConfigFloat("ImplantDenialEdgeProgress", a_value / 100.0)
        if a_value < GooBelt_Utils.ConfigFloat("ImplantDenialResumeProgress", 0.50) * 100.0
            GooBelt_Utils.SetConfigFloat("ImplantDenialResumeProgress", a_value / 100.0)
            ForcePageReset()
            return
        endif
        SetSliderOptionValue(a_option, a_value, "${0}%")
    elseif a_option == _oidDenialResume
        GooBelt_Utils.SetConfigFloat("ImplantDenialResumeProgress", a_value / 100.0)
        SetSliderOptionValue(a_option, a_value, "${0}%")
    elseif a_option == _oidDenialCooldown
        GooBelt_Utils.SetConfigFloat("ImplantDenialCooldownSeconds", a_value)
        SetSliderOptionValue(a_option, a_value, "${0} s")
    elseif a_option == _oidLockoutMin
        GooBelt_Utils.SetConfigFloat("WardedLockoutMinDays", a_value)
        if a_value > GooBelt_Utils.ConfigFloat("WardedLockoutMaxDays", 3.5)
            GooBelt_Utils.SetConfigFloat("WardedLockoutMaxDays", a_value)
            ForcePageReset()
        else
            SetSliderOptionValue(a_option, a_value, "${0} d")
        endif
    elseif a_option == _oidLockoutMax
        GooBelt_Utils.SetConfigFloat("WardedLockoutMaxDays", a_value)
        if a_value < GooBelt_Utils.ConfigFloat("WardedLockoutMinDays", 1.0)
            GooBelt_Utils.SetConfigFloat("WardedLockoutMinDays", a_value)
            ForcePageReset()
        else
            SetSliderOptionValue(a_option, a_value, "${0} d")
        endif
    elseif a_option == _oidLockoutCap
        GooBelt_Utils.SetConfigFloat("WardedLockoutCapDays", a_value)
        SetSliderOptionValue(a_option, a_value, "${0} d")
    elseif a_option == _oidNicoleReturn
        GooBelt_Utils.SetConfigFloat("NicoleReturnDays", a_value)
        SetSliderOptionValue(a_option, a_value, "${0} d")
    elseif a_option == _oidResearchDays
        GooBelt_Utils.SetConfigFloat("PureGooResearchDays", a_value)
        SetSliderOptionValue(a_option, a_value, "${0} d")
    elseif a_option == _oidAutonomousLinger
        GooBelt_Utils.SetConfigFloat("AutonomousPetLingerMinutes", a_value)
        SetSliderOptionValue(a_option, a_value, "${0} min")
    elseif a_option == _oidEvolutionValue
        GooBelt_Utils.SetConfigFloat("McmEvolutionThreshold", a_value)
        if GooBelt_Utils.ConfigBool("McmEvolutionOverride", False)
            EvolutionThresholdOverride.SetValueInt(a_value as Int)
        endif
        SetSliderOptionValue(a_option, a_value, "${0}")
    elseif a_option == _oidPureValue
        GooBelt_Utils.SetConfigFloat("McmPureGooThreshold", a_value)
        if GooBelt_Utils.ConfigBool("McmPureGooOverride", False)
            PureGooThresholdOverride.SetValueInt(a_value as Int)
        endif
        SetSliderOptionValue(a_option, a_value, "${0}")
    endif
EndEvent

Event OnOptionMenuOpen(Int a_option)
    if a_option == _oidDefaultStrength
        SetMenuDialogStartIndex(GooBelt_Utils.ConfigInt("ImplantDefaultStrength", 3) - 1)
        SetMenuDialogDefaultIndex(2)
        SetMenuDialogOptions(StrengthOptions())
    elseif a_option == _oidAutonomousTask
        SetMenuDialogStartIndex(DebugTaskIndex())
        SetMenuDialogDefaultIndex(0)
        SetMenuDialogOptions(TaskOptions())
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
    elseif a_option == _oidAutonomousTask
        Int loc_index = a_index
        if loc_index < 0 || loc_index > 8
            loc_index = 0
        endif
        GooBelt_Utils.SetConfigInt("AutonomousDebugTask", loc_index)
        String[] loc_tasks = TaskOptions()
        SetMenuOptionValue(_oidAutonomousTask, loc_tasks[loc_index])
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

; The strength names are translation keys; SkyUI translates them for the menu and its value.
String[] Function StrengthOptions()
    String[] loc_options = new String[5]
    loc_options[0] = "$GooBelt_Strength_1"
    loc_options[1] = "$GooBelt_Strength_2"
    loc_options[2] = "$GooBelt_Strength_3"
    loc_options[3] = "$GooBelt_Strength_4"
    loc_options[4] = "$GooBelt_Strength_5"
    return loc_options
EndFunction

String Function StrengthLabel(Int aiValue)
    if aiValue <= 1
        return "$GooBelt_Strength_1"
    elseif aiValue == 2
        return "$GooBelt_Strength_2"
    elseif aiValue == 3
        return "$GooBelt_Strength_3"
    elseif aiValue == 4
        return "$GooBelt_Strength_4"
    endif
    return "$GooBelt_Strength_5"
EndFunction

; The debug task menu order; the controller maps menu index + 1 to its queued action.
String[] Function TaskOptions()
    String[] loc_options = new String[9]
    loc_options[0] = "$GooBelt_Task_Random"
    loc_options[1] = "$GooBelt_Task_Stillness"
    loc_options[2] = "$GooBelt_Task_Kneel"
    loc_options[3] = "$GooBelt_Task_Composure"
    loc_options[4] = "$GooBelt_Task_Confine"
    loc_options[5] = "$GooBelt_Task_Attention"
    loc_options[6] = "$GooBelt_Task_Pet"
    loc_options[7] = "$GooBelt_Task_Denial"
    loc_options[8] = "$GooBelt_Task_Release"
    return loc_options
EndFunction

Int Function DebugTaskIndex()
    Int loc_index = GooBelt_Utils.ConfigInt("AutonomousDebugTask", 0)
    if loc_index < 0 || loc_index > 8
        loc_index = 0
    endif
    return loc_index
EndFunction

GooBelt_AutonomousMasterScript Function Autonomous()
    return GooBelt_Utils.AutonomousMaster()
EndFunction

GooBelt_ImplantRenderScript Function WornImplant()
    UDCustomDeviceMain loc_main = GooBelt_Utils.UdMain()
    if !loc_main || !ImplantRendered
        return None
    endif
    return GooBelt_Utils.RegisteredDevice(loc_main, Game.GetPlayer(), ImplantRendered) as GooBelt_ImplantRenderScript
EndFunction

Function MarkOptionInProgress(Int a_option)
    if a_option < 0
        return
    endif
    SetTextOptionValue(a_option, "$GooBelt_Value_InProgress")
    SetOptionFlags(a_option, OPTION_FLAG_DISABLED)
EndFunction

Function DisableAutonomousDebugActions()
    if _oidAutonomousEnd >= 0
        SetOptionFlags(_oidAutonomousEnd, OPTION_FLAG_DISABLED)
    endif
    if _oidAutonomousComplete >= 0
        SetOptionFlags(_oidAutonomousComplete, OPTION_FLAG_DISABLED)
    endif
    if _oidAutonomousTriggerTask >= 0
        SetOptionFlags(_oidAutonomousTriggerTask, OPTION_FLAG_DISABLED)
    endif
    if _oidAutonomousCancelTask >= 0
        SetOptionFlags(_oidAutonomousCancelTask, OPTION_FLAG_DISABLED)
    endif
EndFunction

; The value shown for a removal row: Remove when the item is present and idle, In Progress while it is queued or
; being removed, and the caller's absent label otherwise.
String Function RemovalValue(Actor akPlayer, Armor akInventory, Armor akRendered, String asAbsent)
    if !akPlayer || !akInventory || !akRendered
        return asAbsent
    endif
    if akPlayer.GetItemCount(akInventory) == 0 && akPlayer.GetItemCount(akRendered) == 0
        return asAbsent
    endif
    if GooBelt_Utils.IsRemovalQueued(akPlayer, akInventory) \
        || GooBelt_Utils.IsDeviceRemovalInProgress(akPlayer, akInventory)
        return "$GooBelt_Value_InProgress"
    endif
    return "$GooBelt_Value_Remove"
EndFunction

Int Function AddRemovalAction(Actor akPlayer, String asLabel, Armor akInventory, Armor akRendered, String asAbsent)
    String loc_value = RemovalValue(akPlayer, akInventory, akRendered, asAbsent)
    Int loc_flags = OPTION_FLAG_NONE
    if loc_value != "$GooBelt_Value_Remove"
        loc_flags = OPTION_FLAG_DISABLED
    endif
    return AddTextOption(asLabel, loc_value, loc_flags)
EndFunction

Bool Function InstallImplant()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !InitQuest
        return False
    endif
    if WornImplant()
        return False
    endif
    ; Deferred to the ticker after the MCM closes; the click thread must not lock a device.
    StorageUtil.SetIntValue(loc_player, GooBelt_Utils.McmInstallImplantKey(), 1)
    Debug.Notification("The implant installation will run when the menu closes.")
    return True
EndFunction

Bool Function RemoveAutonomousGear(Armor akInventory, Armor akRendered)
    if !akInventory || !akRendered
        return False
    endif
    Message loc_msg = Game.GetFormFromFile(GooBelt_FormIds.McmRemoveAutonomousGearMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
    if loc_msg && loc_msg.Show() != 0
        return False
    endif
    ; A debug option: allowed during a contract too. Scripted removals pass the Autonomous seal, and the Master re-fits a
    ; removed mandatory piece on its next retry.
    GooBelt_Utils.EnqueueRemoval(akInventory, akRendered)
    return True
EndFunction

Bool Function RemoveImplant()
    Armor loc_inventory = Game.GetFormFromFile(GooBelt_FormIds.ImplantInventoryId(), GooBelt_FormIds.GooBeltPlugin()) as Armor
    if !ImplantRendered || !loc_inventory || Game.GetPlayer().GetItemCount(ImplantRendered) == 0
        Debug.Notification("The Dwemer Implant is not worn.")
        return False
    endif
    ; A debug backup: allowed during a contract too. The Master's next tick finds no implant and ends the contract.
    Message loc_msg = Game.GetFormFromFile(GooBelt_FormIds.McmRemoveImplantMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
    if loc_msg && loc_msg.Show() != 0
        return False
    endif
    GooBelt_Utils.EnqueueRemoval(loc_inventory, ImplantRendered)
    return True
EndFunction

Function ProcessPendingActions()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || Utility.IsInMenuMode()
        return
    endif
    if StorageUtil.GetIntValue(loc_player, GooBelt_Utils.McmInstallImplantKey(), 0) == 1
        StorageUtil.SetIntValue(loc_player, GooBelt_Utils.McmInstallImplantKey(), 0)
        if InitQuest
            InitQuest.InstallImplant()
        endif
    endif
    if StorageUtil.GetIntValue(loc_player, GooBelt_Utils.McmInstallRingKey(), 0) == 1
        StorageUtil.SetIntValue(loc_player, GooBelt_Utils.McmInstallRingKey(), 0)
        if Marriage
            Marriage.RequestRingLock()
        endif
    endif
EndFunction

Function ProcessPendingRemovals()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || Utility.IsInMenuMode()
        return
    endif
    if StorageUtil.FormListCount(loc_player, GooBelt_Utils.RemovalInventoryKey()) == 0
        return
    endif
    Form loc_inventory = StorageUtil.FormListGet(loc_player, GooBelt_Utils.RemovalInventoryKey(), 0)
    Form loc_rendered = StorageUtil.FormListGet(loc_player, GooBelt_Utils.RemovalRenderedKey(), 0)
    StorageUtil.FormListRemoveAt(loc_player, GooBelt_Utils.RemovalInventoryKey(), 0)
    StorageUtil.FormListRemoveAt(loc_player, GooBelt_Utils.RemovalRenderedKey(), 0)
    if !loc_inventory || !loc_rendered
        return
    endif

    if loc_inventory == ImplantInventory
        RemoveImplantNow(loc_inventory as Armor)
    elseif Marriage && (loc_inventory == Marriage.RingInventory || loc_rendered == Marriage.RingRendered)
        if Marriage.RemoveRing()
            Debug.Notification("Nicole's Ring was removed.")
        else
            Debug.Notification("Nicole's Ring could not be removed.")
        endif
    else
        GooBelt_AutonomousMasterScript loc_ab2 = Autonomous()
        if loc_ab2
            loc_ab2.RemoveAutonomousGear(loc_inventory as Armor, loc_rendered as Armor, loc_inventory.GetName())
        endif
    endif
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

Bool Function RemoveRing()
    if !Marriage
        Debug.Notification("Nicole's Ring is not available.")
        return False
    endif
    if Game.GetPlayer().GetItemCount(Marriage.RingRendered) == 0 \
        && Game.GetPlayer().GetItemCount(Marriage.RingInventory) == 0
        Debug.Notification("Nicole's Ring is not worn.")
        return False
    endif
    if ConfirmRemoveRing && ConfirmRemoveRing.Show() != 0
        return False
    endif
    GooBelt_Utils.EnqueueRemoval(Marriage.RingInventory, Marriage.RingRendered)
    return True
EndFunction

Bool Function InstallRing()
    if !Marriage
        Debug.Notification("Nicole's Ring is not available.")
        return False
    endif
    if Game.GetPlayer().GetItemCount(Marriage.RingRendered) > 0
        Debug.Notification("Nicole's Ring is already worn.")
        return False
    endif
    if ConfirmInstallRing && ConfirmInstallRing.Show() != 0
        return False
    endif
    StorageUtil.SetIntValue(Game.GetPlayer(), GooBelt_Utils.McmInstallRingKey(), 1)
    Debug.Notification("The ring installation will run when the menu closes.")
    return True
EndFunction
