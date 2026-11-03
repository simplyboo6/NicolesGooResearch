Scriptname TIF_GooBelt_Wylandriah extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_QuestController controller = GetOwningQuest() as GooBelt_QuestController
    if controller
        controller.Stage20()
    endif
EndFunction
