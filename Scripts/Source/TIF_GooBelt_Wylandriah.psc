Scriptname TIF_GooBelt_Wylandriah extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_GuardMonitorScript monitor = GetOwningQuest() as GooBelt_GuardMonitorScript
    if monitor
        monitor.StartWylandriahEntry()
    endif
EndFunction
