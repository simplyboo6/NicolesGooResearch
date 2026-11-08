Scriptname GooBelt_EvolutionQuestScript extends Quest
{Goo Evolution: fits the evolving belt, totals its magic exposure, evolves it into the Warded belt and hands that to Nicole.}

zadLibs Property libs Auto
UDCustomDeviceMain Property UDCDmain Auto

; Devices from UnforgivingDevices.esp, fitted in this order because the belt's rendered keywords
; block plugs and piercings. The plugs and piercing stay on for the rest of the quest.
Armor Property PlugAnalInventory Auto
Armor Property PlugVaginalInventory Auto
Armor Property PiercingInventory Auto
Armor Property EvolvingBeltInventory Auto
Armor Property WardedBeltInventory Auto

; Worn-state keywords. The belt keyword is only used while no other belt is on.
Keyword Property PlugAnalKeyword Auto
Keyword Property PlugVaginalKeyword Auto
Keyword Property PiercingKeyword Auto
Keyword Property BeltKeyword Auto
Keyword Property LockableKeyword Auto

; Console testing: any value above 0 replaces 250 + 25 * level as the threshold.
GlobalVariable Property ThresholdOverride Auto
GlobalVariable Property WardedRecipesUnlocked Auto
Spell Property AnalysisSpell Auto
; UD_ModEvolveHitEffect_SPELL from UnforgivingDevices.esp, the spell UD itself casts on a wearer whose
; device evolves (UD_ModOutcome_Evolution.EvolveExplosion).
Spell Property EvolveExplosion Auto
ReferenceAlias Property NicoleAlias Auto
GooBelt_QuestController Property GooProtection Auto

; Player flags read by the belt render scripts (GooBelt_BeltRenderScript).
String Property LockedKey = "GooBelt_EvolutionLocked" AutoReadOnly
; Set only around our own unlockRestrain/RemoveDevice calls and cleared right after them. Never used
; for lockout counting.
String Property AuthorizedKey = "GooBelt_RemovalAuthorized" AutoReadOnly
; Form flag read by GooBelt_EquipScript.LockDevice: the device whose lock must not count blocked
; devices. Must match GooBelt_EquipScript.SkipLockoutKey.
String Property SkipLockoutKey = "GooBelt_SkipLockoutCount" AutoReadOnly
; Game time, stored on Nicole, at which she swaps to the Warded set.
String Property NicoleSetTimeKey = "GooBelt_NicoleSetTime" AutoReadOnly
; While set on an actor, UD's slot maintenance (removeLostRenderDevices etc.) does not run. UD sets it
; around its own "Unlock all" (UD_CustomDevice_NPCSlot.removeAllDevices).
String Property BlockSlotUpdateKey = "UD_blockSlotUpdate" AutoReadOnly

; Rendered devices UD has finished setting up (UDEvent_DeviceLocked) or removing (UDEvent_DeviceUnlocked) on the
; player. StorageUtil form lists on this quest rather than array members, so an old save's script instance needs no
; new member.
String Property LockedDevicesKey = "GooBelt_EvolutionUDLocked" AutoReadOnly
String Property UnlockedDevicesKey = "GooBelt_EvolutionUDUnlocked" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
String Property UnlockedEventName = "UDEvent_DeviceUnlocked" AutoReadOnly
; Oldest entries are dropped past this, as events for devices this quest never waits on also arrive.
Int Property MaxTrackedDevices = 16 AutoReadOnly

Float Property NicoleSetDelayDays = 1.0 AutoReadOnly
; How long to wait for a device to appear or vanish before carrying on, in real seconds.
Float Property DeviceTimeoutSeconds = 15.0 AutoReadOnly
Float Property DevicePollSeconds = 0.5 AutoReadOnly
; Pause after a removal: DD re-equips a device that an earlier removal unequipped as a side effect
; (zadEquipScript "Caught remove-all"), and that lands a moment later.
Float Property RemoveSettleSeconds = 1.0 AutoReadOnly
Int Property MaxRemoveAttempts = 3 AutoReadOnly
; How long to wait for the dialogue menu to close before showing a notification, in real seconds.
Float Property NotificationFirstDelaySeconds = 1.0 AutoReadOnly
Float Property NotificationMaxWaitSeconds = 30.0 AutoReadOnly
Float Property NotificationPollSeconds = 0.5 AutoReadOnly
; Lets the analysis cast play before the quest moves on.
Float Property AnalysisDelaySeconds = 4.0 AutoReadOnly
; Shortest re-arm, so an update that fires a hair early does not spin.
Float Property MinRearmHours = 0.02 AutoReadOnly

Float _exposure = 0.0
Float _threshold = 0.0
; How many of the 25%, 50% and 75% notifications have been shown.
Int _notified = 0
Bool _fitting = False
Bool _evolving = False
Bool _analysing = False
Bool _completing = False
; A notification is waiting for the dialogue menu to close.
Bool _recipesNotificationPending = False

; Global so the render scripts can call it without a quest reference. The literal must match
; LockedKey, which a global cannot read.
Bool Function IsLocked(Actor akActor) Global
    return akActor && StorageUtil.GetIntValue(akActor, "GooBelt_EvolutionLocked", 0) == 1
EndFunction

; Mod event registrations are not saved, so this runs when fitting starts and on every game load.
Function RegisterUDEvents()
    RegisterForModEvent(LockedEventName, "OnUDDeviceLocked")
    RegisterForModEvent(UnlockedEventName, "OnUDDeviceUnlocked")
EndFunction

; UD sends this once a device is fully initialised, just before InitPostPost.
Event OnUDDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    TrackDevice(LockedDevicesKey, akWearer, akRendered)
EndEvent

; UD sends this at the very end of removing a device, after its own cleanup (belts restore the arousal exposure rate).
Event OnUDDeviceUnlocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    TrackDevice(UnlockedDevicesKey, akWearer, akRendered)
EndEvent

Function TrackDevice(String asKey, Form akWearer, Form akRendered)
    if akWearer != Game.GetPlayer() || !akRendered
        return
    endif
    if StorageUtil.FormListCount(self, asKey) >= MaxTrackedDevices
        StorageUtil.FormListShift(self, asKey)
    endif
    StorageUtil.FormListAdd(self, asKey, akRendered, False)
EndFunction

; Cleared before the call that triggers the event, never between that call and its wait, so a stale event cannot
; satisfy a new wait.
Function ClearTrackedDevices(String asKey)
    StorageUtil.FormListClear(self, asKey)
EndFunction

; Waits for UD to report akInventory's rendered device in the list, consumes the entry and returns True; returns
; False on timeout (plain DD devices that UD does not manage never send the events).
Bool Function WaitForUDEvent(String asKey, Armor akInventory)
    Armor loc_rendered = None
    if libs && akInventory
        loc_rendered = libs.GetRenderedDevice(akInventory)
    endif
    if !loc_rendered
        return False
    endif

    Float loc_waited = 0.0
    while StorageUtil.FormListFind(self, asKey, loc_rendered) < 0 && loc_waited < DeviceTimeoutSeconds
        Utility.Wait(DevicePollSeconds)
        loc_waited += DevicePollSeconds
    endwhile

    if StorageUtil.FormListFind(self, asKey, loc_rendered) < 0
        return False
    endif
    StorageUtil.FormListRemove(self, asKey, loc_rendered, True)
    return True
EndFunction

Function StartFitting()
    Actor loc_player = Game.GetPlayer()
    if GetStage() != 0 || _fitting
        Debug.Trace("GooBelt: Goo Evolution fitting ignored, stage=" + GetStage())
        return
    endif

    ; Re-checked here because the dialogue condition can be stale by the time the line ends.
    if loc_player.WornHasKeyword(LockableKeyword)
        Debug.Trace("GooBelt: Goo Evolution fitting aborted, the player is wearing a restraint")
        return
    endif

    _fitting = True
    Start()
    SetStage(10)
    _exposure = 0.0
    _notified = 0
    Float loc_override = 0.0
    if ThresholdOverride
        loc_override = ThresholdOverride.GetValue()
    endif
    if loc_override > 0.0
        _threshold = loc_override
    else
        _threshold = 250.0 + 25.0 * loc_player.GetLevel()
    endif
    Debug.Trace("GooBelt: Goo Evolution started, threshold=" + _threshold)
    RegisterUDEvents()
    FitAll()
EndFunction

; Every step skips a device that is already worn, so a load in the middle of the fitting can run
; this again.
Function FitAll()
    _fitting = True
    Actor loc_player = Game.GetPlayer()
    StorageUtil.SetIntValue(loc_player, LockedKey, 1)
    FitDevice(loc_player, PlugAnalInventory, PlugAnalKeyword)
    FitDevice(loc_player, PlugVaginalInventory, PlugVaginalKeyword)
    FitDevice(loc_player, PiercingInventory, PiercingKeyword)
    FitDevice(loc_player, EvolvingBeltInventory, BeltKeyword)

    SetStage(20)
    SetObjectiveDisplayed(20, True)
    _fitting = False
EndFunction

Function Briefed()
    if GetStage() != 20
        return
    endif

    SetObjectiveCompleted(20, True)
    SetStage(30)
    SetObjectiveDisplayed(30, True)
EndFunction

; Called by the evolving belt for every hostile Destruction hit UD reports on the player.
Function AddExposure(Float afDamage)
    Int loc_stage = GetStage()
    if (loc_stage != 20 && loc_stage != 30) || _evolving || _threshold <= 0.0
        return
    endif

    _exposure += afDamage
    Debug.Trace("GooBelt: Goo Evolution exposure " + _exposure + " / " + _threshold + " (+" + afDamage + ")")

    Int loc_tier = ((_exposure / _threshold) * 4.0) as Int
    while _notified < 3 && _notified < loc_tier
        _notified += 1
        if _notified == 1
            Debug.Notification("The belt feels faintly warm against your skin.")
        elseif _notified == 2
            Debug.Notification("The belt hums with a low heat, and the goo shifts beneath the steel.")
        else
            Debug.Notification("The belt throbs with heat, the goo straining as if it is about to burst.")
        endif
    endwhile

    if _exposure >= _threshold
        _evolving = True
        Evolve()
    endif
EndFunction

; Replaces the evolving belt with the Warded belt, like UD's own evolution outcome
; (UD_ModOutcome_Evolution: destroy the device, cast EvolveExplosion, lock the new device). The plugs
; and piercing are deliberately left on: the Warded belt is locked over them. Each step checks what is
; worn, so running it again after an interrupted attempt carries on.
Function Evolve()
    Actor loc_player = Game.GetPlayer()
    Debug.Trace("GooBelt: Goo Evolution threshold reached; evolving")
    ; Cleared right after the removal; a lock must never run with it set.
    StorageUtil.SetIntValue(loc_player, AuthorizedKey, 1)
    ; Cleared below on the only path out of this function; OnGameLoaded clears it after an interrupted run.
    StorageUtil.SetIntValue(loc_player, BlockSlotUpdateKey, 1)

    RemoveDevice(loc_player, EvolvingBeltInventory, BeltKeyword, True)
    ; DD can re-equip the belt after a removal; check again and retry.
    EnsureRemoved(loc_player, EvolvingBeltInventory, BeltKeyword)

    ; Cleared before the new belt so UD registers it normally.
    StorageUtil.UnSetIntValue(loc_player, BlockSlotUpdateKey)
    StorageUtil.SetIntValue(loc_player, AuthorizedKey, 0)

    if IsDevicePresent(loc_player, EvolvingBeltInventory, BeltKeyword, True)
        ; Stage and exposure stay, so a later hit calls Evolve again.
        Debug.Trace("GooBelt: Goo Evolution could not remove the evolving belt; staying at stage " + GetStage() + " to retry on the next hit")
        _evolving = False
        return
    endif

    if EvolveExplosion
        Debug.Trace("GooBelt: Goo Evolution casting " + EvolveExplosion + " on the player")
        EvolveExplosion.Cast(loc_player)
    else
        Debug.Trace("GooBelt: Goo Evolution has no EvolveExplosion spell")
    endif

    ; Lock and move on, like UD_ModOutcome_Evolution: waiting for the belt to be worn delayed the stage by
    ; ~50 s when the Papyrus VM was overloaded in combat. The skip key names the Warded belt, and
    ; GooBelt_EquipScript.LockDevice consumes it only when it really equips that belt, so the plugs and
    ; piercing beneath cannot start a lockout however late the lock runs.
    Bool loc_locked = False
    if WardedBeltInventory && BeltKeyword && !loc_player.WornHasKeyword(BeltKeyword)
        StorageUtil.SetFormValue(loc_player, SkipLockoutKey, WardedBeltInventory)
        ClearTrackedDevices(LockedDevicesKey)
        libs.LockDevice(loc_player, WardedBeltInventory)
        loc_locked = True
    else
        Debug.Trace("GooBelt: Goo Evolution has no Warded belt to fit (already worn or properties missing)")
    endif
    Debug.Notification("The Goo-Steel Chastity Belt has evolved into the Warded Goo-Steel Chastity Belt!")

    SetStage(40)
    ; Exposure counts from stage 20, so the belt can evolve before the briefing completed objective 20.
    SetObjectiveCompleted(20, True)
    SetObjectiveCompleted(30, True)
    SetObjectiveDisplayed(40, True)
    _evolving = False

    ; Only a safety net now: traces if the belt never appears. The skip key is not cleared here, as
    ; LockDevice may still run late; OnGameLoaded clears it once the belt is worn.
    if loc_locked
        WaitForDevice(loc_player, WardedBeltInventory, BeltKeyword)
    endif
EndFunction

; Nicole casts the analysis spell at the player; akCaster is the actor who spoke the dialogue line.
Function BeginAnalysis(Actor akCaster)
    if GetStage() != 40 || _analysing
        return
    endif

    _analysing = True
    Actor loc_nicole = akCaster
    if !loc_nicole
        Debug.Trace("GooBelt: Goo Evolution analysis has no speaker; falling back to the Nicole alias")
        loc_nicole = NicoleAlias.GetActorReference()
    endif

    if loc_nicole && AnalysisSpell
        Debug.Trace("GooBelt: Goo Evolution " + loc_nicole + " casts " + AnalysisSpell + " at the player")
        AnalysisSpell.Cast(loc_nicole, Game.GetPlayer())
    else
        Debug.Trace("GooBelt: Goo Evolution analysis cast skipped, caster=" + loc_nicole + " spell=" + AnalysisSpell)
    endif

    ; Lets the cast play before the next objective appears.
    Utility.Wait(AnalysisDelaySeconds)
    SetObjectiveCompleted(40, True)
    SetStage(50)
    SetObjectiveDisplayed(50, True)
    _analysing = False
EndFunction

; Nicole releases the player: she takes the Warded belt, the recipes unlock and the quest ends.
Function Complete()
    if GetStage() != 50 || _completing
        return
    endif

    _completing = True
    Actor loc_player = Game.GetPlayer()
    Actor loc_nicole = NicoleAlias.GetActorReference()
    StorageUtil.SetIntValue(loc_player, AuthorizedKey, 1)
    ; Not destroyed: the belt stays in the inventory so it can be handed to Nicole.
    RemoveDevice(loc_player, WardedBeltInventory, BeltKeyword, False)
    StorageUtil.SetIntValue(loc_player, AuthorizedKey, 0)

    if loc_player.WornHasKeyword(BeltKeyword)
        ; Stay at stage 50 so the topic can be offered again.
        Debug.Trace("GooBelt: Goo Evolution could not remove the Warded belt; staying at stage 50 to retry")
        _completing = False
        return
    endif

    StorageUtil.UnSetFormValue(loc_player, SkipLockoutKey)
    StorageUtil.SetIntValue(loc_player, LockedKey, 0)

    ; Not handed to Nicole: until her swap comes due (a game day) it would sit unequipped in her
    ; inventory where it could be pickpocketed. GooBelt_QuestController.WearNicolePiece adds her own copy
    ; when the set is due.
    Int loc_count = loc_player.GetItemCount(WardedBeltInventory)
    if loc_count > 0
        loc_player.RemoveItem(WardedBeltInventory, loc_count, True)
    endif

    if WardedRecipesUnlocked && WardedRecipesUnlocked.GetValue() < 1
        WardedRecipesUnlocked.SetValue(1)
        Debug.Trace("GooBelt: GooBelt_WardedRecipesUnlocked set to " + WardedRecipesUnlocked.GetValue())
        ; A notification shown while the dialogue menu is open is lost, so it waits for the menu to close.
        _recipesNotificationPending = True
        RegisterForSingleUpdate(NotificationFirstDelaySeconds)
    endif

    if loc_nicole
        StorageUtil.SetFloatValue(loc_nicole, NicoleSetTimeKey, Utility.GetCurrentGameTime() + NicoleSetDelayDays)
        ArmNicoleSetTimer()
    endif

    SetObjectiveCompleted(50, True)
    SetStage(100)
    _completing = False
EndFunction

Event OnUpdate()
    if !_recipesNotificationPending
        return
    endif

    Float loc_waited = 0.0
    ; WaitMenuMode, not Wait: Wait does not advance while a menu is open.
    while UI.IsMenuOpen("Dialogue Menu") && loc_waited < NotificationMaxWaitSeconds
        Utility.WaitMenuMode(NotificationPollSeconds)
        loc_waited += NotificationPollSeconds
    endwhile

    _recipesNotificationPending = False
    Debug.Trace("GooBelt: Goo Evolution recipe notification shown after waiting " + loc_waited + "s for the dialogue menu")
    Debug.Notification("Nicole's findings have unlocked the Warded Goo-Steel recipes.")
EndEvent

; True once Nicole should be wearing the Warded set.
Bool Function WardedSetDue()
    if GetStage() < 100
        return False
    endif

    Actor loc_nicole = NicoleAlias.GetActorReference()
    if !loc_nicole
        return False
    endif

    Float loc_due = StorageUtil.GetFloatValue(loc_nicole, NicoleSetTimeKey, 0.0)
    return loc_due > 0.0 && Utility.GetCurrentGameTime() >= loc_due
EndFunction

Function ArmNicoleSetTimer()
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if !loc_nicole
        return
    endif

    Float loc_due = StorageUtil.GetFloatValue(loc_nicole, NicoleSetTimeKey, 0.0)
    if loc_due <= 0.0
        return
    endif

    Float loc_hours = (loc_due - Utility.GetCurrentGameTime()) * 24.0
    if loc_hours < MinRearmHours
        loc_hours = MinRearmHours
    endif
    RegisterForSingleUpdateGameTime(loc_hours)
EndFunction

Event OnUpdateGameTime()
    if GetStage() < 100 || !GooProtection
        return
    endif

    if WardedSetDue()
        GooProtection.EquipNicoleSet()
    else
        ArmNicoleSetTimer()
    endif
EndEvent

; The player alias calls this on every load. Skyrim saves active Papyrus stacks and resumes them
; (reasoned, unverified), so a guard that is set means its thread is still in flight and is left alone.
; A step is resumed only when its guard is False, and transient flags are cleared only when the thread
; that owns them is not running.
Function OnGameLoaded()
    Actor loc_player = Game.GetPlayer()
    RegisterUDEvents()
    ; Events from before the load cannot satisfy a wait that starts after it.
    ClearTrackedDevices(LockedDevicesKey)
    ClearTrackedDevices(UnlockedDevicesKey)
    Int loc_stage = GetStage()
    if loc_stage >= 100
        if !_completing
            StorageUtil.SetIntValue(loc_player, AuthorizedKey, 0)
        endif
        if GooProtection
            GooProtection.EquipNicoleSet()
        endif
        ArmNicoleSetTimer()
        if _recipesNotificationPending
            RegisterForSingleUpdate(NotificationFirstDelaySeconds)
        endif
        return
    endif

    if loc_stage == 10
        if !_fitting
            FitAll()
        endif
        return
    endif

    if loc_stage >= 20
        if !_evolving && !_completing
            StorageUtil.SetIntValue(loc_player, AuthorizedKey, 0)
        endif
        if !_evolving
            ; A save made mid-removal would otherwise leave UD's slot maintenance blocked.
            StorageUtil.UnSetIntValue(loc_player, BlockSlotUpdateKey)
            ; The lock has run once the Warded belt is worn; until then a late LockDevice still needs the key.
            if loc_stage >= 40 && loc_player.WornHasKeyword(BeltKeyword)
                StorageUtil.UnSetFormValue(loc_player, SkipLockoutKey)
            endif
        endif
        ; A save made mid-evolution that lost its thread; the next hit would also finish the job.
        if !_evolving && loc_stage < 40 && _threshold > 0.0 && _exposure >= _threshold
            _evolving = True
            Evolve()
        endif
    endif
EndFunction

; Locks a device and waits until it is worn, or traces if it never appears.
Function FitDevice(Actor akActor, Armor akInventory, Keyword akKeyword)
    if !akInventory || !akKeyword
        Debug.Trace("GooBelt: Goo Evolution cannot fit a device (inventory item or keyword missing)")
        return
    endif

    if akActor.WornHasKeyword(akKeyword)
        Debug.Trace("GooBelt: Goo Evolution fit skipped, " + akInventory + " already worn")
        return
    endif

    ClearTrackedDevices(LockedDevicesKey)
    libs.LockDevice(akActor, akInventory)
    WaitForDevice(akActor, akInventory, akKeyword)
EndFunction

; Waits until UD reports the device fully set up (UDEvent_DeviceLocked), so the next device is not locked while UD is
; still initialising this one. Falls back to the worn check, bounded by DeviceTimeoutSeconds, for plain DD devices.
Function WaitForDevice(Actor akActor, Armor akInventory, Keyword akKeyword)
    if WaitForUDEvent(LockedDevicesKey, akInventory)
        Debug.Trace("GooBelt: Goo Evolution fitted " + akInventory + " (UD finished setting it up)")
        return
    endif

    Debug.Trace("GooBelt: Goo Evolution got no UD " + LockedEventName + " event for " + akInventory + "; checking the worn state")
    if akActor.WornHasKeyword(akKeyword)
        Debug.Trace("GooBelt: Goo Evolution fitted " + akInventory)
    else
        Debug.Trace("GooBelt: Goo Evolution timed out fitting " + akInventory)
    endif
EndFunction

; True while the device is still on the actor. The inventory item only counts when the device is
; being destroyed: a kept device (Complete) is expected to stay in the inventory.
Bool Function IsDevicePresent(Actor akActor, Armor akInventory, Keyword akKeyword, Bool abDestroy)
    return akActor.WornHasKeyword(akKeyword) || (abDestroy && akActor.GetItemCount(akInventory) > 0)
EndFunction

; Unlocks a worn device through UD (so the render script runs its own removal) and waits until it is
; neither worn nor, when destroyed, in the inventory. The worn keyword alone is not enough: DD can
; re-equip the device straight after (see RemoveSettleSeconds). The evolution flag tells UD to skip
; the device's unlock rewards.
Function RemoveDevice(Actor akActor, Armor akInventory, Keyword akKeyword, Bool abDestroy)
    if !akInventory || !akKeyword || !IsDevicePresent(akActor, akInventory, akKeyword, abDestroy)
        return
    endif

    ; Cleared before the removal that triggers the event.
    ClearTrackedDevices(UnlockedDevicesKey)
    Bool loc_expectEvent = False
    if akActor.WornHasKeyword(akKeyword)
        UD_CustomDevice_RenderScript loc_device = None
        if UDCDmain
            loc_device = UDCDmain.getDeviceByInventory(akActor, akInventory)
        endif

        if loc_device
            loc_expectEvent = True
            loc_device.unlockRestrain(abDestroy, True, True)
        else
            ; No DD fallback: every device passed here is ours and carries zad_QuestItem, which
            ; zadlibs_UDPatch.UnlockDevice refuses.
            Debug.Trace("GooBelt: Goo Evolution found no UD script for " + akInventory + "; cannot remove it")
        endif
    else
        ; Not worn, but the inventory item is left over.
        Int loc_left = akActor.GetItemCount(akInventory)
        Debug.Trace("GooBelt: Goo Evolution removing " + loc_left + " leftover " + akInventory + " from the inventory")
        akActor.RemoveItem(akInventory, loc_left, True)
    endif

    Float loc_waited = 0.0
    while IsDevicePresent(akActor, akInventory, akKeyword, abDestroy) && loc_waited < DeviceTimeoutSeconds
        Utility.Wait(DevicePollSeconds)
        loc_waited += DevicePollSeconds
    endwhile

    ; UD sends the unlock event after its own cleanup, which the settle only approximated. The settle stays for
    ; devices UD does not manage, where no event comes.
    if loc_expectEvent && WaitForUDEvent(UnlockedDevicesKey, akInventory)
        Debug.Trace("GooBelt: Goo Evolution removed " + akInventory + " (UD finished removing it)")
    else
        if loc_expectEvent
            Debug.Trace("GooBelt: Goo Evolution got no UD " + UnlockedEventName + " event for " + akInventory + "; settling instead")
        endif
        Utility.Wait(RemoveSettleSeconds)
    endif
    if IsDevicePresent(akActor, akInventory, akKeyword, abDestroy)
        Debug.Trace("GooBelt: Goo Evolution timed out removing " + akInventory)
    endif
EndFunction

; Checks a destroyed device is really gone after its removal, and retries the removal if it is not.
Function EnsureRemoved(Actor akActor, Armor akInventory, Keyword akKeyword)
    if !akInventory || !akKeyword
        return
    endif

    Int loc_attempt = 0
    while loc_attempt < MaxRemoveAttempts && IsDevicePresent(akActor, akInventory, akKeyword, True)
        loc_attempt += 1
        Debug.Trace("GooBelt: Goo Evolution retry " + loc_attempt + "/" + MaxRemoveAttempts + " removing " + akInventory)
        RemoveDevice(akActor, akInventory, akKeyword, True)
    endwhile

    if IsDevicePresent(akActor, akInventory, akKeyword, True)
        Debug.Trace("GooBelt: Goo Evolution could not remove " + akInventory + " after " + MaxRemoveAttempts + " attempts")
    else
        Debug.Trace("GooBelt: Goo Evolution verified " + akInventory + " removed")
    endif
EndFunction
