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
