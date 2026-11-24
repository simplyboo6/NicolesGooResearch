Scriptname TIF_GooBelt_MarriageRingLove extends TopicInfo

GooBelt_NicoleMarriageScript Property Marriage Auto

; Runs when "I really love the ring." ends. The ring's "Nicole's devices" button appears from now on.
Function Fragment_0(ObjectReference akSpeakerRef)
    Marriage.SetControlsUnlocked(True)
EndFunction
