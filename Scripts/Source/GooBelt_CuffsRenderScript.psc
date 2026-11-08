Scriptname GooBelt_CuffsRenderScript extends UD_CustomDevice_RenderScript
; Serves both the Warded arm cuffs and leg cuffs; mirrors GooBelt_CollarRenderScript. It extends the
; generic UD base rather than UD_CustomArmCuffs/LegCuffs_RenderScript, which add tie-up behaviour
; these inert cuffs must not have. Relies on the explicit properties below rather than the UD
; boilerplate overrides.

Keyword Property RemovalToken Auto

; True only while UD's own key unlock (_keyUnlockDevice) runs. Holding a Soul Key is not enough: UD's
; modifier and debug per-device unlocks also call unlockRestrain and must not remove this device.
Bool _keyUnlockActive = False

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
    Actor loc_wearer = GetWearer()
    Bool loc_force = False
    if loc_wearer
        loc_force = StorageUtil.GetIntValue(loc_wearer, "UD_blockSlotUpdate") == 1
    endif

    if !_keyUnlockActive && !loc_force
        Debug.Trace("GooBelt: blocked unauthorized cuffs unlockRestrain (not a key unlock)")
        return
    endif

    ; Refuse even during a key unlock while sealed. UD's own maintenance (UD_blockSlotUpdate) stays allowed.
    if ObeysWardedLockout && loc_wearer && !loc_force && GooBelt_WardedMonitorScript.IsSealed(loc_wearer)
        Debug.Trace("GooBelt: refused unlockRestrain while the Warded lockout is active")
        return
    endif

    ; UD's "Unlock all" loops on unlockRestrain until the slot is empty, so with UD_blockSlotUpdate set this
    ; must always reach the parent; a failed token injection is only traced.
    Bool loc_tokenReady = RemovalToken && UDCDmain && UDCDmain.UD_QuestKeywords
    if loc_tokenReady && !UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
        Keyword[] loc_tokens = new Keyword[1]
        loc_tokens[0] = RemovalToken
        UDCDmain.InjectQuestKeywords(loc_tokens)
        Debug.Trace("GooBelt: injected removal token on demand for cuffs")
        loc_tokenReady = UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
    endif

    if !loc_tokenReady
        Debug.Trace("GooBelt: removal token missing for cuffs unlock")
        if !loc_force
            return
        endif
    endif

    Debug.Trace("GooBelt: authorized cuffs unlock")
    parent.unlockRestrain(abForceDestroy, abWaitForRemove, bEvolution)
EndFunction

; Only UD's key minigame/NPC key path reaches here. The flag covers its synchronous unlockRestrain call.
Function _keyUnlockDevice()
    _keyUnlockActive = True
    parent._keyUnlockDevice()
    _keyUnlockActive = False
EndFunction
