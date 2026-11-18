Scriptname TIF_GooBelt_PureGooSuitTest extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_PureGooSuitQuestScript loc_suit = GetOwningQuest() as GooBelt_PureGooSuitQuestScript
    if loc_suit
        loc_suit.TestDiscussed()
    endif
EndFunction
