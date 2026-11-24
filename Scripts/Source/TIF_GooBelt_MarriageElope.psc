Scriptname TIF_GooBelt_MarriageElope extends TopicInfo

GooBelt_NicoleMarriageScript Property Marriage Auto

; Runs when her Elope forcegreet (the package GooBelt_NicoleElopeForcegreetPackage) has said its lines. Another mod (NFF's Elope) married her
; without our proposal; she now asks for her ring, which is locked on a moment later, and the state becomes "married" like the temple's.
Function Fragment_0(ObjectReference akSpeakerRef)
    Marriage.SetMarriageState(Marriage.StateMarried)
    Marriage.RequestRingLock()
EndFunction
