Scriptname TIF_GooBelt_PureGooSuitFollow extends TopicInfo

; Vanilla's DialogueFollower quest, as in the generic recruit fragment.
Quest Property DialogueFollower Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    DialogueFollowerScript loc_follower = DialogueFollower as DialogueFollowerScript
    if loc_follower
        loc_follower.SetFollower(akSpeakerRef)
        Debug.Trace("GooBelt: Nicole joined the player as a follower")
    endif
EndFunction
