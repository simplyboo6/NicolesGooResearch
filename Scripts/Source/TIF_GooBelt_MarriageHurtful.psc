Scriptname TIF_GooBelt_MarriageHurtful extends TopicInfo

GooBelt_NicoleMarriageScript Property Marriage Auto
; The follower quest, the faction that says she follows, and the faction that lets the player recruit her.
Quest Property pDialogueFollower Auto
Faction Property CurrentFollowerFaction Auto
Faction Property PotentialFollowerFaction Auto
; Nicole's farmhouse faction: the player's membership makes the farmhouse theirs, so it goes.
Faction Property NicoleHouseFaction Auto

; Vanilla's TIF__00074317 (break-up stage 200: rank -2 and MarriageExcludedFaction) plus the spec's permanent rejection: she leaves the
; party, can no longer be recruited, and her farmhouse is trespass again.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_nicole = akSpeakerRef as Actor
    GetOwningQuest().SetStage(200)
    if loc_nicole.IsInFaction(CurrentFollowerFaction)
        (pDialogueFollower as DialogueFollowerScript).DismissFollower(0, 0)
    endif
    loc_nicole.RemoveFromFaction(PotentialFollowerFaction)
    Game.GetPlayer().RemoveFromFaction(NicoleHouseFaction)
    Marriage.SetMarriageState(Marriage.StateSpurned)
EndFunction
