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
; PlayerMarriedFaction (0C6472): vanilla adds a spouse at the wedding. NFF's Elope adds her without our proposal, and its divorce removes her.
Faction Property PlayerMarriedFaction Auto

; Short globals the dialogue conditions read (GetGlobalValue); SyncGlobals keeps them in step with the state below. GetVMQuestVariable on this
; script's own variables did not make the proposal show in game (0.3.136), so no condition reads the script.
GlobalVariable Property MarriageStateGlobal Auto
GlobalVariable Property ProposalReadyGlobal Auto
GlobalVariable Property RingControlsGlobal Auto
; Nicole's two divorce lines (GooBelt_NicoleMarriage topics, said with Say one after the other: Say plays one response of a topic).
Topic Property DivorceLineOne Auto
Topic Property DivorceLineTwo Auto

; The device-control menus (Records/NicoleControlsMenu.cs; spec "Device controls"): the main menu and one message box per submenu. The
; buttons are resolved by index, so each Main* constant and Pick* function follows its MESG's button order.
Message Property ControlsMainMsg Auto
Message Property ControlsBeltMsg Auto
Message Property ControlsBraMsg Auto
Message Property ControlsCuffsMsg Auto
Message Property ControlsSuitMsg Auto
Message Property ControlsHoodMsg Auto
Message Property ControlsColorMsg Auto
; Nicole's barks (GooBelt_NicoleMarriage topics, said with Say): applying, UD busy, belt or catsuit off, wards off, wards on, and hood set to
; "Nicole chooses".
Topic Property BarkApplying Auto
Topic Property BarkBusy Auto
Topic Property BarkOff Auto
Topic Property BarkWardsOff Auto
Topic Property BarkWardsOn Auto
Topic Property BarkHood Auto

; The main menu's buttons: Belt, Bra, Cuffs, Suit and Color open a submenu, Wards and Bondage flip on one click, and any other index is Done (index 7).
Int Property MainBelt = 0 AutoReadOnly
Int Property MainBra = 1 AutoReadOnly
Int Property MainCuffs = 2 AutoReadOnly
Int Property MainSuit = 3 AutoReadOnly
Int Property MainColor = 4 AutoReadOnly
Int Property MainWards = 5 AutoReadOnly
Int Property MainBondage = 6 AutoReadOnly
; Real seconds between the Done button and the change, and between retries while UD is busy with her.
Float Property ApplyDelaySeconds = 0.25 AutoReadOnly
Float Property ApplyRetrySeconds = 1.0 AutoReadOnly
; Retries before the change is left for her next load (about 120 s).
Int Property ApplyMaxTries = 120 AutoReadOnly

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
; The soft dependency on Nether's Follower Framework (never a master: no compile dependency on its scripts).
String Property NffPluginName = "nwsFollowerFramework.esp" AutoReadOnly
; Real seconds between the two divorce lines, and from the lines to the ring removal.
Float Property DivorceLineSeconds = 4.0 AutoReadOnly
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

; No arrays (script-level arrays added after a save cannot be created on it). These three stay Auto properties for save compatibility; the
; dialogue reads the globals above, which SyncGlobals sets from them.
; Write them through the functions below; the properties are Hidden because nothing else sets them.
Int Property MarriageState = 0 Auto Hidden
; Game days Nicole has been the player's teammate since The Pure Goo Suit completed. It keeps counting after 14.
Float Property TeammateDays = 0.0 Auto Hidden
; Set by the "I really love the ring" conversation; it shows the ring's "Nicole's devices" button.
Bool Property ControlsUnlocked = False Auto Hidden

; Set by Done in the control menu while Nicole is loaded; OnUpdate then applies her set. Cleared once it ran, or when she is no longer loaded.
Bool _applyPending = False
Int _applyTries = 0
; Real time the Done button queued the apply, for the timing trace.
Float _applyStartSeconds = 0.0
; A group other than the wards changed during this visit, so her set must be applied.
Bool _setChanged = False
; The barks owed for this visit's changes; only one is said (BarkWardsOff, BarkWardsOn, BarkOff, then BarkHood).
Bool _barkOff = False
Bool _barkWardsOff = False
Bool _barkWardsOn = False
Bool _barkHood = False

Bool _followedBeforeWedding = False
; Set when a divorce was detected; OnUpdate runs it off the detecting thread. _divorcing guards a divorce already running.
Bool _divorcePending = False
Bool _divorcing = False
; Her two divorce lines were said for this divorce; cleared when it completes, so the hourly retries do not repeat them.
Bool _divorceSpoken = False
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
    SyncGlobals()
    Tick()
EndEvent

; Called by the Player alias script on every load; re-registers the timer in case the registration was lost.
Function OnGameLoaded()
    ; Also resyncs after a console setpqv or any change made outside the setters.
    SyncGlobals()
    Tick()
    ; After Tick, whose wedding poll would otherwise replace this registration (the poll runs after the lock).
    if _ringLockPending || _divorcePending
        RegisterForSingleUpdate(RingLockDelaySeconds)
    elseif _applyPending
        RegisterForSingleUpdate(ApplyDelaySeconds)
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
    CheckMarriage()
    ; A lock or divorce that failed all its attempts has no update registered; the hourly tick tries again.
    if (_ringLockPending && !_lockingRing) || (_divorcePending && !_divorcing)
        RegisterForSingleUpdate(RingLockDelaySeconds)
    endif
    SyncGlobals()
    ArmWeddingPoll()
    RegisterForSingleUpdateGameTime(TickHours)
EndFunction

; Mirrors the script state into the globals the dialogue conditions read: the state, 1 once she has traveled ProposalDays, and 1 once the controls are unlocked.
Function SyncGlobals()
    if MarriageStateGlobal
        MarriageStateGlobal.SetValueInt(MarriageState)
    endif
    if ProposalReadyGlobal
        if TeammateDays >= ProposalDays
            ProposalReadyGlobal.SetValueInt(1)
        else
            ProposalReadyGlobal.SetValueInt(0)
        endif
    endif
    if RingControlsGlobal
        if ControlsUnlocked
            RingControlsGlobal.SetValueInt(1)
        else
            RingControlsGlobal.SetValueInt(0)
        endif
    endif
EndFunction

; True when Nether's Follower Framework is installed; resolved at runtime, like Devious Curses.
Bool Function IsNffInstalled()
    return Game.GetModByName(NffPluginName) != 255
EndFunction

; Called from the tick, a game load (through Tick) and the Player alias's OnLocationChange. Compares Nicole's PlayerMarriedFaction membership with
; our state, which sees a marriage or divorce another mod made.
Function CheckMarriage()
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if !loc_nicole || !PlayerMarriedFaction
        return
    endif
    Bool loc_inFaction = loc_nicole.IsInFaction(PlayerMarriedFaction)
    if loc_inFaction
        ; Elope. Not gated on NFF: the faction test is cheap and it does not matter who married her. From none or declined, and from engaged
        ; when our wedding is not in its window: our own wedding adds her to the faction at its stage 100, while the state is still engaged
        ; and before the greeting sets married, but an Elope with the wedding not running (or not done) is not ours.
        Bool loc_ownCeremony = WeddingQuest && (WeddingQuest.IsRunning() || WeddingQuest.GetStageDone(WeddingDoneStage))
        if MarriageState == StateNone || MarriageState == StateDeclined || (MarriageState == StateEngaged && !loc_ownCeremony)
            SetMarriageState(StateEloped)
            ; Starts her forcegreet package now rather than at her next package evaluation.
            loc_nicole.EvaluatePackage()
        endif
    elseif MarriageState == StateEloped
        ; Divorced before her forcegreet ran: nothing was locked yet.
        SetMarriageState(StateNone)
    elseif MarriageState == StateMarried && IsNffInstalled() && !_divorcePending && !_divorcing
        ; Divorce: only NFF takes her out of the faction, so it is gated on NFF.
        Debug.Trace("GooBelt: Nicole left PlayerMarriedFaction while married; the divorce is pending")
        _divorcePending = True
        RegisterForSingleUpdate(RingLockDelaySeconds)
    endif
EndFunction

; The divorce (spec "NFF paths"): her two lines, the authorized ring removal, her choices cleared, the wards on, the controls revoked, the state
; back to "none" and her stage-based set. The timer keeps its value. If the ring cannot be removed the state stays "married" and the next check
; tries again.
Function Divorce()
    _divorcePending = False
    if _divorcing || MarriageState != StateMarried
        return
    endif
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if !loc_nicole || loc_nicole.IsInFaction(PlayerMarriedFaction)
        return
    endif
    _divorcing = True
    if !_divorceSpoken && loc_nicole.Is3DLoaded()
        _divorceSpoken = True
        SayBark(DivorceLineOne)
        Utility.Wait(DivorceLineSeconds)
        SayBark(DivorceLineTwo)
        Utility.Wait(DivorceLineSeconds)
    endif
    if !RemoveRing()
        Debug.Trace("GooBelt: the divorce could not remove the ring; it is retried at the next check")
        _divorcing = False
        return
    endif
    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if loc_controller
        loc_controller.ClearNicoleChoices()
    endif
    ; Also lets the "I really love the ring" topic show after a future remarriage.
    SetControlsUnlocked(False)
    SetMarriageState(StateNone)
    _divorceSpoken = False
    ReapplyNicoleSet()
    _divorcing = False
    Debug.Trace("GooBelt: the divorce is complete")
EndFunction

; While engaged and before the wedding quest can run its ceremony, remembers whether she is the player's teammate, so that after the
; ceremony dismisses her the quest can take her back. Called on the proposal, every hourly tick and every load. Once the wedding quest
; runs (booking with Maramal starts it) or its stage 10 is done, the dismiss may have happened, so the flag is never overwritten.
Function RecordFollowing()
    if MarriageState != StateEngaged
        return
    endif
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if !loc_nicole
        return
    endif
    Bool loc_following = loc_nicole.IsPlayerTeammate()
    ; Read the quest after the teammate flag: a dismiss that landed in between is not recorded.
    if !WeddingQuest || (!WeddingQuest.IsRunning() && !WeddingQuest.GetStageDone(WeddingStartStage))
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
    if _divorcePending
        Divorce()
    endif
    if _applyPending
        ApplyControls()
    endif
    PollWedding()
EndEvent

Function PollWedding()
    if !WeddingQuest
        return
    endif
    if !WeddingQuest.IsRunning()
        ; The quest can stop between two polls, right after stage 100; the vows still need handling once.
        if _startHandled && !_doneHandled && WeddingQuest.GetStageDone(WeddingDoneStage)
            _doneHandled = True
            HandleVowsDone()
        endif
        return
    endif
    if !WeddingQuest.GetStageDone(WeddingStartStage)
        ; A ceremony that has not started: arm both steps for it.
        _startHandled = False
        _doneHandled = False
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

; The wedding dismissed her; when she was traveling with the player before it, she follows again. Clears the snapshot either way.
Function RehireAfterWedding()
    Bool loc_followed = _followedBeforeWedding
    ; Cleared so that a later marriage takes a fresh snapshot.
    _followedBeforeWedding = False
    if !loc_followed
        Debug.Trace("GooBelt: Nicole was not following before the wedding; not re-hired")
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
    SyncGlobals()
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

; Unlocking stores her current set as the choices (GooBelt_QuestController.StoreDefaultNicoleChoices), so nothing changes until the player does.
Function SetControlsUnlocked(Bool abValue)
    if abValue && !ControlsUnlocked
        GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
        if loc_controller
            loc_controller.StoreDefaultNicoleChoices()
        endif
    endif
    ControlsUnlocked = abValue
    SyncGlobals()
EndFunction

; Shows the controls main menu with Message.Show and runs the controls loop from the pressed button. Returns True to close UD's device menu.
Bool Function ShowDeviceControls()
    if !ControlsMainMsg
        Debug.Trace("GooBelt: cannot open Nicole's device controls (menu missing)")
        return True
    endif
    return OpenDeviceControls(ControlsMainMsg.Show())
EndFunction

; The ring's Special button: the ring shows the main menu (ShowDeviceControls) and passes the pressed button as aiFirstPick, then this runs the main menu in a loop (each
; submenu or toggle stores its choice at once and shows it in a notification: a MESG button cannot show a value) until Done, then applies her set off this thread. Back in a submenu returns to the
; main menu. Like the Warded lockout picker, the menus open inside UD's menu callback. True closes UD's device menu.
Bool Function OpenDeviceControls(Int aiFirstPick)
    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    if !loc_controller || !ControlsMainMsg
        Debug.Trace("GooBelt: cannot open Nicole's device controls (controller or menu missing)")
        return True
    endif
    _setChanged = False
    Bool loc_done = False
    Int loc_pick = aiFirstPick
    while !loc_done
        if loc_pick == MainBelt
            PickBelt(loc_controller)
        elseif loc_pick == MainBra
            PickBra(loc_controller)
        elseif loc_pick == MainCuffs
            PickCuffs(loc_controller)
        elseif loc_pick == MainSuit
            PickSuit(loc_controller)
        elseif loc_pick == MainColor
            PickColor(loc_controller)
        elseif loc_pick == MainWards
            ToggleChoice(loc_controller, loc_controller.GroupWards, "Wards")
        elseif loc_pick == MainBondage
            ToggleChoice(loc_controller, loc_controller.GroupBondage, "Bondage")
        else
            loc_done = True
        endif
        if !loc_done
            loc_pick = ControlsMainMsg.Show()
        endif
    endwhile
    FinishControls()
    return True
EndFunction

; Stores one choice and tells the player; the barks and the apply flag follow from what changed.
Function Choose(GooBelt_QuestController akController, String asGroup, String asLabel, String asName, Int aiValue)
    Debug.Notification(asLabel + ": " + asName + ".")
    StoreChoice(akController, asGroup, aiValue)
EndFunction

; Stores a choice without telling the player (the merged cuffs menu tells once for its two groups).
Function StoreChoice(GooBelt_QuestController akController, String asGroup, Int aiValue)
    if akController.GetNicoleChoice(asGroup) == aiValue
        return
    endif
    akController.SetNicoleChoice(asGroup, aiValue)
    if asGroup == akController.GroupWards
        ; Only the watcher reads it, so nothing needs applying.
        _barkWardsOff = aiValue == 0
        _barkWardsOn = aiValue != 0
        return
    endif
    _setChanged = True
    ; Recomputed rather than only set, so switching a piece back on in the same visit drops its bark.
    if asGroup == akController.GroupBelt || asGroup == akController.GroupCatsuit
        if aiValue == 0
            _barkOff = True
        elseif akController.GetNicoleChoice(akController.GroupBelt) != 0 && akController.GetNicoleChoice(akController.GroupCatsuit) != 0
            _barkOff = False
        endif
    elseif asGroup == akController.GroupHood
        _barkHood = aiValue == 0
    endif
EndFunction

Function PickBelt(GooBelt_QuestController akController)
    Int loc_pick = ControlsBeltMsg.Show()
    if loc_pick == 0
        Choose(akController, akController.GroupBelt, "Belt", "Warded", 1)
    elseif loc_pick == 1
        Choose(akController, akController.GroupBelt, "Belt", "Goo-Steel", 2)
    elseif loc_pick == 2
        Choose(akController, akController.GroupBelt, "Belt", "Soul-Goo", 3)
    elseif loc_pick == 3
        Choose(akController, akController.GroupBelt, "Belt", "none", 0)
    endif
EndFunction

Function PickBra(GooBelt_QuestController akController)
    Int loc_pick = ControlsBraMsg.Show()
    if loc_pick == 0
        Choose(akController, akController.GroupBra, "Bra", "Warded", 1)
    elseif loc_pick == 1
        Choose(akController, akController.GroupBra, "Bra", "Goo-Steel", 2)
    elseif loc_pick == 2
        Choose(akController, akController.GroupBra, "Bra", "none", 0)
    endif
EndFunction

; The merged cuffs menu (one menu for both groups): Both, Arms only, Legs only, None, Back. It sets the arm and leg cuffs'
; two stored choices, so EquipNicoleSet still reads one key per piece.
Function PickCuffs(GooBelt_QuestController akController)
    Int loc_pick = ControlsCuffsMsg.Show()
    if loc_pick == 0
        Debug.Notification("Cuffs: Both.")
        StoreChoice(akController, akController.GroupArmCuffs, 1)
        StoreChoice(akController, akController.GroupLegCuffs, 1)
    elseif loc_pick == 1
        Debug.Notification("Cuffs: Arms only.")
        StoreChoice(akController, akController.GroupArmCuffs, 1)
        StoreChoice(akController, akController.GroupLegCuffs, 0)
    elseif loc_pick == 2
        Debug.Notification("Cuffs: Legs only.")
        StoreChoice(akController, akController.GroupArmCuffs, 0)
        StoreChoice(akController, akController.GroupLegCuffs, 1)
    elseif loc_pick == 3
        Debug.Notification("Cuffs: None.")
        StoreChoice(akController, akController.GroupArmCuffs, 0)
        StoreChoice(akController, akController.GroupLegCuffs, 0)
    endif
EndFunction

; The Suit submenu: Catsuit, Gloves and Boots flip on one click (the menu stays open), Hood opens its own menu, Back returns.
Function PickSuit(GooBelt_QuestController akController)
    Bool loc_back = False
    while !loc_back
        Int loc_pick = ControlsSuitMsg.Show()
        if loc_pick == 0
            ToggleChoice(akController, akController.GroupCatsuit, "Catsuit")
        elseif loc_pick == 1
            ToggleChoice(akController, akController.GroupGloves, "Gloves")
        elseif loc_pick == 2
            ToggleChoice(akController, akController.GroupBoots, "Boots")
        elseif loc_pick == 3
            PickHood(akController)
        else
            loc_back = True
        endif
    endwhile
EndFunction

; Flips an on/off group (1 on, 0 off) and tells the player the new value.
Function ToggleChoice(GooBelt_QuestController akController, String asGroup, String asLabel)
    if akController.GetNicoleChoice(asGroup) == 0
        Choose(akController, asGroup, asLabel, "on", 1)
    else
        Choose(akController, asGroup, asLabel, "off", 0)
    endif
EndFunction

; The one color of the catsuit, gloves, boots and hood: Black, Red, White, Back.
Function PickColor(GooBelt_QuestController akController)
    Int loc_pick = ControlsColorMsg.Show()
    if loc_pick == 0
        Choose(akController, akController.GroupColor, "Color", "Black", 1)
    elseif loc_pick == 1
        Choose(akController, akController.GroupColor, "Color", "Red", 2)
    elseif loc_pick == 2
        Choose(akController, akController.GroupColor, "Color", "White", 3)
    endif
EndFunction

; The hood: On, Off, Nicole chooses, Back.
Function PickHood(GooBelt_QuestController akController)
    Int loc_pick = ControlsHoodMsg.Show()
    if loc_pick == 0
        Choose(akController, akController.GroupHood, "Hood", "on", 1)
    elseif loc_pick == 1
        Choose(akController, akController.GroupHood, "Hood", "off", 2)
    elseif loc_pick == 2
        Choose(akController, akController.GroupHood, "Hood", "Nicole chooses", 0)
    endif
EndFunction

; Nicole says a bark when she is loaded; away, there is nobody to hear it.
Function SayBark(Topic akTopic)
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if loc_nicole && akTopic && loc_nicole.Is3DLoaded()
        loc_nicole.Say(akTopic)
    endif
EndFunction

; True while UD or the controller is still working on her devices.
Bool Function IsNicoleBusy(Actor akNicole)
    GooBelt_NicoleScript loc_script = akNicole as GooBelt_NicoleScript
    GooBelt_QuestController loc_controller = GooProtection as GooBelt_QuestController
    return (loc_script && loc_script.IsUdBusy(None, None)) || (loc_controller && loc_controller.IsNicoleSetBusy())
EndFunction

; After Done. A change to the set is applied now when her 3D is loaded (off this thread, from OnUpdate); away, it is only stored and her
; next load applies it (GooBelt_NicoleScript.OnLoad). A wards-only change needs no apply, so its bark is said at once.
Function FinishControls()
    Actor loc_nicole = NicoleAlias.GetActorReference()
    Bool loc_loaded = loc_nicole && loc_nicole.Is3DLoaded()
    if !loc_loaded
        ClearBarks()
        return
    endif
    if !_setChanged
        SayPendingBark()
        return
    endif
    if IsNicoleBusy(loc_nicole)
        SayBark(BarkBusy)
    else
        SayBark(BarkApplying)
    endif
    _applyPending = True
    _applyTries = 0
    _applyStartSeconds = Utility.GetCurrentRealTime()
    RegisterForSingleUpdate(ApplyDelaySeconds)
EndFunction

; Runs from OnUpdate: applies her set once UD is free (retrying every ApplyRetrySeconds, up to ApplyMaxTries), then says the bark.
Function ApplyControls()
    Actor loc_nicole = NicoleAlias.GetActorReference()
    if !loc_nicole || !loc_nicole.Is3DLoaded()
        ; Her load applies the stored choices.
        _applyPending = False
        ClearBarks()
        return
    endif
    if IsNicoleBusy(loc_nicole) && _applyTries < ApplyMaxTries
        _applyTries += 1
        RegisterForSingleUpdate(ApplyRetrySeconds)
        return
    endif
    _applyPending = False
    ReapplyNicoleSet()
    Debug.Trace("GooBelt: ring apply took " + (Utility.GetCurrentRealTime() - _applyStartSeconds) + " s")
    SayPendingBark()
EndFunction

; Says the most important owed bark, and forgets the rest.
Function SayPendingBark()
    if _barkWardsOff
        SayBark(BarkWardsOff)
    elseif _barkWardsOn
        SayBark(BarkWardsOn)
    elseif _barkOff
        SayBark(BarkOff)
    elseif _barkHood
        SayBark(BarkHood)
    endif
    ClearBarks()
EndFunction

Function ClearBarks()
    _barkOff = False
    _barkWardsOff = False
    _barkWardsOn = False
    _barkHood = False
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
