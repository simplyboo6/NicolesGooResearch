Scriptname TIF_GooBelt_PureGooSuitStart extends TopicInfo

; The offer lives on the Goo Protection quest, which owns the dialogue, so The Pure Goo Suit quest (not running yet) is
; reached through this property.
GooBelt_PureGooSuitQuestScript Property PureGooSuit Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    if PureGooSuit
        PureGooSuit.StartAdventure()
    endif
EndFunction
