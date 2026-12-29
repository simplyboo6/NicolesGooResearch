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
ReferenceAlias Property ChestAlias Auto

; A container menu delays the acquisition sequence; an update polls until it closes.
Bool _acquiring = False

; The last lock attempt failed; the watch must not retry and re-show the popups until load or a new item add.
Bool _acquireFailed = False

; ForceRefTo applies rapidly but not immediately, so the objective refresh waits for the next watch tick.
Bool _markerRefreshPending = False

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
    endif
    EnsureChestItem()
    EnsureFound()
    EnsureMarker()
    ArmWatch()
EndEvent

; The player alias's OnPlayerLoadGame.
Function OnLoadGame()
    _acquireFailed = False
    EnsureChestItem()
    EnsureFound()
    EnsureMarker()
    ArmWatch()
EndFunction

; The player alias's OnLocationChange.
Function OnPlayerLocationChange(Location akNewLoc)
    ; A location change is the reliable entry/exit signal for the Alftand area; cell changes inside the area
    ; (Alftand01 -> Alftand02 share AlftandLocation) are covered by the one-second watch.
    if akNewLoc == GooBelt_Utils.AlftandLocation()
        RegisterForSingleUpdate(0.5)
    endif
EndFunction

; The player alias's OnItemAdded.
Function OnPlayerItemAdded(Form akBaseObject)
    if !akBaseObject || akBaseObject != ImplantInventory || !DwemerImplantFound || DwemerImplantFound.GetValueInt() == 1
        return
    endif
    _acquireFailed = False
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

; Points the visible quest's stage-10 alias (alias 2) at the Animonculory chest while the player is in the chest's
; cell, and at the Animonculory's persistent entry door otherwise. The chest is temporary, so the door keeps the
; compass marker alive before the cell loads; swapping the alias also heals a quest already at stage 10 on an old save.
Function EnsureMarker()
    if !DwemerControl || !DwemerControl.IsRunning() || DwemerControl.GetStage() != 10
        return
    endif
    ReferenceAlias loc_alias = DwemerControl.GetAlias(2) as ReferenceAlias
    if !loc_alias
        return
    endif
    ObjectReference loc_target = MarkerTarget()
    if !loc_target
        Debug.Trace("GooBelt: the Dwemer Control marker has no target")
        return
    endif
    if loc_alias.GetReference() == loc_target
        if _markerRefreshPending
            _markerRefreshPending = False
            RefreshStage10Marker()
        endif
        return
    endif
    loc_alias.ForceRefTo(loc_target)
    _markerRefreshPending = True
    Debug.Trace("GooBelt: moved the Dwemer Control marker to its cell target")
EndFunction

; True while the player is in Alftand's location (Alftand01 and Alftand02 share it).
Bool Function InAlftand()
    Actor loc_player = Game.GetPlayer()
    Location loc_alftand = GooBelt_Utils.AlftandLocation()
    return loc_player && loc_alftand && loc_player.GetCurrentLocation() == loc_alftand
EndFunction

; Rearms the one-second watch only inside Alftand and only while it has work: the stage-10 marker or an unfound
; implant to seed. Outside Alftand, location events drive the work instead.
Function ArmWatch()
    if !InAlftand()
        return
    endif
    Bool loc_marker = DwemerControl && DwemerControl.IsRunning() && DwemerControl.GetStage() == 10
    Bool loc_seed = DwemerImplantFound && DwemerImplantFound.GetValueInt() == 0
    if loc_marker || loc_seed
        RegisterForSingleUpdate(1.0)
    endif
EndFunction

; The chest while the player is in its cell, otherwise the Animonculory door (falling back to the surface marker).
ObjectReference Function MarkerTarget()
    ObjectReference loc_chest = GooBelt_Utils.AlftandChest()
    if !loc_chest
        loc_chest = ChestAlias.GetReference()
    endif
    Actor loc_player = Game.GetPlayer()
    if loc_player && loc_chest
        Cell loc_playerCell = loc_player.GetParentCell()
        Cell loc_chestCell = loc_chest.GetParentCell()
        if loc_playerCell && loc_chestCell && loc_playerCell == loc_chestCell
            return loc_chest
        endif
    endif
    ObjectReference loc_door = GooBelt_Utils.AlftandAnimonculoryDoor()
    if loc_door
        return loc_door
    endif
    return GooBelt_Utils.AlftandMapMarker()
EndFunction

; Re-displays the stage-10 objective while it is shown so the compass and map pick up the alias's new reference.
Function RefreshStage10Marker()
    if !DwemerControl || !DwemerControl.IsRunning() || DwemerControl.GetStage() != 10
        return
    endif
    if !DwemerControl.IsObjectiveDisplayed(10)
        return
    endif
    DwemerControl.SetObjectiveDisplayed(10, False)
    DwemerControl.SetObjectiveDisplayed(10, True)
EndFunction

; Adds exactly one implant to the Alftand chest when it is still findable and the player holds neither copy.
Function EnsureChestItem()
    if !DwemerImplantFound || !ImplantInventory || DwemerImplantFound.GetValueInt() == 1
        return
    endif
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return
    endif
    if loc_player.GetItemCount(ImplantInventory) > 0 || (ImplantRendered && loc_player.GetItemCount(ImplantRendered) > 0)
        return
    endif
    ; The chest alias is forced to a temporary reference, so it stays empty while the cell is unloaded and does not
    ; refill on its own. Resolve the chest by ID, like MarkerTarget, and only write while its cell is loaded: the watch
    ; also runs in the Glacial Ruins, which shares AlftandLocation but not the chest's cell.
    ObjectReference loc_chest = GooBelt_Utils.AlftandChest()
    if !loc_chest
        loc_chest = ChestAlias.GetReference()
    endif
    if !loc_chest
        Debug.Trace("GooBelt: not seeding the Alftand chest; the chest is missing")
        return
    endif
    Cell loc_playerCell = loc_player.GetParentCell()
    Cell loc_chestCell = loc_chest.GetParentCell()
    if !loc_playerCell || !loc_chestCell || loc_playerCell != loc_chestCell
        return
    endif
    if ChestAlias && ChestAlias.GetReference() != loc_chest
        ChestAlias.ForceRefTo(loc_chest)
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
    if DwemerImplantFound.GetValueInt() == 0 && !_acquireFailed && ImplantInventory \
        && loc_player.GetItemCount(ImplantInventory) > 0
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
        _acquireFailed = True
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
        _acquireFailed = True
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
