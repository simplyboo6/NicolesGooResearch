Scriptname TIF_GooBelt_NicoleFollowerFollow extends TopicInfo

; Vanilla's DialogueFollower quest (0750BA). Our topic belongs to GooBelt_NicoleFollower, so GetOwningQuest() is not it. The body is
; vanilla's own "Follow me." fragment on INFO 07A1EB.
Quest Property pDialogueFollower Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    DialogueFollowerScript loc_follower = pDialogueFollower as DialogueFollowerScript
    if loc_follower
        loc_follower.FollowerFollow()
    endif
EndFunction
