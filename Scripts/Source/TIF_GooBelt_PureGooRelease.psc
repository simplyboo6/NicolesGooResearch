Scriptname TIF_GooBelt_PureGooRelease extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_PureGooBeltQuestScript pureGoo = GetOwningQuest() as GooBelt_PureGooBeltQuestScript
    if pureGoo
        pureGoo.Complete()
    endif
EndFunction
