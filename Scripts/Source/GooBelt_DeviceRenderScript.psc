Scriptname GooBelt_DeviceRenderScript extends UD_CustomDevice_RenderScript
; Base for all our rendered devices: inescapable, sealed by the Warded lockout, the Goo Evolution lock or The Pure Goo
; Belt lock, and removed only by the Soul Key (UD's key unlock), UD's own maintenance or our scripted removals. It
; extends the generic UD base rather than UD's typed scripts, whose tie-up or hood behavior these devices must not
; have, so every device is inert (no activation). Relies on the explicit properties below rather than the UD
; boilerplate overrides.

Keyword Property RemovalToken Auto

; True only while UD's own key unlock (_keyUnlockDevice) runs. Holding a Soul Key is not enough: UD's
; modifier and debug per-device unlocks also call unlockRestrain and must not remove this device.
Bool _keyUnlockActive = False

; False on the bondage mode devices: no Soul Key, lockpick or repair route removes it (bondage mode and our own
; scripted removals do). The menu entries are always hidden and UD's own maintenance pass still works.
Bool Property KeyUnlockable = True Auto

; Set only on the Warded rendered devices. While the wearer is sealed the Locks button and the key, lockpick and repair
; minigames are removed. Expiry changes nothing else: the Soul Key is still needed afterward.
Bool Property ObeysWardedLockout = False Auto

; Set on the Abadon Master's summoned gear: no UD/DD removal while its contract is active. The MCM's scripted removal
; authorizes the unlock, so it still works after the contract ends.
Bool Property ObeysAbadonLock = False Auto

; Set only on the Warded devices: the Special menu offers to extend the lockout, with the duration picker
; WardedLockoutMsg. The monitor is looked up at runtime (GooBelt_Utils), never linked: the Goo-Steel items
; carry no monitor property.
Bool Property HasWardedMenu = False Auto
Message Property WardedLockoutMsg Auto
; Set only on the Warded arm cuffs, whose tie-up is the invisible binding. Only marks them: the arm release button is on every
; Warded piece's menu (AddWardedMenu), so the binding, which has no inventory entry, can be released from any of them.
Bool Property TiesArms = False Auto

; Button indices of the Special menu (GooBelt_WardedSpecialMsg) and of the duration picker. Message.Show returns
; the absolute index, hidden buttons included, so these follow the MESG button order. Each button is shown by the
; UDCDmain.currentDeviceMenu_switchN its MESG condition reads (see AddWardedMenu): engage 1, release bondage mode 2,
; remove gag 6, release arms 4, extend 3, start lockout 5. The gag and arms buttons are the shared bondage menu's, repeated here.
Int Property MenuEngage = 0 AutoReadOnly
Int Property MenuReleaseBondage = 1 AutoReadOnly
Int Property MenuWardedGag = 2 AutoReadOnly
Int Property MenuWardedArms = 3 AutoReadOnly
Int Property MenuExtend = 4 AutoReadOnly
Int Property MenuStartLockout = 5 AutoReadOnly
; Button indices of the gag and arm restraints' shared Special menu (GooBelt_BondageSpecialMsg), shown by switch 2 and switch 1.
Int Property MenuBondageGag = 0 AutoReadOnly
Int Property MenuBondageArms = 1 AutoReadOnly
Int Property PickUpToDay = 0 AutoReadOnly
Int Property PickOneToThreeDays = 1 AutoReadOnly
Int Property PickThreeToSevenDays = 2 AutoReadOnly
Int Property PickOneToTwoWeeks = 3 AutoReadOnly

; Set only on the evolving belt and the Warded belt. While the Goo Evolution quest runs the
; wearer's EvolutionLockedKey flag seals them exactly like a Warded lockout.
Bool Property ObeysEvolutionLock = False Auto

; Set only on the prototype Soul-Goo belt (The Pure Goo Belt quest). While the quest runs the wearer's PureGooLockedKey
; flag seals it exactly like a Warded lockout.
Bool Property ObeysPureGooLock = False Auto

; Set only on the player's spare suit (The Pure Goo Suit quest). While the quest runs, or until Nicole removes the suit, the
; wearer's PureGooSuitLockedKey flag seals it exactly like a Warded lockout.
Bool Property ObeysPureGooSuitLock = False Auto

; Set only on Nicole's own devices: they are sealed against every actor and only our authorized removals take them off. UD's
; "unlock all" flag (UD_blockSlotUpdate) does not authorize a removal either. UD sets that flag only around its own debug
; "Unlock all" (UD_CustomDevice_NPCSlot.removeAllDevices) and its slot maintenance skips an actor that has it, so ordinary
; slot updates, which only re-render, never need it.
Bool Property NicoleOnly = False Auto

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
    return GooBelt_Utils.IsRemovalAuthorized(akWearer)
EndFunction

Bool Function IsLockoutSealed()
    Actor loc_wearer = GetWearer()
    if ObeysWardedLockout && GooBelt_WardedMonitorScript.IsSealed(loc_wearer)
        return True
    endif
    if ObeysEvolutionLock && GooBelt_EvolutionQuestScript.IsLocked(loc_wearer)
        return True
    endif
    if ObeysPureGooLock && GooBelt_PureGooBeltQuestScript.IsLocked(loc_wearer)
        return True
    endif
    if ObeysPureGooSuitLock && GooBelt_PureGooSuitQuestScript.IsLocked(loc_wearer)
        return True
    endif
    ; The player's Abadon Master holds the nine Abadon Steel pieces while its contract runs. Gate it like the Warded seal so
    ; a follower's Warded piece is not affected, and leave the AB belt/pet suit alone (they do not obey the Warded lockout).
    if ObeysAbadonLock
        GooBelt_AbadonMasterScript loc_ab = GooBelt_Utils.AbadonMaster()
        if loc_ab && loc_ab.IsActive() && loc_wearer == Game.GetPlayer()
            return True
        endif
    endif
    return False
EndFunction

; True while UD's own "Unlock all" runs on the wearer, which forces the removal unless the device is Nicole's.
Bool Function IsUdForcedRemoval(Actor akWearer)
    return !NicoleOnly && akWearer && StorageUtil.GetIntValue(akWearer, GooBelt_Utils.UdBlockSlotUpdateKey()) == 1
EndFunction

Function SealMenu()
    ; The time-lock bits and UD_LockList are left alone; only the menu entries go.
    UDCDmain.currentDeviceMenu_allowLockMenu = False
    UDCDmain.currentDeviceMenu_allowkey = False
    UDCDmain.currentDeviceMenu_allowlockpick = False
    UDCDmain.currentDeviceMenu_allowlockrepair = False
EndFunction

; UD resets the switches before the menu init hooks run, so they are set here. Only the player's own devices
; offer them. Bondage mode can be engaged when it is off, but only once Nicole has released the first lockout (Trapped
; in Wards stage 20; before that she engages it herself in her release reply). When it is on it can be released
; outside a lockout. A lockout can be started while none runs and extended while one does; both are hidden while
; Nicole holds the rolls. The gag and arms release buttons follow the shared bondage menu's rules (AddBondageReleaseButtons) and
; are offered on every Warded piece, lockout or not.
Function AddWardedMenu()
    Actor loc_player = Game.GetPlayer()
    if !HasWardedMenu || GetWearer() != loc_player
        return
    endif

    GooBelt_WardedMonitorScript loc_monitor = GooBelt_Utils.WardedMonitor()
    if !GooBelt_Utils.IsBondageActive(loc_player)
        if loc_monitor && loc_monitor.NicoleReleasedFirstLockout()
            UDCDmain.currentDeviceMenu_switch1 = True
            UDCDmain.currentDeviceMenu_allowSpecialMenu = True
        endif
    else
        if !GooBelt_WardedMonitorScript.IsSealed(loc_player)
            UDCDmain.currentDeviceMenu_switch2 = True
            UDCDmain.currentDeviceMenu_allowSpecialMenu = True
        endif
    endif

    if loc_monitor && loc_monitor.CanExtendManually()
        if GooBelt_WardedMonitorScript.IsSealed(loc_player)
            UDCDmain.currentDeviceMenu_switch3 = True
        else
            UDCDmain.currentDeviceMenu_switch5 = True
        endif
        UDCDmain.currentDeviceMenu_allowSpecialMenu = True
    endif

    AddBondageReleaseButtons(True)
EndFunction

; The Special menu of the goo's gag and arm restraints (GooBelt_BondageSpecialMsg): each button shows only while the goo's device of
; that type is worn and not already released or freed (the wearer can then take it off for an hour). No free hands are needed and a
; Warded lockout does not matter. Only the player's own devices, and only while bondage mode is on. A device already released by
; hand says when the goo takes hold again. Both the wearer's and a helper's menu come here.
Function SetBondageMenuSwitches()
    AddBondageReleaseButtons(False)
EndFunction

; Shows the gag and arms release buttons and the minutes-left notices, for the shared bondage menu (switches 2 and 1) or, with
; abWarded, for the Warded pieces' menu (switches 6 and 4). The one place that decides when the buttons apply.
Function AddBondageReleaseButtons(Bool abWarded)
    Actor loc_player = Game.GetPlayer()
    GooBelt_BondageMonitorScript loc_bondage = GooBelt_Utils.BondageMonitor()
    if GetWearer() != loc_player || !loc_bondage || !GooBelt_Utils.IsBondageActive(loc_player)
        return
    endif
    if loc_bondage.CanRemoveGag()
        if abWarded
            UDCDmain.currentDeviceMenu_switch6 = True
        else
            UDCDmain.currentDeviceMenu_switch2 = True
        endif
        UDCDmain.currentDeviceMenu_allowSpecialMenu = True
    endif
    if loc_bondage.CanReleaseArms()
        if abWarded
            UDCDmain.currentDeviceMenu_switch4 = True
        else
            UDCDmain.currentDeviceMenu_switch1 = True
        endif
        UDCDmain.currentDeviceMenu_allowSpecialMenu = True
    endif
    GooBelt_Utils.NotifyMinutesLeft("The goo will gag you again in about ", loc_bondage.GagReturnAt())
    GooBelt_Utils.NotifyMinutesLeft("The goo will bind your arms again in about ", loc_bondage.ArmsReturnAt())
EndFunction

; Runs one of the shared bondage menu's buttons. The device comes off on the monitor's next pass, not here: this runs inside the
; device's own menu. True closes the menu; Back and a button that does not apply leave it open.
Bool Function HandleBondageMenuChoice(Int aiChoice)
    GooBelt_BondageMonitorScript loc_bondage = GooBelt_Utils.BondageMonitor()
    Actor loc_player = Game.GetPlayer()
    if !loc_bondage || GetWearer() != loc_player || !GooBelt_Utils.IsBondageActive(loc_player)
        return False
    endif
    if aiChoice == MenuBondageGag
        loc_bondage.RemoveGagManually()
        return True
    elseif aiChoice == MenuBondageArms
        loc_bondage.ReleaseArmsManually()
        return True
    endif
    return False
EndFunction

; Runs one of the Warded Special menu's buttons: the bondage mode ones, the gag and arms releases or the lockout extension. True closes the device menu. Both menu
; paths (the wearer's and a helper's) come here: a helper may do exactly what the wearer may.
Bool Function ProcessWardedChoice(Int aiChoice)
    GooBelt_BondageMonitorScript loc_bondage = GooBelt_Utils.BondageMonitor()
    Actor loc_player = Game.GetPlayer()
    if aiChoice == MenuExtend || aiChoice == MenuStartLockout
        return ExtendWardedLockout()
    elseif aiChoice == MenuWardedGag
        return HandleBondageMenuChoice(MenuBondageGag)
    elseif aiChoice == MenuWardedArms
        return HandleBondageMenuChoice(MenuBondageArms)
    endif
    if !loc_bondage || GetWearer() != loc_player
        return False
    endif

    if aiChoice == MenuEngage
        loc_bondage.EngageBondage(loc_player)
    elseif aiChoice == MenuReleaseBondage
        ; Refused while sealed, whatever the menu showed.
        loc_bondage.ReleaseBondage(loc_player, False)
    else
        return False
    endif
    return True
EndFunction

; Shows the duration picker and starts or extends the lockout. True closes the device menu, which Back must not do.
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
    if HasWardedMenu && msgChoice >= MenuEngage && msgChoice <= MenuStartLockout
        return ProcessWardedChoice(msgChoice)
    endif
    return parent.proccesSpecialMenu(msgChoice)
EndFunction

; A companion helping the wearer may use the same buttons under the same rules.
Bool Function proccesSpecialMenuWH(Actor akSource, Int msgChoice)
    if HasWardedMenu && msgChoice >= MenuEngage && msgChoice <= MenuStartLockout
        return ProcessWardedChoice(msgChoice)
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
    Bool loc_force = IsUdForcedRemoval(loc_wearer)

    ; A device without a key route (KeyUnlockable false) ignores _keyUnlockActive.
    Bool loc_keyAllowed = _keyUnlockActive && KeyUnlockable

    if !loc_scripted && !loc_keyAllowed && !loc_force
        Debug.Trace("GooBelt: blocked unauthorized unlockRestrain of " + getDeviceName() + " (not a key unlock)")
        return
    endif

    ; Refuse even during a key unlock while sealed (Warded lockout or the Goo Evolution quest lock).
    ; UD's own maintenance (UD_blockSlotUpdate) and our scripted removals stay allowed.
    if !loc_scripted && loc_wearer && IsLockoutSealed() && !loc_force
        Debug.Trace("GooBelt: refused unlockRestrain of " + getDeviceName() \
            + " while a lockout or the Goo Evolution quest lock is active")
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
    Bool loc_tracked = loc_wearer && deviceInventory
    if loc_tracked
        ; The repair skips a device with this set, so it cannot re-lock one that is being taken off on purpose. The
        ; record is forgotten for the duration too, in case a path ignores the flag.
        GooBelt_Utils.SetDeviceRemovalInProgress(loc_wearer, deviceInventory)
        GooBelt_Utils.ForgetLockedDevice(loc_wearer, deviceInventory)
    endif
    parent.unlockRestrain(abForceDestroy, abWaitForRemove, bEvolution)
    if loc_tracked
        GooBelt_Utils.ClearDeviceRemovalInProgress(loc_wearer, deviceInventory)
        ; A removal UD aborted keeps its record, so the repair can still see the worn device. The rendered copy is the
        ; device's presence; the inventory item may deliberately outlive a non-destroy removal for the quest to clear.
        Bool loc_gone
        if deviceRendered
            loc_gone = loc_wearer.GetItemCount(deviceRendered) == 0
        else
            loc_gone = loc_wearer.GetItemCount(deviceInventory) == 0
        endif
        if loc_gone
            ; The temper record goes with a key unlock. Not on UDEvent_DeviceUnlocked: the jail repair's stale-entry cleanup sends it too.
            StorageUtil.UnsetFloatValue(loc_wearer, GooBelt_Utils.TemperRecordKey(deviceInventory))
        else
            GooBelt_Utils.RecordLockedDevice(loc_wearer, deviceInventory)
            Debug.Trace("GooBelt: unlock of " + getDeviceName() + " did not remove it; lock record kept")
        endif
    endif
EndFunction

; Only UD's key minigame/NPC key path reaches here. The flag covers its synchronous unlockRestrain call.
Function _keyUnlockDevice()
    _keyUnlockActive = True
    parent._keyUnlockDevice()
    _keyUnlockActive = False
EndFunction
