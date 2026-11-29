Scriptname GooBelt_PureGooSuitQuestScript extends Quest
{The Pure Goo Suit: Nicole joins the player as a temporary companion to test her suit in Yngol Barrow, \
    waits at its map marker when the
 player leaves early, goes home after the boss dies, changes into the armored Red Soul-Goo suit after the configured research wait (default four game days), \
     unlocks
 the armored recipes and may then join as a vanilla follower.}

; The objectives target these aliases (Nicole) or are named in their text (the ruin).
ReferenceAlias Property NicoleAlias Auto
LocationAlias Property Ruin Auto
ReferenceAlias Property Boss Auto
; 0 = Nicole keeps her own schedule, 1 = follows the player, 2 = waits at the ruin's map marker. The follow and wait packages are
; gated on this value; EvaluatePackage must follow every change.
GlobalVariable Property CompanionState Auto
; Set to 1 at stage 100; gates the 24 armored Soul-Goo recipes.
GlobalVariable Property RecipeUnlocked Auto
; Vanilla's PotentialFollowerFaction (05C84D): lets her appear in the "Follow me" topic once the quest completes.
Faction Property PotentialFollowerFaction Auto
; Owns Nicole's outfit; EquipNicoleSet puts her into the Red suit from stage 70.
GooBelt_QuestController Property GooProtection Auto

; The player's spare suit (Nicole's Spare Soul-Goo Catsuit, Gloves, Ballet Boots and Hood), locked on at the start and removed by
; Nicole at her stage-50 Blocking test speech or through the fallback topic. Fitted and removed like The Pure Goo Belt's prototype belt.
zadLibs Property libs Auto
UDCustomDeviceMain Property UDCDmain Auto
Keyword Property LockableKeyword Auto
Armor Property SpareCatsuitInventory Auto
Armor Property SpareGlovesInventory Auto
Armor Property SpareBootsInventory Auto
Armor Property SpareHoodInventory Auto

Int Property StateNone = 0 AutoReadOnly
Int Property StateFollow = 1 AutoReadOnly
Int Property StateWait = 2 AutoReadOnly

; Rendered devices UD has finished setting up (UDEvent_DeviceLocked) on the player, as a StorageUtil form list on this quest.
String Property LockedDevicesKey = "GooBelt_PureGooSuitUDLocked" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
; Oldest entries are dropped past this, as events for devices this quest never waits on also arrive.
Int Property MaxTrackedDevices = 16 AutoReadOnly

; Objective shown while Nicole waits at the ruin; the others are shown by the stage that owns them.
Int Property WaitObjective = 20 AutoReadOnly

; Game-time limits. Hours for the two short ones, days for the research.
Float Property WaitTimeoutHours = 72.0 AutoReadOnly
Float Property BackstopHours = 24.0 AutoReadOnly
Float Property ResearchDays = 4.0 AutoReadOnly

; How long to wait for the dialogue menu to close before showing a notification, in real seconds.
Float Property NotificationFirstDelaySeconds = 1.0 AutoReadOnly
Float Property NotificationMaxWaitSeconds = 30.0 AutoReadOnly
Float Property NotificationPollSeconds = 0.5 AutoReadOnly

; The player has been inside the ruin: leaving the farmhouse on the way there must not count as leaving early.
Bool _enteredRuin = False
; Game time (Utility.GetCurrentGameTime, in days) the current timer started, or 0.0 when it is not running. Plain variables,
; not an array, because a script-level array added after a save cannot be created on that save's quest instance.
Float _waitStart = 0.0
Float _backstopStart = 0.0
Float _researchStart = 0.0
Float _researchDuration = 0.0
; A notification is waiting for the dialogue menu to close.
Bool _recipeNotificationPending = False
; Guards so a game load in the middle of a fitting or removal does not start a second thread over the same pieces.
Bool _fittingSuit = False
Bool _removingSuit = False

; True while the spare suit is locked on the wearer. Global so the render script can call it without a quest reference.
Bool Function IsLocked(Actor akActor) Global
    return akActor && StorageUtil.GetIntValue(akActor, GooBelt_Utils.PureGooSuitLockedKey(), 0) == 1
EndFunction

; Mod event registrations are not saved, so this runs when the fitting starts and on every game load.
Function RegisterUDEvents()
    RegisterForModEvent(LockedEventName, "OnUDDeviceLocked")
EndFunction

; UD sends this once a device is fully initialized, just before InitPostPost.
Event OnUDDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    GooBelt_Utils.TrackLockedDevice(self, LockedDevicesKey, akWearer, akRendered, MaxTrackedDevices)
EndEvent

; Called by the "Okay" line (after Nicole has spoken it). The Ruin, Boss and RuinMarker aliases are forced to Yngol Barrow, so
; Start() fails only if the quest cannot start at all; that is traced and shown to nobody.
Function StartAdventure()
    if IsRunning()
        Debug.Trace("GooBelt: The Pure Goo Suit start ignored, already running at stage " + GetStage())
        return
    endif

    ; Re-checked here because the dialogue condition can be stale by the time the line ends.
    if Game.GetPlayer().WornHasKeyword(LockableKeyword)
        Debug.Trace("GooBelt: The Pure Goo Suit start aborted, the player is wearing a restraint")
        Debug.Notification("Nicole can't seal the suit over your restraints. Ask her again once you're free.")
        return
    endif

    if !Start()
        Debug.Trace("GooBelt: The Pure Goo Suit could not start (an alias did not fill)")
        return
    endif

    ; The boss's cell is reset before anything else, so the boss is alive again by the time the player arrives (as the Companions
    ; radiant quest CR02QuestScript does). Other cells of the ruin keep whatever state they had.
    ObjectReference loc_boss = Boss.GetReference()
    if loc_boss
        Cell loc_cell = loc_boss.GetParentCell()
        if loc_cell
            loc_cell.Reset()
        endif
    endif

    ; The script state is reset here because the quest has no Run Once flag and so can run again after a Stop().
    _enteredRuin = False
    _waitStart = 0.0
    _backstopStart = 0.0
    _researchStart = 0.0
    _recipeNotificationPending = False
    UnregisterForUpdateGameTime()

    SetCompanionState(StateFollow)
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if loc_nicole
        ; A teammate fights alongside the player; the flag is cleared again when she heads home.
        loc_nicole.SetPlayerTeammate(True, False)
    endif

    SetStage(10)
    SetObjectiveDisplayed(10, True)
    Debug.Trace("GooBelt: The Pure Goo Suit started, ruin=" + Ruin.GetLocation())
    ; Only a quest that has started locks the suit on: a start that failed returned above and locked nothing.
    FitSuit()
EndFunction

; Locks the four pieces on the player in order and waits for UD to finish each. Skips a piece that is already worn, so a load in
; the middle of the fitting can run this again. A piece that is still not worn after its attempts leaves the rest unfitted; the
; next load retries.
Function FitSuit()
    if _fittingSuit
        return
    endif
    _fittingSuit = True
    Actor loc_player = Game.GetPlayer()
    StorageUtil.SetIntValue(loc_player, GooBelt_Utils.PureGooSuitLockedKey(), 1)
    RegisterUDEvents()
    if !FitPiece(loc_player, SpareCatsuitInventory) || !FitPiece(loc_player, SpareGlovesInventory) \
        || !FitPiece(loc_player, SpareBootsInventory) || !FitPiece(loc_player, SpareHoodInventory)
        Debug.Trace("GooBelt: The Pure Goo Suit fitting stopped at an unworn piece; the next load retries")
    endif
    _fittingSuit = False
EndFunction

; Locks one piece and waits until UD reports it set up, falling back to the worn check when no event arrives. Retries up to
; GooBelt_Utils.MaxRemoveAttempts() times and returns True when the piece is worn at the end.
Bool Function FitPiece(Actor akActor, Armor akInventory)
    if !akInventory || !libs
        Debug.Trace("GooBelt: The Pure Goo Suit cannot fit a piece (inventory item or zadLibs missing)")
        return False
    endif

    Armor loc_rendered = libs.GetRenderedDevice(akInventory)
    if loc_rendered && akActor.GetItemCount(loc_rendered) > 0
        return True
    endif

    Int loc_attempt = 0
    while loc_attempt < GooBelt_Utils.MaxRemoveAttempts()
        loc_attempt += 1
        if GooBelt_Utils.FitDeviceAndWait(self, LockedDevicesKey, akActor, libs, akInventory, loc_rendered, None, "", \
            GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), "The Pure Goo Suit")
            return True
        endif
        Debug.Trace("GooBelt: The Pure Goo Suit fit attempt " + loc_attempt + "/" + GooBelt_Utils.MaxRemoveAttempts() \
            + " failed for " + akInventory)
    endwhile
    return False
EndFunction

; Nicole takes the spare suit off the player (her authorized removal: the pieces are sealed against every other route). Called at
; her stage-50 Blocking test speech and by the fallback topic. The pieces are deleted, which is how she keeps them. The quest lock clears
; once every piece is gone; one that cannot be removed leaves the lock on and the fallback topic available.
Function RemoveSuit()
    if _removingSuit
        return
    endif
    _removingSuit = True
    Actor loc_player = Game.GetPlayer()
    ; Reverse of the fitting order.
    Bool loc_gone = RemovePiece(loc_player, SpareHoodInventory)
    loc_gone = RemovePiece(loc_player, SpareBootsInventory) && loc_gone
    loc_gone = RemovePiece(loc_player, SpareGlovesInventory) && loc_gone
    loc_gone = RemovePiece(loc_player, SpareCatsuitInventory) && loc_gone
    if loc_gone
        StorageUtil.SetIntValue(loc_player, GooBelt_Utils.PureGooSuitLockedKey(), 0)
        ; Nothing waits on UD's device events any more.
        UnregisterForModEvent(LockedEventName)
        Debug.Trace("GooBelt: The Pure Goo Suit removed the spare suit")
    else
        Debug.Trace("GooBelt: The Pure Goo Suit could not remove every spare piece; the lock stays on")
    endif
    _removingSuit = False
EndFunction

Bool Function RemovePiece(Actor akActor, Armor akInventory)
    if !akInventory || !libs
        return True
    endif
    Armor loc_rendered = libs.GetRenderedDevice(akInventory)
    return GooBelt_Utils.RemoveDeviceWithRetries(akActor, UDCDmain, akInventory, loc_rendered, None, True, True, \
        GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), \
            GooBelt_Utils.RemoveSettleSeconds(), "The Pure Goo Suit", True)
EndFunction

; Sets the companion state and has Nicole re-evaluate her packages, which does not happen on its own when a global changes.
Function SetCompanionState(Int aiState)
    if CompanionState
        CompanionState.SetValueInt(aiState)
    endif
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if loc_nicole
        loc_nicole.EvaluatePackage()
    endif
    ; Her hood is on for the whole adventure (follow and wait) and off whenever she goes back to state 0, whichever path led there.
    if GooProtection
        GooProtection.SetNicoleHood()
    endif
    Debug.Trace("GooBelt: The Pure Goo Suit companion state " + aiState)
EndFunction

; Nicole's teammate flag and packages go back to normal and she walks home on her own schedule.
Function SendNicoleHome()
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if loc_nicole
        loc_nicole.SetPlayerTeammate(False, False)
    endif
    SetCompanionState(StateNone)
EndFunction

Int Function GetCompanionState()
    if CompanionState
        return CompanionState.GetValueInt()
    endif
    return StateNone
EndFunction

; True when the player is in the ruin's location or a location inside it.
Bool Function IsPlayerInRuin()
    Location loc_ruin = Ruin.GetLocation()
    return loc_ruin && Game.GetPlayer().IsInLocation(loc_ruin)
EndFunction

; The player alias calls this on every location change.
Function OnPlayerLocationChanged()
    if !IsRunning()
        return
    endif

    Int loc_stage = GetStage()
    Int loc_state = GetCompanionState()
    if loc_stage == 10 || loc_stage == 50
        Bool loc_inside = IsPlayerInRuin()
        if loc_inside
            _enteredRuin = True
        elseif loc_stage == 10 && loc_state == StateFollow && _enteredRuin
            BeginWaiting()
        elseif loc_stage == 50 && loc_state == StateFollow && _enteredRuin
            ; The boss is dead and the player has left, so she heads home without a talk.
            Debug.Trace("GooBelt: The Pure Goo Suit player left the ruin after the boss died; Nicole goes home")
            _backstopStart = 0.0
            SendNicoleHome()
        endif
    endif
    CheckTimers()
EndFunction

; The player left the ruin before the boss died: she stops following and waits at the ruin's map marker.
Function BeginWaiting()
    Debug.Trace("GooBelt: The Pure Goo Suit player left the ruin early; Nicole waits")
    _waitStart = Utility.GetCurrentGameTime()
    SetCompanionState(StateWait)
    SetObjectiveDisplayed(WaitObjective, True)
    CheckTimers()
EndFunction

; "Let's carry on."
Function Resume()
    if GetCompanionState() != StateWait
        return
    endif

    _waitStart = 0.0
    SetObjectiveDisplayed(WaitObjective, False)
    SetCompanionState(StateFollow)
    CheckTimers()
    Debug.Trace("GooBelt: The Pure Goo Suit resumed after waiting")
EndFunction

; The Boss alias calls this when the ruin's leader dies.
Function BossKilled()
    if GetStage() != 10
        return
    endif

    ; The player may have come back and killed the boss without asking her to carry on.
    if GetCompanionState() == StateWait
        _waitStart = 0.0
        SetObjectiveDisplayed(WaitObjective, False)
        SetCompanionState(StateFollow)
    endif

    SetObjectiveCompleted(10, True)
    SetStage(50)
    SetObjectiveDisplayed(50, True)
    ; She keeps following until the player leaves the ruin, or for this long if they never do or never talk to her.
    _backstopStart = Utility.GetCurrentGameTime()
    Debug.Trace("GooBelt: The Pure Goo Suit boss killed")
    CheckTimers()
EndFunction

; Her stage-50 Blocking test speech (no prompt): she heads home to research and the four-day wait starts.
Function TestDiscussed()
    if GetStage() != 50
        return
    endif

    _backstopStart = 0.0
    ; Stage 60 is set first so the Blocking stage-50 speech cannot replay while the slow removal runs (UD's cleanup timeout can
    ; make it take about 40 s). A piece that will not come off is left to the "Can you get me out of this suit?" topic, which is
    ; offered from stage 60 while the player holds a spare piece.
    SetObjectiveCompleted(50, True)
    SetStage(60)
    SetObjectiveDisplayed(60, True)
    ; She lets the player out of the spare suit while she is still beside them, then heads home.
    RemoveSuit()
    SendNicoleHome()
    _researchStart = Utility.GetCurrentGameTime()
    _researchDuration = GooBelt_Utils.PureGooResearchDays()
    Debug.Trace("GooBelt: The Pure Goo Suit research started for " + _researchDuration + " days at game time " + _researchStart)
    CheckTimers()
EndFunction

; The one place every game-time deadline is checked: the update below, a game load and every location change come here. It acts on
; the deadline that applies to the current stage and state, then schedules a single update for the next one.
Function CheckTimers()
    if !IsRunning()
        return
    endif

    Float loc_now = Utility.GetCurrentGameTime()
    Int loc_stage = GetStage()
    Int loc_state = GetCompanionState()
    ; Game hours until the next deadline, or 0.0 when none is pending.
    Float loc_next = 0.0
    ; Game hours left on the deadline of the current stage and state.
    Float loc_left = 0.0

    if loc_stage == 10 && loc_state == StateWait && _waitStart > 0.0
        loc_left = WaitTimeoutHours - (loc_now - _waitStart) * 24.0
        if loc_left <= 0.0
            WaitExpired()
            return
        endif
        loc_next = loc_left
    elseif loc_stage == 50 && loc_state == StateFollow && _backstopStart > 0.0
        loc_left = BackstopHours - (loc_now - _backstopStart) * 24.0
        if loc_left <= 0.0
            ; She heads home on her own; the "Talk to Nicole" objective follows her there.
            Debug.Trace("GooBelt: The Pure Goo Suit backstop expired; Nicole goes home")
            _backstopStart = 0.0
            SendNicoleHome()
        else
            loc_next = loc_left
        endif
    elseif loc_stage == 60 && _researchStart > 0.0
        Float loc_duration = _researchDuration
        if loc_duration <= 0.0
            loc_duration = GooBelt_Utils.PureGooResearchDays()
        endif
        loc_left = loc_duration * 24.0 - (loc_now - _researchStart) * 24.0
        if loc_left <= 0.0
            ResearchDone()
            return
        endif
        loc_next = loc_left
    endif

    if loc_next > 0.0
        ; A hair-early wake must not re-register inside this event at a short interval (the CK wiki's freeze range),
        ; and a pending registration is replaced deliberately.
        if loc_next < GooBelt_Utils.MinRearmHours()
            loc_next = GooBelt_Utils.MinRearmHours()
        endif
        UnregisterForUpdateGameTime()
        RegisterForSingleUpdateGameTime(loc_next)
    else
        UnregisterForUpdateGameTime()
    endif
EndFunction

Event OnUpdateGameTime()
    CheckTimers()
EndEvent

; She waited 72 game hours: she goes home, and the quest stops so her offer is available again (accepting it starts a new run).
Function WaitExpired()
    Debug.Trace("GooBelt: The Pure Goo Suit wait expired; Nicole returns to the farmhouse")
    _waitStart = 0.0
    SetObjectiveDisplayed(WaitObjective, False)
    SendNicoleHome()
    UnregisterForUpdateGameTime()
    if IsLocked(Game.GetPlayer())
        Debug.Notification("Nicole has returned to the farmhouse. She can take your suit off when you visit.")
    else
        Debug.Notification("Nicole has returned to the farmhouse.")
    endif
    Stop()
EndFunction

; After the configured research wait (default four game days): Nicole changes into the Red suit and the player is asked to visit.
Function ResearchDone()
    _researchStart = 0.0
    SetObjectiveCompleted(60, True)
    SetStage(70)
    SetObjectiveDisplayed(70, True)
    Debug.Trace("GooBelt: The Pure Goo Suit research finished")
    if GooProtection
        GooProtection.EquipNicoleSet()
    endif
    UnregisterForUpdateGameTime()
EndFunction

; "I like the new suit.": the armored recipes unlock, she becomes a potential follower and the quest completes. It is not stopped,
; so its dialogue stays available.
Function Complete()
    if GetStage() != 70
        return
    endif

    if RecipeUnlocked && RecipeUnlocked.GetValue() < 1
        RecipeUnlocked.SetValue(1)
        Debug.Trace("GooBelt: GooBelt_SoulGooArmorRecipesUnlocked set to " + RecipeUnlocked.GetValue())
        ; A notification shown while the dialogue menu is open is lost, so it waits for the menu to close.
        _recipeNotificationPending = True
        RegisterForSingleUpdate(NotificationFirstDelaySeconds)
    endif

    Actor loc_nicole = NicoleAlias.GetActorReference()
    if loc_nicole
        loc_nicole.AddToFaction(PotentialFollowerFaction)
        ; Vanilla's recruit topic needs a relationship rank of 1 or more.
        if loc_nicole.GetRelationshipRank(Game.GetPlayer()) < 1
            loc_nicole.SetRelationshipRank(Game.GetPlayer(), 1)
        endif
    endif

    SetObjectiveCompleted(70, True)
    SetStage(100)
    Debug.Trace("GooBelt: The Pure Goo Suit completed")
EndFunction

Event OnUpdate()
    if !_recipeNotificationPending
        return
    endif

    Float loc_waited = GooBelt_Utils.WaitForDialogueClosed(NotificationMaxWaitSeconds, NotificationPollSeconds)

    _recipeNotificationPending = False
    Debug.Trace("GooBelt: The Pure Goo Suit recipe notification shown after waiting " + loc_waited \
        + "s for the dialogue menu")
    Debug.Notification("Nicole's findings have unlocked the armored Soul-Goo recipes.")
EndEvent

; The player alias calls this on every load. Timers are re-checked because the game may have been saved before a deadline and
; loaded after it; Nicole's outfit is put right again from stage 70.
Function OnGameLoaded()
    if !IsRunning()
        return
    endif

    Int loc_stage = GetStage()
    if loc_stage >= 70 && GooProtection
        GooProtection.EquipNicoleSet()
    endif
    if IsLocked(Game.GetPlayer())
        RegisterUDEvents()
        ; A load in the middle of the fitting suspends its thread, and Papyrus resumes that thread on load (the guard stays set and
        ; the resumed call finishes the fitting). This retry covers a fitting that never started or stopped early; FitSuit skips
        ; pieces that are already worn.
        if loc_stage == 10
            FitSuit()
        endif
    endif
    if _recipeNotificationPending
        RegisterForSingleUpdate(NotificationFirstDelaySeconds)
    endif
    CheckTimers()
EndFunction
