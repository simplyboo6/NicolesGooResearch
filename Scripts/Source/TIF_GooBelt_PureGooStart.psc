Scriptname TIF_GooBelt_PureGooStart extends TopicInfo

; The offer lives on the Goo Protection quest, which owns the dialogue, so The Pure Goo Belt quest (not running yet) is
; reached through this property.
GooBelt_PureGooBeltQuestScript Property PureGoo Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    if PureGoo
        PureGoo.StartFitting()
    endif
EndFunction
