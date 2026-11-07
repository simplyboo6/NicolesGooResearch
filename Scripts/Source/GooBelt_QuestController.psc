Scriptname GooBelt_QuestController extends Quest

GlobalVariable Property BeltRecipeUnlocked Auto
GlobalVariable Property BraRecipeUnlocked Auto
Key Property SoulKey Auto
Ingredient Property ConcentratedGoo Auto
MiscObject Property BlackSoulGem Auto
MiscObject Property Gold Auto
Armor Property GooBeltInventory Auto
Armor Property GooBeltRendered Auto
Armor Property GooBeltLesserWarding Auto
Armor Property GooBeltGreaterWarding Auto
Faction Property NicoleHouseFaction Auto
ObjectReference Property NicoleRef Auto

Int Property KeyPrice = 500 AutoReadOnly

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
        Debug.Notification("Nicole's notes have unlocked the Goo-Steel Chastity Belt recipe.")
    endif
EndFunction

Function UnlockBraRecipe()
    if BraRecipeUnlocked && BraRecipeUnlocked.GetValue() < 1
        BraRecipeUnlocked.SetValue(1)
        Debug.Notification("Nicole's instructions have unlocked the Goo-Steel Chastity Bra recipe.")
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
    WelcomePlayerToHouse()
    SetObjectiveCompleted(40, True)
    SetObjectiveDisplayed(50, True)
    Debug.Notification("Nicole has returned to the farmhouse.")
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

Event OnPlayerLoadGame()
    if GetStage() >= 50
        WelcomePlayerToHouse()
    endif
    if GetStage() >= 70
        EquipNicoleBelt()
    endif
EndEvent

Function WelcomePlayerToHouse()
    if GetStage() < 50 || !NicoleHouseFaction
        return
    endif

    Actor player = Game.GetPlayer()
    if !player || player.IsInFaction(NicoleHouseFaction)
        return
    endif

    player.AddToFaction(NicoleHouseFaction)
    player.SetFactionRank(NicoleHouseFaction, 0)
    Debug.Trace("GooBelt: welcomed the player into Nicole's household")
EndFunction

Function EquipNicoleBelt()
    Actor nicole = NicoleRef as Actor
    if !nicole || !GooBeltInventory
        Debug.Trace("GooBelt: cannot equip Nicole's belt (Nicole or belt missing)")
        return
    endif

    if nicole.IsEquipped(GooBeltInventory) && (!GooBeltRendered || nicole.IsEquipped(GooBeltRendered))
        return
    endif

    ; RemoveItem (and the unequip it triggers) fires OnItemRemoved on Nicole's script;
    ; AddItem fires OnItemAdded. This guard stops the recovery handler from re-entering
    ; while the belt is restored.
    StorageUtil.SetIntValue(nicole, "GooBelt_NicoleBeltRecovery", 1)

    if !nicole.IsEquipped(GooBeltInventory)
        if GooBeltRendered
            Int renderedCount = nicole.GetItemCount(GooBeltRendered)
            if renderedCount > 0
                nicole.RemoveItem(GooBeltRendered, renderedCount, true)
            endif
        endif

        if nicole.GetItemCount(GooBeltInventory) < 1
            nicole.AddItem(GooBeltInventory, 1, true)
        endif
        nicole.EquipItem(GooBeltInventory, true, true)
    endif

    if GooBeltRendered && !nicole.IsEquipped(GooBeltRendered)
        if nicole.GetItemCount(GooBeltRendered) < 1
            nicole.AddItem(GooBeltRendered, 1, true)
        endif
        nicole.EquipItem(GooBeltRendered, true, true)
    endif

    StorageUtil.SetIntValue(nicole, "GooBelt_NicoleBeltRecovery", 0)
    Debug.Trace("GooBelt: equipped the Goo-Steel Chastity Belt on Nicole")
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
