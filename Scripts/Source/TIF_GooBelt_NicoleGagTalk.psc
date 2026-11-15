Scriptname TIF_GooBelt_NicoleGagTalk extends TopicInfo

zadGagQuestScript Property Gag Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    ; DD's own "I understand you." (zadGagTif05) does the same: canTalk hides DD's and Devious Interests' gag branches until the Dialogue Menu closes.
    if Gag
        Gag.enableTalk()
    endif
EndFunction
