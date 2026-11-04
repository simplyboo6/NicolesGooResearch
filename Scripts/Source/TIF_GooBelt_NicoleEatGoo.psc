Scriptname TIF_GooBelt_NicoleEatGoo extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_QuestController controller = GetOwningQuest() as GooBelt_QuestController
    if controller
        controller.NicoleFeedGoo()
    endif
EndFunction

Function Fragment_1(ObjectReference akSpeakerRef)
    GooBelt_QuestController controller = GetOwningQuest() as GooBelt_QuestController
    if controller
        controller.NicoleTestComplete()
    endif
EndFunction
