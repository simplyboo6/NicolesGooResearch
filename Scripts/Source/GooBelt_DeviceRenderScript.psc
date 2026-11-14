Scriptname GooBelt_DeviceRenderScript extends UD_CustomDevice_RenderScript
; Base for all our rendered devices: inescapable, sealed by the Warded lockout or the Goo Evolution lock, and
; removed only by the Soul Key (UD's key unlock), UD's own maintenance or our scripted removals. It extends the
; generic UD base rather than UD's typed scripts, whose tie-up or hood behaviour these devices must not have, so
; every device is inert (no activation). Relies on the explicit properties below rather than the UD boilerplate
; overrides.

Keyword Property RemovalToken Auto

; True only while UD's own key unlock (_keyUnlockDevice) runs. Holding a Soul Key is not enough: UD's
; modifier and debug per-device unlocks also call unlockRestrain and must not remove this device.
Bool _keyUnlockActive = False

; False only on the Soul-Goo panel gag: no Soul Key, lockpick or repair route removes it (bondage mode and our own
; scripted removals do). The menu entries are always hidden and UD's own maintenance pass still works.
Bool Property KeyUnlockable = True Auto

; Set only on the Warded rendered devices. While the wearer is sealed the Locks button and the
; key, lockpick and repair minigames are removed. Expiry changes nothing else: the Soul Key is
; still needed afterwards.
Bool Property ObeysWardedLockout = False Auto

; Set only on the Warded devices: the Special menu offers to extend the lockout, with the duration picker
; WardedLockoutMsg. The monitor is looked up at runtime (GooBelt_Utils), never linked: the Goo-Steel items
; carry no monitor property.
Bool Property HasWardedMenu = False Auto
Message Property WardedLockoutMsg Auto

; Button indices of the Special menu (GooBelt_WardedSpecialMsg) and of the duration picker. Message.Show returns
; the absolute index, hidden buttons included, so these follow the MESG button order. Extend is shown by
; UDCDmain.currentDeviceMenu_switch3 (see AddWardedMenu), which its MESG condition reads.
Int Property MenuExtend = 0 AutoReadOnly
Int Property PickUpToDay = 0 AutoReadOnly
Int Property PickOneToThreeDays = 1 AutoReadOnly
Int Property PickThreeToSevenDays = 2 AutoReadOnly
Int Property PickOneToTwoWeeks = 3 AutoReadOnly

; Set only on the evolving belt and the Warded belt. While the Goo Evolution quest runs the
; wearer's "GooBelt_EvolutionLocked" flag seals them exactly like a Warded lockout.
Bool Property ObeysEvolutionLock = False Auto

; Our own scripted removals (Goo Evolution) set this player flag around the unlock and clear it
; afterwards; it bypasses both seals.
String Property RemovalAuthorizedKey = "GooBelt_RemovalAuthorized" AutoReadOnly

Function InitPost()
    parent.InitPost()
    ; UD treats "none" like "Share" when it activates a device directly (UDCustomDeviceMain.activateDevice), so
    ; canBeActivated below keeps us out of other devices' Share picks (UD_CustomDevice_NPCSlot).
    UD_ActiveEffectName = "none"
EndFunction

bool Function canBeActivated()
    return False
EndFunction

Function activateDevice()
    ; Modifier outcomes (UD_ModOutcome_ActivateDevice) and the debug menu call this directly, bypassing canBeActivated.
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
    ; Our devices are inescapable; weapon hits and scripted wear must not unlock them.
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

; Whether this removal is one of our own scripted ones, which bypasses both seals and a missing key route.
Bool Function IsScriptedRemoval(Actor akWearer)
    return StorageUtil.GetIntValue(akWearer, RemovalAuthorizedKey, 0) == 1
EndFunction

Bool Function IsLockoutSealed()
    Actor loc_wearer = GetWearer()
    if ObeysWardedLockout && GooBelt_WardedMonitorScript.IsSealed(loc_wearer)
        return True
    endif
    return ObeysEvolutionLock && GooBelt_EvolutionQuestScript.IsLocked(loc_wearer)
EndFunction

Function SealMenu()
    ; The time-lock bits and UD_LockList are left alone; only the menu entries go.
    UDCDmain.currentDeviceMenu_allowLockMenu = False
    UDCDmain.currentDeviceMenu_allowkey = False
    UDCDmain.currentDeviceMenu_allowlockpick = False
    UDCDmain.currentDeviceMenu_allowlockrepair = False
EndFunction

; UD resets the switches before the menu init hooks run, so they are set here. Only the player's own devices
; offer it, and not while Nicole holds the rolls.
Function AddWardedMenu()
    if !HasWardedMenu || GetWearer() != Game.GetPlayer()
        return
    endif

    GooBelt_WardedMonitorScript loc_monitor = GooBelt_Utils.WardedMonitor()
    if loc_monitor && loc_monitor.CanExtendManually()
        UDCDmain.currentDeviceMenu_switch3 = True
        UDCDmain.currentDeviceMenu_allowSpecialMenu = True
    endif
EndFunction

; Shows the duration picker and extends the lockout. True closes the device menu, which Back must not do.
Bool Function ExtendWardedLockout()
    if !WardedLockoutMsg
        return False
    endif

    Float loc_min = 0.0
    Float loc_max = 0.0
    Int loc_pick = WardedLockoutMsg.Show()
    if loc_pick == PickUpToDay
        loc_min = 1.0 / 24.0
        loc_max = 1.0
    elseif loc_pick == PickOneToThreeDays
        loc_min = 1.0
        loc_max = 3.0
    elseif loc_pick == PickThreeToSevenDays
        loc_min = 3.0
        loc_max = 7.0
    elseif loc_pick == PickOneToTwoWeeks
        loc_min = 7.0
        loc_max = 14.0
    else
        return False
    endif

    GooBelt_WardedMonitorScript loc_monitor = GooBelt_Utils.WardedMonitor()
    if !loc_monitor
        return False
    endif
    loc_monitor.ExtendLockoutManually(GetWearer(), loc_min, loc_max)
    return True
EndFunction

Function onDeviceMenuInitPost(bool[] aControl)
    parent.onDeviceMenuInitPost(aControl)
    if !KeyUnlockable || IsLockoutSealed()
        SealMenu()
    endif
    AddWardedMenu()
EndFunction

Function onDeviceMenuInitPostWH(bool[] aControl)
    parent.onDeviceMenuInitPostWH(aControl)
    if !KeyUnlockable || IsLockoutSealed()
        SealMenu()
    endif
    AddWardedMenu()
EndFunction

Bool Function proccesSpecialMenu(Int msgChoice)
    if HasWardedMenu && msgChoice == MenuExtend
        return ExtendWardedLockout()
    endif
    return parent.proccesSpecialMenu(msgChoice)
EndFunction

; A companion helping the wearer may extend the lockout too.
Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    if HasWardedMenu && msgChoice == MenuExtend
        return ExtendWardedLockout()
    endif
    return parent.proccesSpecialMenuWH(akSource, msgChoice)
EndFunction

Int Function LockMinigameAllowed(Float afAccesibility)
    ; Also gates NPC auto-unlock, which would otherwise bypass the hidden menu.
    if !KeyUnlockable || IsLockoutSealed()
        return 0
    endif
    return parent.LockMinigameAllowed(afAccesibility)
EndFunction

Function unlockRestrain(bool abForceDestroy = false, bool abWaitForRemove = True, Bool bEvolution = False)
    Actor loc_wearer = GetWearer()
    Bool loc_scripted = loc_wearer && IsScriptedRemoval(loc_wearer)
    ; UD sets this wearer flag around its own debug "Unlock all".
    Bool loc_force = loc_wearer && StorageUtil.GetIntValue(loc_wearer, "UD_blockSlotUpdate") == 1

    ; A device without a key route (KeyUnlockable false) ignores _keyUnlockActive.
    Bool loc_keyAllowed = _keyUnlockActive && KeyUnlockable

    if !loc_scripted && !loc_keyAllowed && !loc_force
        Debug.Trace("GooBelt: blocked unauthorized unlockRestrain of " + getDeviceName() + " (not a key unlock)")
        return
    endif

    ; Refuse even during a key unlock while sealed (Warded lockout or the Goo Evolution quest lock).
    ; UD's own maintenance (UD_blockSlotUpdate) and our scripted removals stay allowed.
    if !loc_scripted && loc_wearer && IsLockoutSealed() && !loc_force
        Debug.Trace("GooBelt: refused unlockRestrain of " + getDeviceName() + " while a lockout or the Goo Evolution quest lock is active")
        return
    endif

    ; UD's "Unlock all" loops on unlockRestrain until the slot is empty, so with UD_blockSlotUpdate set this
    ; must always reach the parent; a failed token injection is only traced.
    Bool loc_tokenReady = RemovalToken && UDCDmain && UDCDmain.UD_QuestKeywords
    if loc_tokenReady && !UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
        Keyword[] loc_tokens = new Keyword[1]
        loc_tokens[0] = RemovalToken
        UDCDmain.InjectQuestKeywords(loc_tokens)
        Debug.Trace("GooBelt: injected removal token on demand for " + getDeviceName())
        loc_tokenReady = UDCDmain.UD_QuestKeywords.HasForm(RemovalToken)
    endif

    if !loc_tokenReady
        Debug.Trace("GooBelt: removal token missing for unlock of " + getDeviceName())
        if !loc_force
            return
        endif
    endif

    Debug.Trace("GooBelt: authorized unlock of " + getDeviceName())
    parent.unlockRestrain(abForceDestroy, abWaitForRemove, bEvolution)
EndFunction

; Only UD's key minigame/NPC key path reaches here. The flag covers its synchronous unlockRestrain call.
Function _keyUnlockDevice()
    _keyUnlockActive = True
    parent._keyUnlockDevice()
    _keyUnlockActive = False
EndFunction
