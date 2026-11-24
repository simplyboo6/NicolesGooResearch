Scriptname TIF_GooBelt_MarriageGreeting extends TopicInfo

GooBelt_NicoleMarriageScript Property Marriage Auto

; Runs when her post-wedding greeting (RelationshipMarriageFIN topic 02E118, or HearthFires' 003D71 for a player with children) starts.
; Vanilla's TIF__0002E11A sets FIN stage 5 here; ours also records that they are married and asks the quest script for the ring lock.
Function Fragment_0(ObjectReference akSpeakerRef)
    GetOwningQuest().SetStage(5)
    Marriage.SetMarriageState(Marriage.StateMarried)
    Marriage.RequestRingLock()
EndFunction
