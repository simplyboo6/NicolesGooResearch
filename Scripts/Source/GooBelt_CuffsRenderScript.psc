Scriptname GooBelt_CuffsRenderScript extends UD_CustomDevice_RenderScript
; Serves both the Warded arm cuffs and leg cuffs; mirrors GooBelt_CollarRenderScript. It extends the
; generic UD base rather than UD_CustomArmCuffs/LegCuffs_RenderScript, which add tie-up behaviour
; these inert cuffs must not have. Relies on the explicit properties below rather than the UD
; boilerplate overrides.

Keyword Property RemovalToken Auto

Bool _removalAuthorized = False

Function InitPost()
    UD_DeviceType = "Cuffs"
EndFunction

Function safeCheck()
    parent.safeCheck()
    EnforceInescapable()
EndFunction

Function patchDevice()
    EnforceInescapable()
EndFunction

Function EnforceInescapable()
    UD_CutChance = 0.0
    UD_ResistPhysical = 0.0
    UD_ResistMagicka = 0.0
    UD_base_stat_drain = 0.0
    UD_durability_damage_base = 0.0
    UD_StruggleCritChance = 0
    UD_StruggleCritDuration = 0.0
    UD_StruggleCritMul = 0.0
    UD_Cooldown = 0
    UD_Level = 1
    UD_HealthScalingDisabled = True
    ResetHealth()
EndFunction

Function decreaseDurabilityAndCheckUnlock(float afValue, float afCondMult = 1.0, Bool abCheckCondition = True)
    ; The cuffs are inescapable; weapon hits and scripted wear must not unlock it.
EndFunction

float Function getDurability()
    return getMaxDurability()
EndFunction

float Function getMaxDurability()
    if UD_Health > 0.0
        return UD_Health
    endif
    return 100.0
EndFunction

float Function getRelativeDurability()
    return 1.0
EndFunction

float Function getCondition()
    return 0.0
EndFunction

float Function getRelativeCondition()
    return 1.0
EndFunction

; Set only on the Warded rendered devices. While the wearer is sealed the Locks button and the
; key, lockpick and repair minigames are removed. Expiry changes nothing else: the Soul Key is
; still needed afterwards.
Bool Property ObeysWardedLockout = False Auto

Bool Function IsLockoutSealed()
    return ObeysWardedLockout && GooBelt_WardedMonitorScript.IsSealed(GetWearer())
EndFunction

Function SealMenu()
    ; The time-lock bits and UD_LockList are left alone; only the menu entries go.
    UDCDmain.currentDeviceMenu_allowLockMenu = False
    UDCDmain.currentDeviceMenu_allowkey = False
    UDCDmain.currentDeviceMenu_allowlockpick = False
    UDCDmain.currentDeviceMenu_allowlockrepair = False
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    if IsLockoutSealed()
        SealMenu()
    endif
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    if IsLockoutSealed()
        SealMenu()
    endif
EndFunction

Int Function LockMinigameAllowed(Float afAccesibility)
    ; Also gates NPC auto-unlock, which would otherwise bypass the hidden menu.
    if IsLockoutSealed()
        return 0
    endif
    return parent.LockMinigameAllowed(afAccesibility)
EndFunction

Function unlockRestrain(bool abForceDestroy = false, bool abWaitForRemove = True, Bool bEvolution = False)
    Bool loc_authorized = _removalAuthorized
    Actor loc_wearer = GetWearer()
    Int loc_keyCount = 0
    if zad_deviceKey && loc_wearer
        loc_keyCount = loc_wearer.GetItemCount(zad_deviceKey)
    endif

    if !loc_authorized && loc_wearer
        if loc_keyCount > 0
            loc_authorized = True
        elseif StorageUtil.GetIntValue(loc_wearer, "UD_blockSlotUpdate") == 1
            loc_authorized = True
        endif
    endif

    if !loc_authorized
        Debug.Trace("GooBelt: blocked unauthorized cuffs unlockRestrain (keyCount=" + loc_keyCount + ")")
        return
    endif

    ; Refuse even with a Soul Key while sealed. UD's own maintenance (UD_blockSlotUpdate) and
    ; our own scripted removal (_removalAuthorized) stay allowed.
    if ObeysWardedLockout && !_removalAuthorized && loc_wearer \
        && GooBelt_WardedMonitorScript.IsSealed(loc_wearer) \
        && StorageUtil.GetIntValue(loc_wearer, "UD_blockSlotUpdate") != 1
        Debug.Trace("GooBelt: refused unlockRestrain while the Warded lockout is active")
        return
    endif

    if !RemovalToken || !UDCDmain || !UDCDmain.UD_QuestKeywords
        Debug.Trace("GooBelt: cannot authorize cuffs removal (token or UD registry missing)")
        return
    endif

    if !UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
        Keyword[] loc_tokens = new Keyword[1]
        loc_tokens[0] = RemovalToken
        UDCDmain.InjectQuestKeywords(loc_tokens)
        Debug.Trace("GooBelt: injected removal token on demand for cuffs")
    endif

    if !UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
        Debug.Trace("GooBelt: removal token still missing; aborting cuffs unlock")
        return
    endif

    Debug.Trace("GooBelt: authorized cuffs unlock (keyCount=" + loc_keyCount + ")")
    parent.unlockRestrain(abForceDestroy, abWaitForRemove, bEvolution)
EndFunction
