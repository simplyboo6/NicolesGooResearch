Scriptname GooBelt_QuestController extends Quest

GlobalVariable Property BeltRecipeUnlocked Auto
GlobalVariable Property BraRecipeUnlocked Auto
Key Property SoulKey Auto
Ingredient Property ConcentratedGoo Auto
MiscObject Property BlackSoulGem Auto
MiscObject Property Gold Auto
Armor Property GooBeltInventory Auto
Armor Property GooBeltRendered Auto
Faction Property NicoleHouseFaction Auto
ObjectReference Property NicoleRef Auto
; Goo Evolution decides, a game day after it completes, that Nicole swaps her Goo-Steel belt for
; the Warded set below.
GooBelt_EvolutionQuestScript Property GooEvolution Auto
Armor Property WardedBeltInventory Auto
Armor Property WardedBeltRendered Auto
Armor Property WardedBraInventory Auto
Armor Property WardedBraRendered Auto
Armor Property WardedCollarInventory Auto
Armor Property WardedCollarRendered Auto
Armor Property WardedArmCuffsInventory Auto
Armor Property WardedArmCuffsRendered Auto
Armor Property WardedLegCuffsInventory Auto
Armor Property WardedLegCuffsRendered Auto
; The Pure Goo Belt quest changes Nicole from stage 60: her mage robes go (the empty outfit) and she wears the Warded
; set with the unarmored Black Soul-Goo pieces.
GooBelt_PureGooBeltQuestScript Property PureGoo Auto
Outfit Property NicoleEmptyOutfit Auto
Armor Property SoulGooCatsuitInventory Auto
Armor Property SoulGooCatsuitRendered Auto
Armor Property SoulGooGlovesInventory Auto
Armor Property SoulGooGlovesRendered Auto
Armor Property SoulGooBootsInventory Auto
Armor Property SoulGooBootsRendered Auto
; The Pure Goo Suit quest changes her again from its stage 70: the Light Red armored catsuit, gloves and ballet boots replace the
; Black ones.
GooBelt_PureGooSuitQuestScript Property PureGooSuit Auto
Armor Property ArmoredRedCatsuitInventory Auto
Armor Property ArmoredRedCatsuitRendered Auto
Armor Property ArmoredRedGlovesInventory Auto
Armor Property ArmoredRedGlovesRendered Auto
Armor Property ArmoredRedBootsInventory Auto
Armor Property ArmoredRedBootsRendered Auto

; Set on Nicole once her outfit is the empty one, so SetOutfit is not repeated on every EquipNicoleSet.
String Property NicoleSoulGooOutfitKey = "GooBelt_NicoleSoulGooOutfit" AutoReadOnly

; True while EquipNicoleSet runs, so overlapping callers do not race over the same equips.
Bool _equippingNicoleSet = False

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
    return akActor && GooBeltInventory && akActor.IsEquipped(GooBeltInventory)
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
    RegisterForSingleUpdateGameTime(3.0 * 24.0)
    Debug.Trace("GooBelt: belt equipped; Nicole returns after three game days")
EndFunction

; Nicole's return is waited for on game time: one wake at the return time, not a poll. A time change (or a wake that
; lands early) arms the wake again for what is left.
Function CheckNicoleReturn()
    if GetStage() != 40
        return
    endif

    Actor player = Game.GetPlayer()
    if !player || !NicoleRef
        ; Not resolvable right now: look again in a game hour rather than ending the wait.
        Debug.Trace("GooBelt: Nicole's return check found no player or Nicole reference; trying again in one game hour")
        RegisterForSingleUpdateGameTime(1.0)
        return
    endif

    Float returnTime = StorageUtil.GetFloatValue(player, "GooBelt_NicoleReturnTime")
    Float now = Utility.GetCurrentGameTime()
    if returnTime > 0.0 && now < returnTime
        RegisterForSingleUpdateGameTime((returnTime - now) * 24.0)
        return
    endif

    NicoleRef.Enable()
    SetStage(50)
    WelcomePlayerToHouse()
    SetObjectiveCompleted(40, True)
    SetObjectiveDisplayed(50, True)
    Debug.Notification("Nicole has returned to the farmhouse.")
    Debug.Trace("GooBelt: Nicole returned after the three-game-day delay")
EndFunction

Event OnUpdateGameTime()
    CheckNicoleReturn()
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
    EquipNicoleSet()
    Debug.Trace("GooBelt: goo test complete; key purchase unlocked")
EndFunction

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

Bool Function IsWardedSetDue()
    return GooEvolution && GooEvolution.WardedSetDue()
EndFunction

; True once The Pure Goo Belt has reached stage 60 and Nicole wears the Soul-Goo outfit.
Bool Function IsSoulGooOutfitDue()
    return PureGoo && PureGoo.GetStage() >= 60
EndFunction

; True once The Pure Goo Suit has reached stage 70 and Nicole wears the Red outfit instead of the Black one.
Bool Function IsRedOutfitDue()
    return PureGooSuit && PureGooSuit.GetStage() >= 70
EndFunction

; True for the pieces Nicole should be wearing now, so a stolen one is pulled back and the Goo-Steel
; belt she has swapped out is not. In the Soul-Goo outfit that is seven pieces (three Soul-Goo, four Warded); the Warded
; bra and the Soul-Goo hood are not hers then. In the Red outfit the three Soul-Goo pieces are the Light Red ones, not the Black ones.
Bool Function IsNicoleSetPiece(Form akItem)
    if IsRedOutfitDue()
        return akItem == WardedBeltInventory || akItem == WardedBeltRendered \
            || akItem == WardedCollarInventory || akItem == WardedCollarRendered \
            || akItem == WardedArmCuffsInventory || akItem == WardedArmCuffsRendered \
            || akItem == WardedLegCuffsInventory || akItem == WardedLegCuffsRendered \
            || akItem == ArmoredRedCatsuitInventory || akItem == ArmoredRedCatsuitRendered \
            || akItem == ArmoredRedGlovesInventory || akItem == ArmoredRedGlovesRendered \
            || akItem == ArmoredRedBootsInventory || akItem == ArmoredRedBootsRendered
    endif
    if IsSoulGooOutfitDue()
        return akItem == WardedBeltInventory || akItem == WardedBeltRendered \
            || akItem == WardedCollarInventory || akItem == WardedCollarRendered \
            || akItem == WardedArmCuffsInventory || akItem == WardedArmCuffsRendered \
            || akItem == WardedLegCuffsInventory || akItem == WardedLegCuffsRendered \
            || akItem == SoulGooCatsuitInventory || akItem == SoulGooCatsuitRendered \
            || akItem == SoulGooGlovesInventory || akItem == SoulGooGlovesRendered \
            || akItem == SoulGooBootsInventory || akItem == SoulGooBootsRendered
    endif
    if IsWardedSetDue()
        return akItem == WardedBeltInventory || akItem == WardedBeltRendered \
            || akItem == WardedBraInventory || akItem == WardedBraRendered \
            || akItem == WardedCollarInventory || akItem == WardedCollarRendered \
            || akItem == WardedArmCuffsInventory || akItem == WardedArmCuffsRendered \
            || akItem == WardedLegCuffsInventory || akItem == WardedLegCuffsRendered
    endif
    return akItem == GooBeltInventory || akItem == GooBeltRendered
EndFunction

; Puts Nicole in whichever set she should wear: the Goo-Steel belt from stage 70, then the five
; Warded pieces once the Goo Evolution quest says so, then the Warded belt, collar and cuffs with the three Soul-Goo pieces
; (no bra, no hood) once The Pure Goo Belt reaches stage 60, then the same with the Light Red armored pieces in place of the Black
; ones once The Pure Goo Suit reaches stage 70. Safe to call repeatedly.
Function EquipNicoleSet()
    Actor nicole = NicoleRef as Actor
    if !nicole || !GooBeltInventory
        Debug.Trace("GooBelt: cannot equip Nicole's set (Nicole or belt missing)")
        return
    endif

    ; OnLoad, OnItemRemoved, the game-time timer and the load handler can all get here on separate
    ; threads; a second run would race the first over the same equips.
    if _equippingNicoleSet
        Debug.Trace("GooBelt: Nicole's set is already being equipped; skipping")
        return
    endif
    _equippingNicoleSet = True

    ; RemoveItem (and the unequip it triggers) fires OnItemRemoved on Nicole's script;
    ; AddItem fires OnItemAdded. This counter stops the recovery handler from re-entering
    ; while the set is restored. A counter, not a flag: overlapping threads each hold one count.
    StorageUtil.AdjustIntValue(nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), 1)

    if IsSoulGooOutfitDue() || IsRedOutfitDue()
        ; The robes are the NPC's default outfit, which Skyrim re-equips, so an empty outfit replaces it (once).
        if NicoleEmptyOutfit && StorageUtil.GetIntValue(nicole, NicoleSoulGooOutfitKey, 0) == 0
            nicole.SetOutfit(NicoleEmptyOutfit, False)
            StorageUtil.SetIntValue(nicole, NicoleSoulGooOutfitKey, 1)
        endif
        ; The Goo-Steel belt must be gone first, as below; the Warded bra she wore under the robes comes off too.
        WearNicolePiece(nicole, GooBeltInventory, GooBeltRendered, False)
        WearNicolePiece(nicole, WardedBraInventory, WardedBraRendered, False)
        EquipNicoleWardedSet(nicole, False)
        ; In the Red outfit the Black pieces come off and the Light Red ones go on.
        Bool redDue = IsRedOutfitDue()
        WearNicolePiece(nicole, SoulGooCatsuitInventory, SoulGooCatsuitRendered, !redDue)
        WearNicolePiece(nicole, SoulGooGlovesInventory, SoulGooGlovesRendered, !redDue)
        WearNicolePiece(nicole, SoulGooBootsInventory, SoulGooBootsRendered, !redDue)
        if redDue
            WearNicolePiece(nicole, ArmoredRedCatsuitInventory, ArmoredRedCatsuitRendered, True)
            WearNicolePiece(nicole, ArmoredRedGlovesInventory, ArmoredRedGlovesRendered, True)
            WearNicolePiece(nicole, ArmoredRedBootsInventory, ArmoredRedBootsRendered, True)
        endif
    elseif IsWardedSetDue()
        ; The Goo-Steel belt must be gone first: while it is on, its keywords would make the Warded
        ; belt count it as a blocked device and start a lockout on Nicole.
        WearNicolePiece(nicole, GooBeltInventory, GooBeltRendered, False)
        EquipNicoleWardedSet(nicole, True)
    elseif GetStage() >= 70
        WearNicolePiece(nicole, GooBeltInventory, GooBeltRendered, True)
    endif

    StorageUtil.AdjustIntValue(nicole, GooBelt_Utils.NicoleBeltRecoveryKey(), -1)
    _equippingNicoleSet = False
EndFunction

; Wears the Warded belt, collar and both cuffs, and the bra too when abWithBra (the Soul-Goo outfit has no bra).
Function EquipNicoleWardedSet(Actor akNicole, Bool abWithBra)
    WearNicolePiece(akNicole, WardedBeltInventory, WardedBeltRendered, True)
    if abWithBra
        WearNicolePiece(akNicole, WardedBraInventory, WardedBraRendered, True)
    endif
    WearNicolePiece(akNicole, WardedCollarInventory, WardedCollarRendered, True)
    WearNicolePiece(akNicole, WardedArmCuffsInventory, WardedArmCuffsRendered, True)
    WearNicolePiece(akNicole, WardedLegCuffsInventory, WardedLegCuffsRendered, True)
EndFunction

; Wears the inventory item and its rendered device, or (abWear False) takes both away. The pair is
; equipped directly, not through DD's lock flow, so a stolen piece can be put back the same way.
Function WearNicolePiece(Actor akNicole, Armor akInventory, Armor akRendered, Bool abWear)
    if !akInventory
        return
    endif

    if !abWear
        if akRendered && akNicole.GetItemCount(akRendered) > 0
            akNicole.RemoveItem(akRendered, akNicole.GetItemCount(akRendered), True)
        endif
        if akNicole.GetItemCount(akInventory) > 0
            akNicole.RemoveItem(akInventory, akNicole.GetItemCount(akInventory), True)
        endif
        return
    endif

    if akNicole.IsEquipped(akInventory) && (!akRendered || akNicole.IsEquipped(akRendered))
        return
    endif

    if !akNicole.IsEquipped(akInventory)
        if akRendered
            Int renderedCount = akNicole.GetItemCount(akRendered)
            if renderedCount > 0
                akNicole.RemoveItem(akRendered, renderedCount, true)
            endif
        endif

        if akNicole.GetItemCount(akInventory) < 1
            akNicole.AddItem(akInventory, 1, true)
        endif
        akNicole.EquipItem(akInventory, true, true)
    endif

    if akRendered && !akNicole.IsEquipped(akRendered)
        if akNicole.GetItemCount(akRendered) < 1
            akNicole.AddItem(akRendered, 1, true)
        endif
        akNicole.EquipItem(akRendered, true, true)
    endif
    Debug.Trace("GooBelt: equipped " + akInventory + " on Nicole")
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
        Debug.Notification("Nicole needs one filled Black Soul Gem and 500 septims.")
        return
    endif

    player.RemoveItem(BlackSoulGem, 1)
    player.RemoveItem(Gold, KeyPrice)
    player.AddItem(SoulKey, 1)
    Debug.Trace("GooBelt: sold Soul Key for one filled Black Soul Gem and 500 septims")
    Debug.Notification("Nicole hands you a Soul Key.")

    if GetStage() == 70
        SetStage(100)
        SetObjectiveCompleted(70, True)
    endif
EndFunction
