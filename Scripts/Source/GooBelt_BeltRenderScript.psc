Scriptname GooBelt_BeltRenderScript extends UD_CustomBelt_RenderScript

Keyword Property RemovalToken Auto

; True only while UD's own key unlock (_keyUnlockDevice) runs. Holding a Soul Key is not enough: UD's
; modifier and debug per-device unlocks also call unlockRestrain and must not remove this device.
Bool _keyUnlockActive = False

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
    ; The belt is inescapable; weapon hits and scripted wear must not unlock it.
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

; Set only on the evolving belt and the Warded belt. While the Goo Evolution quest runs the
; wearer's "GooBelt_EvolutionLocked" flag seals them exactly like a Warded lockout.
Bool Property ObeysEvolutionLock = False Auto

; Set only on the evolving belt's rendered record. The quest totals the magic damage UD reports.
GooBelt_EvolutionQuestScript Property EvolutionQuest Auto

; Our own scripted removals (Goo Evolution) set this player flag around the unlock and clear it
; afterwards; it bypasses both seals.
String Property RemovalAuthorizedKey = "GooBelt_RemovalAuthorized" AutoReadOnly

Bool Function IsLockoutSealed()
    Actor loc_wearer = GetWearer()
    if ObeysWardedLockout && GooBelt_WardedMonitorScript.IsSealed(loc_wearer)
        return True
    endif
    return ObeysEvolutionLock && GooBelt_EvolutionQuestScript.IsLocked(loc_wearer)
EndFunction

Function onSpellHitPost(Form source, Float afDamage = -1.0)
    parent.onSpellHitPost(source, afDamage)
    ; UD only reports hostile Destruction spells and enchantments with afDamage > 0.
    if EvolutionQuest && !IsUnlocked && afDamage > 0.0 && GetWearer() == Game.GetPlayer()
        EvolutionQuest.AddExposure(afDamage)
    endif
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
    Bool loc_scripted = False
    Bool loc_force = False
    if loc_wearer
        loc_scripted = StorageUtil.GetIntValue(loc_wearer, RemovalAuthorizedKey, 0) == 1
        loc_force = StorageUtil.GetIntValue(loc_wearer, "UD_blockSlotUpdate") == 1
    endif

    ; UD can leave this script marked unlocked while the belt is still worn, after which its unlockRestrain aborts
    ; forever and "Unlock all" loops on it. Seen after a Goo Evolution removal; the cause is not yet known.
    if IsUnlocked && loc_wearer && deviceRendered && loc_wearer.IsEquipped(deviceRendered)
        RecoverStaleUnlock(loc_wearer, loc_scripted || loc_force, abForceDestroy)
        return
    endif

    if !loc_scripted && !_keyUnlockActive && !loc_force
        Debug.Trace("GooBelt: blocked unauthorized unlockRestrain (not a key unlock)")
        return
    endif

    ; Refuse even during a key unlock while sealed (Warded lockout or the Goo Evolution quest lock).
    ; UD's own maintenance (UD_blockSlotUpdate) and our scripted removals stay allowed.
    if !loc_scripted && loc_wearer && IsLockoutSealed() && !loc_force
        Debug.Trace("GooBelt: refused unlockRestrain while a lockout or the Goo Evolution quest lock is active")
        return
    endif

    ; UD's "Unlock all" loops on unlockRestrain until the slot is empty, so with UD_blockSlotUpdate set this
    ; must always reach the parent; a failed token injection is only traced.
    Bool loc_tokenReady = RemovalToken && UDCDmain && UDCDmain.UD_QuestKeywords
    if loc_tokenReady && !UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
        Keyword[] loc_tokens = new Keyword[1]
        loc_tokens[0] = RemovalToken
        UDCDmain.InjectQuestKeywords(loc_tokens)
        Debug.Trace("GooBelt: injected removal token on demand")
        loc_tokenReady = UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
    endif

    if !loc_tokenReady
        Debug.Trace("GooBelt: removal token missing for unlock")
        if !loc_force
            return
        endif
    endif

    Debug.Trace("GooBelt: authorized unlock")
    parent.unlockRestrain(abForceDestroy, abWaitForRemove, bEvolution)
EndFunction

; Only UD's key minigame/NPC key path reaches here. The flag covers its synchronous unlockRestrain call.
Function _keyUnlockDevice()
    _keyUnlockActive = True
    parent._keyUnlockDevice()
    _keyUnlockActive = False
EndFunction

; Finishes a removal UD abandoned, with the same DD call UD's own unlock makes. UD's minigame() reaches this
; without running _keyUnlockDevice, so holding the Soul Key is the only authorization available here.
Function RecoverStaleUnlock(Actor akWearer, Bool abAuthorized, Bool abForceDestroy)
    Bool loc_hasKey = zad_deviceKey && akWearer.GetItemCount(zad_deviceKey) > 0
    if !abAuthorized && (!loc_hasKey || IsLockoutSealed())
        Debug.Trace("GooBelt: stale unlocked belt left on (no Soul Key, or sealed)")
        return
    endif

    Debug.Trace("GooBelt: finishing the removal of a belt UD already marked unlocked")
    libs.RemoveQuestDevice(akWearer, deviceInventory, deviceRendered, UD_DeviceKeyword, RemovalToken, zad_DestroyOnRemove || hasModifier("DOR") || abForceDestroy)
EndFunction
