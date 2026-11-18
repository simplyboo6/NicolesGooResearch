Scriptname TIF_GooBelt_PureGooSuitResume extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_PureGooSuitQuestScript loc_suit = GetOwningQuest() as GooBelt_PureGooSuitQuestScript
    if loc_suit
        loc_suit.Resume()
    endif
EndFunction
