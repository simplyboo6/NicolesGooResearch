Scriptname TIF_GooBelt_EvolutionBriefing extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_EvolutionQuestScript evolution = GetOwningQuest() as GooBelt_EvolutionQuestScript
    if evolution
        evolution.Briefed()
    endif
EndFunction
