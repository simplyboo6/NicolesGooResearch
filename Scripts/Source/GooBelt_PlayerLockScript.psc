Scriptname GooBelt_PlayerLockScript extends Quest
{Holds the player's locked devices as quest objects. The vanilla jail confiscates everything that is not a quest object, and
 the quest-object flag comes from a reference alias, not the base object. One empty Optional + QuestObject alias pair
 (inventory item, rendered item) per DD device type keyword, filled when a device locks on the player and cleared on an
 authorized unlock. A quest of its own, so its properties are filled on a save made before it existed: a property added to a
 running quest or item script is not. Reached through GooBelt_Utils.PlayerLocks.}

zadLibs Property libs Auto
; The ring has no real type keyword: its own is the zad_DeviousDevice of its equip script.
Keyword Property RingKeyword Auto
; The inventory items of the Warded set, for the repair of a set that was locked before the lock record existed.
Armor Property WardedBeltInventory Auto
Armor Property WardedBraInventory Auto
Armor Property WardedCollarInventory Auto
Armor Property WardedArmCuffsInventory Auto
Armor Property WardedLegCuffsInventory Auto
ReferenceAlias Property LockBeltInv Auto
ReferenceAlias Property LockBeltRend Auto
ReferenceAlias Property LockBraInv Auto
ReferenceAlias Property LockBraRend Auto
ReferenceAlias Property LockCollarInv Auto
ReferenceAlias Property LockCollarRend Auto
ReferenceAlias Property LockArmCuffsInv Auto
ReferenceAlias Property LockArmCuffsRend Auto
ReferenceAlias Property LockLegCuffsInv Auto
ReferenceAlias Property LockLegCuffsRend Auto
ReferenceAlias Property LockSuitInv Auto
ReferenceAlias Property LockSuitRend Auto
ReferenceAlias Property LockGlovesInv Auto
ReferenceAlias Property LockGlovesRend Auto
ReferenceAlias Property LockBootsInv Auto
ReferenceAlias Property LockBootsRend Auto
ReferenceAlias Property LockHoodInv Auto
ReferenceAlias Property LockHoodRend Auto
ReferenceAlias Property LockGagInv Auto
ReferenceAlias Property LockGagRend Auto
ReferenceAlias Property LockHeavyBondageInv Auto
ReferenceAlias Property LockHeavyBondageRend Auto
ReferenceAlias Property LockRingInv Auto
ReferenceAlias Property LockRingRend Auto

Int Property PlayerLockSlotCount = 12 AutoReadOnly

; The slot (0-11, the order of the aliases in PlayerLockSlots.cs) of a DD device type keyword, or -1.
Int Function PlayerLockSlot(Keyword akKeyword)
    if !akKeyword
        return -1
    endif
    if akKeyword == libs.zad_DeviousBelt
        return 0
    endif
    if akKeyword == libs.zad_DeviousBra
        return 1
    endif
    if akKeyword == libs.zad_DeviousCollar
        return 2
    endif
    if akKeyword == libs.zad_DeviousArmCuffs
        return 3
    endif
    if akKeyword == libs.zad_DeviousLegCuffs
        return 4
    endif
    if akKeyword == libs.zad_DeviousSuit
        return 5
    endif
    if akKeyword == libs.zad_DeviousGloves
        return 6
    endif
    if akKeyword == libs.zad_DeviousBoots
        return 7
    endif
    if akKeyword == libs.zad_DeviousHood
        return 8
    endif
    if akKeyword == libs.zad_DeviousGag
        return 9
    endif
    if akKeyword == libs.zad_DeviousHeavyBondage
        return 10
    endif
    if akKeyword == RingKeyword
        return 11
    endif
    return -1
EndFunction

; The alias of a slot's inventory item (abRendered False) or rendered item. None on a save whose quest predates the aliases.
ReferenceAlias Function PlayerLockAlias(Int aiSlot, Bool abRendered)
    if aiSlot == 0
        if abRendered
            return LockBeltRend
        endif
        return LockBeltInv
    endif
    if aiSlot == 1
        if abRendered
            return LockBraRend
        endif
        return LockBraInv
    endif
    if aiSlot == 2
        if abRendered
            return LockCollarRend
        endif
        return LockCollarInv
    endif
    if aiSlot == 3
        if abRendered
            return LockArmCuffsRend
        endif
        return LockArmCuffsInv
    endif
    if aiSlot == 4
        if abRendered
            return LockLegCuffsRend
        endif
        return LockLegCuffsInv
    endif
    if aiSlot == 5
        if abRendered
            return LockSuitRend
        endif
        return LockSuitInv
    endif
    if aiSlot == 6
        if abRendered
            return LockGlovesRend
        endif
        return LockGlovesInv
    endif
    if aiSlot == 7
        if abRendered
            return LockBootsRend
        endif
        return LockBootsInv
    endif
    if aiSlot == 8
        if abRendered
            return LockHoodRend
        endif
        return LockHoodInv
    endif
    if aiSlot == 9
        if abRendered
            return LockGagRend
        endif
        return LockGagInv
    endif
    if aiSlot == 10
        if abRendered
            return LockHeavyBondageRend
        endif
        return LockHeavyBondageInv
    endif
    if aiSlot == 11
        if abRendered
            return LockRingRend
        endif
        return LockRingInv
    endif
    return None
EndFunction

; Forces akItem, the reference inside the player's inventory, into its slot's alias so the engine treats it as a quest object.
; Called by GooBelt_EquipScript.LockDevice (the inventory item) and GooBelt_DeviceRenderScript.InitPost (the rendered item).
; Whether the vanilla jail then leaves the item alone, and whether ForceRefTo works on an item reference inside an actor's
; inventory, is reasoned, unverified: the trace reports the outcome.
Function HoldAsQuestObject(Keyword akKeyword, ObjectReference akItem, Bool abRendered, String asLabel)
    Int loc_slot = PlayerLockSlot(akKeyword)
    ReferenceAlias loc_alias = PlayerLockAlias(loc_slot, abRendered)
    ReferenceAlias loc_other = PlayerLockAlias(loc_slot, !abRendered)
    if !akItem || !loc_alias
        Debug.Trace("GooBelt: " + asLabel + " not held as a quest object: no alias for keyword " + akKeyword \
            + " (slot " + loc_slot + ", quest " + self + " may predate the aliases)")
        return
    endif
    loc_alias.ForceRefTo(akItem)
    Bool loc_held = loc_alias.GetReference() == akItem
    Bool loc_otherHeld = loc_other && loc_other.GetReference() != None
    if abRendered
        Debug.Trace("GooBelt: " + asLabel + " held as a quest object (inv=" + loc_otherHeld + ", rend=" + loc_held + ")")
    else
        Debug.Trace("GooBelt: " + asLabel + " held as a quest object (inv=" + loc_held + ", rend=" + loc_otherHeld + ")")
    endif
EndFunction

; Clears the aliases that hold this device, so an authorized removal can take the items away.
Function ReleasePlayerLock(Form akInventory, Form akRendered)
    Int loc_slot = 0
    while loc_slot < PlayerLockSlotCount
        ReleaseIfHolding(PlayerLockAlias(loc_slot, False), akInventory)
        ReleaseIfHolding(PlayerLockAlias(loc_slot, True), akRendered)
        loc_slot += 1
    endwhile
EndFunction

Function ReleaseIfHolding(ReferenceAlias akAlias, Form akBase)
    if !akAlias || !akBase
        return
    endif
    ObjectReference loc_ref = akAlias.GetReference()
    if loc_ref && loc_ref.GetBaseObject() == akBase
        akAlias.Clear()
        Debug.Trace("GooBelt: released quest object hold of " + akBase + " (" + akAlias.GetName() + ")")
    endif
EndFunction

; Clears every alias whose item the player no longer has (lost to a removal nothing authorized, or an unlock that never ran).
Function ReleaseStalePlayerLocks(Actor akPlayer)
    Int loc_slot = 0
    while loc_slot < PlayerLockSlotCount
        ReleaseIfStale(akPlayer, PlayerLockAlias(loc_slot, False))
        ReleaseIfStale(akPlayer, PlayerLockAlias(loc_slot, True))
        loc_slot += 1
    endwhile
EndFunction

Function ReleaseIfStale(Actor akPlayer, ReferenceAlias akAlias)
    if !akAlias
        return
    endif
    ObjectReference loc_ref = akAlias.GetReference()
    if loc_ref && akPlayer.GetItemCount(loc_ref.GetBaseObject()) == 0
        akAlias.Clear()
        Debug.Trace("GooBelt: released stale quest object hold " + akAlias.GetName() + " (" + loc_ref + " is not in the inventory)")
    endif
EndFunction

; Fills the rendered alias of a device that was locked before the holds existed, when it is empty. Traced once per device.
Function AdoptRenderedHold(Keyword akKeyword, ObjectReference akRendered, String asLabel)
    ReferenceAlias loc_alias = PlayerLockAlias(PlayerLockSlot(akKeyword), True)
    if !akRendered || !loc_alias || loc_alias.GetReference()
        return
    endif
    loc_alias.ForceRefTo(akRendered)
    Debug.Trace("GooBelt: " + asLabel + " adopted as a quest object (rend=" + (loc_alias.GetReference() == akRendered) + ")")
EndFunction

Bool Function HasWardedInventory(Actor akPlayer)
    return akPlayer.GetItemCount(WardedBeltInventory) > 0 || akPlayer.GetItemCount(WardedBraInventory) > 0 \
        || akPlayer.GetItemCount(WardedCollarInventory) > 0 || akPlayer.GetItemCount(WardedArmCuffsInventory) > 0 \
        || akPlayer.GetItemCount(WardedLegCuffsInventory) > 0
EndFunction
