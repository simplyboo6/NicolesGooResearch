Scriptname TIF_GooBelt_EvolutionAnalyse extends TopicInfo

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_EvolutionQuestScript evolution = GetOwningQuest() as GooBelt_EvolutionQuestScript
    if evolution
        evolution.BeginAnalysis(akSpeakerRef as Actor)
    endif
EndFunction
