Scriptname TIF_GooBelt_MarriageReconcile extends TopicInfo

; Vanilla's TIF__00074316: break-up stage 100 (rank 3, courting faction, courting stage 20, then the quest stops).
Function Fragment_0(ObjectReference akSpeakerRef)
    GetOwningQuest().SetStage(100)
EndFunction
