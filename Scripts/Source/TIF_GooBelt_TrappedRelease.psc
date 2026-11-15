Scriptname TIF_GooBelt_TrappedRelease extends TopicInfo

; The Trapped in Wards quest has no script of its own; the Warded monitor holds the lockout state. The fragment is
; OnEnd, so it runs after Nicole's whole reply: it releases the held lockout and then engages bondage mode on her
; behalf. The removals of another mod's gag and heavy bondage and the fitting happen in the bondage monitor's
; reconcile, not here.
GooBelt_WardedMonitorScript Property Monitor Auto
GooBelt_BondageMonitorScript Property Bondage Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    if Monitor
        Monitor.ReleaseHeldLockout()
    endif
    if Bondage
        Bondage.EngageBondage(Game.GetPlayer(), True)
    endif
EndFunction
