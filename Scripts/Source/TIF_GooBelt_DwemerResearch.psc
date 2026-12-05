Scriptname TIF_GooBelt_DwemerResearch extends TopicInfo
{Starts the visible Dwemer Control quest from Nicole's post-suit research question.}

Function Fragment_0(ObjectReference akSpeakerRef)
    GooBelt_DwemerControlMonitorScript loc_monitor = GooBelt_Utils.DwemerControlMonitor()
    if loc_monitor
        loc_monitor.EnsureChestItem()
    endif
    Quest loc_quest = GooBelt_Utils.DwemerControlQuest()
    if !loc_quest
        return
    endif
    if !loc_quest.IsRunning()
        loc_quest.Start()
    endif
    if loc_quest.GetStage() < 10
        loc_quest.SetStage(10)
    endif
    loc_quest.SetObjectiveDisplayed(10, True)
EndFunction
