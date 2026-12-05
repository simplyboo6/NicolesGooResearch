Scriptname TIF_GooBelt_DwemerImplant extends TopicInfo
{Sets the Dwemer Implant discussed state and completes the visible Dwemer Control quest if it is running.}

GlobalVariable Property DwemerImplantDiscussed Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    if DwemerImplantDiscussed
        DwemerImplantDiscussed.SetValue(1)
    endif
    Quest loc_quest = GooBelt_Utils.DwemerControlQuest()
    if !loc_quest || !loc_quest.IsRunning()
        return
    endif
    if loc_quest.GetStage() < 20
        loc_quest.SetStage(20)
    endif
    loc_quest.SetObjectiveCompleted(20, True)
    loc_quest.SetObjectiveDisplayed(20, False)
    loc_quest.SetStage(100)
EndFunction
