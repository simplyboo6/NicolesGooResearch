Scriptname TIF_GooBelt_NicoleFollowerEndFavor extends TopicInfo

; The body of vanilla's "No. Never mind." fragment: she leaves favor mode.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    if loc_speaker
        loc_speaker.SetDoingFavor(false)
    endif
EndFunction
