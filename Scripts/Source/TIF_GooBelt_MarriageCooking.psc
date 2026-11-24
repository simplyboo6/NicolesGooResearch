Scriptname TIF_GooBelt_MarriageCooking extends TopicInfo

; The meal vanilla's TIF__000C6447 hands over (the cooking topic of RelationshipMarriageFIN). The once-a-day limit is the INFO's reset field.
Potion Property FoodMarriageMeal Auto

Function Fragment_0(ObjectReference akSpeakerRef)
    Game.GetPlayer().AddItem(FoodMarriageMeal)
EndFunction
