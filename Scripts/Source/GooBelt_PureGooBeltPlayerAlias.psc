Scriptname GooBelt_PureGooBeltPlayerAlias extends ReferenceAlias
{Lets The Pure Goo Belt quest resume after a load; OnPlayerLoadGame only reaches an alias holding the player.}

Event OnPlayerLoadGame()
    GooBelt_PureGooBeltQuestScript loc_quest = GetOwningQuest() as GooBelt_PureGooBeltQuestScript
    if loc_quest
        loc_quest.OnGameLoaded()
    endif
EndEvent
