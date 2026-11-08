Scriptname GooBelt_EvolutionPlayerAlias extends ReferenceAlias
{Lets the Goo Evolution quest resume after a load; OnPlayerLoadGame only reaches an alias holding the player.}

Event OnPlayerLoadGame()
    GooBelt_EvolutionQuestScript loc_quest = GetOwningQuest() as GooBelt_EvolutionQuestScript
    if loc_quest
        loc_quest.OnGameLoaded()
    endif
EndEvent
