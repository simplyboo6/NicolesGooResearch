Scriptname TIF_GooBelt_MarriageWeddingHouse extends TopicInfo

; The house alias of RelationshipMarriageFIN (the city, homestead or Creation Club house this INFO's topic names).
ReferenceAlias Property House Auto

; The body shared by every wedding-day house INFO of HearthFires (BYOH_TIF__01003E51, TIF__000CD595, TIF__02000D29 and the rest, probed in
; docs/nicoles-ring-probes.md): FIN stage 10, then move her in. The player-house INFO also sets stage 20 (TIF_GooBelt_MarriageWeddingOwnHouse).
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(loc_speaker, House)
EndFunction
