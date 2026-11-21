Scriptname GooBelt_SoulGooMonitorScript extends Quest
{Soul-Goo monitor (docs/spec/devices/soul-goo.md "Soul-Goo set" and "Monitor"). Blocking: a device in a category a worn
 Soul-Goo piece blocks (for the catsuit: heavy bondage, plugs, piercings, harnesses and corsets; for the gloves,
 mittens; for the boots, hobbles and shackles; for the hood, gags and blindfolds) that locks onto any actor wearing the
 piece (the player, Nicole in her own Soul-Goo outfit, or a follower) is removed again, unless it is ours, a quest
 device or a generic-blocked one, or the player equipped it deliberately. The catsuit has no chastity function and
 covers nothing. Setup also migrates saves from 0.3.127 and earlier, whose old lock-suppression cover may have left
 device values zeroed (RestoreCoveredDevices).}

zadLibs Property libs Auto
UDCustomDeviceMain Property UDCDmain Auto
; On every rendered and inventory record of ours, so our own devices are never blocked.
Keyword Property GooBeltDeviceKeyword Auto
; Every rendered Soul-Goo piece of a type: the Black piece, the armored Heavy/Light ones and the player's spare suit
; piece. A piece of the list is "worn" while the wearer holds it (rendered devices are in the inventory exactly while
; locked). Nicole's own renders are in none of them; WearsKind adds them (GooBelt_FormIds.NicoleSoulGooRendered).
FormList Property SoulGooCatsuitList Auto
FormList Property SoulGooGlovesList Auto
FormList Property SoulGooBootsList Auto
FormList Property SoulGooHoodList Auto
; DEVIOUS INTERESTS COMPATIBILITY: the six armored catsuit inventory records then the six rendered ones, whose
; ArmorCuirass keyword GooBelt_EquipScript removes around every equip while Devious Interests is installed (its
; naked-time handler, din_PlayerScript.psc:65-73, unequips body clothing and armor 0.5 s after an equip, and DD
; re-equips our quest item, which loops).
FormList Property ArmouredCatsuitList Auto
String Property DeviousInterestsPlugin = "DeviousInterests.esp" AutoReadOnly
String Property Po3Plugin = "po3_PapyrusExtender.dll" AutoReadOnly
; Real seconds after the last equip before ArmorCuirass is put back (Devious Interests checks it 0.5 s after an equip).
Float Property KeywordRestoreSeconds = 5.0 AutoReadOnly

; State is StorageUtil only (no script-level arrays: they cannot be created on an old save's instance).
; MIGRATION from 0.3.127 and earlier, whose lock-suppression cover saved these (read by RestoreCoveredDevices only;
; nothing writes them any more). The covered rendered devices, as a form list on this quest. Per rendered device R, on
; R itself: the original accessibility of each lock, the original durability damage and the original cut chance.
String Property SuppressedKey = "GooBelt_CoverSuppressed" AutoReadOnly
String Property AccessKey = "GooBelt_CoverAccess" AutoReadOnly
String Property DurabilityKey = "GooBelt_CoverDurability" AutoReadOnly
String Property CutKey = "GooBelt_CoverCut" AutoReadOnly

; Soul-Goo blocking queue: four parallel StorageUtil lists on this quest (inventory form, rendered form, 1 when the
; entry came from DD's DDI_DeviceEquipped rather than UD's event, and the wearer). Stale entries after a load are dropped in Setup.
String Property BlockQueueKey = "GooBelt_SoulGooBlockQueue" AutoReadOnly
String Property BlockQueueRenderedKey = "GooBelt_SoulGooBlockQueueRendered" AutoReadOnly
String Property BlockQueueDDKey = "GooBelt_SoulGooBlockQueueDD" AutoReadOnly
String Property BlockQueueActorKey = "GooBelt_SoulGooBlockQueueActor" AutoReadOnly
; Wearers whose removal ran in the current queue drain, cleaned up once the queue is empty.
String Property BlockCleanupActorKey = "GooBelt_SoulGooBlockCleanupActor" AutoReadOnly
Int Property MaxBlockQueued = 8 AutoReadOnly
; Real seconds. UD's InitPostPost may still be running for a freshly locked device; a DD-only event can precede UD's
; registration of the same device, so it waits for UD to know it.
Float Property BlockSettleSeconds = 1.0 AutoReadOnly
Float Property BlockUdLookupSeconds = 3.0 AutoReadOnly
Float Property BlockRemoveTimeoutSeconds = 5.0 AutoReadOnly
Float Property BlockPollSeconds = 0.25 AutoReadOnly
; The player's deliberate equips: a device the player equips from the inventory or a container menu is stamped with the
; real time (StorageUtil float on the player, one key per inventory form) and is not blocked while the stamp is recent.
String Property DeliberateKey = "GooBelt_DeliberateEquip" AutoReadOnly
Float Property DeliberateSeconds = 30.0 AutoReadOnly

Bool _blocking = False
; Devious Interests compatibility: whether DeviousInterests.esp is loaded, looked up once per game load (Setup).
Bool _diChecked = False
Bool _diInstalled = False
; The inventory form and wearer being removed now, so a second event for them is not queued again.
Armor _activeBlock = None
Actor _activeWearer = None
; The blocked-device keywords of IsBlockedBySoulGoo, read from libs once per game load (SetupBlockKeywords) instead of
; building arrays per check. Single variables, not arrays: a script-level array cannot be created on an existing save's
; quest instance (AGENTS.md durable gotchas), while a new plain variable can.
Keyword _kwHeavyBondage = None
Keyword _kwStraitJacket = None
Keyword _kwYoke = None
Keyword _kwElbowTie = None
Keyword _kwPetSuit = None
Keyword _kwHobbleSkirt = None
Keyword _kwHobbleSkirtRelaxed = None
Keyword _kwAnkleShackles = None
Keyword _kwGag = None
Keyword _kwBlindfold = None
Keyword _kwPlugAnal = None
Keyword _kwPlugVaginal = None
Keyword _kwPiercingsVaginal = None
Keyword _kwPiercingsNipple = None
Keyword _kwHarness = None
Keyword _kwCorset = None

; Runs at startup and on every game load (from the alias).
Function Setup()
    ; A blocking thread lost to the load would leave this set and disable the monitor.
    _blocking = False
    _activeBlock = None
    _activeWearer = None
    ClearBlockQueue()
    StorageUtil.FormListClear(self, BlockCleanupActorKey)
    SetupBlockKeywords()
    ; Devious Interests compatibility: PO3 form edits last for the session, so a reload in the same session could keep
    ; ArmorCuirass hidden. A no-op when it is present, so it runs without Devious Interests too.
    _diChecked = False
    RestoreCuirassKeyword()
    RegisterForModEvent("DDI_DeviceEquipped", "OnDDDeviceEquipped")
    RegisterForModEvent("UDEvent_DeviceLocked", "OnUDDeviceLocked")
    RegisterForModEvent("UDEvent_DeviceUnlocked", "OnUDDeviceUnlocked")
    RestoreCoveredDevices()
EndFunction

; Reads the blocked-device keywords from libs; per game load, from Setup, and lazily when a check runs before Setup has.
Function SetupBlockKeywords()
    if !libs
        return
    endif
    _kwHeavyBondage = libs.zad_DeviousHeavyBondage
    _kwStraitJacket = libs.zad_DeviousStraitJacket
    _kwYoke = libs.zad_DeviousYoke
    _kwElbowTie = libs.zad_DeviousElbowTie
    _kwPetSuit = libs.zad_DeviousPetSuit
    _kwHobbleSkirt = libs.zad_DeviousHobbleSkirt
    _kwHobbleSkirtRelaxed = libs.zad_DeviousHobbleSkirtRelaxed
    _kwAnkleShackles = libs.zad_DeviousAnkleShackles
    _kwGag = libs.zad_DeviousGag
    _kwBlindfold = libs.zad_DeviousBlindfold
    _kwPlugAnal = libs.zad_DeviousPlugAnal
    _kwPlugVaginal = libs.zad_DeviousPlugVaginal
    _kwPiercingsVaginal = libs.zad_DeviousPiercingsVaginal
    _kwPiercingsNipple = libs.zad_DeviousPiercingsNipple
    _kwHarness = libs.zad_DeviousHarness
    _kwCorset = libs.zad_DeviousCorset
EndFunction

; Devious Interests compatibility: True when DeviousInterests.esp is loaded. Looked up once per game load; without it
; GooBelt_EquipScript never hides ArmorCuirass.
Bool Function DeviousInterestsInstalled()
    if !_diChecked
        _diInstalled = Game.GetModByName(DeviousInterestsPlugin) != 255
        _diChecked = True
        if !_diInstalled
            Debug.Trace("GooBelt: Devious Interests not detected; ArmorCuirass stays on the armored catsuits")
        endif
    endif
    return _diInstalled
EndFunction

; Devious Interests compatibility: called by GooBelt_EquipScript after it hides ArmorCuirass; a later call moves the
; restore back, so the keyword returns only KeywordRestoreSeconds after the last equip.
Function ScheduleKeywordRestore()
    RegisterForSingleUpdate(KeywordRestoreSeconds)
EndFunction

Event OnUpdate()
    RestoreCuirassKeyword()
EndEvent

; Devious Interests compatibility: puts ArmorCuirass back on every armored catsuit record (inventory and rendered) that
; lost it. Idempotent, and a no-op when nothing was hidden.
Function RestoreCuirassKeyword()
    Keyword loc_keyword = GooBelt_Utils.ArmorCuirassKeyword()
    if !loc_keyword || !ArmouredCatsuitList || !zadNativeFunctions.PluginInstalled(Po3Plugin)
        return
    endif
    Int loc_index = ArmouredCatsuitList.GetSize()
    while loc_index > 0
        loc_index -= 1
        Form loc_catsuit = ArmouredCatsuitList.GetAt(loc_index)
        if loc_catsuit && !loc_catsuit.HasKeyword(loc_keyword)
            PO3_SKSEFunctions.AddKeywordToForm(loc_catsuit, loc_keyword)
            Debug.Trace("GooBelt: restored " + loc_keyword + " on " + loc_catsuit)
        endif
    endwhile
EndFunction

Event OnUDDeviceLocked(String asSource, Form akActor, Form akInventory, Form akRendered)
    Actor loc_actor = akActor as Actor
    if !loc_actor
        return
    endif
    Armor loc_rendered = akRendered as Armor
    if !loc_rendered
        return
    endif
    if !libs || !UDCDmain
        return
    endif
    ; The cheap check first, since this event fires for every actor UD locks a device on; the player's pieces are
    ; checked in IsBlockedBySoulGoo.
    if loc_actor != Game.GetPlayer() && !WearsAnySoulGoo(loc_actor)
        return
    endif
    if QueueIfBlocked(loc_actor, akInventory as Armor, loc_rendered, False)
        ProcessBlocks()
    endif
EndEvent

; DD's own event, for devices UD does not manage. It also fires for UD devices, before UD registers them, so the
; processor checks whether UD knows the device. Push order: inventory device, device keyword, actor (zadLibs.psc
; 1393-1395).
Event OnDDDeviceEquipped(Form akInventory, Form akKeyword, Form akActor)
    Actor loc_actor = akActor as Actor
    if !loc_actor
        return
    endif
    Armor loc_inventory = akInventory as Armor
    if !loc_inventory
        return
    endif
    if !libs || !UDCDmain || loc_inventory.HasKeyword(GooBeltDeviceKeyword)
        return
    endif
    ; The cheap check for every other actor DD equips a device on; the player's pieces are checked in IsBlockedBySoulGoo.
    if loc_actor != Game.GetPlayer() && !WearsAnySoulGoo(loc_actor)
        return
    endif
    Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
    if loc_rendered && QueueIfBlocked(loc_actor, loc_inventory, loc_rendered, True)
        ProcessBlocks()
    endif
EndEvent

Event OnUDDeviceUnlocked(String asSource, Form akActor, Form akInventory, Form akRendered)
    if akActor != Game.GetPlayer()
        return
    endif
    ; A later scripted re-lock of the same device is blocked again.
    StorageUtil.UnsetFloatValue(Game.GetPlayer(), DeliberateKey + akInventory)
EndEvent

; MIGRATION from 0.3.127 and earlier: the old lock-suppression cover made a covered nipple piercing's locks inaccessible
; and zeroed its durability damage and cut chance, saving the originals per device. A save made then may still list
; such devices; this restores each one the player still wears (the saved lock accessibility as a delta from the current
; value, the durability damage and the cut chance) and forgets every entry, so the list is empty afterwards and later
; loads do nothing. A worn device UD does not know yet (UD may not have registered it this early in a load) stays
; listed for the next load; one the player no longer wears is forgotten without a restore.
Function RestoreCoveredDevices()
    Int loc_listed = StorageUtil.FormListCount(self, SuppressedKey)
    if loc_listed == 0
        return
    endif
    if !libs || !UDCDmain
        Debug.Trace("GooBelt: cover migration skipped; libs=" + libs + " UDCDmain=" + UDCDmain)
        return
    endif
    Actor loc_player = Game.GetPlayer()
    while loc_listed > 0
        loc_listed -= 1
        Armor loc_rendered = StorageUtil.FormListGet(self, SuppressedKey, loc_listed) as Armor
        if !loc_rendered
            StorageUtil.FormListRemoveAt(self, SuppressedKey, loc_listed)
        elseif loc_player.GetItemCount(loc_rendered) == 0
            Debug.Trace("GooBelt: cover migration forgetting removed device " + loc_rendered)
            Forget(loc_rendered)
        else
            UD_CustomDevice_RenderScript loc_device = UDCDmain.getDeviceByRender(loc_player, loc_rendered)
            if loc_device
                Int loc_saved = StorageUtil.IntListCount(loc_rendered, AccessKey)
                Int loc_locks = loc_device.GetLockNumber()
                Int loc_lock = 0
                while loc_lock < loc_saved && loc_lock < loc_locks
                    ; A delta from the current value (0 after the old cover's clamp), so a lock another mod changed is
                    ; still restored exactly.
                    loc_device.UpdateLockAccessibility(loc_lock, StorageUtil.IntListGet(loc_rendered, AccessKey, loc_lock) \
                        - loc_device.GetNthLockAccessibility(loc_lock))
                    loc_lock += 1
                endwhile
                loc_device.UD_durability_damage_base = StorageUtil.GetFloatValue(loc_rendered, DurabilityKey, \
                    loc_device.UD_durability_damage_base)
                loc_device.UD_CutChance = StorageUtil.GetFloatValue(loc_rendered, CutKey, loc_device.UD_CutChance)
                Debug.Trace("GooBelt: cover migration restored " + loc_rendered)
                Forget(loc_rendered)
            else
                Debug.Trace("GooBelt: cover migration waiting for UD to know " + loc_rendered)
            endif
        endif
    endwhile
EndFunction

; Clears the saved originals and the list entry without touching the device.
Function Forget(Armor akRendered)
    StorageUtil.IntListClear(akRendered, AccessKey)
    StorageUtil.UnsetFloatValue(akRendered, DurabilityKey)
    StorageUtil.UnsetFloatValue(akRendered, CutKey)
    StorageUtil.FormListRemove(self, SuppressedKey, akRendered, True)
EndFunction

; ---- Blocking (docs/spec/devices/soul-goo.md "Monitor") ----

; True when the actor wears any rendered piece of the list. A loop over the entries, not GetItemCount on the list
; itself.
Bool Function WearsAny(Actor akWearer, FormList akPieces)
    if !akPieces
        return False
    endif
    Int loc_index = akPieces.GetSize()
    while loc_index > 0
        loc_index -= 1
        Form loc_piece = akPieces.GetAt(loc_index)
        if loc_piece && akWearer.GetItemCount(loc_piece) > 0
            return True
        endif
    endwhile
    return False
EndFunction

; WearsAny plus Nicole's own renders of the kind (0 catsuit, 1 gloves, 2 boots, 3 hood), which are in no list.
Bool Function WearsKind(Actor akWearer, FormList akPieces, Int aiKind)
    if WearsAny(akWearer, akPieces)
        return True
    endif
    Armor loc_black = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.NicoleSoulGooRendered(aiKind, False))
    if loc_black && akWearer.GetItemCount(loc_black) > 0
        return True
    endif
    Armor loc_red = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.NicoleSoulGooRendered(aiKind, True))
    return loc_red && akWearer.GetItemCount(loc_red) > 0
EndFunction

; True when the actor wears a Soul-Goo piece of any of the four kinds.
Bool Function WearsAnySoulGoo(Actor akWearer)
    return WearsKind(akWearer, SoulGooCatsuitList, 0) || WearsKind(akWearer, SoulGooGlovesList, 1) \
        || WearsKind(akWearer, SoulGooBootsList, 2) || WearsKind(akWearer, SoulGooHoodList, 3)
EndFunction

; Queues the device when a Soul-Goo piece the actor wears blocks it and it is not exempt. True when it was queued.
Bool Function QueueIfBlocked(Actor akWearer, Armor akInventory, Armor akRendered, Bool abFromDD)
    if !akInventory || !akRendered || !IsBlockedBySoulGoo(akWearer, akRendered) || IsExempt(akInventory, akRendered) \
        || IsDeliberatePlayerEquip(akWearer, akInventory)
        return False
    endif
    return EnqueueBlock(akWearer, akInventory, akRendered, abFromDD)
EndFunction

; Called by the player alias for every equip. Stamps a DD inventory device (not ours) the player equips while the
; inventory or a container menu is open: only a deliberate equip happens from a menu, while traps and other mods' scripted
; locks do not. UD's OnEquipped (UD_CustomDevice_EquipScript.psc 253-279) goes on to LockDevice, and UD's locked event
; is only sent after that completes (UD_Events.psc 5-9), so the stamp is in place before the blocking looks for it.
Function NoteEquip(Form akBaseObject)
    Armor loc_armor = akBaseObject as Armor
    if !loc_armor || !libs || !loc_armor.HasKeyword(libs.zad_InventoryDevice) || loc_armor.HasKeyword(GooBeltDeviceKeyword)
        return
    endif
    if UI.IsMenuOpen("InventoryMenu") || UI.IsMenuOpen("ContainerMenu")
        StorageUtil.SetFloatValue(Game.GetPlayer(), DeliberateKey + loc_armor, Utility.GetCurrentRealTime())
    endif
EndFunction

; True when the wearer is the player and equipped this inventory device deliberately a moment ago. Real time restarts
; with each game session, so a stamp in the future is stale.
Bool Function IsDeliberatePlayerEquip(Actor akWearer, Armor akInventory)
    if akWearer != Game.GetPlayer() || !akInventory
        return False
    endif
    Float loc_stamp = StorageUtil.GetFloatValue(akWearer, DeliberateKey + akInventory, -1.0)
    Float loc_now = Utility.GetCurrentRealTime()
    if loc_stamp < 0.0 || loc_now < loc_stamp || loc_now - loc_stamp > DeliberateSeconds
        return False
    endif
    Debug.Trace("GooBelt: Soul-Goo allows " + akInventory + "; the player equipped it")
    return True
EndFunction

; True when a Soul-Goo piece the actor wears blocks this rendered device's category.
Bool Function IsBlockedBySoulGoo(Actor akWearer, Armor akRendered)
    if !akRendered || !libs || akRendered.HasKeyword(GooBeltDeviceKeyword)
        return False
    endif
    if !_kwHeavyBondage
        SetupBlockKeywords()
    endif

    if WearsKind(akWearer, SoulGooCatsuitList, 0)
        ; The catsuit has no chastity function, so the plugs, piercings, harnesses and corsets that a trap or script
        ; forces on its wearer are pushed off like the heavy bondage. DD's Plug (Pair) carries both plug keywords and
        ; is one removal.
        if akRendered.HasKeyword(_kwHeavyBondage) || akRendered.HasKeyword(_kwStraitJacket) \
            || akRendered.HasKeyword(_kwYoke) || akRendered.HasKeyword(_kwElbowTie) \
            || akRendered.HasKeyword(_kwPetSuit) \
            || akRendered.HasKeyword(_kwPlugAnal) || akRendered.HasKeyword(_kwPlugVaginal) \
            || akRendered.HasKeyword(_kwPiercingsVaginal) || akRendered.HasKeyword(_kwPiercingsNipple) \
            || akRendered.HasKeyword(_kwHarness) || akRendered.HasKeyword(_kwCorset)
            return True
        endif
    endif
    if WearsKind(akWearer, SoulGooGlovesList, 1) && akRendered.HasKeyword(libs.zad_DeviousBondageMittens)
        return True
    endif
    if WearsKind(akWearer, SoulGooBootsList, 2)
        if akRendered.HasKeyword(_kwHobbleSkirt) || akRendered.HasKeyword(_kwHobbleSkirtRelaxed) \
            || akRendered.HasKeyword(_kwAnkleShackles)
            return True
        endif
    endif
    if WearsKind(akWearer, SoulGooHoodList, 3)
        if akRendered.HasKeyword(_kwGag) || akRendered.HasKeyword(_kwBlindfold)
            return True
        endif
    endif
    return False
EndFunction

; Devices that must never be removed: ours, and quest devices (UD's unlockRestrain removes those through their quest
; keywords, so a quest device must not even be queued).
Bool Function IsExempt(Armor akInventory, Armor akRendered)
    if !akInventory || !akRendered
        Debug.Trace("GooBelt: blocking exempt, a form is None")
        return True
    endif
    if akInventory.HasKeyword(GooBeltDeviceKeyword) || akRendered.HasKeyword(GooBeltDeviceKeyword)
        Debug.Trace("GooBelt: blocking exempt " + akInventory + ", one of ours")
        return True
    endif
    if akInventory.HasKeyword(libs.zad_QuestItem) || akRendered.HasKeyword(libs.zad_QuestItem) \
        || akInventory.HasKeyword(libs.zad_BlockGeneric) || akRendered.HasKeyword(libs.zad_BlockGeneric)
        Debug.Trace("GooBelt: blocking exempt " + akInventory + ", quest or generic-blocked device")
        return True
    endif
    Formlist loc_questKeywords = UDCDmain.UD_QuestKeywords
    Int loc_index = 0
    while loc_questKeywords && loc_index < loc_questKeywords.GetSize()
        Keyword loc_keyword = loc_questKeywords.GetAt(loc_index) as Keyword
        if loc_keyword && (akInventory.HasKeyword(loc_keyword) || akRendered.HasKeyword(loc_keyword))
            Debug.Trace("GooBelt: blocking exempt " + akInventory + ", UD quest keyword " + loc_keyword)
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction

Function ClearBlockQueue()
    StorageUtil.FormListClear(self, BlockQueueKey)
    StorageUtil.FormListClear(self, BlockQueueRenderedKey)
    StorageUtil.IntListClear(self, BlockQueueDDKey)
    StorageUtil.FormListClear(self, BlockQueueActorKey)
EndFunction

; True when the entry was queued. Never queues an inventory form that is already queued or being removed on the same
; wearer (the same device can be on two actors at once).
Bool Function EnqueueBlock(Actor akWearer, Armor akInventory, Armor akRendered, Bool abFromDD)
    Bool loc_duplicate = akInventory == _activeBlock && akWearer == _activeWearer
    Int loc_queued = StorageUtil.FormListCount(self, BlockQueueKey)
    Int loc_index = 0
    while !loc_duplicate && loc_index < loc_queued
        loc_duplicate = StorageUtil.FormListGet(self, BlockQueueKey, loc_index) == akInventory \
            && StorageUtil.FormListGet(self, BlockQueueActorKey, loc_index) == akWearer
        loc_index += 1
    endwhile
    if loc_duplicate
        Debug.Trace("GooBelt: blocking already has " + akInventory + " on " + akWearer + "; not queued again")
        return False
    endif
    if loc_queued >= MaxBlockQueued
        Debug.Trace("GooBelt: blocking queue full; dropped " + akInventory)
        return False
    endif
    ; Duplicates allowed in all four lists so they stay index-aligned.
    StorageUtil.FormListAdd(self, BlockQueueKey, akInventory, True)
    StorageUtil.FormListAdd(self, BlockQueueRenderedKey, akRendered, True)
    StorageUtil.IntListAdd(self, BlockQueueDDKey, abFromDD as Int, True)
    StorageUtil.FormListAdd(self, BlockQueueActorKey, akWearer, True)
    Debug.Trace("GooBelt: Soul-Goo blocks " + akInventory + " on " + akWearer + " (from DD event " + abFromDD \
        + "); queued")
    return True
EndFunction

; Serial: concurrent callers only drain the queue that the running loop is already draining.
Function ProcessBlocks()
    if _blocking
        return
    endif

    _blocking = True
    while True
        while StorageUtil.FormListCount(self, BlockQueueKey) > 0
            Armor loc_inventory = StorageUtil.FormListShift(self, BlockQueueKey) as Armor
            Armor loc_rendered = StorageUtil.FormListShift(self, BlockQueueRenderedKey) as Armor
            Bool loc_fromDD = StorageUtil.IntListShift(self, BlockQueueDDKey) == 1
            Actor loc_wearer = StorageUtil.FormListShift(self, BlockQueueActorKey) as Actor
            _activeBlock = loc_inventory
            _activeWearer = loc_wearer
            if loc_wearer
                BlockOne(loc_wearer, loc_inventory, loc_rendered, loc_fromDD)
            endif
            _activeBlock = None
            _activeWearer = None
        endwhile
        ; One UD slot cleanup per wearer for the whole drained queue rather than one per removed device.
        CleanUpBlockedWearers()
        _blocking = False
        ; An entry queued after the last check was left to this loop, so look again before leaving.
        if StorageUtil.FormListCount(self, BlockQueueKey) == 0
            return
        endif
        _blocking = True
    endwhile
EndFunction

; Runs the UD slot cleanup for each wearer RemoveBlocked recorded, then forgets them.
Function CleanUpBlockedWearers()
    while StorageUtil.FormListCount(self, BlockCleanupActorKey) > 0
        Actor loc_wearer = StorageUtil.FormListShift(self, BlockCleanupActorKey) as Actor
        if loc_wearer
            CleanUpUdSlot(loc_wearer)
        endif
    endwhile
EndFunction

; Safety net for stale UD slot entries left by a removal; an NPC outside UD's slots has none.
Function CleanUpUdSlot(Actor akWearer)
    UD_CustomDevice_NPCSlot loc_slot = UDCDmain.getNPCSlot(akWearer)
    if loc_slot
        loc_slot.removeUnusedDevices(True)
    endif
EndFunction

Function BlockOne(Actor akWearer, Armor akInventory, Armor akRendered, Bool abFromDD)
    UD_CustomDevice_RenderScript loc_device = None
    if abFromDD
        ; UD may not know the device yet. If it does, it is removed as a UD device (UD's own event for it is not queued
        ; again).
        Float loc_waited = 0.0
        loc_device = GooBelt_Utils.FindUdDevice(akWearer, UDCDmain, akInventory, akRendered)
        while !loc_device && loc_waited < BlockUdLookupSeconds
            Utility.Wait(BlockPollSeconds)
            loc_waited += BlockPollSeconds
            loc_device = GooBelt_Utils.FindUdDevice(akWearer, UDCDmain, akInventory, akRendered)
        endwhile
    endif
    ; UD's InitPostPost may still be running.
    Utility.Wait(BlockSettleSeconds)

    if akWearer.GetItemCount(akRendered) == 0
        Debug.Trace("GooBelt: blocking skipped " + akInventory + ", no longer worn")
        return
    endif
    ; The Soul-Goo piece may have been taken off meanwhile, and the exemptions are checked again before any removal.
    if !IsBlockedBySoulGoo(akWearer, akRendered) || IsExempt(akInventory, akRendered)
        Debug.Trace("GooBelt: blocking skipped " + akInventory + ", no longer blocked or exempt")
        return
    endif
    if IsDeliberatePlayerEquip(akWearer, akInventory)
        return
    endif

    RemoveBlocked(akWearer, akInventory, akRendered, abFromDD, loc_device, False)
EndFunction

; Removes one worn device the Soul-Goo keeps off the wearer, through the same path for every caller (BlockOne and
; PushOffDevice): the exemptions and any "still blocked" check are the caller's. True when the rendered device is gone.
; The UD slot cleanup runs now with abCleanUp, otherwise the wearer is recorded for ProcessBlocks to clean up once the
; queue is drained.
Bool Function RemoveBlocked(Actor akWearer, Armor akInventory, Armor akRendered, Bool abFromDD, \
    UD_CustomDevice_RenderScript akDevice, Bool abCleanUp)
    UD_CustomDevice_RenderScript loc_device = akDevice
    if !loc_device
        loc_device = GooBelt_Utils.FindUdDevice(akWearer, UDCDmain, akInventory, akRendered)
    endif
    ; A pushed-off device stays in the wearer's inventory unless it is destroy-on-remove. UD's unlockRestrain applies
    ; that rule itself (DestroyOnRemove property or DOR modifier). DD's libs.UnlockDevice does not: only
    ; zadEquipScript.RemoveDevice reads the property (zadEquipScript.psc:525), so it is read here the way UD does.
    if loc_device
        Debug.Trace("GooBelt: Soul-Goo removing UD device " + akInventory)
        loc_device.unlockRestrain(False)
    elseif abFromDD
        Keyword loc_keyword = libs.GetDeviceKeyword(akInventory)
        Bool loc_destroy = zadNativeFunctions.GetPropertyBool(akInventory, "DestroyOnRemove")
        Debug.Trace("GooBelt: Soul-Goo removing DD device " + akInventory + " keyword " + loc_keyword + " destroy=" \
            + loc_destroy)
        libs.UnlockDevice(akWearer, akInventory, akRendered, loc_keyword, loc_destroy)
    else
        Debug.Trace("GooBelt: blocking found no UD device for " + akInventory + " and no DD marker; not removed")
        return False
    endif

    Float loc_removeWaited = 0.0
    while akWearer.GetItemCount(akRendered) > 0 && loc_removeWaited < BlockRemoveTimeoutSeconds
        Utility.Wait(BlockPollSeconds)
        loc_removeWaited += BlockPollSeconds
    endwhile
    Bool loc_removed = akWearer.GetItemCount(akRendered) == 0
    if loc_removed
        if akWearer.GetItemCount(akInventory) == 0
            Debug.Trace("GooBelt: Soul-Goo removed " + akInventory + "; it was destroyed")
        else
            Debug.Trace("GooBelt: Soul-Goo removed " + akInventory + "; it was kept")
        endif
        if akWearer == Game.GetPlayer()
            Debug.Notification("The Soul-Goo pushes the " + akInventory.GetName() + " off.")
        elseif akWearer.Is3DLoaded()
            Debug.Notification("The Soul-Goo pushes the " + akInventory.GetName() + " off " + akWearer.GetDisplayName() \
                + ".")
        endif
    else
        Debug.Trace("GooBelt: Soul-Goo could not remove " + akInventory)
    endif

    ; Safety net for stale UD slot entries left by the removal (see CleanUpUdSlot).
    if abCleanUp
        CleanUpUdSlot(akWearer)
    else
        StorageUtil.FormListAdd(self, BlockCleanupActorKey, akWearer, False)
    endif
    return loc_removed
EndFunction

; Results of PushOffDevice.
Int Property PushOffDone = 0 AutoReadOnly
Int Property PushOffExempt = 1 AutoReadOnly
Int Property PushOffFailed = 2 AutoReadOnly

; Pushes a worn device that is not one of ours off the player on another quest's behalf (the bondage monitor's re-bind),
; with BlockOne's removal: destroy-on-remove devices are destroyed, others stay in the inventory. Exempt devices (quest
; and generic-blocked ones) are never removed. May block for several seconds.
Int Function PushOffDevice(Armor akInventory)
    Armor loc_rendered = None
    if akInventory
        loc_rendered = zadNativeFunctions.GetRenderDevice(akInventory)
    endif
    if !libs || !UDCDmain || IsExempt(akInventory, loc_rendered)
        return PushOffExempt
    endif
    ; Whether UD knows the device decides the removal path, as in BlockOne; DD's own path covers the rest.
    if RemoveBlocked(Game.GetPlayer(), akInventory, loc_rendered, True, None, True)
        return PushOffDone
    endif
    return PushOffFailed
EndFunction
