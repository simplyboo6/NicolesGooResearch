Scriptname TIF_GooBelt_MarriageFarmhouse extends TopicInfo

; RelationshipMarriageFIN. This INFO belongs to our own topic, so GetOwningQuest() is not FIN.
Quest Property FIN Auto

; "Stay at your farmhouse for now.": FIN stage 10 only, with no MoveSpouse and no stage 20, so the player gets no ownership and she keeps
; living at her farmhouse on her own packages. Lover's Comfort needs FIN stage 10 or later.
Function Fragment_0(ObjectReference akSpeakerRef)
    FIN.SetStage(10)
EndFunction
