Scriptname TIF_GooBelt_MarriageMoveOwnHouse extends TopicInfo

; The player's own house alias (SpouseHouse, alias 9 of RelationshipMarriageFIN).
ReferenceAlias Property SpouseHouse Auto

; HearthFires' TIF__000C57F9 ("Your old place would suit us just fine."): move her in, then stage 20.
Function Fragment_0(ObjectReference akSpeakerRef)
    Actor loc_speaker = akSpeakerRef as Actor
    (GetOwningQuest() as RelationshipMarriageSpouseHouseScript).MoveSpouse(loc_speaker, SpouseHouse)
    GetOwningQuest().SetStage(20)
EndFunction
