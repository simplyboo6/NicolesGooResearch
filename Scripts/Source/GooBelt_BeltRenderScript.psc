Scriptname GooBelt_BeltRenderScript extends GooBelt_DeviceRenderScript
; Serves the Warded belt, the evolving belt and the prototype Soul-Goo belt, the only devices with scripted removals and
; spell-damage tracking.

; Set only on the evolving belt's rendered record. The quest totals the magic damage UD reports.
GooBelt_EvolutionQuestScript Property EvolutionQuest Auto
; Set only on the prototype Soul-Goo belt's rendered record. The Pure Goo Belt quest totals the same damage.
GooBelt_PureGooBeltQuestScript Property PureGooQuest Auto

Function InitPost()
    parent.InitPost()
    UD_DeviceType = "Belt"
EndFunction

Function onSpellHitPost(Form source, Float afDamage = -1.0)
    parent.onSpellHitPost(source, afDamage)
    ; UD only reports hostile Destruction spells and enchantments with afDamage > 0.
    Bool loc_exposed = (EvolutionQuest || PureGooQuest) && !IsUnlocked && afDamage > 0.0 && GetWearer() == Game.GetPlayer()
    if EvolutionQuest && loc_exposed
        EvolutionQuest.AddExposure(afDamage)
    endif
    if PureGooQuest && loc_exposed
        PureGooQuest.AddExposure(afDamage)
    endif
EndFunction

Function unlockRestrain(bool abForceDestroy = false, bool abWaitForRemove = True, Bool bEvolution = False)
    Actor loc_wearer = GetWearer()

    ; UD can leave this script marked unlocked while the belt is still worn, after which its unlockRestrain aborts
    ; forever and "Unlock all" loops on it. Seen after a Goo Evolution removal; the cause is not yet known.
    if IsUnlocked && loc_wearer && deviceRendered && loc_wearer.IsEquipped(deviceRendered)
        Bool loc_force = IsUdForcedRemoval(loc_wearer)
        RecoverStaleUnlock(loc_wearer, IsScriptedRemoval(loc_wearer) || loc_force, abForceDestroy)
        return
    endif

    parent.unlockRestrain(abForceDestroy, abWaitForRemove, bEvolution)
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
    GooBelt_Utils.SetDeviceRemovalInProgress(akWearer, deviceInventory)
    libs.RemoveQuestDevice(akWearer, deviceInventory, deviceRendered, UD_DeviceKeyword, RemovalToken, \
        zad_DestroyOnRemove || hasModifier("DOR") || abForceDestroy)
    GooBelt_Utils.ClearDeviceRemovalInProgress(akWearer, deviceInventory)
    ; This path bypasses the base's cleanup, so the lock and temper records are dropped here once the belt is gone.
    if !deviceRendered || akWearer.GetItemCount(deviceRendered) == 0
        GooBelt_Utils.ForgetLockedDevice(akWearer, deviceInventory)
        StorageUtil.UnsetFloatValue(akWearer, GooBelt_Utils.TemperRecordKey(deviceInventory))
    endif
EndFunction
