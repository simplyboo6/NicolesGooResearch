Scriptname GooBelt_NicoleMarriagePlayerAlias extends ReferenceAlias
{Lets the marriage quest re-check its timer after a load; the event only reaches an alias holding the player.}

Event OnPlayerLoadGame()
    GooBelt_NicoleMarriageScript loc_quest = GetOwningQuest() as GooBelt_NicoleMarriageScript
    if loc_quest
        loc_quest.OnGameLoaded()
    endif
EndEvent

; A divorce or elope happens while the player travels; the check is cheap.
Event OnLocationChange(Location akOldLoc, Location akNewLoc)
    GooBelt_NicoleMarriageScript loc_quest = GetOwningQuest() as GooBelt_NicoleMarriageScript
    if loc_quest
        loc_quest.CheckMarriage()
    endif
EndEvent
