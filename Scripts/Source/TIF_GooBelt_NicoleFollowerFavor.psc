Scriptname TIF_GooBelt_NicoleFollowerFavor extends TopicInfo

; The body of vanilla's "I need you to do something." fragment on INFO 0E1567: she enters favor mode, which makes vanilla's
; favor-state topics (and ours) apply to her.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    if loc_speaker
        loc_speaker.SetDoingFavor()
    endif
EndFunction
