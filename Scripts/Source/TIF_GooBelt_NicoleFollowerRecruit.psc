Scriptname TIF_GooBelt_NicoleFollowerRecruit extends TopicInfo

; Vanilla's DialogueFollower quest (0750BA), as in vanilla's recruit fragment on INFO 0B0EE9 and TIF_GooBelt_PureGooSuitFollow.
Quest Property pDialogueFollower Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    DialogueFollowerScript loc_follower = pDialogueFollower as DialogueFollowerScript
    if loc_follower
        loc_follower.SetFollower(akSpeakerRef)
        Debug.Trace("GooBelt: Nicole rejoined the player as a follower")
    endif
EndFunction
