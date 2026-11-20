Scriptname TIF_GooBelt_NicoleFollowerTrade extends TopicInfo

; The body of vanilla's trade fragment on INFO 07A1E8.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    if loc_speaker
        loc_speaker.OpenInventory()
    endif
EndFunction
