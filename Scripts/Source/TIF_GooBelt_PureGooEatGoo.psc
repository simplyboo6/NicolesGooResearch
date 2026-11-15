Scriptname TIF_GooBelt_PureGooEatGoo extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_PureGooBeltQuestScript pureGoo = GetOwningQuest() as GooBelt_PureGooBeltQuestScript
    if pureGoo
        pureGoo.FeedGoo()
    endif
EndFunction
