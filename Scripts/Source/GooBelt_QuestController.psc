Scriptname GooBelt_QuestController extends Quest

GlobalVariable Property BeltRecipeUnlocked Auto
Key Property SoulKey Auto
MiscObject Property BlackSoulGem Auto
MiscObject Property Gold Auto
Armor Property GooBeltInventory Auto
Armor Property GooBeltLesserWarding Auto
Armor Property GooBeltGreaterWarding Auto
ObjectReference Property NicoleRef Auto

Int Property KeyPrice = 500 AutoReadOnly

Function SetNicoleRef(ObjectReference akNicole)
    NicoleRef = akNicole
EndFunction

Function SetShackMarker(ObjectReference akMarker)
    ReferenceAlias markerAlias = GetAlias(4) as ReferenceAlias
    if markerAlias && akMarker
        markerAlias.ForceRefTo(akMarker)
    endif
EndFunction

Function Stage20()
    if GetStage() != 10
        return
    endif

    SetStage(20)
    SetObjectiveCompleted(10, True)
    SetObjectiveDisplayed(20, True)
    Debug.Trace("GooBelt: Wylandriah sent player to Nicole")
EndFunction

Function JournalRead()
    if BeltRecipeUnlocked && BeltRecipeUnlocked.GetValue() < 1
        BeltRecipeUnlocked.SetValue(1)
        Debug.Notification("Nicole's notes have unlocked the Goo Resistant Chastity Belt recipe.")
    endif

    if GetStage() != 20
        return
    endif

    SetStage(30)
    SetObjectiveCompleted(20, True)
    SetObjectiveDisplayed(30, True)
    Debug.Trace("GooBelt: journal unlocked the belt recipe")

    Actor player = Game.GetPlayer()
    if player && ((GooBeltInventory && player.IsEquipped(GooBeltInventory)) \
        || (GooBeltLesserWarding && player.IsEquipped(GooBeltLesserWarding)) \
        || (GooBeltGreaterWarding && player.IsEquipped(GooBeltGreaterWarding)))
        NotifyBeltEquipped(player)
    endif
EndFunction

Function NotifyBeltEquipped(Actor akActor)
    if akActor != Game.GetPlayer()
        return
    endif

    if GetStage() < 30 || GetStage() >= 40
        return
    endif

    SetStage(40)
    SetObjectiveCompleted(30, True)
    SetObjectiveDisplayed(40, True)
    StorageUtil.SetFloatValue(akActor, "GooBelt_NicoleReturnTime", Utility.GetCurrentGameTime() + 1.0)
    RegisterForSingleUpdate(30.0)
    Debug.Notification("Nicole isn't back yet. Return to the shack tomorrow.")
    Debug.Trace("GooBelt: belt equipped; Nicole returns after one game day")
EndFunction

Event OnUpdate()
    if GetStage() != 40
        return
    endif

    Actor player = Game.GetPlayer()
    if !player || !NicoleRef
        return
    endif

    Float returnTime = StorageUtil.GetFloatValue(player, "GooBelt_NicoleReturnTime")
    if returnTime > 0.0 && Utility.GetCurrentGameTime() < returnTime
        RegisterForSingleUpdate(30.0)
        return
    endif

    NicoleRef.Enable()
    SetStage(50)
    SetObjectiveCompleted(40, True)
    SetObjectiveDisplayed(50, True)
    Debug.Notification("Nicole has returned to the shack.")
    Debug.Trace("GooBelt: Nicole returned after the one-day delay")
EndEvent

Function NicoleConfronted()
    if GetStage() != 50
        return
    endif

    SetStage(60)
    SetObjectiveCompleted(50, True)
    SetObjectiveDisplayed(60, True)
    Debug.Trace("GooBelt: Nicole confronted about wearing the belt")
EndFunction

Function TryBuySoulKey(Actor akSpeaker)
    if GetStage() < 60
        return
    endif

    Actor player = Game.GetPlayer()
    if !player || !SoulKey || !BlackSoulGem || !Gold
        Debug.Trace("GooBelt: Soul Key sale properties missing")
        return
    endif

    if !NicoleRef || akSpeaker != NicoleRef
        return
    endif

    if player.GetItemCount(BlackSoulGem) < 1 || player.GetItemCount(Gold) < KeyPrice
        Debug.Notification("Nicole needs one Black Soul Gem and 500 septims.")
        return
    endif

    player.RemoveItem(BlackSoulGem, 1)
    player.RemoveItem(Gold, KeyPrice)
    player.AddItem(SoulKey, 1)
    Debug.Trace("GooBelt: sold Soul Key for one Black Soul Gem and 500 gold")
    Debug.Notification("Nicole hands you a Soul Key.")

    SetStage(100)
    SetObjectiveCompleted(60, True)
EndFunction
