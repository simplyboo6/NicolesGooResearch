Scriptname TIF_GooBelt_EvolutionStart extends TopicInfo

; The offer lives on the Goo Protection quest, which owns the dialogue, so the Goo Evolution quest
; (not running yet) is reached through this property.
GooBelt_EvolutionQuestScript Property GooEvolution Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    if GooEvolution
        GooEvolution.StartFitting()
    endif
EndFunction
