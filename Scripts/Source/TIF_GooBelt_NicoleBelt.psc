Scriptname TIF_GooBelt_NicoleBelt extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_QuestController controller = GetOwningQuest() as GooBelt_QuestController
    if controller
        controller.NicoleConfronted()
    endif
EndFunction
