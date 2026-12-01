Scriptname GooBelt_AutonomousEquipScript extends GooBelt_EquipScript
{Inventory script for the Autonomous Master's summoned Steel set, plugs and piercings. UD's stock filters refuse plugs and
 piercings while a belt or bra is worn; the contract validates its own slots before fitting, so its gear bypasses that
 filter. Foreign devices still never get this script.}

Int Function OnEquippedFilter(actor akActor, bool silent = false)
    if deviceRendered && deviceRendered.HasKeyword(GooBelt_Utils.AutonomousGearKeyword())
        return 0
    endif
    return parent.OnEquippedFilter(akActor, silent)
EndFunction

; Clicking the worn piece's inventory item removes it, with a confirmation, when no contract is active: the same deferred
; destroy-removal as the MCM's debug options. During a contract the stock UD menu stays as it was.
Function DeviceMenu(Int msgChoice = 0)
    GooBelt_AutonomousMasterScript loc_ab = GooBelt_Utils.AutonomousMaster()
    if deviceRendered && deviceRendered.HasKeyword(GooBelt_Utils.AutonomousGearKeyword()) && !(loc_ab && loc_ab.IsActive()) \
        && Game.GetPlayer().GetItemCount(deviceRendered) > 0
        Message loc_msg = Game.GetFormFromFile(GooBelt_FormIds.McmRemoveAutonomousGearMsgId(), GooBelt_FormIds.GooBeltPlugin()) as Message
        if loc_msg && loc_msg.Show() == 0
            GooBelt_Utils.EnqueueRemoval(deviceInventory, deviceRendered)
            return
        endif
    endif
    parent.DeviceMenu(msgChoice)
EndFunction
