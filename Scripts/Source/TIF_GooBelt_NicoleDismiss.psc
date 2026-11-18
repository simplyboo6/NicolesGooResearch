Scriptname TIF_GooBelt_NicoleDismiss extends TopicInfo

; Property names and logic copied from vanilla's generic dismiss INFO 07A1EA (TIF__0007A1EA).
Quest Property pDialogueFollower Auto
Faction Property DismissedFollowerFaction Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    if loc_speaker && !loc_speaker.IsInFaction(DismissedFollowerFaction)
        (pDialogueFollower as DialogueFollowerScript).DismissFollower(0, 0)
        Debug.Trace("GooBelt: Nicole was dismissed as a follower")
    endif
EndFunction
