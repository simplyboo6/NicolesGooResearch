Scriptname TIF_GooBelt_PureGooResult extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_PureGooBeltQuestScript pureGoo = GetOwningQuest() as GooBelt_PureGooBeltQuestScript
    if pureGoo
        pureGoo.Refit()
    endif
EndFunction
