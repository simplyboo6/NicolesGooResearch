Scriptname GooBelt_Utils Hidden
; Global helpers and form lookups shared by our scripts. The form IDs and plugin names come from the generated
; GooBelt_FormIds (tools/GooBelt.Records/Papyrus/PapyrusFormIds.cs), never hard-coded here.
; Globals cannot read AutoReadOnly properties, so the constants are functions. Lookups are resolved at runtime
; rather than held in properties.

zadLibs Function DdLibs() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DdLibsId(), GooBelt_FormIds.DeviousIntegrationPlugin()) as zadLibs
EndFunction

UDCustomDeviceMain Function UdMain() Global
    return Game.GetFormFromFile(GooBelt_FormIds.UdMainId(), GooBelt_FormIds.UnforgivingDevicesPlugin()) \
        as UDCustomDeviceMain
EndFunction

; Unforgiving Devices' Concentrated Black Goo. Resolved at runtime for saves whose monitor script has no ConcentratedGoo
; property filled; the property is still preferred where it exists.
Ingredient Function ConcentratedGoo() Global
    return Game.GetFormFromFile(GooBelt_FormIds.ConcentratedGooId(), GooBelt_FormIds.UnforgivingDevicesPlugin()) as Ingredient
EndFunction

; GooBelt's visible conjuration pulse, resolved at runtime so the scripts need no new spell property.
Spell Function ConjureSpell() Global
    return Game.GetFormFromFile(GooBelt_FormIds.ConjureSpellId(), GooBelt_FormIds.GooBeltPlugin()) as Spell
EndFunction

; Plays the conjuration effect around the player for a device a script has just conjured. Callers play it once per
; successful scripted action and only when a new piece was fitted. The explicit target makes the hit visual land on
; the player even when the spell's delivery is target-based.
Function CastConjureEffect(Actor akActor) Global
    if !akActor || akActor != Game.GetPlayer()
        return
    endif
    Spell loc_spell = ConjureSpell()
    if loc_spell
        Debug.Trace("GooBelt: casting conjuration effect " + loc_spell + " on " + akActor)
        loc_spell.Cast(akActor, akActor)
    else
        Debug.Trace("GooBelt: conjuration effect spell is unavailable")
    endif
EndFunction

GooBelt_WardedMonitorScript Function WardedMonitor() Global
    return Game.GetFormFromFile(GooBelt_FormIds.WardedMonitorId(), GooBelt_FormIds.GooBeltPlugin()) \
        as GooBelt_WardedMonitorScript
EndFunction

GooBelt_BondageMonitorScript Function BondageMonitor() Global
    return Game.GetFormFromFile(GooBelt_FormIds.BondageMonitorId(), GooBelt_FormIds.GooBeltPlugin()) \
        as GooBelt_BondageMonitorScript
EndFunction

; The Autonomous Master contract controller. It is start-game enabled, so the lookup is valid before the implant is worn.
GooBelt_AutonomousMasterScript Function AutonomousMaster() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousMasterId(), GooBelt_FormIds.GooBeltPlugin()) \
        as GooBelt_AutonomousMasterScript
EndFunction

; The hidden Dwemer Control manager. Start-game enabled, but the implant ticker starts it on an older save.
GooBelt_DwemerControlMonitorScript Function DwemerControlMonitor() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DwemerControlMonitorId(), GooBelt_FormIds.GooBeltPlugin()) \
        as GooBelt_DwemerControlMonitorScript
EndFunction

; The visible Dwemer Control quest, which has no script of its own.
Quest Function DwemerControlQuest() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DwemerControlQuestId(), GooBelt_FormIds.GooBeltPlugin()) as Quest
EndFunction

; Alftand's persistent map marker in Skyrim.esm, the last-resort stage-10 objective fallback.
ObjectReference Function AlftandMapMarker() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AlftandMapMarkerId(), GooBelt_FormIds.SkyrimPlugin()) \
        as ObjectReference
EndFunction

; The Alftand Animonculory's persistent door back to the Glacial Ruins, the stage-10 marker until the chest loads.
ObjectReference Function AlftandAnimonculoryDoor() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AlftandAnimonculoryDoorId(), GooBelt_FormIds.SkyrimPlugin()) \
        as ObjectReference
EndFunction

; The Alftand Animonculory chest; its temporary reference resolves only while its cell is loaded.
ObjectReference Function AlftandChest() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AlftandChestId(), GooBelt_FormIds.SkyrimPlugin()) as ObjectReference
EndFunction

; Alftand's location in Skyrim.esm; Alftand01 and Alftand02 share it, so location changes alone miss cell changes.
Location Function AlftandLocation() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AlftandLocationId(), GooBelt_FormIds.SkyrimPlugin()) as Location
EndFunction

; The Dwemer Implant found global, for the Init script when its own property was not set on an old save.
GlobalVariable Function DwemerImplantFound() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DwemerImplantFoundId(), GooBelt_FormIds.GooBeltPlugin()) as GlobalVariable
EndFunction

; The hidden ability the bondage monitor adds to the player to learn when combat starts and ends.
Spell Function BondageCombatAbility() Global
    return Game.GetFormFromFile(GooBelt_FormIds.BondageCombatAbilityId(), \
        GooBelt_FormIds.GooBeltPlugin()) as Spell
EndFunction

; The Dwemer Implant's three constant wellness abilities. Looked up at runtime so an implant script instance from an
; older save needs no new property (docs/spec/devices/implant.md "Wellness").
Spell Function DwemerImplantWellnessHealth() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DwemerImplantWellnessHealthId(), \
        GooBelt_FormIds.GooBeltPlugin()) as Spell
EndFunction

Spell Function DwemerImplantWellnessMagicka() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DwemerImplantWellnessMagickaId(), \
        GooBelt_FormIds.GooBeltPlugin()) as Spell
EndFunction

Spell Function DwemerImplantWellnessStamina() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DwemerImplantWellnessStaminaId(), \
        GooBelt_FormIds.GooBeltPlugin()) as Spell
EndFunction

; Adds each ability the actor lacks. The implant render script calls this while the device is worn and its one-second
; ticker calls it as a safety net, so a dispel or a missed init is repaired within a second.
Function EnsureDwemerImplantWellness(Actor akActor) Global
    if !akActor
        return
    endif
    Bool loc_added = False
    Spell loc_health = DwemerImplantWellnessHealth()
    if loc_health && !akActor.HasSpell(loc_health)
        akActor.AddSpell(loc_health, False)
        loc_added = True
    endif
    Spell loc_magicka = DwemerImplantWellnessMagicka()
    if loc_magicka && !akActor.HasSpell(loc_magicka)
        akActor.AddSpell(loc_magicka, False)
        loc_added = True
    endif
    Spell loc_stamina = DwemerImplantWellnessStamina()
    if loc_stamina && !akActor.HasSpell(loc_stamina)
        akActor.AddSpell(loc_stamina, False)
        loc_added = True
    endif
    if loc_added
        Debug.Trace("GooBelt: added the Dwemer Implant wellness abilities to " + akActor)
    endif
EndFunction

; Removes each ability the actor has; the no-op when the spell is already absent keeps the ticker and the unequip
; handlers safe to run together.
Function RemoveDwemerImplantWellness(Actor akActor) Global
    if !akActor
        return
    endif
    Bool loc_removed = False
    Spell loc_health = DwemerImplantWellnessHealth()
    if loc_health && akActor.HasSpell(loc_health)
        akActor.RemoveSpell(loc_health)
        loc_removed = True
    endif
    Spell loc_magicka = DwemerImplantWellnessMagicka()
    if loc_magicka && akActor.HasSpell(loc_magicka)
        akActor.RemoveSpell(loc_magicka)
        loc_removed = True
    endif
    Spell loc_stamina = DwemerImplantWellnessStamina()
    if loc_stamina && akActor.HasSpell(loc_stamina)
        akActor.RemoveSpell(loc_stamina)
        loc_removed = True
    endif
    if loc_removed
        Debug.Trace("GooBelt: removed the Dwemer Implant wellness abilities from " + akActor)
    endif
EndFunction

GooBelt_SoulGooMonitorScript Function SoulGooMonitor() Global
    return Game.GetFormFromFile(GooBelt_FormIds.SoulGooMonitorId(), GooBelt_FormIds.GooBeltPlugin()) \
        as GooBelt_SoulGooMonitorScript
EndFunction

; The guard monitor quest (start-game enabled, so it exists before Goo Protection starts). Its poll is re-armed from an
; existing player alias on load, because a new alias added to an already-running quest may not fill on an old save.
GooBelt_GuardMonitorScript Function GuardMonitor() Global
    return Game.GetFormFromFile(GooBelt_FormIds.GuardMonitorId(), GooBelt_FormIds.GooBeltPlugin()) \
        as GooBelt_GuardMonitorScript
EndFunction

; The Goo Protection quest; it is not start-game enabled, so callers check IsRunning() before calling its functions.
GooBelt_QuestController Function QuestController() Global
    return Game.GetFormFromFile(GooBelt_FormIds.GooProtectionQuestId(), GooBelt_FormIds.GooBeltPlugin()) \
        as GooBelt_QuestController
EndFunction

; True while the player's bondage mode is on.
Bool Function IsBondageActive(Actor akActor) Global
    return akActor && StorageUtil.GetIntValue(akActor, BondageActiveKey(), 0) == 1
EndFunction

Armor Function BondageRestraintRendered(Int aiKind, Int aiColor = 0) Global
    Int loc_id = GooBelt_FormIds.BondageRestraint(aiKind, aiColor, True)
    if loc_id == 0
        return None
    endif
    return GooBeltArmor(loc_id)
EndFunction

Armor Function BondageRestraintInventory(Int aiKind, Int aiColor = 0) Global
    Int loc_id = GooBelt_FormIds.BondageRestraint(aiKind, aiColor, False)
    if loc_id == 0
        return None
    endif
    return GooBeltArmor(loc_id)
EndFunction

; The large ball gag of bondage mode in a color (0 black, 1 red, 2 white; the same colors as the arm restraints), or None when out of range.
Armor Function BondageGagRendered(Int aiColor) Global
    Int loc_id = GooBelt_FormIds.BondageGag(aiColor, True)
    if loc_id == 0
        return None
    endif
    return GooBeltArmor(loc_id)
EndFunction

Armor Function BondageGagInventory(Int aiColor) Global
    Int loc_id = GooBelt_FormIds.BondageGag(aiColor, False)
    if loc_id == 0
        return None
    endif
    return GooBeltArmor(loc_id)
EndFunction

; The color index of the large ball gag the actor wears (its rendered copy is in the inventory exactly while locked), or -1 when none.
Int Function WornBondageGagColor(Actor akActor) Global
    Int loc_color = 0
    while loc_color < GooBelt_FormIds.BondageColourCount()
        Armor loc_rendered = BondageGagRendered(loc_color)
        if loc_rendered && akActor.GetItemCount(loc_rendered) > 0
            return loc_color
        endif
        loc_color += 1
    endwhile
    return -1
EndFunction

; True for the inventory or rendered record of a large ball gag of any color. The armor cast keeps the lookups off the many
; inventory events of other forms (gold, potions).
Bool Function IsBondageGagForm(Form akForm) Global
    if !(akForm as Armor)
        return False
    endif
    Int loc_color = 0
    while loc_color < GooBelt_FormIds.BondageColourCount()
        if akForm == BondageGagRendered(loc_color) || akForm == BondageGagInventory(loc_color)
            return True
        endif
        loc_color += 1
    endwhile
    return False
EndFunction

; The next color to try in a walk over one kind's colors (from 0 up to GooBelt_FormIds.BondageColourCount()). The binding
; has one color only, so it ends the walk at once.
Int Function NextRestraintColor(Int aiKind, Int aiColor) Global
    if aiKind == GooBelt_FormIds.BondageBindingKind()
        return GooBelt_FormIds.BondageColourCount()
    endif
    return aiColor + 1
EndFunction

; The kind of the arm restraint the actor wears in any color, or -1 when none.
Int Function WornArmRestraintKind(Actor akActor) Global
    Int loc_kind = 0
    while loc_kind < GooBelt_FormIds.BondageRestraintCount()
        Int loc_color = 0
        while loc_color < GooBelt_FormIds.BondageColourCount()
            Armor loc_rendered = BondageRestraintRendered(loc_kind, loc_color)
            if loc_rendered && akActor.GetItemCount(loc_rendered) > 0
                return loc_kind
            endif
            loc_color = NextRestraintColor(loc_kind, loc_color)
        endwhile
        loc_kind += 1
    endwhile
    return -1
EndFunction

; True when the actor holds any form of the list (rendered devices are in the inventory exactly while locked). A loop
; over the entries, not GetItemCount on the list itself.
Bool Function WearsAnyOf(Actor akActor, FormList akForms) Global
    if !akForms
        return False
    endif
    Int loc_index = akForms.GetSize()
    while loc_index > 0
        loc_index -= 1
        Form loc_form = akForms.GetAt(loc_index)
        if loc_form && akActor.GetItemCount(loc_form) > 0
            return True
        endif
    endwhile
    return False
EndFunction

; The inventory form of the heavy bondage the actor wears, or None. UD's own record first (a stale entry is ignored),
; then DD's worn-device lookup for devices UD does not manage.
Armor Function WornHeavyBondageInventory(Actor akActor) Global
    UDCustomDeviceMain loc_main = UdMain()
    zadLibs loc_libs = DdLibs()
    if !loc_libs
        return None
    endif
    if loc_main
        UD_CustomDevice_RenderScript loc_device = loc_main.getHeavyBondageDevice(akActor)
        if loc_device && loc_device.deviceInventory && loc_device.deviceRendered \
            && akActor.GetItemCount(loc_device.deviceRendered) > 0
            return loc_device.deviceInventory
        endif
    endif
    return zadNativeFunctions.GetWornDevice(akActor, loc_libs.zad_DeviousHeavyBondage)
EndFunction

; On every rendered and inventory record of ours, so our own devices can be told apart from other mods'.
Keyword Function DeviceKeyword() Global
    return Game.GetFormFromFile(GooBelt_FormIds.DeviceKeywordId(), GooBelt_FormIds.GooBeltPlugin()) as Keyword
EndFunction

Armor Function GooBeltArmor(Int aiFormId) Global
    return Game.GetFormFromFile(aiFormId, GooBelt_FormIds.GooBeltPlugin()) as Armor
EndFunction

; The Warded set's inventory items: 0 belt, 1 bra, 2 collar, 3 arm cuffs, 4 leg cuffs. Looked up, never script properties
; (a property added to an existing script is not filled on an existing save).
Armor Function WardedInventory(Int aiPiece) Global
    If aiPiece == 0
        return GooBeltArmor(GooBelt_FormIds.WardedBeltInventoryId())
    ElseIf aiPiece == 1
        return GooBeltArmor(GooBelt_FormIds.WardedBraInventoryId())
    ElseIf aiPiece == 2
        return GooBeltArmor(GooBelt_FormIds.WardedCollarInventoryId())
    ElseIf aiPiece == 3
        return GooBeltArmor(GooBelt_FormIds.WardedArmCuffsInventoryId())
    EndIf
    return GooBeltArmor(GooBelt_FormIds.WardedLegCuffsInventoryId())
EndFunction

; The rendered copy UD keeps in the inventory exactly while the piece is worn; use this for first-wear checks.
Armor Function WardedRendered(Int aiPiece) Global
    return zadNativeFunctions.GetRenderDevice(WardedInventory(aiPiece))
EndFunction

; Skyrim.esm ArmorCuirass: Devious Interests unequips an item that carries it at its naked time.
Keyword Function ArmorCuirassKeyword() Global
    return Game.GetFormFromFile(GooBelt_FormIds.ArmorCuirassId(), GooBelt_FormIds.SkyrimPlugin()) as Keyword
EndFunction

; The plugs and piercings a cover makes inaccessible.
Keyword[] Function BlockableKeywords(zadLibs akLibs) Global
    Keyword[] loc_keywords = new Keyword[4]
    loc_keywords[0] = akLibs.zad_DeviousPlugAnal
    loc_keywords[1] = akLibs.zad_DeviousPlugVaginal
    loc_keywords[2] = akLibs.zad_DeviousPiercingsVaginal
    loc_keywords[3] = akLibs.zad_DeviousPiercingsNipple
    return loc_keywords
EndFunction

; Shared by GooBelt_EvolutionQuestScript and GooBelt_BondageMonitorScript. Each quest keeps its own mod event
; registration (events are per registrant) and passes itself as the owner of the form list its handler fills.

; Records a rendered device UD finished setting up on the player, or on akExpectedWearer when given (Nicole's set). The
; oldest entries are dropped past aiMaxTracked, as events for devices the quest never waits on also arrive.
Function TrackLockedDevice(Form akOwner, String asKey, Form akWearer, Form akRendered, Int aiMaxTracked, \
    Form akExpectedWearer = None) Global
    Form loc_expected = akExpectedWearer
    if !loc_expected
        loc_expected = Game.GetPlayer()
    endif
    if akWearer != loc_expected || !akRendered
        return
    endif
    if StorageUtil.FormListCount(akOwner, asKey) >= aiMaxTracked
        StorageUtil.FormListShift(akOwner, asKey)
    endif
    StorageUtil.FormListAdd(akOwner, asKey, akRendered, False)
EndFunction

; Waits for akRendered to appear in the owner's list, consumes the entry and returns True; returns False on timeout
; (plain DD devices that UD does not manage never send the event). The list is cleared by the caller before the call
; that triggers the event, never between that call and this wait, so a stale event cannot satisfy it.
Bool Function WaitForLockedEvent(Form akOwner, String asKey, Armor akRendered, Float afTimeoutSeconds, \
    Float afPollSeconds) Global
    Float loc_waited = 0.0
    while StorageUtil.FormListFind(akOwner, asKey, akRendered) < 0 && loc_waited < afTimeoutSeconds
        Utility.Wait(afPollSeconds)
        loc_waited += afPollSeconds
    endwhile

    if StorageUtil.FormListFind(akOwner, asKey, akRendered) < 0
        return False
    endif
    StorageUtil.FormListRemove(akOwner, asKey, akRendered, True)
    return True
EndFunction

; Whether the device is worn. With a keyword that is the worn-keyword test (the keyword is only meaningful while no
; other device carries it); without one, the rendered device being in the inventory, which is exactly while it is
; locked.
Bool Function IsDeviceWorn(Actor akActor, Armor akRendered, Keyword akKeyword) Global
    if akKeyword
        return akActor.WornHasKeyword(akKeyword)
    endif
    return akActor.GetItemCount(akRendered) > 0
EndFunction

; True while the device is still on the actor. The inventory item only counts when abCountInventory: a destroyed device
; leaves none, while a kept one is expected to stay in the inventory.
Bool Function IsDevicePresent(Actor akActor, Armor akInventory, Armor akRendered, Keyword akKeyword, \
    Bool abCountInventory) Global
    return IsDeviceWorn(akActor, akRendered, akKeyword) || (abCountInventory && akActor.GetItemCount(akInventory) > 0)
EndFunction

; How long FinishUDRemoval lets UD finish its own removal before forcing it.
Float Function UDRemovalWaitSeconds() Global
    return 10.0
EndFunction

; How long FinishUDRemoval keeps waiting once the rendered armor is already off the actor. The visible removal has then
; finished (play-test: the device is off about 1 s after the unlock), and UD never marks our scripted removals done, so
; waiting the full UDRemovalWaitSeconds() only added about 10 s per item. A short settle still lets a late UD callback run.
Float Function UDRemovalGoneWaitSeconds() Global
    return 2.0
EndFunction

; How long to wait for a device to appear or vanish before carrying on, in real seconds, and how often to look.
Float Function DeviceTimeoutSeconds() Global
    return 15.0
EndFunction

Float Function DevicePollSeconds() Global
    return 0.5
EndFunction

; Pause after a removal: DD re-equips a device that an earlier removal unequipped as a side effect (zadEquipScript "Caught
; remove-all"), and that lands a moment later. Real seconds.
Float Function RemoveSettleSeconds() Global
    return 1.0
EndFunction

; Removal (and fit) passes before a quest gives up on a device.
Int Function MaxRemoveAttempts() Global
    return 3
EndFunction

; Shortest re-arm of a game-time timer, in game hours. The CK wiki warns that re-registering for less than about
; 0.0238-0.0244 h inside OnUpdateGameTime can freeze the game, so this floor is above that range.
Float Function MinRearmHours() Global
    return 0.05
EndFunction

; Plugin names of the soft dependencies we test for at runtime.
String Function Po3PluginName() Global
    return "po3_PapyrusExtender.dll"
EndFunction

String Function DeviousInterestsPluginName() Global
    return "DeviousInterests.esp"
EndFunction

; The magic exposure a Goo Evolution belt must absorb at the given player level; The Pure Goo Belt needs twice this.
Float Function ExposureThreshold(Int aiLevel) Global
    Float loc_base = 250.0
    Float loc_perLevel = 25.0
    return loc_base + loc_perLevel * aiLevel
EndFunction

; True for a quest or generic-blocked device (zad_QuestItem or zad_BlockGeneric on either form): only the mod that owns it
; removes it, since the Devious Curses Magic Key and DD's generic removals skip both keywords.
Bool Function IsQuestOrGenericBlocked(zadLibs akLibs, Armor akInventory, Armor akRendered) Global
    return akInventory.HasKeyword(akLibs.zad_QuestItem) || akRendered.HasKeyword(akLibs.zad_QuestItem) \
        || akInventory.HasKeyword(akLibs.zad_BlockGeneric) || akRendered.HasKeyword(akLibs.zad_BlockGeneric)
EndFunction

; Waits for the dialogue menu to close, for at most afMaxWaitSeconds, and returns how long it waited. A notification shown
; while the menu is open is lost, so the quests announce after a dialogue line only once this returns. WaitMenuMode, not
; Wait: Wait does not advance while a menu is open.
Float Function WaitForDialogueClosed(Float afMaxWaitSeconds, Float afPollSeconds) Global
    Float loc_waited = 0.0
    while UI.IsMenuOpen("Dialogue Menu") && loc_waited < afMaxWaitSeconds
        Utility.WaitMenuMode(afPollSeconds)
        loc_waited += afPollSeconds
    endwhile
    return loc_waited
EndFunction

; UD's inventory lookup always fails for an NPC outside its slots (UDCustomDeviceMain.psc:2427 reads a StorageUtil key that
; UD_CustomDevice_EquipScript.psc:323 never writes on the actor), so unregistered wearers are looked up by the rendered
; device instead. The item-count guard avoids UD's error log when the render is gone.
UD_CustomDevice_RenderScript Function FindUdDevice(Actor akActor, UDCustomDeviceMain akMain, Armor akInventory, \
    Armor akRendered) Global
    if !akMain
        return None
    endif
    if akMain.isRegistered(akActor)
        return akMain.getDeviceByInventory(akActor, akInventory)
    elseif akRendered && akActor.GetItemCount(akRendered) > 0
        return akMain.getDeviceScriptByRender(akActor, akRendered)
    endif
    return None
EndFunction

; The registered UD device for akRendered on akActor, or None. Asks only UD's NPC slot: UDCustomDeviceMain.getDeviceByRender
; (UDCustomDeviceMain.psc:2444) falls back to a native lookup that logs an error while UD is still setting up a just-locked
; device, which sits in the inventory a moment before the slot lists it.
UD_CustomDevice_RenderScript Function RegisteredDevice(UDCustomDeviceMain akMain, Actor akActor, Armor akRendered) Global
    if !akMain || !akActor || !akRendered || akActor.GetItemCount(akRendered) <= 0 || !akMain.isRegistered(akActor)
        return None
    endif
    UD_CustomDevice_NPCSlot loc_slot = akMain.getNPCSlot(akActor)
    if !loc_slot
        return None
    endif
    return loc_slot.getDeviceByRender(akRendered)
EndFunction


; Last-resort removal shared by the catsuit and Pet-suit paths: when UD's authorized unlock leaves one of our own
; quest devices on the actor (seen on the catsuit and the Pet suit), remove the UD entry and the rendered/inventory
; copies directly. The ignore flag keeps DD's OnUnequipped handler from re-adding the quest item while the copies go.
Bool Function ForceRemoveOwnedDevice(Actor akActor, Armor akInventory, Armor akRendered, String asLabel) Global
    if !akActor || !akInventory || !akRendered
        return False
    endif
    Int loc_inventory = akActor.GetItemCount(akInventory)
    Int loc_rendered = akActor.GetItemCount(akRendered)
    if loc_inventory == 0 && loc_rendered == 0
        return True
    endif
    Debug.Trace("GooBelt: force-removing stuck " + akInventory + " (" + asLabel + ") from " + akActor)
    UDCustomDeviceMain loc_main = UdMain()
    SetIgnoreUnequip(akActor, akInventory)
    Int loc_pass = 0
    ; DD's OnUnequipped can re-add the quest inventory item after the rendered copy comes off; wait for that callback and
    ; strip the leftover on a second pass. Both passes keep the ignore flag set, then it is cleared once.
    while loc_pass < 2 && (akActor.GetItemCount(akRendered) > 0 || akActor.GetItemCount(akInventory) > 0)
        if loc_pass > 0
            Debug.Trace("GooBelt: force-removing residual " + akInventory + " (" + asLabel + ") from " + akActor)
        else
            UD_CustomDevice_RenderScript loc_device = FindUdDevice(akActor, loc_main, akInventory, akRendered)
            if loc_device
                loc_device.removeDevice(akActor)
                if loc_main && loc_main.isRegistered(akActor)
                    loc_main.getNPCSlot(akActor).unregisterDevice(loc_device)
                endif
            endif
        endif
        loc_rendered = akActor.GetItemCount(akRendered)
        if loc_rendered > 0
            akActor.UnequipItem(akRendered, False, True)
            akActor.RemoveItem(akRendered, loc_rendered, True)
        endif
        loc_inventory = akActor.GetItemCount(akInventory)
        if loc_inventory > 0
            akActor.RemoveItem(akInventory, loc_inventory, True)
        endif
        Utility.Wait(RemoveSettleSeconds())
        loc_pass += 1
    endwhile
    ClearIgnoreUnequip(akActor, akInventory)
    return akActor.GetItemCount(akRendered) == 0 && akActor.GetItemCount(akInventory) == 0
EndFunction

; UD often never runs removeDevice after scripted removals, leaving an entry marked unlocked that a later re-lock sits
; behind (getDeviceByInventory returns the first match). Waits for UD's own removal first: forcing removeDevice and
; unregisterDevice while UD's was still in flight (seen in a play-test on boots and gloves) is reasoned, unverified, to leave
; the player unable to equip weapons until the next animation. While the rendered armor is still on the actor UD's removal
; is genuinely in flight, so the full UDRemovalWaitSeconds() applies. A render that is already gone means the visible
; removal finished, so only UDRemovalGoneWaitSeconds() is waited before forcing. Only a removal UD has not finished after
; that is forced. No-op when UD already finished.
Function FinishUDRemoval(Actor akActor, UDCustomDeviceMain akMain, UD_CustomDevice_RenderScript akDevice, \
    String asLabel) Global
    if !akMain || !akDevice.IsUnlocked || akDevice._isRemoved
        return
    endif

    ; Finished means UD marked the device removed or dropped its entry from the actor's slot.
    Float loc_waited = 0.0
    Float loc_limit = UDRemovalWaitSeconds()
    while !akDevice._isRemoved && FindUdDevice(akActor, akMain, akDevice.deviceInventory, \
        akDevice.deviceRendered) == akDevice \
        && loc_waited < loc_limit
        ; Rechecked each step: the render can come off while UD's removal runs. Devices without a rendered armor keep the full wait.
        if akDevice.deviceRendered && akActor.GetItemCount(akDevice.deviceRendered) == 0
            loc_limit = UDRemovalGoneWaitSeconds()
        endif
        Utility.Wait(0.2)
        loc_waited += 0.2
    endwhile

    if akDevice._isRemoved || FindUdDevice(akActor, akMain, akDevice.deviceInventory, \
        akDevice.deviceRendered) != akDevice
        Debug.Trace("GooBelt: " + asLabel + " UD finished removing " + akDevice.deviceInventory + " itself after " \
            + loc_waited + " s; no forcing needed")
        return
    endif

    ; Acts only on this UD instance (removeDevice and unregisterDevice take the script, not a keyword). Play-test evidence for the
    ; scope: after the MCM removal of the Autonomous nipple piercings, the player's own Jeweled Rings (Nipples) (Soulgem) were
    ; unequipped by DD ("Starting unequip operation for zad_DeviousPiercingsNipple") 15 s after being equipped, while this
    ; forced cleanup of the stale entry was still pending (cause not pinned; see AGENTS.md known caveats).
    Debug.Trace("GooBelt: " + asLabel + " forced UD's cleanup of " + akDevice.deviceInventory + " after " \
        + loc_waited + " s (limit " + loc_limit + " s)")
    akDevice.removeDevice(akActor)
    if akMain.isRegistered(akActor)
        akMain.getNPCSlot(akActor).unregisterDevice(akDevice)
    endif
EndFunction

; The registered UD device of akInventory on akActor that is still live (not unlocked, not removed), or None. UD can keep an old
; unlocked entry in the slot ahead of a re-fitted copy of the same item, which getDeviceByInventory then returns first.
UD_CustomDevice_RenderScript Function LiveUdDevice(Actor akActor, UDCustomDeviceMain akMain, Armor akInventory) Global
    if !akMain || !akActor || !akInventory || !akMain.isRegistered(akActor)
        return None
    endif
    UD_CustomDevice_NPCSlot loc_slot = akMain.getNPCSlot(akActor)
    if !loc_slot || !loc_slot.UD_equipedCustomDevices
        return None
    endif
    Int loc_index = 0
    while loc_index < loc_slot.UD_equipedCustomDevices.Length
        UD_CustomDevice_RenderScript loc_device = loc_slot.UD_equipedCustomDevices[loc_index]
        if loc_device && loc_device.deviceInventory == akInventory && !loc_device.IsUnlocked && !loc_device._isRemoved
            return loc_device
        endif
        loc_index += 1
    endwhile
    return None
EndFunction

; One removal pass: unlocks a worn device through UD (so the render script runs its own removal) and waits until it is
; gone, then finishes UD's cleanup. The caller guards on IsDevicePresent and owns the authorization flag and any
; retries.
; abDestroy is passed to unlockRestrain and decides whether the inventory item counts as present. The evolution flag
; tells UD to skip the device's unlock rewards. DD can re-equip a device that an earlier removal unequipped as a side
; effect, which lands a moment after, hence the settle pause. A rendered device worn with no inventory item is orphaned
; (UD cannot unlock it, e.g. after another mod re-locked the render alone), so it is unequipped and removed directly;
; what UD and DD do on a directly removed render is reasoned, unverified.
Function RemoveDeviceOnce(Actor akActor, UDCustomDeviceMain akMain, Armor akInventory, Armor akRendered, \
    Keyword akKeyword, Bool abDestroy, Float afTimeoutSeconds, Float afPollSeconds, Float afSettleSeconds, \
    String asLabel) Global
    UD_CustomDevice_RenderScript loc_device = None
    ; The repair must not re-lock a device that is being taken off on purpose. The count nests with the render script's
    ; own unlockRestrain.
    if akInventory
        SetDeviceRemovalInProgress(akActor, akInventory)
    endif
    ; akRendered is None for devices without a rendered item (Goo Evolution, The Pure Goo Belt); they have no orphan case.
    if akRendered && akActor.GetItemCount(akRendered) > 0 && akActor.GetItemCount(akInventory) == 0
        ; A rendered copy worn without its inventory item: UD cannot unlock it, so it is removed directly. The ignore
        ; flag stops DD re-adding the quest item, as the repair does.
        loc_device = FindUdDevice(akActor, akMain, akInventory, akRendered)
        Debug.Trace("GooBelt: " + asLabel + " found orphaned " + akRendered \
            + " with no inventory item; removing it directly")
        SetIgnoreUnequip(akActor, akInventory)
        akActor.UnequipItem(akRendered, False, True)
        akActor.RemoveItem(akRendered, akActor.GetItemCount(akRendered), True)
        Utility.Wait(afSettleSeconds)
        ClearIgnoreUnequip(akActor, akInventory)
        ; FinishUDRemoval deliberately does nothing for an entry UD never unlocked, so a stale entry is forced out here.
        if loc_device && !loc_device._isRemoved
            loc_device.removeDevice(akActor)
            if akMain.isRegistered(akActor)
                akMain.getNPCSlot(akActor).unregisterDevice(loc_device)
            endif
        endif
    elseif IsDeviceWorn(akActor, akRendered, akKeyword)
        loc_device = FindUdDevice(akActor, akMain, akInventory, akRendered)

        if loc_device
            loc_device.unlockRestrain(abDestroy, True, True)
        else
            ; No DD fallback: every device passed here is ours and carries zad_QuestItem, which
            ; zadlibs_UDPatch.UnlockDevice refuses.
            Debug.Trace("GooBelt: " + asLabel + " found no UD script for " + akInventory + "; cannot remove it")
        endif
    else
        ; Not worn, but the inventory item is left over. DD re-equips a quest item it sees unequipped without a removal
        ; token (zadEquipScript.psc:282-289, 354-371), so UD ignores the unequip while the copy goes.
        Int loc_left = akActor.GetItemCount(akInventory)
        Debug.Trace("GooBelt: " + asLabel + " removing " + loc_left + " leftover " + akInventory \
            + " from the inventory")
        SetIgnoreUnequip(akActor, akInventory)
        akActor.RemoveItem(akInventory, loc_left, True)
        Utility.Wait(afSettleSeconds)
        ClearIgnoreUnequip(akActor, akInventory)
    endif

    Float loc_waited = 0.0
    while IsDevicePresent(akActor, akInventory, akRendered, akKeyword, abDestroy) && loc_waited < afTimeoutSeconds
        ; The rendered device is gone but duplicate inventory copies remain (a removal destroys only one while the
        ; inventory counts): nothing will take them, so remove them now instead of polling out the timeout.
        if abDestroy && !IsDeviceWorn(akActor, akRendered, akKeyword) && akActor.GetItemCount(akInventory) > 0
            Int loc_extra = akActor.GetItemCount(akInventory)
            Debug.Trace("GooBelt: " + asLabel + " removing " + loc_extra + " leftover " + akInventory \
                + " copies after the unlock")
            SetIgnoreUnequip(akActor, akInventory)
            akActor.RemoveItem(akInventory, loc_extra, True)
            ; Let the queued unequip/remove events run with the ignore flag still set.
            Utility.Wait(afPollSeconds)
            ClearIgnoreUnequip(akActor, akInventory)
            loc_waited += afPollSeconds
        else
            Utility.Wait(afPollSeconds)
            loc_waited += afPollSeconds
        endif
    endwhile

    ; DD's re-equip after a removal ("Caught remove-all") only applies to the player (zadEquipScript compares the actor
    ; with libs.PlayerRef), so only the player's removals need the settle pause.
    if akActor == Game.GetPlayer()
        Utility.Wait(afSettleSeconds)
    endif
    if !IsDevicePresent(akActor, akInventory, akRendered, akKeyword, abDestroy)
        ; An authorized removal that worked: the device must not be repaired as a lost one. A failed one keeps its record.
        ForgetLockedDevice(akActor, akInventory)
        ; A later fresh copy must not inherit the temper. Only an authorized removal clears it, never the jail/repair path.
        StorageUtil.UnsetFloatValue(akActor, TemperRecordKey(akInventory))
        if loc_device
            FinishUDRemoval(akActor, akMain, loc_device, asLabel)
        endif
    endif
    if akInventory
        ClearDeviceRemovalInProgress(akActor, akInventory)
    endif
EndFunction

; Our own scripted removals (Goo Evolution, the bondage monitor) bypass both lockout seals and a missing key route while
; they hold the player's authorization, read by GooBelt_DeviceRenderScript.IsScriptedRemoval and the Warded monitor. It
; is a count, so overlapping removals by different quests cannot clear each other's: every AuthorizeRemoval needs
; exactly one RevokeRemoval on every path out. Never used for lockout counting.
String Function RemovalAuthorizedKey() Global
    return "GooBelt_RemovalAuthorized"
EndFunction

Function AuthorizeRemoval(Actor akActor) Global
    StorageUtil.AdjustIntValue(akActor, RemovalAuthorizedKey(), 1)
EndFunction

; Floors at 0 (and forgets the key there), so a revoke after a ResetRemoval cannot leave a negative count.
Function RevokeRemoval(Actor akActor) Global
    if StorageUtil.AdjustIntValue(akActor, RemovalAuthorizedKey(), -1) <= 0
        StorageUtil.UnsetIntValue(akActor, RemovalAuthorizedKey())
    endif
EndFunction

; Drops every holder's authorization. Only for recovery from a thread a game load lost mid-removal, which can never
; revoke; the revokes of threads that are still running then find 0 and stay there.
Function ResetRemoval(Actor akActor) Global
    StorageUtil.UnsetIntValue(akActor, RemovalAuthorizedKey())
EndFunction

Bool Function IsRemovalAuthorized(Actor akActor) Global
    return StorageUtil.GetIntValue(akActor, RemovalAuthorizedKey(), 0) > 0
EndFunction

; Locks a device through DD and waits until UD reports akRendered set up; True when the event arrived (the entry is
; consumed). False on timeout, or at once without a rendered device: plain DD devices that UD does not manage never send
; the event, so the caller checks the worn state. The owner's list is cleared before the lock and never between it and
; the wait, so a stale event cannot satisfy it. A non-empty asEquipFlagKey names a player flag set across the lock, and
; cleared only after the wait: the equip event that the lock triggers arrives after LockDevice returns.
Bool Function LockDeviceAndWait(Form akOwner, String asKey, Actor akActor, zadLibs akLibs, Armor akInventory, \
    Armor akRendered, String asEquipFlagKey, Float afTimeoutSeconds, Float afPollSeconds, String asLabel) Global
    StorageUtil.FormListClear(akOwner, asKey)
    if asEquipFlagKey != ""
        StorageUtil.SetIntValue(akActor, asEquipFlagKey, 1)
    endif
    akLibs.LockDevice(akActor, akInventory)

    Bool loc_event = False
    if akRendered
        loc_event = WaitForLockedEvent(akOwner, asKey, akRendered, afTimeoutSeconds, afPollSeconds)
    else
        Debug.Trace("GooBelt: " + asLabel + " has no rendered device for " + akInventory + "; not waiting for UD")
    endif
    if asEquipFlagKey != ""
        StorageUtil.SetIntValue(akActor, asEquipFlagKey, 0)
    endif
    return loc_event
EndFunction

; Locks a device through LockDeviceAndWait and, when UD sent no event, falls back to the worn check (the keyword when
; given, else the rendered device in the inventory). True when the device is worn afterward. The caller guards on an
; already worn device and a missing inventory item, rendered device or zadLibs.
Bool Function FitDeviceAndWait(Form akOwner, String asKey, Actor akActor, zadLibs akLibs, Armor akInventory, \
    Armor akRendered, Keyword akKeyword, String asEquipFlagKey, Float afTimeoutSeconds, Float afPollSeconds, \
    String asLabel) Global
    if LockDeviceAndWait(akOwner, asKey, akActor, akLibs, akInventory, akRendered, asEquipFlagKey, afTimeoutSeconds, \
        afPollSeconds, asLabel)
        Debug.Trace("GooBelt: " + asLabel + " fitted " + akInventory + " (UD finished setting it up)")
        ; Still checked: a lock DD refuses after the event leaves the device off.
        return IsDeviceWorn(akActor, akRendered, akKeyword)
    endif

    Bool loc_worn = IsDeviceWorn(akActor, akRendered, akKeyword)
    if loc_worn
        Debug.Trace("GooBelt: " + asLabel + " got no UD device-locked event for " + akInventory + "; it is worn")
    else
        Debug.Trace("GooBelt: " + asLabel + " timed out fitting " + akInventory)
    endif
    return loc_worn
EndFunction

; Removes a device through RemoveDeviceOnce, up to aiAttempts passes while it is still present (see IsDevicePresent for
; abCountInventory), and returns True once it is gone. With abAuthorize the whole loop holds the player's removal
; authorization. Traces each pass beyond the first and the final failure.
Bool Function RemoveDeviceWithRetries(Actor akActor, UDCustomDeviceMain akMain, Armor akInventory, Armor akRendered, \
    Keyword akKeyword, Bool abDestroy, Bool abCountInventory, Int aiAttempts, Float afTimeoutSeconds, \
    Float afPollSeconds, Float afSettleSeconds, String asLabel, Bool abAuthorize) Global
    if !IsDevicePresent(akActor, akInventory, akRendered, akKeyword, abCountInventory)
        return True
    endif

    ; The device is identified by its base forms, so a copy locked while this removal still runs (play-test: the belt re-fitted
    ; by a new contract 15 s into the removal of the old one, then taken off by retry 2/3) would be removed too. Remember the
    ; UD instance this removal started with and stop as soon as a different live instance of the same inventory item exists.
    UD_CustomDevice_RenderScript loc_original = LiveUdDevice(akActor, akMain, akInventory)
    if !loc_original
        loc_original = FindUdDevice(akActor, akMain, akInventory, akRendered)
    endif

    if abAuthorize
        AuthorizeRemoval(akActor)
    endif
    Int loc_attempt = 0
    Bool loc_replaced = False
    while !loc_replaced && loc_attempt < aiAttempts \
        && IsDevicePresent(akActor, akInventory, akRendered, akKeyword, abCountInventory)
        UD_CustomDevice_RenderScript loc_live = LiveUdDevice(akActor, akMain, akInventory)
        loc_replaced = loc_original && loc_live && loc_live != loc_original
        if loc_replaced
            ; The target of this removal is gone and the newer copy is not ours to touch.
            Debug.Trace("GooBelt: " + asLabel + " stops removing " + akInventory + ": a newer copy was locked since it started")
        else
            loc_attempt += 1
            if loc_attempt > 1
                Debug.Trace("GooBelt: " + asLabel + " retry " + loc_attempt + "/" + aiAttempts + " removing " \
                    + akInventory)
            endif
            RemoveDeviceOnce(akActor, akMain, akInventory, akRendered, akKeyword, abDestroy, afTimeoutSeconds, \
                afPollSeconds, afSettleSeconds, asLabel)
        endif
    endwhile
    if abAuthorize
        RevokeRemoval(akActor)
    endif

    if loc_replaced
        return True
    endif
    if IsDevicePresent(akActor, akInventory, akRendered, akKeyword, abCountInventory)
        Debug.Trace("GooBelt: " + asLabel + " could not remove " + akInventory + " after " + aiAttempts \
            + " attempt(s)")
        return False
    endif
    return True
EndFunction

; Shows asPrefix, the minutes until afUntilDays (game days) rounded up, and " minutes."; nothing once it has passed.
Function NotifyMinutesLeft(String asPrefix, Float afUntilDays) Global
    Float loc_remaining = afUntilDays - Utility.GetCurrentGameTime()
    if loc_remaining > 0.0
        Int loc_minutes = Math.Ceiling(loc_remaining * 24.0 * 60.0)
        Debug.Notification(asPrefix + loc_minutes + " minutes.")
    endif
EndFunction

; Shared StorageUtil keys: each is used by more than one script, or by a global function and a property of its script
; (globals cannot read AutoReadOnly properties). The strings are in existing saves and must never change.

; Set on the player (1) while bondage mode is on.
String Function BondageActiveKey() Global
    return "GooBelt_BondageActive"
EndFunction

; The Autonomous Master's per-save state keys, all on the player. The full key is GooBelt.Autonomous.<name>.
String Function AutonomousKey(String asName) Global
    return "GooBelt.Autonomous." + asName
EndFunction

; Real time the player last used the Concentrated Black Goo. The Soul-Goo monitor treats the Abadon devices the goo
; locks as the player's own action for a short window, instead of pushing them off.
String Function PlayerGooCausedKey() Global
    return "GooBelt_PlayerGooCaused"
EndFunction

; Set on the player (1) around the bondage monitor's own LockDevice calls; GooBelt_EquipScript refuses the bondage items
; without it.
String Function BondageEquipAuthorizedKey() Global
    return "GooBelt_BondageEquipAuthorized"
EndFunction

; Player flag (1) while the Goo Evolution quest runs, read by the belt render scripts.
String Function EvolutionLockedKey() Global
    return "GooBelt_EvolutionLocked"
EndFunction

; Player flag (1) while The Pure Goo Belt quest runs, read by the prototype belt's render script.
String Function PureGooLockedKey() Global
    return "GooBelt_PureGooLocked"
EndFunction

; Player flag (1) while The Pure Goo Suit quest has the spare suit locked on the player, read by the spare suit's render scripts.
String Function PureGooSuitLockedKey() Global
    return "GooBelt_PureGooSuitLocked"
EndFunction

; Player form flag set by Goo Evolution to the Warded belt's inventory item just before it locks the belt over the
; plugs and piercing, read by GooBelt_EquipScript.LockDevice so that device's lock does not count blocked devices.
; Keyed to the device so no other LockDevice can consume it.
String Function SkipLockoutCountKey() Global
    return "GooBelt_SkipLockoutCount"
EndFunction

; Game days, per wearer, after which the Warded pieces stop refusing removal minigames.
String Function WardedLockUntilKey() Global
    return "GooBelt_WardedLockUntil"
EndFunction

; Game days of lockout rolled but not yet counting down, per wearer (the player only).
String Function WardedLockHeldDaysKey() Global
    return "GooBelt_WardedLockHeldDays"
EndFunction

; Player form list of the inventory forms of our devices that locked successfully and were not removed by an authorized
; unlock or removal. GooBelt_WardedMonitorScript.RepairMissingRenders re-locks an entry whose inventory item the player
; still has but whose rendered copy is gone (a jail strip: DD re-equips only the inventory item of a quest device).
String Function LockedDevicesKey() Global
    return "GooBelt_LockedDevices"
EndFunction

; Player form flag set to the inventory item being re-locked by the repair; GooBelt_EquipScript.LockDevice and
; GooBelt_WardedMonitorScript.ExtendLockout read it so a repair never starts or extends the Warded lockout.
String Function RepairingKey() Global
    return "GooBelt_LockRepairing"
EndFunction

; The deferred-removal queue shared by the MCM and the Autonomous inventory items: the one-second implant ticker runs
; GooBelt_MCMConfigScript.ProcessPendingRemovals once no menu is open, so a removal never runs inside a menu.
Function EnqueueRemoval(Form akInventory, Form akRendered) Global
    Actor loc_player = Game.GetPlayer()
    if !loc_player || !akInventory || !akRendered
        return
    endif
    ; No duplicates: one click queues one removal, and a second pass over an already removed device would only race a refit.
    StorageUtil.FormListAdd(loc_player, RemovalInventoryKey(), akInventory, False)
    StorageUtil.FormListAdd(loc_player, RemovalRenderedKey(), akRendered, False)
    Debug.Notification("The removal will run when the menu closes.")
EndFunction

String Function RemovalInventoryKey() Global
    return "GooBelt_MCM_RemovalInventory"
EndFunction

String Function RemovalRenderedKey() Global
    return "GooBelt_MCM_RemovalRendered"
EndFunction

Bool Function IsRemovalQueued(Actor akActor, Form akInventory) Global
    if !akActor || !akInventory
        return False
    endif
    return StorageUtil.FormListFind(akActor, RemovalInventoryKey(), akInventory) >= 0
EndFunction

String Function McmInstallImplantKey() Global
    return "GooBelt.MCM.InstallImplant"
EndFunction

String Function McmInstallRingKey() Global
    return "GooBelt.MCM.InstallRing"
EndFunction

; Keyword on every Autonomous Master's summoned Steel piece, plug and piercing. It lets their equip script tell our own set
; apart from foreign devices while leaving the stock DD/UD slot checks in place for everyone else.
Keyword Function AutonomousGearKeyword() Global
    return Game.GetFormFromFile(GooBelt_FormIds.AutonomousGearKeywordId(), GooBelt_FormIds.GooBeltPlugin()) as Keyword
EndFunction

; Player float: Utility.GetCurrentRealTime() when GooBelt_EquipScript.OnContainerChanged last moved a locked device back (a
; device taken into a chest, as the jail does). Real time restarts with the game, so a stamp ahead of the clock is from an earlier session and does not
; count; GooBelt_WardedMonitorScript.ResetRepairFailures also clears it on every load.
String Function JailStripAtKey() Global
    return "GooBelt_JailStripAt"
EndFunction

; How long after the last device moved back the strip is still taken as running, in real-time seconds. The jail strips over a
; few seconds of events, so the rendered copies are gone only after the first of them.
Float Function JailStripWindowSeconds() Global
    return 30.0
EndFunction

; True while a jail strip is recent: the devices may look missing before any rendered copy is actually gone.
Bool Function IsJailStripRecent(Actor akActor) Global
    Float loc_at = StorageUtil.GetFloatValue(akActor, JailStripAtKey(), 0.0)
    Float loc_now = Utility.GetCurrentRealTime()
    return loc_at > 0.0 && loc_at <= loc_now && loc_now - loc_at < JailStripWindowSeconds()
EndFunction

; True when GooBeltNative.dll is loaded and new enough (interface version 2) for RemoveWeakestCopies to count stacked copies.
Bool Function NativeCopyRankingAvailable() Global
    return SKSE.GetPluginVersion("GooBeltNative") > 0 && GooBeltNative.GetVersion() >= 2
EndFunction

Function RecordLockedDevice(Actor akActor, Form akInventory) Global
    if akInventory && akActor == Game.GetPlayer()
        StorageUtil.FormListAdd(akActor, LockedDevicesKey(), akInventory, False)
    endif
EndFunction

; Per-device count on the player while an authorized removal is in progress. GooBelt_WardedMonitorScript skips a recorded
; device with this set, so the lost-render repair never re-locks a device that is being taken off. A count, because
; RemoveDeviceOnce and the render script's unlockRestrain can nest.
String Function RemovingDeviceKey(Form akInventory) Global
    return "GooBelt_Removing_" + akInventory
EndFunction

Function SetDeviceRemovalInProgress(Actor akActor, Form akInventory) Global
    if akInventory && akActor == Game.GetPlayer()
        StorageUtil.AdjustIntValue(akActor, RemovingDeviceKey(akInventory), 1)
    endif
EndFunction

Function ClearDeviceRemovalInProgress(Actor akActor, Form akInventory) Global
    if akInventory
        if StorageUtil.AdjustIntValue(akActor, RemovingDeviceKey(akInventory), -1) <= 0
            StorageUtil.UnsetIntValue(akActor, RemovingDeviceKey(akInventory))
        endif
    endif
EndFunction

; Drops the count outright (game load only): a save made mid-removal would otherwise keep the repair off forever.
Function ResetDeviceRemovalInProgress(Actor akActor, Form akInventory) Global
    if akInventory
        StorageUtil.UnsetIntValue(akActor, RemovingDeviceKey(akInventory))
    endif
EndFunction

Bool Function IsDeviceRemovalInProgress(Actor akActor, Form akInventory) Global
    return akActor && akInventory && StorageUtil.GetIntValue(akActor, RemovingDeviceKey(akInventory), 0) > 0
EndFunction

; Float on the actor: the best temper seen on an armored Soul-Goo piece (GooBelt_SoulGooPlayerAlias.SyncTemper restores it).
String Function TemperRecordKey(Form akInventory) Global
    return "GooBelt_Temper_" + akInventory
EndFunction

Function ForgetLockedDevice(Actor akActor, Form akInventory) Global
    if akInventory && akActor == Game.GetPlayer()
        StorageUtil.FormListRemove(akActor, LockedDevicesKey(), akInventory, True)
    endif
EndFunction

; Integer on Nicole: 0 turns her protection watcher off (the "Wards" choice of Nicole's ring menu); absent means on, so read it
; with a default of 1. The divorce resets it. Read by GooBelt_NicoleScript.
String Function NicoleWardsKey() Global
    return "GooBelt_RingCtl_Wards"
EndFunction

; The integer on Nicole that stores one group of her device controls (GooBelt_QuestController.GroupBelt and the other Group*
; properties; the Wards group is NicoleWardsKey). The divorce clears them.
String Function RingCtlKey(String asGroup) Global
    return "GooBelt_RingCtl_" + asGroup
EndFunction

; A counter on Nicole: above zero means a belt recovery or a set equip is in progress on some thread.
String Function NicoleBeltRecoveryKey() Global
    return "GooBelt_NicoleBeltRecovery"
EndFunction

; Remove duplicate UD entries for one inventory device after a jail race. Dropping the extra inventory copy does not
; unregister the old script, so both entries keep opening menus. Keep the first live entry.
Function CleanupDuplicateUdDevices(Actor akActor, Armor akInventory) Global
    if !akActor || !akInventory
        return
    endif
    UDCustomDeviceMain loc_main = UdMain()
    if !loc_main || !loc_main.isRegistered(akActor)
        return
    endif
    UD_CustomDevice_NPCSlot loc_slot = loc_main.getNPCSlot(akActor)
    if !loc_slot
        return
    endif
    UD_CustomDevice_RenderScript loc_keep = None
    Int loc_index = 0
    while loc_index < loc_slot.UD_equipedCustomDevices.Length && loc_slot.UD_equipedCustomDevices[loc_index]
        UD_CustomDevice_RenderScript loc_device = loc_slot.UD_equipedCustomDevices[loc_index]
        if loc_device && loc_device.deviceInventory == akInventory
            if !loc_keep
                loc_keep = loc_device
            elseif loc_device != loc_keep
                Debug.Trace("GooBelt: removing duplicate UD entry for " + akInventory)
                ; Unregister only: removeDevice fires onRemoveDevicePost and a fake DeviceUnlocked, which would clear the
                ; shared orgasm keys the kept implant is using. sortSlots moves the next entry into this index.
                loc_slot.unregisterDevice(loc_device)
                if loc_slot.UD_equipedCustomDevices[loc_index] == loc_device
                    loc_index += 1
                endif
            else
                loc_index += 1
            endif
        else
            loc_index += 1
        endif
    endwhile
EndFunction

; UD's own flag: while set on an actor, UD's slot maintenance (removeLostRenderDevices etc.) does not run. UD sets it
; around its own "Unlock all" (UD_CustomDevice_NPCSlot.removeAllDevices).
String Function UdBlockSlotUpdateKey() Global
    return "UD_blockSlotUpdate"
EndFunction

; True while UD's own "Unlock all" runs on the wearer, which forces the removal unless the device is Nicole's.
Bool Function IsUdForcedRemoval(Actor akWearer, Bool abNicoleOnly) Global
    return !abNicoleOnly && akWearer && StorageUtil.GetIntValue(akWearer, UdBlockSlotUpdateKey()) == 1
EndFunction

; The shared unlockRestrain gate of our rendered devices (GooBelt_DeviceRenderScript and the Autonomous plug and piercing scripts).
; abScripted is one of our authorized removals, abKeyAllowed a UD key unlock on a device with a key route, abForced UD's "Unlock all"
; and abSealed an active lockout. UD's own maintenance (abForced) and our scripted removals stay allowed while sealed.
Bool Function UnlockPermitted(UD_CustomDevice_RenderScript akDevice, Bool abScripted, Bool abKeyAllowed, Bool abForced, \
    Bool abSealed) Global
    if !abScripted && !abKeyAllowed && !abForced
        Debug.Trace("GooBelt: blocked unauthorized unlockRestrain of " + akDevice.getDeviceName() + " (not a key unlock)")
        return False
    endif
    if !abScripted && abSealed && !abForced
        Debug.Trace("GooBelt: refused unlockRestrain of " + akDevice.getDeviceName() \
            + " while a lockout or the Goo Evolution quest lock is active")
        return False
    endif
    return True
EndFunction

; UD sets _IsUnlocked/UpdatePaused before it matches quest keywords (UD_CustomDevice_RenderScript.psc:1435 and :1456-1463), so the
; removal token must already be in UD_QuestKeywords when the parent runs. False means the removal must not reach the parent. UD's
; "Unlock all" loops on unlockRestrain until the slot is empty, so a forced removal always reaches it (a failed injection is only
; traced).
Bool Function PrepareRemovalToken(UD_CustomDevice_RenderScript akDevice, Keyword akToken, Bool abForced) Global
    Bool loc_tokenReady = akToken && akDevice.UDCDmain && akDevice.UDCDmain.UD_QuestKeywords
    if loc_tokenReady && !akDevice.UDCDmain.UD_QuestKeywords.HasForm(akToken)
        Keyword[] loc_tokens = new Keyword[1]
        loc_tokens[0] = akToken
        akDevice.UDCDmain.InjectQuestKeywords(loc_tokens)
        Debug.Trace("GooBelt: injected removal token on demand for " + akDevice.getDeviceName())
        loc_tokenReady = akDevice.UDCDmain.UD_QuestKeywords.HasForm(akToken)
    endif

    if !loc_tokenReady
        Debug.Trace("GooBelt: removal token missing for unlock of " + akDevice.getDeviceName())
        return abForced
    endif
    return True
EndFunction

; Marks an authorized removal on the player before UD's unlockRestrain runs. The repair skips a device with the mark, so it cannot
; re-lock one that is being taken off on purpose; the lock record is forgotten for the duration too, in case a path ignores the mark.
; True when the removal is tracked, to pass to EndTrackedRemoval.
Bool Function BeginTrackedRemoval(UD_CustomDevice_RenderScript akDevice, Actor akWearer) Global
    Debug.Trace("GooBelt: authorized unlock of " + akDevice.getDeviceName())
    Bool loc_tracked = akWearer && akDevice.deviceInventory
    if loc_tracked
        SetDeviceRemovalInProgress(akWearer, akDevice.deviceInventory)
        ForgetLockedDevice(akWearer, akDevice.deviceInventory)
    endif
    return loc_tracked
EndFunction

; Closes BeginTrackedRemoval. A removal UD aborted keeps its record, so the repair can still see the worn device. The rendered copy is
; the device's presence; the inventory item may deliberately outlive a non-destroy removal for the quest to clear.
Function EndTrackedRemoval(UD_CustomDevice_RenderScript akDevice, Actor akWearer, Bool abTracked) Global
    if !abTracked
        return
    endif
    ClearDeviceRemovalInProgress(akWearer, akDevice.deviceInventory)
    Bool loc_gone
    if akDevice.deviceRendered
        loc_gone = akWearer.GetItemCount(akDevice.deviceRendered) == 0
    else
        loc_gone = akWearer.GetItemCount(akDevice.deviceInventory) == 0
    endif
    if loc_gone
        ; The temper record goes with a key unlock. Not on UDEvent_DeviceUnlocked: the jail repair's stale-entry cleanup sends it too.
        StorageUtil.UnsetFloatValue(akWearer, TemperRecordKey(akDevice.deviceInventory))
    else
        RecordLockedDevice(akWearer, akDevice.deviceInventory)
        Debug.Trace("GooBelt: unlock of " + akDevice.getDeviceName() + " did not remove it; lock record kept")
    endif
EndFunction

; Autonomous plug and piercing vibration lease. UD vibration durations are seconds, and its orgasm updater subtracts Round(UDG_NPCOrgasmUpT)
; seconds per update (UD_OrgasmUpdater.psc:24-29, UD_CustomVibratorBase_RenderScript.psc:846-884); the MCM can change that interval and a
; loop only ends on an update. Each device is leased AutonomousLeaseTicks updates' worth of seconds at a time, and the Master tops it up while a tease runs, so a Master that stops ticking leaves nothing vibrating for long. Never a forever
; vibrator (-1): UD skips those when it turns vibrators off, and starting one bypasses canVibrate (UD_CustomVibratorBase_RenderScript.psc:208-210).
Int Function AutonomousLeaseTicks() Global
    return 3
EndFunction

Int Function AutonomousTickSeconds(UD_CustomVibratorBase_RenderScript akVib) Global
    Int loc_interval = 1
    if akVib.UDmain && akVib.UDmain.UDGV && akVib.UDmain.UDGV.UDG_NPCOrgasmUpT
        ; Rounded like UD does, not truncated.
        loc_interval = Math.Floor(akVib.UDmain.UDGV.UDG_NPCOrgasmUpT.Value + 0.5) as Int
    endif
    if loc_interval < 1
        loc_interval = 1
    endif
    return loc_interval
EndFunction

; Keeps one Autonomous plug or piercing vibrating at aiStrength; safe to call every tick. A running vibrator only has its strength changed
; when it differs (ForceStrength restarts the sound, UD_CustomVibratorBase_RenderScript.psc:539) and its lease topped up when low
; (ForceDuration adds, :580-598). A stopped vibrator is started with a fresh lease, unless its loop is still winding down:
; stopVibrating only zeroes the counter and the loop ends on its next tick (:495-497), a vibrate() before that returns silently
; (:764-766) and the tick then wipes the forced values (:918-920), so the next call retries.
Function AutonomousVibrateDevice(UD_CustomVibratorBase_RenderScript akVib, Int aiStrength) Global
    if !akVib
        return
    endif
    if aiStrength <= 0
        AutonomousStopDevice(akVib)
        return
    endif
    ; UD never registers or ticks the loop without a wearer slot (UD_CustomVibratorBase_RenderScript.psc:807-811); the next Master tick retries.
    if !akVib.UD_WearerSlot
        return
    endif
    Int loc_tick = AutonomousTickSeconds(akVib)
    Int loc_lease = AutonomousLeaseTicks() * loc_tick
    if akVib.isVibrating()
        if akVib.getCurrentVibStrenth() != aiStrength
            akVib.ForceStrength(aiStrength)
        endif
        if akVib.getRemainingVibrationDuration() <= loc_lease - loc_tick
            akVib.ForceDuration(loc_lease)
        endif
    elseif !akVib.VibLoopOn
        akVib.ForceStrength(aiStrength)
        akVib.ForceDuration(loc_lease)
        akVib.vibrate()
    endif
EndFunction

; Never stopVibratingAndWait: it blocks until the loop's next tick.
Function AutonomousStopDevice(UD_CustomVibratorBase_RenderScript akVib) Global
    if akVib && akVib.isVibrating()
        akVib.stopVibrating()
    endif
EndFunction

; UD's per-item flag that makes its OnUnequipped return at once (UD_CustomDevice_EquipScript.psc:292-300); without it
; DD re-equips a quest item that is unequipped.
Function SetIgnoreUnequip(Actor akActor, Armor akInventory) Global
    String loc_flag = "UD_ignoreEvent" + akInventory
    StorageUtil.SetIntValue(akActor, loc_flag, Math.LogicalOr(StorageUtil.GetIntValue(akActor, loc_flag, 0), 0x100))
EndFunction

; Clears the flag when no unequip event consumed it, so a later real unequip is not ignored.
Function ClearIgnoreUnequip(Actor akActor, Armor akInventory) Global
    String loc_flag = "UD_ignoreEvent" + akInventory
    Int loc_value = StorageUtil.GetIntValue(akActor, loc_flag, 0)
    If Math.LogicalAnd(loc_value, 0x100) != 0
        StorageUtil.SetIntValue(akActor, loc_flag, Math.LogicalAnd(loc_value, 0xEFF))
    EndIf
EndFunction

; MCM settings, per save, stored on the player under GooBelt_Config_<name>. Existing scripts read them through these
; helpers with the script's own default, so old saves behave exactly as before the MCM existed.
String Function ConfigKey(String asName) Global
    return "GooBelt_Config_" + asName
EndFunction

Float Function ConfigFloat(String asName, Float afDefault) Global
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return afDefault
    endif
    return StorageUtil.GetFloatValue(loc_player, ConfigKey(asName), afDefault)
EndFunction

Int Function ConfigInt(String asName, Int aiDefault) Global
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return aiDefault
    endif
    return StorageUtil.GetIntValue(loc_player, ConfigKey(asName), aiDefault)
EndFunction

Bool Function ConfigBool(String asName, Bool abDefault) Global
    Actor loc_player = Game.GetPlayer()
    if !loc_player
        return abDefault
    endif
    if abDefault
        return StorageUtil.GetIntValue(loc_player, ConfigKey(asName), 1) != 0
    endif
    return StorageUtil.GetIntValue(loc_player, ConfigKey(asName), 0) != 0
EndFunction

Function SetConfigFloat(String asName, Float afValue) Global
    Actor loc_player = Game.GetPlayer()
    if loc_player
        StorageUtil.SetFloatValue(loc_player, ConfigKey(asName), afValue)
    endif
EndFunction

Function SetConfigInt(String asName, Int aiValue) Global
    Actor loc_player = Game.GetPlayer()
    if loc_player
        StorageUtil.SetIntValue(loc_player, ConfigKey(asName), aiValue)
    endif
EndFunction

Function SetConfigBool(String asName, Bool abValue) Global
    Actor loc_player = Game.GetPlayer()
    if loc_player
        StorageUtil.SetIntValue(loc_player, ConfigKey(asName), abValue as Int)
    endif
EndFunction

; The two Nicole waits exposed by the MCM.
Float Function NicoleReturnDays() Global
    return ConfigFloat("NicoleReturnDays", 3.0)
EndFunction

Float Function PureGooResearchDays() Global
    return ConfigFloat("PureGooResearchDays", 4.0)
EndFunction
