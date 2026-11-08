Scriptname TIF_GooBelt_TrappedHowLong extends TopicInfo

; The Trapped in Wards quest has no script of its own; the Warded monitor holds the lockout state.
GooBelt_WardedMonitorScript Property Monitor Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    if Monitor
        Monitor.ShowRemainingTime()
    endif
EndFunction
