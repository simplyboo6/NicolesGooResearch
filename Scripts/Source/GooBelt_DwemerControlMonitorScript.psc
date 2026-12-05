Scriptname GooBelt_DwemerControlMonitorScript extends Quest
{Dwemer Control's hidden manager (docs/spec/quests/dwemer-control.md). It seeds the Alftand chest, handles the
 acquisition sequence and the found/discussed state, and advances the visible quest; the player alias forwards the
 item/load/location events.}

Armor Property ImplantInventory Auto
Armor Property ImplantRendered Auto
Message Property PierceMsg Auto
Message Property ErrorMsg Auto
Message Property WellnessMsg Auto
GlobalVariable Property DwemerImplantFound Auto
Quest Property DwemerControl Auto
zadLibs Property libs Auto
Location Property AlftandLocation Auto
ReferenceAlias Property ChestAlias Auto

; A container menu delays the acquisition sequence; an update polls until it closes.
Bool _acquiring = False

Event OnInit()
    ; The aliases can fill a moment after the quest starts, especially when the ticker starts it on an old save.
    RegisterForSingleUpdate(0.5)
EndEvent

Event OnUpdate()
    if _acquiring
        if Utility.IsInMenuMode()
            RegisterForSingleUpdate(0.1)
            return
        endif
        _acquiring = False
        AcquireImplant()
        return
    endif
    EnsureChestItem()
    EnsureFound()
    EnsureMarker()
EndEvent

; The player alias's OnPlayerLoadGame.
Function OnLoadGame()
    EnsureChestItem()
    EnsureFound()
    RegisterForSingleUpdate(1.0)
    EnsureMarker()
EndFunction

; The player alias's OnLocationChange.
Function OnPlayerLocationChange(Location akNewLoc)
    if akNewLoc == AlftandLocation
        RegisterForSingleUpdate(0.5)
    endif
EndFunction

; The player alias's OnItemAdded.
Function OnPlayerItemAdded(Form akBaseObject)
    if !akBaseObject || akBaseObject != ImplantInventory || !DwemerImplantFound || DwemerImplantFound.GetValueInt() == 1
        return
    endif
    RequestAcquire()
EndFunction

; Starts the acquisition sequence once; OnUpdate polls until a container menu closes.
Function RequestAcquire()
    if _acquiring
        return
    endif
    _acquiring = True
    RegisterForSingleUpdate(0.1)
EndFunction

; Fills the visible quest's Alftand map-marker alias (alias 2) when it is running and still empty: a quest already at
; stage 10 on a save made before the alias existed, or one whose forced marker reference was not loaded.
Function EnsureMarker()
    if !DwemerControl || !DwemerControl.IsRunning()
        return
    endif
    ReferenceAlias loc_alias = DwemerControl.GetAlias(2) as ReferenceAlias
    if !loc_alias || loc_alias.GetReference()
        return
    endif
    ObjectReference loc_marker = GooBelt_Utils.AlftandMapMarker()
    if !loc_marker
        Debug.Trace("GooBelt: Alftand's map marker is missing; the Dwemer Control marker alias stays empty")
        return
    endif
    loc_alias.ForceRefTo(loc_marker)
    Debug.Trace("GooBelt: forced Alftand's map marker into the Dwemer Control marker alias")
EndFunction

; Adds exactly one implant to the Alftand chest when it is still findable and the player holds neither copy.
Function EnsureChestItem()
    if !DwemerImplantFound || DwemerImplantFound.GetValueInt() == 1 || !ImplantInventory
        Debug.Trace("GooBelt: not seeding the Alftand chest; the implant is already found or the record is missing")
        return
    endif
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    if loc_player.GetItemCount(ImplantInventory) > 0 || (ImplantRendered && loc_player.GetItemCount(ImplantRendered) > 0)
        return
    endif
    ObjectReference loc_chest = ChestAlias.GetReference()
    if !loc_chest
        Debug.Trace("GooBelt: not seeding the Alftand chest; the chest alias is empty")
        return
    endif
    if loc_chest.GetItemCount(ImplantInventory) == 0
        loc_chest.AddItem(ImplantInventory, 1)
        Debug.Trace("GooBelt: placed the Dwemer Implant in the Alftand chest")
    endif
EndFunction

; An implant already worn on a save made before this quest sets the found state on load.
Function EnsureFound()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !DwemerImplantFound || !ImplantRendered
        return
    endif
    if loc_player.GetItemCount(ImplantRendered) > 0
        if DwemerImplantFound.GetValueInt() == 0
            DwemerImplantFound.SetValue(1)
            Debug.Trace("GooBelt: the worn Dwemer Implant sets the found state on load")
        endif
        AdvanceToFound()
        return
    endif
    if DwemerImplantFound.GetValueInt() == 0 && ImplantInventory && loc_player.GetItemCount(ImplantInventory) > 0
        Debug.Trace("GooBelt: the inventory-only Dwemer Implant starts the acquisition sequence on load")
        RequestAcquire()
    endif
EndFunction

; The chest menu has closed: play the three popups around the lock, then set the found state.
Function AcquireImplant()
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !ImplantInventory
        return
    endif
    if !libs
        Debug.Trace("GooBelt: the Dwemer Implant cannot lock; zadLibs is missing")
        return
    endif
    if DwemerImplantFound && DwemerImplantFound.GetValueInt() == 1
        return
    endif
    if PierceMsg
        PierceMsg.Show()
    endif
    if ErrorMsg
        ErrorMsg.Show()
    endif
    if !libs.LockDevice(loc_player, ImplantInventory)
        Debug.Trace("GooBelt: the Dwemer Implant did not lock; the player can equip it by hand")
        return
    endif
    if WellnessMsg
        WellnessMsg.Show()
    endif
    if DwemerImplantFound
        DwemerImplantFound.SetValue(1)
    endif
    AdvanceToFound()
EndFunction

; Moves the visible quest from stage 10 to 20 once the implant is found.
Function AdvanceToFound()
    if !DwemerControl || !DwemerControl.IsRunning() || DwemerControl.GetStage() != 10
        return
    endif
    DwemerControl.SetStage(20)
    DwemerControl.SetObjectiveCompleted(10, True)
    DwemerControl.SetObjectiveDisplayed(10, False)
    DwemerControl.SetObjectiveDisplayed(20, True)
EndFunction
