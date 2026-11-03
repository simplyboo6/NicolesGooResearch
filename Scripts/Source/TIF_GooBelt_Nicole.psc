Scriptname TIF_GooBelt_Nicole extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_QuestController controller = GetOwningQuest() as GooBelt_QuestController
    if controller
        controller.TryBuySoulKey(akSpeakerRef as Actor)
    endif
EndFunction
