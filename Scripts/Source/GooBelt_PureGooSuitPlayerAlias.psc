Scriptname GooBelt_PureGooSuitPlayerAlias extends ReferenceAlias
{Lets The Pure Goo Suit quest follow the player's location and resume after a load; both events only reach an alias holding the player.}

Event OnPlayerLoadGame()
    GooBelt_PureGooSuitQuestScript loc_quest = GetOwningQuest() as GooBelt_PureGooSuitQuestScript
    if loc_quest
        loc_quest.OnGameLoaded()
    endif
EndEvent

Event OnLocationChange(Location akOldLoc, Location akNewLoc)
    GooBelt_PureGooSuitQuestScript loc_quest = GetOwningQuest() as GooBelt_PureGooSuitQuestScript
    if loc_quest
        loc_quest.OnPlayerLocationChanged()
    endif
EndEvent
