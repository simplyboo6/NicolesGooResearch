Scriptname GooBelt_NicoleMarriageScript extends Quest
{Nicole's Ring: the marriage state and the 14-day teammate timer that unlocks the proposal. Hidden start-game quest; its dialogue and fragments are in the records.}

; Nicole, forced to her placed reference.
ReferenceAlias Property NicoleAlias Auto
; The Pure Goo Suit quest: the timer starts at its stage 100.
Quest Property PureGooSuit Auto
; Vanilla's courting quest RelationshipMarriage (074793): its stage 30 means Maramal has booked the wedding.
Quest Property RelationshipMarriage Auto
; Vanilla's wedding quest RelationshipMarriageWedding (07404E). It runs from the booking; stage 10 is the ceremony starting (it dismisses a
; following spouse) and stage 100 the vows done (a second dismiss, and it starts the post-wedding quest).
Quest Property WeddingQuest Auto
; The follower quest (DialogueFollower, 0750BA): SetFollower makes her follow again after the ceremony dismissed her.
Quest Property DialogueFollower Auto
; The Goo Protection quest, whose script (GooBelt_QuestController) re-applies her set.
Quest Property GooProtection Auto
; zad_DeviousGag: a gag blocks the player's vows.
Keyword Property GagKeyword Auto
; Nicole's ring (GooBelt_NicoleRing_Inventory and _Rendered): locked on the player after the wedding, removed again by a divorce.
Armor Property RingInventory Auto
Armor Property RingRendered Auto

; The marriage state (spec "Implementation").
Int Property StateNone = 0 AutoReadOnly
Int Property StateDeclined = 1 AutoReadOnly
Int Property StateEngaged = 2 AutoReadOnly
Int Property StateMarried = 3 AutoReadOnly
Int Property StateEloped = 4 AutoReadOnly
Int Property StateSpurned = 5 AutoReadOnly

; The Pure Goo Suit's completion stage.
Int Property SuitCompleteStage = 100 AutoReadOnly
; The proposal topic's condition tests the timer against 14.0 (the spec's "Relationship timer"); the trace marks the day it passes.
Float Property ProposalDays = 14.0 AutoReadOnly
; The ring lock starts this long after the request, in real seconds. Updates do not fire in menu mode, so it runs once the greeting has closed.
Float Property RingLockDelaySeconds = 2.0 AutoReadOnly
; The ring lock's UD event, and the StorageUtil list of rendered devices UD reported (as the other quests keep).
String Property LockedDevicesKey = "GooBelt_NicoleRingUDLocked" AutoReadOnly
String Property LockedEventName = "UDEvent_DeviceLocked" AutoReadOnly
Int Property MaxTrackedDevices = 16 AutoReadOnly
; One game hour between ticks.
Float Property TickHours = 1.0 AutoReadOnly
; The wedding poll interval, in real seconds.
Float Property PollSeconds = 3.0 AutoReadOnly
; RelationshipMarriage stage 30: booked at Maramal.
Int Property BookedStage = 30 AutoReadOnly
; RelationshipMarriageWedding stages: 10 is the ceremony starting, 100 the vows done.
Int Property WeddingStartStage = 10 AutoReadOnly
Int Property WeddingDoneStage = 100 AutoReadOnly

; No arrays (script-level arrays added after a save cannot be created on it). These two are Auto properties because the proposal
; topic's GetVMQuestVariable conditions read their compiler-generated backing variables ("::MarriageState_var" and
; "::TeammateDays_var", like DD's "::canTalk_var"; a plain variable has no such name): rename them in Records/NicoleMarriage.cs too. ControlsUnlocked
; is the third: the "I really love the ring" topic tests it.
; Write them through the functions below; the properties are Hidden because nothing else sets them.
Int Property MarriageState = 0 Auto Hidden
; Game days Nicole has been the player's teammate since The Pure Goo Suit completed. It keeps counting after 14.
Float Property TeammateDays = 0.0 Auto Hidden
; Set by the "I really love the ring" conversation; it shows the ring's "Nicole's devices" button.
Bool Property ControlsUnlocked = False Auto Hidden

Bool _followedBeforeWedding = False
; Set by RequestRingLock, cleared once the ring is worn; a game load starts the lock again while it is set.
Bool _ringLockPending = False
; True while a lock attempt runs, so a game load in the middle does not start a second one.
Bool _lockingRing = False
; Each wedding step runs once per ceremony: set when the poll sees the stage, cleared when it sees the quest running before stage 10.
Bool _startHandled = False
Bool _doneHandled = False
; Game time (Utility.GetCurrentGameTime, in days) of the last tick, or 0.0 before the first.
Float _lastTick = 0.0

Event OnInit()
    Tick()
EndEvent

; Called by the Player alias script on every load; re-registers the timer in case the registration was lost.
Function OnGameLoaded()
    Tick()
    ; After Tick, whose wedding poll would otherwise replace this registration (the poll runs after the lock).
    if _ringLockPending
        RegisterForSingleUpdate(RingLockDelaySeconds)
    endif
EndFunction

Event OnUpdateGameTime()
    Tick()
EndEvent

; Adds the game time since the last tick when Nicole counts as traveling with the player, then arms the next tick.
Function Tick()
    Float loc_now = Utility.GetCurrentGameTime()
    if _lastTick > 0.0 && loc_now > _lastTick && CountsTime()
        Float loc_before = TeammateDays
        TeammateDays += loc_now - _lastTick
        if loc_before < ProposalDays && TeammateDays >= ProposalDays
            Debug.Trace("GooBelt: Nicole has traveled with the player for " + ProposalDays + " days; the proposal is available")
        endif
    endif
    _lastTick = loc_now
    RecordFollowing()
    ArmWeddingPoll()
    RegisterForSingleUpdateGameTime(TickHours)
EndFunction

; While engaged with the wedding booked, remembers whether she is the player's teammate, so that after the ceremony dismisses her the quest
; can take her back. Stops at the ceremony: the dismiss would record that she is not following.
Function RecordFollowing()
    if MarriageState != StateEngaged || _startHandled || !RelationshipMarriage || !RelationshipMarriage.GetStageDone(BookedStage)
        return
    endif
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if !loc_nicole
        return
    endif
    Bool loc_following = loc_nicole.IsPlayerTeammate()
    ; Read the stage after the teammate flag: a dismiss that landed in between is not recorded.
    if !WeddingQuest || !WeddingQuest.IsRunning() || !WeddingQuest.GetStageDone(WeddingStartStage)
        _followedBeforeWedding = loc_following
    endif
EndFunction

; Polls the wedding quest while it runs, because vanilla gives no event for its stages. Stops when the quest stops; the hourly tick and a
; game load start it again.
Function ArmWeddingPoll()
    if WeddingQuest && WeddingQuest.IsRunning()
        RegisterForSingleUpdate(PollSeconds)
    endif
EndFunction

; One update registration serves both jobs: a pending ring lock runs first, then the wedding poll re-arms itself while the wedding runs.
Event OnUpdate()
    if _ringLockPending
        LockRing()
    endif
    PollWedding()
EndEvent

Function PollWedding()
    if !WeddingQuest || !WeddingQuest.IsRunning()
        return
    endif
    if !WeddingQuest.GetStageDone(WeddingStartStage)
        ; A ceremony that has not started: arm both steps for it and keep the following flag current.
        _startHandled = False
        _doneHandled = False
        RecordFollowing()
    elseif !_startHandled
        _startHandled = True
        HandleCeremonyStart()
    endif
    if WeddingQuest.GetStageDone(WeddingDoneStage) && !_doneHandled
        _doneHandled = True
        HandleVowsDone()
    endif
    RegisterForSingleUpdate(PollSeconds)
EndFunction

; Stage 10 dismissed her if she was following: warn about the gag, and put her set back, since a dismiss may reset her outfit (NFF).
Function HandleCeremonyStart()
    if Game.GetPlayer().WornHasKeyword(GagKeyword)
        Debug.Notification("A gag will block your vows.")
    endif
    ReapplyNicoleSet()
EndFunction

; Stage 100 dismissed her again. Put her set back; she is taken back as a follower once the ring is locked (RehireAfterWedding).
Function HandleVowsDone()
    ReapplyNicoleSet()
EndFunction

; The wedding dismissed her; when she was traveling with the player before it, she follows again.
Function RehireAfterWedding()
    if !_followedBeforeWedding
        return
    endif
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if loc_nicole && !loc_nicole.IsPlayerTeammate()
        (DialogueFollower as DialogueFollowerScript).SetFollower(loc_nicole)
        Debug.Trace("GooBelt: Nicole follows the player again after the wedding")
    endif
EndFunction

Function ReapplyNicoleSet()
    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if loc_controller
        loc_controller.EquipNicoleSet()
    endif
EndFunction

; Time counts only after The Pure Goo Suit is complete and only while she is the player's teammate (following, or told to wait),
; not while she is dismissed home.
Bool Function CountsTime()
    if !PureGooSuit || PureGooSuit.GetStage() < SuitCompleteStage
        return False
    endif
    Actor loc_nicole = NicoleAlias.GetActorReference()
    return loc_nicole && loc_nicole.IsPlayerTeammate()
EndFunction

Int Function GetMarriageState()
    return MarriageState
EndFunction

Function SetMarriageState(Int aiState)
    Debug.Trace("GooBelt: Nicole's marriage state " + MarriageState + " -> " + aiState)
    MarriageState = aiState
EndFunction

; Married in the temple or eloped.
Bool Function IsMarried()
    return MarriageState == StateMarried || MarriageState == StateEloped
EndFunction

Float Function GetTeammateDays()
    return TeammateDays
EndFunction

Bool Function WasFollowerBeforeWedding()
    return _followedBeforeWedding
EndFunction

Function SetFollowerBeforeWedding(Bool abValue)
    _followedBeforeWedding = abValue
EndFunction

Bool Function AreControlsUnlocked()
    return ControlsUnlocked
EndFunction

Function SetControlsUnlocked(Bool abValue)
    ControlsUnlocked = abValue
EndFunction

; The ring's "Nicole's devices" button. The control menu is batch B5; until then this only traces. True closes UD's device menu.
Bool Function OpenDeviceControls()
    Debug.Trace("GooBelt: device controls not built yet")
    return True
EndFunction

; Called from the post-wedding greeting (TIF_GooBelt_MarriageGreeting). Locks Nicole's ring on the player a moment later, off the dialogue thread,
; and then takes her back as a follower. The request stays pending until the ring is worn, so a game load retries it.
Function RequestRingLock()
    _ringLockPending = True
    RegisterForSingleUpdate(RingLockDelaySeconds)
    Debug.Trace("GooBelt: the ring lock was requested")
EndFunction

Bool Function IsRingLockPending()
    return _ringLockPending
EndFunction

; UD sends this once it has set a device up. Mod event registrations are not saved, so LockRing registers before every lock.
Event OnRingDeviceLocked(String asSource, Form akWearer, Form akInventory, Form akRendered)
    GooBelt_Utils.TrackLockedDevice(self, LockedDevicesKey, akWearer, akRendered, MaxTrackedDevices)
EndEvent

; Locks the ring on the player through DD's lock flow (so UD registers it and the authorized removal finds it), as Nicole's own pieces are.
Function LockRing()
    if _lockingRing
        return
    endif
    zadLibs loc_libs = GooBelt_Utils.DdLibs()
    if !RingInventory || !RingRendered || !loc_libs
        Debug.Trace("GooBelt: cannot lock the ring (ring records or zadLibs missing); it stays pending")
        return
    endif
    _lockingRing = True
    Actor loc_player = Game.GetPlayer()
    Bool loc_worn = loc_player.GetItemCount(RingRendered) > 0
    if !loc_worn
        RegisterForModEvent(LockedEventName, "OnRingDeviceLocked")
        Int loc_attempt = 0
        while !loc_worn && loc_attempt < GooBelt_Utils.MaxRemoveAttempts()
            loc_attempt += 1
            loc_worn = GooBelt_Utils.FitDeviceAndWait(self, LockedDevicesKey, loc_player, loc_libs, RingInventory, RingRendered, None, "", \
                GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), "Nicole's ring")
            if !loc_worn
                Debug.Trace("GooBelt: ring lock attempt " + loc_attempt + "/" + GooBelt_Utils.MaxRemoveAttempts() + " failed")
            endif
        endwhile
    endif
    _lockingRing = False
    if loc_worn
        _ringLockPending = False
        Debug.Trace("GooBelt: Nicole's ring is locked on the player")
        RehireAfterWedding()
    endif
EndFunction

; Takes the ring off for a divorce: authorized removal (the ring is sealed against every other route) and the item destroyed. True once it is gone.
Bool Function RemoveRing()
    UDCustomDeviceMain loc_main = GooBelt_Utils.UdMain()
    if !RingInventory || !RingRendered || !loc_main
        Debug.Trace("GooBelt: cannot remove the ring (ring records or UD missing)")
        return False
    endif
    Bool loc_gone = GooBelt_Utils.RemoveDeviceWithRetries(Game.GetPlayer(), loc_main, RingInventory, RingRendered, None, True, True, \
        GooBelt_Utils.MaxRemoveAttempts(), GooBelt_Utils.DeviceTimeoutSeconds(), GooBelt_Utils.DevicePollSeconds(), \
        GooBelt_Utils.RemoveSettleSeconds(), "Nicole's ring", True)
    if loc_gone
        _ringLockPending = False
    endif
    return loc_gone
EndFunction
