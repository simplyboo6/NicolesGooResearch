Scriptname TIF_GooBelt_MarriageWeddingOwnHouse extends TopicInfo

; The player's own house alias (SpouseHouse, alias 9 of RelationshipMarriageFIN).
ReferenceAlias Property SpouseHouse Auto

; HearthFires' TIF__000CD52C (the wedding-day "Living with you would be perfect." INFO): stage 10, move her in, then stage 20, which is what
; gives the player the house.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    GetOwningQuest().SetStage(10)
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(loc_speaker, SpouseHouse)
    GetOwningQuest().SetStage(20)
EndFunction
