Scriptname GooBelt_SoulGooMonitorScript extends Quest
{Soul-Goo monitor (docs/spec/devices/soul-goo.md "Soul-Goo set"). Covered devices: while a Soul-Goo piece, Warded
 belt/bra or the Goo Evolution belt covers a plug or piercing that is not ours, that device's locks are made
 inaccessible and it cannot be struggled or cut; the original values are restored when the cover is removed. Blocking:
 a device in a category a worn Soul-Goo piece blocks (heavy bondage for the catsuit; harnesses are refused by keyword,
 since the catsuit carries the harness keyword, and corsets through UD's harness check; mittens, hobbles and shackles,
 gags and blindfolds) that locks onto the player is removed again, unless it is ours or a quest device.}

zadLibs Property libs Auto
UDCustomDeviceMain Property UDCDmain Auto
; On every rendered and inventory record of ours, so our own devices are never covered.
Keyword Property GooBeltDeviceKeyword Auto
Armor Property WardedBeltRendered Auto
Armor Property WardedBraRendered Auto
Armor Property EvolvingBeltRendered Auto
; Every rendered Soul-Goo piece of a type: the Black piece and the armoured Heavy/Light ones. A piece of the list is
; "worn" while the player holds it (rendered devices are in the inventory exactly while locked).
FormList Property SoulGooCatsuitList Auto
FormList Property SoulGooGlovesList Auto
FormList Property SoulGooBootsList Auto
FormList Property SoulGooHoodList Auto
; DEVIOUS INTERESTS COMPATIBILITY: the six armoured catsuit inventory records then the six rendered ones, whose
; ArmorCuirass keyword GooBelt_EquipScript
; removes around every equip while Devious Interests is installed (its naked-time handler, din_PlayerScript.psc:65-73,
; unequips body clothing and armour 0.5 s after an equip, and DD re-equips our quest item, which loops).
FormList Property ArmouredCatsuitList Auto
String Property DeviousInterestsPlugin = "DeviousInterests.esp" AutoReadOnly
String Property Po3Plugin = "po3_PapyrusExtender.dll" AutoReadOnly
; Real seconds after the last equip before ArmorCuirass is put back (Devious Interests checks it 0.5 s after an equip).
Float Property KeywordRestoreSeconds = 5.0 AutoReadOnly

; State is StorageUtil only (no script-level arrays: they cannot be created on an old save's instance).
; The suppressed rendered devices, as a form list on this quest. Per rendered device R, on R itself:
; the original accessibility of each lock, the original durability damage and the original cut chance.
String Property SuppressedKey = "GooBelt_CoverSuppressed" AutoReadOnly
String Property AccessKey = "GooBelt_CoverAccess" AutoReadOnly
String Property DurabilityKey = "GooBelt_CoverDurability" AutoReadOnly
String Property CutKey = "GooBelt_CoverCut" AutoReadOnly
; Real seconds UD gets to finish registering a freshly locked device before it is swept.
Float Property LockedSettleSeconds = 0.5 AutoReadOnly

; Soul-Goo blocking queue: three parallel StorageUtil lists on this quest (inventory form, rendered form, and 1 when
; the entry came from DD's DDI_DeviceEquipped rather than UD's event). Stale entries after a load are dropped in Setup.
String Property BlockQueueKey = "GooBelt_SoulGooBlockQueue" AutoReadOnly
String Property BlockQueueRenderedKey = "GooBelt_SoulGooBlockQueueRendered" AutoReadOnly
String Property BlockQueueDDKey = "GooBelt_SoulGooBlockQueueDD" AutoReadOnly
Int Property MaxBlockQueued = 8 AutoReadOnly
; Real seconds. UD's InitPostPost may still be running for a freshly locked device; a DD-only event can precede UD's
; registration of the same device, so it waits for UD to know it.
Float Property BlockSettleSeconds = 1.0 AutoReadOnly
Float Property BlockUdLookupSeconds = 3.0 AutoReadOnly
Float Property BlockRemoveTimeoutSeconds = 5.0 AutoReadOnly
Float Property BlockPollSeconds = 0.25 AutoReadOnly

Bool _busy = False
Bool _dirty = False
Bool _blocking = False
; Devious Interests compatibility: whether DeviousInterests.esp is loaded, looked up once per game load (Setup).
Bool _diChecked = False
Bool _diInstalled = False
; Which covers the player wears, read once per sweep (one GetItemCount each) rather than once per keyword per device.
Bool _hasWardedBelt = False
Bool _hasEvolvingBelt = False
Bool _hasWardedBra = False
Bool _hasCatsuit = False
; The inventory form being removed now, so a second event for it is not queued again.
Armor _activeBlock = None

; Properties added after a save was made are not filled on that save's existing script instance, so this
; resolves them itself.
Function EnsureForms()
    if !GooBeltDeviceKeyword
        GooBeltDeviceKeyword = GooBelt_Utils.DeviceKeyword()
        Debug.Trace("GooBelt: healed GooBeltDeviceKeyword=" + GooBeltDeviceKeyword)
    endif
    if !WardedBeltRendered
        WardedBeltRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.WardedBeltRenderedId())
        Debug.Trace("GooBelt: healed WardedBeltRendered=" + WardedBeltRendered)
    endif
    if !WardedBraRendered
        WardedBraRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.WardedBraRenderedId())
        Debug.Trace("GooBelt: healed WardedBraRendered=" + WardedBraRendered)
    endif
    if !EvolvingBeltRendered
        EvolvingBeltRendered = GooBelt_Utils.GooBeltArmor(GooBelt_FormIds.EvolvingBeltRenderedId())
        Debug.Trace("GooBelt: healed EvolvingBeltRendered=" + EvolvingBeltRendered)
    endif
    if !SoulGooCatsuitList
        SoulGooCatsuitList = GooBelt_Utils.GooBeltFormList(GooBelt_FormIds.SoulGooCatsuitListId())
        Debug.Trace("GooBelt: healed SoulGooCatsuitList=" + SoulGooCatsuitList)
    endif
    if !SoulGooGlovesList
        SoulGooGlovesList = GooBelt_Utils.GooBeltFormList(GooBelt_FormIds.SoulGooGlovesListId())
    endif
    if !SoulGooBootsList
        SoulGooBootsList = GooBelt_Utils.GooBeltFormList(GooBelt_FormIds.SoulGooBootsListId())
    endif
    if !SoulGooHoodList
        SoulGooHoodList = GooBelt_Utils.GooBeltFormList(GooBelt_FormIds.SoulGooHoodListId())
    endif
    if !ArmouredCatsuitList
        ArmouredCatsuitList = GooBelt_Utils.GooBeltFormList(GooBelt_FormIds.SoulGooArmouredCatsuitListId())
        Debug.Trace("GooBelt: healed ArmouredCatsuitList=" + ArmouredCatsuitList)
    endif
    if !libs
        libs = GooBelt_Utils.DdLibs()
        Debug.Trace("GooBelt: healed libs=" + libs)
    endif
    if !UDCDmain
        UDCDmain = GooBelt_Utils.UdMain()
        Debug.Trace("GooBelt: healed UDCDmain=" + UDCDmain)
    endif
EndFunction

; Runs at startup and on every game load (from the alias).
Function Setup()
    ; A sweep thread lost to the load would leave these set and disable the monitor.
    _busy = False
    _dirty = False
    _blocking = False
    _activeBlock = None
    ClearBlockQueue()
    EnsureForms()
    ; Devious Interests compatibility: PO3 form edits last for the session, so a reload in the same session could keep
    ; ArmorCuirass hidden. A no-op when it is present, so it runs without Devious Interests too.
    _diChecked = False
    RestoreCuirassKeyword()
    RegisterForModEvent("DDI_DeviceEquipped", "OnDDDeviceEquipped")
    RegisterForModEvent("UDEvent_DeviceLocked", "OnUDDeviceLocked")
    RegisterForModEvent("UDEvent_DeviceUnlocked", "OnUDDeviceUnlocked")
    Sweep()
EndFunction

; Devious Interests compatibility: True when DeviousInterests.esp is loaded. Looked up once per game load; without it
; GooBelt_EquipScript never hides ArmorCuirass.
Bool Function DeviousInterestsInstalled()
    if !_diChecked
        _diInstalled = Game.GetModByName(DeviousInterestsPlugin) != 255
        _diChecked = True
        if !_diInstalled
            Debug.Trace("GooBelt: Devious Interests not detected; ArmorCuirass stays on the armoured catsuits")
        endif
    endif
    return _diInstalled
EndFunction

; Devious Interests compatibility: called by GooBelt_EquipScript after it hides ArmorCuirass; a later call moves the
; restore back, so the keyword returns only
; KeywordRestoreSeconds after the last equip.
Function ScheduleKeywordRestore()
    RegisterForSingleUpdate(KeywordRestoreSeconds)
EndFunction

Event OnUpdate()
    RestoreCuirassKeyword()
EndEvent

; Devious Interests compatibility: puts ArmorCuirass back on every armoured catsuit record (inventory and rendered) that
; lost it.
; Idempotent, and a no-op when nothing was hidden.
Function RestoreCuirassKeyword()
    EnsureForms()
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
    if akActor != Game.GetPlayer()
        return
    endif
    Armor loc_rendered = akRendered as Armor
    if !loc_rendered
        return
    endif
    EnsureForms()
    if !libs || !UDCDmain
        return
    endif

    ; Covers are ours too, so they are told apart first: a cover being locked changes what is covered.
    Bool loc_isCover = IsSuppressionCover(loc_rendered)
    Bool loc_ours = loc_isCover || loc_rendered.HasKeyword(GooBeltDeviceKeyword)
    Bool loc_sweep = loc_isCover
    Bool loc_block = False
    if !loc_ours
        if StorageUtil.FormListFind(self, SuppressedKey, loc_rendered) >= 0
            ; A fresh device instance replaced the old one (for example a put-back re-lock), so the saved originals are
            ; stale.
            Debug.Trace("GooBelt: cover forgetting stale state of re-locked " + loc_rendered)
            Forget(loc_rendered)
        endif
        loc_sweep = GooBelt_Utils.HasAnyKeyword(loc_rendered, GooBelt_Utils.BlockableKeywords(libs))
        ; Queued before the settle wait, which belongs to the sweep; the processor does its own waiting.
        Armor loc_inventory = akInventory as Armor
        if loc_inventory && IsBlockedBySoulGoo(loc_rendered) && !IsExempt(loc_inventory, loc_rendered)
            loc_block = EnqueueBlock(loc_inventory, loc_rendered, False)
        endif
    endif
    if loc_sweep
        Utility.Wait(LockedSettleSeconds)
        Sweep()
    endif
    if loc_block
        ProcessBlocks()
    endif
EndEvent

; DD's own event, for devices UD does not manage. It also fires for UD devices, before UD registers them, so the
; processor checks whether UD knows the device. Push order: inventory device, device keyword, actor (zadLibs.psc
; 1393-1395).
Event OnDDDeviceEquipped(Form akInventory, Form akKeyword, Form akActor)
    if akActor != Game.GetPlayer()
        return
    endif
    Armor loc_inventory = akInventory as Armor
    if !loc_inventory
        return
    endif
    EnsureForms()
    if !libs || !UDCDmain || loc_inventory.HasKeyword(GooBeltDeviceKeyword)
        return
    endif
    Armor loc_rendered = zadNativeFunctions.GetRenderDevice(loc_inventory)
    if loc_rendered && !loc_rendered.HasKeyword(GooBeltDeviceKeyword) && IsBlockedBySoulGoo(loc_rendered) \
        && !IsExempt(loc_inventory, loc_rendered)
        if EnqueueBlock(loc_inventory, loc_rendered, True)
            ProcessBlocks()
        endif
    endif
EndEvent

Event OnUDDeviceUnlocked(String asSource, Form akActor, Form akInventory, Form akRendered)
    if akActor != Game.GetPlayer()
        return
    endif
    Armor loc_rendered = akRendered as Armor
    if !loc_rendered
        return
    endif
    EnsureForms()
    if IsSuppressionCover(loc_rendered)
        ; Removing a cover restores what it covered.
        Sweep()
    elseif StorageUtil.FormListFind(self, SuppressedKey, loc_rendered) >= 0
        ; A covered device that is gone is forgotten, never restored.
        Debug.Trace("GooBelt: cover forgetting removed device " + loc_rendered)
        Forget(loc_rendered)
    endif
EndEvent

; SUPPRESSION COVERS: the lock-suppression list. The members are the Warded belt and bra, the Goo Evolution belt and
; any Soul-Goo catsuit. GooBelt_WardedMonitorScript has a separate put-back cover list (PutBackCoverAt) that differs on
; purpose: it also holds the Goo-Steel belt and bra and the Soul-Goo belt. See docs/spec/devices/soul-goo.md "Covered
; devices" and docs/spec/devices/warded.md "Covered devices are put back".
; True for one of the suppression covers.
Bool Function IsSuppressionCover(Armor akRendered)
    return akRendered == WardedBeltRendered || akRendered == EvolvingBeltRendered || akRendered == WardedBraRendered \
        || (SoulGooCatsuitList && SoulGooCatsuitList.HasForm(akRendered))
EndFunction

; True when a worn cover blocks the keyword, from the state SweepOnce read. A fixed list per cover rather than
; HasKeyword, because the Warded monitor strips the keyword from a cover with PO3 for the duration of a put-back
; re-lock.
Bool Function SuppressionCoverBlocks(Keyword akKeyword)
    if _hasCatsuit
        return True
    endif
    if akKeyword == libs.zad_DeviousPiercingsNipple
        return _hasWardedBra
    endif
    return _hasWardedBelt || _hasEvolvingBelt
EndFunction

; Callers have already excluded our own devices.
Bool Function IsSuppressionCovered(Armor akRendered, Keyword[] akKeywords)
    if !(_hasWardedBelt || _hasEvolvingBelt || _hasWardedBra || _hasCatsuit)
        return False
    endif
    Int loc_index = 0
    while loc_index < akKeywords.Length
        if SuppressionCoverBlocks(akKeywords[loc_index]) && akRendered.HasKeyword(akKeywords[loc_index])
            return True
        endif
        loc_index += 1
    endwhile
    return False
EndFunction

; Idempotent. Concurrent events only ask the running loop to go round again.
Function Sweep()
    _dirty = True
    if _busy
        return
    endif

    _busy = True
    while True
        while _dirty
            _dirty = False
            SweepOnce()
        endwhile
        _busy = False
        ; A caller that arrived after the last check saw _busy and returned, so look again before leaving.
        if !_dirty
            return
        endif
        _busy = True
    endwhile
EndFunction

Function SweepOnce()
    EnsureForms()
    if !libs || !UDCDmain
        Debug.Trace("GooBelt: cover sweep skipped; libs=" + libs + " UDCDmain=" + UDCDmain)
        return
    endif

    Actor loc_player = Game.GetPlayer()
    _hasWardedBelt = WardedBeltRendered && loc_player.GetItemCount(WardedBeltRendered) > 0
    _hasEvolvingBelt = EvolvingBeltRendered && loc_player.GetItemCount(EvolvingBeltRendered) > 0
    _hasWardedBra = WardedBraRendered && loc_player.GetItemCount(WardedBraRendered) > 0
    _hasCatsuit = WearsAny(SoulGooCatsuitList)
    Keyword[] loc_keywords = GooBelt_Utils.BlockableKeywords(libs)
    UD_CustomDevice_NPCSlot loc_slot = UDCDmain.getNPCSlot(loc_player)
    if loc_slot
        UD_CustomDevice_RenderScript[] loc_devices = loc_slot.UD_equipedCustomDevices
        Int loc_index = 0
        while loc_devices && loc_index < loc_devices.Length && loc_devices[loc_index]
            SweepDevice(loc_devices[loc_index], loc_keywords)
            loc_index += 1
        endwhile
    endif

    ; Devices the player no longer holds are gone; their saved values are never restored.
    Int loc_listed = StorageUtil.FormListCount(self, SuppressedKey)
    while loc_listed > 0
        loc_listed -= 1
        Armor loc_gone = StorageUtil.FormListGet(self, SuppressedKey, loc_listed) as Armor
        if !loc_gone || loc_player.GetItemCount(loc_gone) == 0
            Debug.Trace("GooBelt: cover forgetting removed device " + loc_gone)
            if loc_gone
                Forget(loc_gone)
            else
                StorageUtil.FormListRemoveAt(self, SuppressedKey, loc_listed)
            endif
        endif
    endwhile
EndFunction

Function SweepDevice(UD_CustomDevice_RenderScript akDevice, Keyword[] akKeywords)
    Armor loc_rendered = akDevice.deviceRendered
    if !loc_rendered
        return
    endif
    ; Our own devices are never covered; skipped before any other keyword check.
    if loc_rendered.HasKeyword(GooBeltDeviceKeyword)
        return
    endif
    Bool loc_covered = IsSuppressionCovered(loc_rendered, akKeywords)
    Bool loc_listed = StorageUtil.FormListFind(self, SuppressedKey, loc_rendered) >= 0

    if loc_covered && !loc_listed
        StorageUtil.IntListClear(loc_rendered, AccessKey)
        Int loc_locks = akDevice.GetLockNumber()
        Int loc_lock = 0
        while loc_lock < loc_locks
            StorageUtil.IntListAdd(loc_rendered, AccessKey, akDevice.GetNthLockAccessibility(loc_lock), True)
            loc_lock += 1
        endwhile
        StorageUtil.SetFloatValue(loc_rendered, DurabilityKey, akDevice.UD_durability_damage_base)
        StorageUtil.SetFloatValue(loc_rendered, CutKey, akDevice.UD_CutChance)
        StorageUtil.FormListAdd(self, SuppressedKey, loc_rendered, False)
        Debug.Trace("GooBelt: cover suppressing " + loc_rendered + ", " + loc_locks + " lock(s)")
        ApplyCover(akDevice, loc_locks)
    elseif loc_covered
        ApplyCover(akDevice, akDevice.GetLockNumber())
    elseif loc_listed
        Int loc_saved = StorageUtil.IntListCount(loc_rendered, AccessKey)
        Int loc_locks = akDevice.GetLockNumber()
        Int loc_lock = 0
        while loc_lock < loc_saved && loc_lock < loc_locks
            ; A delta from the current value (0 after the suppression clamp), so a lock another mod changed is still
            ; restored exactly.
            akDevice.UpdateLockAccessibility(loc_lock, StorageUtil.IntListGet(loc_rendered, AccessKey, loc_lock) \
                - akDevice.GetNthLockAccessibility(loc_lock))
            loc_lock += 1
        endwhile
        akDevice.UD_durability_damage_base = StorageUtil.GetFloatValue(loc_rendered, DurabilityKey, \
            akDevice.UD_durability_damage_base)
        akDevice.UD_CutChance = StorageUtil.GetFloatValue(loc_rendered, CutKey, akDevice.UD_CutChance)
        Debug.Trace("GooBelt: cover restored " + loc_rendered)
        Forget(loc_rendered)
    endif
EndFunction

Function ApplyCover(UD_CustomDevice_RenderScript akDevice, Int aiLocks)
    Int loc_lock = 0
    while loc_lock < aiLocks
        ; Already inaccessible locks are skipped so a sweep does not take UD's lock mutex for nothing.
        if akDevice.GetNthLockAccessibility(loc_lock) != 0
            akDevice.UpdateLockAccessibility(loc_lock, -100)
        endif
        loc_lock += 1
    endwhile
    akDevice.UD_durability_damage_base = 0.0
    akDevice.UD_CutChance = 0.0
EndFunction

; Clears the saved originals and the list entry without touching the device.
Function Forget(Armor akRendered)
    StorageUtil.IntListClear(akRendered, AccessKey)
    StorageUtil.UnsetFloatValue(akRendered, DurabilityKey)
    StorageUtil.UnsetFloatValue(akRendered, CutKey)
    StorageUtil.FormListRemove(self, SuppressedKey, akRendered, True)
EndFunction

; ---- Blocking (docs/spec/devices/soul-goo.md "Monitor") ----

; True when the player wears any rendered piece of the list. A loop over the entries, not GetItemCount on the list
; itself.
Bool Function WearsAny(FormList akPieces)
    if !akPieces
        return False
    endif
    Actor loc_player = Game.GetPlayer()
    Int loc_index = akPieces.GetSize()
    while loc_index > 0
        loc_index -= 1
        Form loc_piece = akPieces.GetAt(loc_index)
        if loc_piece && loc_player.GetItemCount(loc_piece) > 0
            return True
        endif
    endwhile
    return False
EndFunction

; True when a worn Soul-Goo piece blocks this rendered device's category.
Bool Function IsBlockedBySoulGoo(Armor akRendered)
    if !akRendered || !libs || akRendered.HasKeyword(GooBeltDeviceKeyword)
        return False
    endif

    if WearsAny(SoulGooCatsuitList)
        ; Harnesses and corsets are not listed: the catsuit carries the harness keyword, so UD refuses a harness as a
        ; worn device of the same type and a corset through its harness check (and GooBelt_EquipScript.OnEquippedFilter
        ; guards slot 58 the other way round).
        Keyword[] loc_catsuit = new Keyword[5]
        loc_catsuit[0] = libs.zad_DeviousHeavyBondage
        loc_catsuit[1] = libs.zad_DeviousStraitJacket
        loc_catsuit[2] = libs.zad_DeviousYoke
        loc_catsuit[3] = libs.zad_DeviousElbowTie
        loc_catsuit[4] = libs.zad_DeviousPetSuit
        if GooBelt_Utils.HasAnyKeyword(akRendered, loc_catsuit)
            return True
        endif
    endif
    if WearsAny(SoulGooGlovesList) && akRendered.HasKeyword(libs.zad_DeviousBondageMittens)
        return True
    endif
    if WearsAny(SoulGooBootsList)
        Keyword[] loc_boots = new Keyword[3]
        loc_boots[0] = libs.zad_DeviousHobbleSkirt
        loc_boots[1] = libs.zad_DeviousHobbleSkirtRelaxed
        loc_boots[2] = libs.zad_DeviousAnkleShackles
        if GooBelt_Utils.HasAnyKeyword(akRendered, loc_boots)
            return True
        endif
    endif
    if WearsAny(SoulGooHoodList)
        Keyword[] loc_hood = new Keyword[2]
        loc_hood[0] = libs.zad_DeviousGag
        loc_hood[1] = libs.zad_DeviousBlindfold
        if GooBelt_Utils.HasAnyKeyword(akRendered, loc_hood)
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
EndFunction

; True when the entry was queued. Never queues an inventory form that is already queued or being removed.
Bool Function EnqueueBlock(Armor akInventory, Armor akRendered, Bool abFromDD)
    if akInventory == _activeBlock || StorageUtil.FormListFind(self, BlockQueueKey, akInventory) >= 0
        Debug.Trace("GooBelt: blocking already has " + akInventory + "; not queued again")
        return False
    endif
    if StorageUtil.FormListCount(self, BlockQueueKey) >= MaxBlockQueued
        Debug.Trace("GooBelt: blocking queue full; dropped " + akInventory)
        return False
    endif
    ; Duplicates allowed in all three lists so they stay index-aligned.
    StorageUtil.FormListAdd(self, BlockQueueKey, akInventory, True)
    StorageUtil.FormListAdd(self, BlockQueueRenderedKey, akRendered, True)
    StorageUtil.IntListAdd(self, BlockQueueDDKey, abFromDD as Int, True)
    Debug.Trace("GooBelt: Soul-Goo blocks " + akInventory + " (from DD event " + abFromDD + "); queued")
    return True
EndFunction

; Serial, like Sweep: concurrent callers only drain the queue that the running loop is already draining.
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
            _activeBlock = loc_inventory
            BlockOne(loc_inventory, loc_rendered, loc_fromDD)
            _activeBlock = None
        endwhile
        _blocking = False
        ; An entry queued after the last check was left to this loop, so look again before leaving.
        if StorageUtil.FormListCount(self, BlockQueueKey) == 0
            return
        endif
        _blocking = True
    endwhile
EndFunction

Function BlockOne(Armor akInventory, Armor akRendered, Bool abFromDD)
    Actor loc_player = Game.GetPlayer()
    UD_CustomDevice_RenderScript loc_device = None
    if abFromDD
        ; UD may not know the device yet. If it does, it is removed as a UD device (UD's own event for it is
        ; not queued again).
        Float loc_waited = 0.0
        loc_device = UDCDmain.getDeviceByInventory(loc_player, akInventory)
        while !loc_device && loc_waited < BlockUdLookupSeconds
            Utility.Wait(BlockPollSeconds)
            loc_waited += BlockPollSeconds
            loc_device = UDCDmain.getDeviceByInventory(loc_player, akInventory)
        endwhile
    endif
    ; UD's InitPostPost may still be running.
    Utility.Wait(BlockSettleSeconds)

    if loc_player.GetItemCount(akRendered) == 0
        Debug.Trace("GooBelt: blocking skipped " + akInventory + ", no longer worn")
        return
    endif
    ; The Soul-Goo piece may have been taken off meanwhile, and the exemptions are checked again before any removal.
    if !IsBlockedBySoulGoo(akRendered) || IsExempt(akInventory, akRendered)
        Debug.Trace("GooBelt: blocking skipped " + akInventory + ", no longer blocked or exempt")
        return
    endif

    RemoveBlocked(akInventory, akRendered, abFromDD, loc_device)
EndFunction

; Removes one worn device the Soul-Goo keeps off the player, through the same path for every caller (BlockOne and
; PushOffDevice): the exemptions and any "still blocked" check are the caller's. True when the rendered device is gone.
Bool Function RemoveBlocked(Armor akInventory, Armor akRendered, Bool abFromDD, UD_CustomDevice_RenderScript akDevice)
    Actor loc_player = Game.GetPlayer()
    UD_CustomDevice_RenderScript loc_device = akDevice
    if !loc_device
        loc_device = UDCDmain.getDeviceByInventory(loc_player, akInventory)
    endif
    ; A pushed-off device stays in the player's inventory unless it is destroy-on-remove. UD's unlockRestrain applies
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
        libs.UnlockDevice(loc_player, akInventory, akRendered, loc_keyword, loc_destroy)
    else
        Debug.Trace("GooBelt: blocking found no UD device for " + akInventory + " and no DD marker; not removed")
        return False
    endif

    Float loc_removeWaited = 0.0
    while loc_player.GetItemCount(akRendered) > 0 && loc_removeWaited < BlockRemoveTimeoutSeconds
        Utility.Wait(BlockPollSeconds)
        loc_removeWaited += BlockPollSeconds
    endwhile
    Bool loc_removed = loc_player.GetItemCount(akRendered) == 0
    if loc_removed
        if loc_player.GetItemCount(akInventory) == 0
            Debug.Trace("GooBelt: Soul-Goo removed " + akInventory + "; it was destroyed")
        else
            Debug.Trace("GooBelt: Soul-Goo removed " + akInventory + "; it was kept")
        endif
        Debug.Notification("The Soul-Goo pushes the " + akInventory.GetName() + " off.")
    else
        Debug.Trace("GooBelt: Soul-Goo could not remove " + akInventory)
    endif

    ; Safety net for stale UD slot entries left by the removal.
    UD_CustomDevice_NPCSlot loc_slot = UDCDmain.getNPCSlot(loc_player)
    if loc_slot
        loc_slot.removeUnusedDevices(True)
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
    EnsureForms()
    Armor loc_rendered = None
    if akInventory
        loc_rendered = zadNativeFunctions.GetRenderDevice(akInventory)
    endif
    if !libs || !UDCDmain || IsExempt(akInventory, loc_rendered)
        return PushOffExempt
    endif
    ; Whether UD knows the device decides the removal path, as in BlockOne; DD's own path covers the rest.
    if RemoveBlocked(akInventory, loc_rendered, True, None)
        return PushOffDone
    endif
    return PushOffFailed
EndFunction
