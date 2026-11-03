Scriptname TIF_GooBelt_GuardComment extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_GuardMonitorScript monitor = GetOwningQuest() as GooBelt_GuardMonitorScript
    if monitor
        monitor.StartMainQuest()
    endif
EndFunction
