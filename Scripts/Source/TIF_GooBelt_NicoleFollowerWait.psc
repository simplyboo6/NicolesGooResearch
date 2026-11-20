Scriptname TIF_GooBelt_NicoleFollowerWait extends TopicInfo

; Vanilla's DialogueFollower quest (0750BA); the body is vanilla's own "Wait here." fragment on INFO 07A1E9.
Quest Property pDialogueFollower Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    DialogueFollowerScript loc_follower = pDialogueFollower as DialogueFollowerScript
    if loc_follower
        loc_follower.FollowerWait()
    endif
EndFunction
