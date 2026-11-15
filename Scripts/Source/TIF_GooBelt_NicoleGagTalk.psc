Scriptname TIF_GooBelt_NicoleGagTalk extends TopicInfo

zadGagQuestScript Property Gag Auto
; Game day until which the gag line stays quiet (the INFO needs GameDaysPassed >= this).
GlobalVariable Property QuietUntil Auto
; Five game minutes, in days.
Float Property QuietDays = 0.0035 AutoReadOnly

Function Fragment_0(ObjectReference akSpeakerRef)
    ; DD's own "I understand you." (zadGagTif05) does the same: canTalk hides DD's and Devious Interests' gag branches until the Dialogue Menu closes.
    if Gag
        Gag.enableTalk()
    endif
    ; Reasoned, unverified: DD resets canTalk when the Dialogue Menu closes, which makes the blocking branch valid
    ; again, so Nicole started the line unprompted after a conversation and the next conversation skipped it. The quiet
    ; window keeps the INFO out of reach until the conversation is over.
    if QuietUntil
        QuietUntil.SetValue(Utility.GetCurrentGameTime() + QuietDays)
    endif
EndFunction
