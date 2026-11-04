Scriptname GooBelt_QuestController extends Quest

GlobalVariable Property BeltRecipeUnlocked Auto
Key Property SoulKey Auto
Ingredient Property ConcentratedGoo Auto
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

Function JournalRead()
    UnlockBeltRecipe()

    if IsCompleted() || !IsRunning()
        return
    endif

    Int stage = GetStage()
    if stage >= 30
        ; Reading later only ensures the recipe is unlocked. Do not reset the
        ; stage, objectives, or the Nicole return timer.
        return
    endif

    SetStage(30)
    if stage < 20
        ; The player skipped the guard and Wylandriah conversations entirely.
        SetObjectiveCompleted(10, True)
        SetObjectiveDisplayed(10, False)
        SetObjectiveCompleted(20, True)
        SetObjectiveDisplayed(20, False)
    else
        SetObjectiveCompleted(20, True)
    endif
    SetObjectiveDisplayed(30, True)
    Debug.Trace("GooBelt: journal advanced Goo Protection to stage 30")

    Actor player = Game.GetPlayer()
    if player && IsWearingGooBelt(player)
        NotifyBeltEquipped(player)
    endif
EndFunction

Function UnlockBeltRecipe()
    if BeltRecipeUnlocked && BeltRecipeUnlocked.GetValue() < 1
        BeltRecipeUnlocked.SetValue(1)
        Debug.Notification("Nicole's notes have unlocked the Goo Resistant Chastity Belt recipe.")
    endif
EndFunction

Bool Function IsWearingGooBelt(Actor akActor)
    return akActor && ((GooBeltInventory && akActor.IsEquipped(GooBeltInventory)) \
        || (GooBeltLesserWarding && akActor.IsEquipped(GooBeltLesserWarding)) \
        || (GooBeltGreaterWarding && akActor.IsEquipped(GooBeltGreaterWarding)))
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
    StorageUtil.SetFloatValue(akActor, "GooBelt_NicoleReturnTime", Utility.GetCurrentGameTime() + 3.0)
    RegisterForSingleUpdate(30.0)
    Debug.Notification("Nicole isn't back yet. Return to the shack in a few days.")
    Debug.Trace("GooBelt: belt equipped; Nicole returns after three game days")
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
    Debug.Trace("GooBelt: Nicole returned after the three-game-day delay")
EndEvent

Function NicoleFeedGoo()
    if GetStage() != 50
        return
    endif

    Actor player = Game.GetPlayer()
    if !player || !ConcentratedGoo
        Debug.Trace("GooBelt: cannot force-feed the goo (player or ingredient missing)")
        return
    endif

    player.AddItem(ConcentratedGoo, 1, true)
    player.EquipItem(ConcentratedGoo)
    SetStage(60)
    SetObjectiveCompleted(50, True)
    SetObjectiveDisplayed(60, True)
    SetStage(65)
    SetObjectiveCompleted(60, True)
    SetObjectiveDisplayed(65, True)
    Debug.Trace("GooBelt: Nicole force-fed the player the concentrated black goo")
EndFunction

Function NicoleLater()
    if GetStage() != 50
        return
    endif

    Debug.Trace("GooBelt: player deferred the goo test")
EndFunction

Function NicoleTestComplete()
    if GetStage() != 65
        return
    endif

    SetStage(70)
    SetObjectiveCompleted(65, True)
    SetObjectiveDisplayed(70, True)
    EquipNicoleBelt()
    Debug.Trace("GooBelt: goo test complete; key purchase unlocked")
EndFunction

Function EquipNicoleBelt()
    Actor nicole = NicoleRef as Actor
    if !nicole || !GooBeltInventory
        Debug.Trace("GooBelt: cannot equip Nicole's belt (Nicole or belt missing)")
        return
    endif

    nicole.EquipItem(GooBeltInventory, true, true)
    Debug.Trace("GooBelt: equipped the Goo Resistant Chastity Belt on Nicole")
EndFunction

Function TryBuySoulKey(Actor akSpeaker)
    if GetStage() < 70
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

    if GetStage() == 70
        SetStage(100)
        SetObjectiveCompleted(70, True)
    endif
EndFunction
