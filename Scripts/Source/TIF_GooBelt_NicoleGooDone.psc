Scriptname TIF_GooBelt_NicoleGooDone extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_QuestController controller = GetOwningQuest() as GooBelt_QuestController
    if controller
        controller.NicoleTestComplete()
    endif
EndFunction
