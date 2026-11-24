Scriptname TIF_GooBelt_MarriageKidnapRescued extends TopicInfo

; HearthFires' BYOH_TIF__010008A4 and BYOH_TIF__010008A5 (BanditAttack2's spouse topic): the rescue, quest stage 100.
Function Fragment_0(ObjectReference akSpeakerRef)
    GetOwningQuest().SetStage(100)
EndFunction
