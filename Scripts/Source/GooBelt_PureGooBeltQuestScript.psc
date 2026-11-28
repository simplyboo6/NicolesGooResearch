Scriptname GooBelt_PureGooBeltQuestScript extends Quest
{The Pure Goo Belt: fits the prototype Soul-Goo belt, tests it against concentrated goo, refits it over cursed plugs
 and a piercing, totals its magic exposure (twice the Goo-Steel belt's threshold) and frees the player with the Black
 Soul-Goo belt recipe.}

zadLibs Property libs Auto
UDCustomDeviceMain Property UDCDmain Auto

; Devices from UnforgivingDevices.esp, refitted in this order because the belt's rendered keywords block plugs and
; piercings. The plugs and piercing stay on for the rest of the quest.
Armor Property PlugAnalInventory Auto
Armor Property PlugVaginalInventory Auto
Armor Property PiercingInventory Auto
Armor Property PureGooBeltInventory Auto

; Worn-state keywords. The belt keyword is also what a conflicting device is matched on for every piece.
Keyword Property PlugAnalKeyword Auto
Keyword Property PlugVaginalKeyword Auto
Keyword Property PiercingKeyword Auto
Keyword Property BeltKeyword Auto
Keyword Property LockableKeyword Auto

; The goo Nicole feeds the player (UD_ConcentratedBlackGoo), as in Goo Protection.
Ingredient Property ConcentratedGoo Auto
; Console testing: any value above 0 replaces 2 * (250 + 25 * level) as the threshold.
GlobalVariable Property ThresholdOverride Auto
; Set to 1 when the quest completes; gates the Black Soul-Goo belt recipe.
GlobalVariable Property RecipeUnlocked Auto
; The objectives target this alias.
ReferenceAlias Property NicoleAlias Auto
; Owns the dialogue and Nicole's outfit; EquipNicoleSet puts her into the Soul-Goo outfit from stage 60.
GooBelt_QuestController Property GooProtection Auto

; Rendered devices UD has finished setting up (UDEvent_DeviceLocked) on the player, as a StorageUtil form list on this
; quest.
String Property LockedDevicesKey = "GooBelt_PureGooUDLocked" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
; Oldest entries are dropped past this, as events for devices this quest never waits on also arrive.
Int Property MaxTrackedDevices = 16 AutoReadOnly

; The goo has finished equipping once no device of the player has locked for this long, in real seconds. The wait is
; capped so a goo that equips nothing (every device blocked) cannot hold the quest at stage 30.
Float Property GooSettleSeconds = 5.0 AutoReadOnly
Float Property GooMaxWaitSeconds = 60.0 AutoReadOnly
; How long to wait for the dialogue menu to close before showing a notification, in real seconds.
Float Property NotificationFirstDelaySeconds = 1.0 AutoReadOnly
Float Property NotificationMaxWaitSeconds = 30.0 AutoReadOnly
Float Property NotificationPollSeconds = 0.5 AutoReadOnly
; The absorbed magicka is announced in steps of this many percent.
Int Property StepPercent = 10 AutoReadOnly

Float _exposure = 0.0
Float _threshold = 0.0
; The last 10% step announced, 0 to 10, so a reload does not repeat it.
Int _lastStep = 0
; Real time of the last device UD locked on the player (or of the feeding), read by the goo wait.
Float _lastGooLockTime = 0.0
Bool _fitting = False
Bool _feeding = False
Bool _refitting = False
Bool _finishing = False
Bool _completing = False
; A notification is waiting for the dialogue menu to close.
Bool _recipeNotificationPending = False

; Global so the render script can call it without a quest reference.
Bool Function IsLocked(Actor akActor) Global
    return akActor && StorageUtil.GetIntValue(akActor, GooBelt_Utils.PureGooLockedKey(), 0) == 1
EndFunction

; Mod event registrations are not saved, so this runs when fitting starts and on every game load.
Function RegisterUDEvents()
    RegisterForModEvent(LockedEventName, "OnUDDeviceLocked")
EndFunction

; UD sends this once a device is fully initialized, just before InitPostPost.
Event OnUDDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    GooBelt_Utils.TrackLockedDevice(self, LockedDevicesKey, akWearer, akRendered, MaxTrackedDevices)
    if akWearer == Game.GetPlayer()
        _lastGooLockTime = Utility.GetCurrentRealTime()
    endif
EndEvent

Function StartFitting()
    Actor loc_player = Game.GetPlayer()
    if GetStage() != 0 || _fitting
        Debug.Trace("GooBelt: The Pure Goo Belt fitting ignored, stage=" + GetStage())
        return
    endif

    ; Re-checked here because the dialogue condition can be stale by the time the line ends.
    if loc_player.WornHasKeyword(LockableKeyword)
        Debug.Trace("GooBelt: The Pure Goo Belt fitting aborted, the player is wearing a restraint")
        return
    endif

    if IsRunning()
        Debug.Trace("GooBelt: The Pure Goo Belt fitting ignored, the quest is already running at stage " + GetStage())
        return
    endif

    _fitting = True
    if !Start()
        Debug.Trace("GooBelt: The Pure Goo Belt could not start (an alias did not fill)")
        _fitting = False
        return
    endif
    SetStage(10)
    Debug.Trace("GooBelt: The Pure Goo Belt started")
    RegisterUDEvents()
    FitBelt()
EndFunction

; Skips a belt that is already worn, so a load in the middle of the fitting can run this again. A belt that is still not
; worn after its attempts leaves the quest at stage 10 with the guard cleared, so the next load retries.
Function FitBelt()
    _fitting = True
    Actor loc_player = Game.GetPlayer()
    StorageUtil.SetIntValue(loc_player, GooBelt_Utils.PureGooLockedKey(), 1)
    if !FitPiece(loc_player, PureGooBeltInventory, BeltKeyword)
        Debug.Trace("GooBelt: The Pure Goo Belt could not fit the prototype belt; staying at stage 10 to retry")
        _fitting = False
        return
    endif

    SetStage(20)
    SetObjectiveDisplayed(20, True)
    _fitting = False
EndFunction

; Nicole force-feeds one concentrated goo, as Goo Protection does, and the quest waits for the goo's devices to finish
; locking before the result topic appears.
Function FeedGoo()
    if GetStage() != 20 || _feeding
        return
    endif

    Actor loc_player = Game.GetPlayer()
    if !ConcentratedGoo
        Debug.Trace("GooBelt: The Pure Goo Belt cannot force-feed the goo (ingredient missing)")
        return
    endif

    _feeding = True
    ; Counts as the first lock event, so the wait covers a goo that locks nothing at all.
    _lastGooLockTime = Utility.GetCurrentRealTime()
    loc_player.AddItem(ConcentratedGoo, 1, True)
    loc_player.EquipItem(ConcentratedGoo)
    SetObjectiveCompleted(20, True)
    SetStage(30)
    Debug.Trace("GooBelt: The Pure Goo Belt force-fed the player the concentrated black goo")
    WaitForGoo()
EndFunction

; Waits until no device has locked on the player for GooSettleSeconds, or GooMaxWaitSeconds have passed.
Function WaitForGoo()
    _feeding = True
    Float loc_start = Utility.GetCurrentRealTime()
    ; WaitMenuMode, not Wait: the dialogue menu may still be closing, and Wait does not advance while a menu is open.
    while Utility.GetCurrentRealTime() - _lastGooLockTime < GooSettleSeconds \
        && Utility.GetCurrentRealTime() - loc_start < GooMaxWaitSeconds
        Utility.WaitMenuMode(GooBelt_Utils.DevicePollSeconds())
    endwhile
    Debug.Trace("GooBelt: The Pure Goo Belt goo settled after " + (Utility.GetCurrentRealTime() - loc_start) + "s")

    SetStage(35)
    SetObjectiveDisplayed(35, True)
    _feeding = False
EndFunction

; Nicole takes the belt off and locks the cursed devices on, then the belt again. The belt comes off at stage 35 and the
; stage only moves on once it is gone, so a removal that fails leaves the topic on offer without stepping a stage back.
Function Refit()
    if GetStage() != 35 || _refitting
        return
    endif

    _refitting = True
    Actor loc_player = Game.GetPlayer()
    ; The belt is destroyed: the quest copy is refitted from the inventory item, which LockDevice adds again.
    if !GooBelt_Utils.RemoveDeviceWithRetries(loc_player, UDCDmain, PureGooBeltInventory, None, BeltKeyword, True, \
        True, GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), \
            GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), \
        "The Pure Goo Belt", True)
        Debug.Trace("GooBelt: The Pure Goo Belt could not remove the prototype belt; staying at stage 35")
        _refitting = False
        return
    endif

    SetObjectiveCompleted(35, True)
    SetStage(40)
    RefitAll()
EndFunction

; Every step skips a piece that is already worn, so a load in the middle of the refit can run this again. The refit
; stops at the first piece that is still not worn: the quest stays at stage 40 with the guard cleared, so the next load
; retries, and the later pieces are never fitted over a missing one.
Function RefitAll()
    _refitting = True
    Actor loc_player = Game.GetPlayer()
    if !FitPiece(loc_player, PlugAnalInventory, PlugAnalKeyword) \
        || !FitPiece(loc_player, PlugVaginalInventory, PlugVaginalKeyword) \
        || !FitPiece(loc_player, PiercingInventory, PiercingKeyword) \
        || !FitPiece(loc_player, PureGooBeltInventory, BeltKeyword)
        Debug.Trace("GooBelt: The Pure Goo Belt refit stopped at an unworn piece; staying at stage 40 to retry")
        _refitting = False
        return
    endif

    SetStage(45)
    SetObjectiveDisplayed(45, True)
    _refitting = False
EndFunction

Function Briefed()
    if GetStage() != 45
        return
    endif

    Float loc_override = 0.0
    if ThresholdOverride
        loc_override = ThresholdOverride.GetValue()
    endif
    ; Twice the Goo Evolution threshold, read at the briefing so the player's level then counts.
    if loc_override > 0.0
        _threshold = loc_override
    else
        _threshold = 2.0 * GooBelt_Utils.ExposureThreshold(Game.GetPlayer().GetLevel())
    endif
    _exposure = 0.0
    _lastStep = 0
    Debug.Trace("GooBelt: The Pure Goo Belt briefed, threshold=" + _threshold)

    SetObjectiveCompleted(45, True)
    SetStage(50)
    SetObjectiveDisplayed(50, True)
EndFunction

; Called by the prototype belt for every hostile Destruction hit UD reports on the player.
Function AddExposure(Float afDamage)
    if GetStage() != 50 || _finishing || _threshold <= 0.0
        return
    endif

    _exposure += afDamage
    Debug.Trace("GooBelt: The Pure Goo Belt exposure " + _exposure + " / " + _threshold + " (+" + afDamage + ")")

    Int loc_step = Math.Floor(_exposure / _threshold * 10.0)
    if loc_step > 10
        loc_step = 10
    endif
    ; Only the highest step a hit crossed is shown.
    if loc_step > _lastStep
        _lastStep = loc_step
        Debug.Notification("The belt has absorbed " + (loc_step * StepPercent) + "% of the magicka.")
    endif

    if loc_step >= 10
        _finishing = True
        FinishAbsorbing()
    endif
EndFunction

; The belt does not evolve and no lockout starts: the quest only moves on and Nicole changes into her Soul-Goo outfit.
Function FinishAbsorbing()
    SetObjectiveCompleted(50, True)
    SetStage(60)
    SetObjectiveDisplayed(60, True)
    Debug.Trace("GooBelt: The Pure Goo Belt absorbed all the magicka; it did not evolve")
    if GooProtection
        GooProtection.EquipNicoleSet()
    endif
EndFunction

; Nicole releases the player: the prototype belt is destroyed, the plugs and piercing stay on, and the recipe unlocks.
Function Complete()
    if GetStage() != 60 || _completing
        return
    endif

    _completing = True
    Actor loc_player = Game.GetPlayer()
    ; Destroyed, with any leftover inventory copy: only this quest gives the belt out.
    if !GooBelt_Utils.RemoveDeviceWithRetries(loc_player, UDCDmain, PureGooBeltInventory, None, BeltKeyword, True, \
        True, GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), \
            GooBelt_Utils.DevicePollSeconds(), GooBelt_Utils.RemoveSettleSeconds(), \
        "The Pure Goo Belt", True)
        ; Stay at stage 60 so the topic can be offered again.
        Debug.Trace("GooBelt: The Pure Goo Belt could not remove the prototype belt; staying at stage 60 to retry")
        _completing = False
        return
    endif

    StorageUtil.SetIntValue(loc_player, GooBelt_Utils.PureGooLockedKey(), 0)

    if RecipeUnlocked && RecipeUnlocked.GetValue() < 1
        RecipeUnlocked.SetValue(1)
        Debug.Trace("GooBelt: GooBelt_SoulGooBeltRecipeUnlocked set to " + RecipeUnlocked.GetValue())
        ; A notification shown while the dialogue menu is open is lost, so it waits for the menu to close.
        _recipeNotificationPending = True
        RegisterForSingleUpdate(NotificationFirstDelaySeconds)
    endif

    SetObjectiveCompleted(60, True)
    SetStage(100)
    ; Nothing waits on UD's device events any more.
    UnregisterForModEvent(LockedEventName)
    _completing = False
EndFunction

Event OnUpdate()
    if !_recipeNotificationPending
        return
    endif

    Float loc_waited = GooBelt_Utils.WaitForDialogueClosed(NotificationMaxWaitSeconds, NotificationPollSeconds)

    _recipeNotificationPending = False
    Debug.Trace("GooBelt: The Pure Goo Belt recipe notification shown after waiting " + loc_waited \
        + "s for the dialogue menu")
    Debug.Notification("Nicole's findings have unlocked the Black Soul-Goo Chastity Belt recipe.")
EndEvent

; The player alias calls this on every load. Skyrim saves active Papyrus stacks and resumes them
; (reasoned, unverified), so a guard that is set means its thread is still in flight and is left alone.
; A step is resumed only when its guard is False.
Function OnGameLoaded()
    Actor loc_player = Game.GetPlayer()
    Int loc_stage = GetStage()
    ; A finished quest has nothing left to wait for.
    if loc_stage < 100
        RegisterUDEvents()
    endif
    ; Events from before the load cannot satisfy a wait that starts after it.
    StorageUtil.FormListClear(self, LockedDevicesKey)
    if loc_stage == 0
        return
    endif

    ; The removal-authorization reset is recovery from a thread the load lost (a thread that is still in flight is
    ; skipped by its guard); GooBelt_Utils.ResetRemoval clears the count for every holder, and any revoke that arrives
    ; later floors at 0.
    if !_completing && !_refitting && !_fitting
        GooBelt_Utils.ResetRemoval(loc_player)
    endif

    if loc_stage >= 60 && GooProtection
        GooProtection.EquipNicoleSet()
    endif
    if loc_stage >= 100
        if _recipeNotificationPending
            RegisterForSingleUpdate(NotificationFirstDelaySeconds)
        endif
        return
    endif

    if loc_stage == 10 && !_fitting
        FitBelt()
    elseif loc_stage == 30 && !_feeding
        ; The saved time belongs to an earlier session's clock.
        _lastGooLockTime = Utility.GetCurrentRealTime()
        WaitForGoo()
    elseif loc_stage == 40 && !_refitting
        RefitAll()
    endif
EndFunction

; Locks one piece of the refit and waits until UD reports it set up. A worn device that carries the piece's keyword or
; zad_DeviousBelt (the keywords the Soul-Goo belt blocks) would make UD refuse the lock, so it is removed first; every
; other device stays on. A piece that is already worn is skipped. Retries up to
; GooBelt_Utils.MaxRemoveAttempts() times in total and returns True when the piece is worn at the end.
Bool Function FitPiece(Actor akActor, Armor akInventory, Keyword akKeyword)
    if !akInventory || !akKeyword
        Debug.Trace("GooBelt: The Pure Goo Belt cannot fit a device (inventory item or keyword missing)")
        return False
    endif

    Armor loc_rendered = libs.GetRenderedDevice(akInventory)
    if loc_rendered && akActor.GetItemCount(loc_rendered) > 0
        Debug.Trace("GooBelt: The Pure Goo Belt fit skipped, " + akInventory + " already worn")
        return True
    endif

    Int loc_attempt = 0
    while loc_attempt < GooBelt_Utils.MaxRemoveAttempts()
        loc_attempt += 1
        RemoveConflicting(akActor, akKeyword)
        RemoveConflicting(akActor, BeltKeyword)
        ; Waits for UD's UDEvent_DeviceLocked, so the next device is not locked while UD is still initializing this one.
        if GooBelt_Utils.FitDeviceAndWait(self, LockedDevicesKey, akActor, libs, akInventory, loc_rendered, \
            akKeyword, "", GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), "The Pure Goo Belt")
            return True
        endif
        Debug.Trace("GooBelt: The Pure Goo Belt fit attempt " + loc_attempt + "/" + GooBelt_Utils.MaxRemoveAttempts() \
            + " failed for " \
            + akInventory)
    endwhile
    return False
EndFunction

; Removes the worn device that carries the keyword, if any, through UD (unlockRestrain, as the Soul-Goo monitor does for
; the devices it pushes off). The removal holds our authorization only for its own duration.
Function RemoveConflicting(Actor akActor, Keyword akKeyword)
    Armor loc_inventory = zadNativeFunctions.GetWornDevice(akActor, akKeyword)
    if !loc_inventory
        return
    endif

    Debug.Trace("GooBelt: The Pure Goo Belt removing conflicting " + loc_inventory + " for keyword " + akKeyword)
    GooBelt_Utils.RemoveDeviceWithRetries(akActor, UDCDmain, loc_inventory, None, akKeyword, False, False, \
        GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), \
            GooBelt_Utils.RemoveSettleSeconds(), "The Pure Goo Belt", True)
EndFunction
