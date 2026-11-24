Scriptname GooBelt_NicoleMarriageScript extends Quest
{Nicole's Ring: the marriage state and the 14-day teammate timer that unlocks the proposal. Hidden start-game quest; its dialogue and fragments are in the records.}

; Nicole, forced to her placed reference.
ReferenceAlias Property NicoleAlias Auto
; The Pure Goo Suit quest: the timer starts at its stage 100.
Quest Property PureGooSuit Auto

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
; One game hour between ticks.
Float Property TickHours = 1.0 AutoReadOnly

; No arrays (script-level arrays added after a save cannot be created on it). These two are Auto properties because the proposal
; topic's GetVMQuestVariable conditions read their compiler-generated backing variables ("::MarriageState_var" and
; "::TeammateDays_var", like DD's "::canTalk_var"; a plain variable has no such name): rename them in Records/NicoleMarriage.cs too.
; Write them through the functions below; the properties are Hidden because nothing else sets them.
Int Property MarriageState = 0 Auto Hidden
; Game days Nicole has been the player's teammate since The Pure Goo Suit completed. It keeps counting after 14.
Float Property TeammateDays = 0.0 Auto Hidden

Bool _followedBeforeWedding = False
Bool _controlsUnlocked = False
; Game time (Utility.GetCurrentGameTime, in days) of the last tick, or 0.0 before the first.
Float _lastTick = 0.0

Event OnInit()
    Tick()
EndEvent

; Called by the Player alias script on every load; re-registers the timer in case the registration was lost.
Function OnGameLoaded()
    Tick()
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
    RegisterForSingleUpdateGameTime(TickHours)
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
    return _controlsUnlocked
EndFunction

Function SetControlsUnlocked(Bool abValue)
    _controlsUnlocked = abValue
EndFunction
