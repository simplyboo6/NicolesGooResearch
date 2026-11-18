Scriptname TIF_GooBelt_PureGooSuitComplete extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_PureGooSuitQuestScript loc_suit = GetOwningQuest() as GooBelt_PureGooSuitQuestScript
    if loc_suit
        loc_suit.Complete()
    endif
EndFunction
