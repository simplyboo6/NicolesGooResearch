Scriptname TIF_GooBelt_MarriageMoveHouse extends TopicInfo

; The house alias of RelationshipMarriageFIN the topic names.
ReferenceAlias Property House Auto

; The "move somewhere else" destinations of HearthFires (TIF__000C57F2, BYOH_TIF__01003E2A, TIF__02000D44 and the rest): FIN is already past
; stage 10, so only the move.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(loc_speaker, House)
EndFunction
