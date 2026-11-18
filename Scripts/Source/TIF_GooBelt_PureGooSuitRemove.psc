Scriptname TIF_GooBelt_PureGooSuitRemove extends TopicInfo

; The fallback topic lives on the Goo Protection quest, which always runs, so The Pure Goo Suit quest (possibly stopped) is
; reached through this property.
GooBelt_PureGooSuitQuestScript Property PureGooSuit Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    if PureGooSuit
        PureGooSuit.RemoveSuit()
    endif
EndFunction
