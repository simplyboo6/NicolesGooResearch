# Soul-Goo set

Five Black items (the large ball gags of bondage mode are in [large ball gag](bondage-mode.md#soul-goo-large-ball-gag-bondage-mode-part-1)) built from Devious Devices NG's Black Ebonite devices, for any gender. Their rendered
records link DD's own ArmorAddons in `Devious Devices - Expansion.esm` (a master), so meshes,
textures and footsteps are DD's, with no copies and no shipped files. The Black belt is crafted at the forge once The Pure Goo
Belt quest has unlocked its recipe; the Black catsuit, gloves, boots and hood have no recipe, quest or vendor and are
obtained only with `player.additem`. Six armored Heavy and Light sets in Black, Red and White follow this table ("Armored
sets"), and bondage mode's arm restraints come in Red and White to match the worn catsuit
([bondage mode, "Colors"](bondage-mode.md#colors)). Everything below that says "the catsuit", "the gloves", "the boots" or "the hood" applies to
the Black piece and to every armored piece of that type, unless it says otherwise.

| Item | DD source (inventory, `Devious Devices - Expansion.esm`) | Blocks by keyword | Blocks by monitor | Inventory / rendered EditorID |
| --- | --- | --- | --- | --- |
| **Black Soul-Goo Chastity Belt** | `zadNG_beltEboniteBlack_ID` `A2001E` | Same as the Goo-Steel belt: anal and vaginal plugs, vaginal piercings | none | `GooBelt_SoulGooBelt_Inventory` / `_Rendered` |
| **Red Soul-Goo Chastity Belt** | `zadNG_beltEboniteRed_ID` `A20026` (ARMA `A20024`) | As the Black belt | none | `GooBelt_SoulGooBeltRed_Inventory` / `_Rendered` |
| **White Soul-Goo Chastity Belt** | `zadNG_beltEboniteWhite_ID` `A20028` (ARMA `A20025`) | As the Black belt | none | `GooBelt_SoulGooBeltWhite_Inventory` / `_Rendered` |
| **Black Soul-Goo Catsuit** | `zadNG_CatsuitLatexBlack_ID` `A1001B` | suits, arm cuffs | heavy bondage (armbinders, yokes, elbow binders, straitjackets), chastity belts and bras, anal and vaginal plugs, vaginal and nipple piercings, harnesses, corsets | `GooBelt_SoulGooCatsuit_Inventory` / `_Rendered` |
| **Black Soul-Goo Gloves** | `zadx_catsuit_gloves_black_Inventory` `03D2C6` | gloves | bondage mittens | `GooBelt_SoulGooGloves_Inventory` / `_Rendered` |
| **Black Soul-Goo Ballet Boots** | `zadx_catsuit_balletboots_black_Inventory` `03D2D4` | boots, leg cuffs | hobble skirts, ankle shackles | `GooBelt_SoulGooBoots_Inventory` / `_Rendered` |
| **Black Soul-Goo Hood** | `zadx_hood_rubber_openeyesmouth_black_Inventory` `03D859` ("Black Ebonite Mask (Open)") | hoods, collars (its mask has a collar-like band) | gags, blindfolds | `GooBelt_SoulGooHood_Inventory` / `_Rendered` |

## Enchanting

Only the 24 armored Heavy and Light pieces (below) are enchantable by the player at an arcane enchanter. The
original Black Soul-Goo catsuit, gloves, ballet boots and hood are not: their inventory records carry
`MagicDisallowEnchanting` and no clothing keyword, like every other device. The armored inventory records
drop `MagicDisallowEnchanting` and carry the vanilla armor slot keyword, which the enchanter's worn-restriction lists
match. DD equips the inventory item as well as the rendered one while the device is locked, so the enchantment applies
while worn. The rendered records, the belt and every other device keep `MagicDisallowEnchanting`. The armored
inventory records carry no description, so the enchantment text is not replaced on the item card and in the
enchanter.

## Armored sets

Six armored sets, Heavy and Light in Black, Red and White, each a catsuit, gloves, ballet boots and hood (24
devices, 48 ARMO records). Every piece behaves like the Black Soul-Goo piece of its type (same device keywords,
slots, `GooBelt_SoulGooRenderScript`, Soul Lock and Soul Key, `ObeysWardedLockout`, blocking), and adds armor stats and an enchantable inventory item, which the Black pieces do
not have. The Black Soul-Goo pieces above have neither. The armored pieces are crafted at the forge ([Recipes](#recipes)).

- **Inventory record** (the one DD keeps equipped while locked, slotless): `HeavyArmor` or `LightArmor`, the armor rating
  of the vanilla class piece (Heavy: Daedric; Light: Dragonscale; read from Skyrim.esm and asserted by the
  verifier), so the item card shows the rating. The Light pieces also keep the vanilla Dragonscale weight (catsuit 10, gloves 3, boots 3, hood 4).
  The Heavy pieces weigh less than Daedric (since 0.3.170): catsuit 40, gloves 6, boots 6, hood 6 (the verifier asserts these
  weights on our records, and still asserts Skyrim.esm's Daedric numbers 50/6/10/15 as the rating source). The carried weight is the inventory
  record's weight. It carries `ArmorHeavy` `06BBD2`
  or `ArmorLight` `06BBD3` and the vanilla slot keyword (`ArmorCuirass` `06C0EC`, `ArmorGauntlets` `06C0EF`, `ArmorBoots`
  `06C0ED`, `ArmorHelmet` `06C0EE`) in place of `MagicDisallowEnchanting`, which is what makes it enchantable. No `Clothing*`
  keyword, no material keyword, no `EITM`, no description. The game ignores the armor rating of a slotless record (the item card shows the rating, the inventory armor total stays 0), so the rating here is for the card
  only and is never counted twice.
- **Rendered record** (slotted; the Black piece's record plus): the same `HeavyArmor`/`LightArmor` type, the same rating, and
  the class and slot keywords, so the game counts the rating and perks that check item or worn keywords (Juggernaut, Agile
  Defender, Well Fitted, Custom Fit) see it, and the material keyword of the matching stats: `ArmorMaterialDaedric`
  `06BBD4` on Heavy, `ArmorMaterialDragonscale` `06BBD6` on Light. Vanilla Matching Set needs four worn pieces with one such
  material keyword, so only the rendered record carries it (Matching Set counts worn apparel and the rendered
  record is the counted armor); it cannot be double-counted or affect enchanting. The Black originals and every other device
  have none. The inventory record has no material keyword (the keywords sit on the rendered record only, so Matching Set cannot count a piece twice). It keeps `MagicDisallowEnchanting` (the enchanter lists only the
  inventory record) and weighs 0, so the worn total equals the inventory record's weight (40/6/6/6 Heavy, vanilla Light; DD puts both records in the inventory). An item already owned in a save takes the new weight from the plugin record, since the weight is not stored in the save (reasoned, unverified; TESTPLAN SM11). Both
  records are playable (no NonPlayable flag), the rendered one nameless with the default race like DD's own. The inventory
  armor total rises with the pieces locked on, Heavy/Light Armor skill XP is gained when hit, and Well Fitted, Custom Fit,
  Juggernaut and Agile Defender raise the armor value (checked in game); Matching Set is accepted.
- No catsuit rendered record (Black, armored, spare and Nicole's) and none of Nicole's own device renders carries DD's `zad_NoHide` keyword (Integration `0x043F84`): DD NG's hider drops a non-hide-valid armor on a bound
  NPC when its naked-NPC setting is on, which made Nicole's whole outfit vanish under heavy bondage. With it absent, DD's default slot filters apply (a worn slot 32 armor hides slots 49, 51, 56 and 58; no other
  piece of ours is affected), so belts, bras and piercings worn under the catsuit are hidden according to DD's hider settings, for Nicole as for the player. Only the modelless Soul-Goo binding keeps `zad_NoHide`.
- The monitors recognize the pieces through four form lists (`GooBelt_SoulGooCatsuitsRendered`,
  `GooBelt_SoulGooGlovesRendered`, `GooBelt_SoulGooBootsRendered`, `GooBelt_SoulGooHoodsRendered`), each holding the Black rendered piece first, then the six armored ones, then the rendered piece of Nicole's Spare Soul-Goo set from The Pure Goo Suit (the player's quest-only copy of the Black piece). The catsuit list drives the catsuit blocking; no catsuit is a put-back cover.
- Red and white hoods have no Argonian, Khajiit or Orc armatures in DD, so those races get the default mesh.
- **Devious Interests compatibility.** Devious Interests' naked-time handler (`din_PlayerScript.psc:65-73`,
  `OnObjectEquipped`) waits 0.5 s after an equip and unequips the item when its base form has `ClothingBody` or
  `ArmorCuirass`, and DD re-equips a quest item, which looped. The armored catsuits keep `ArmorCuirass` permanently
  (Matching Set, Well Fitted, enchanting), but `GooBelt_EquipScript` removes it from the base form with PO3
  (`RemoveKeywordOnForm`), only when `DeviousInterests.esp` is loaded (`Game.GetModByName`, looked up once per load; without
  it the keyword is never touched), at the start of `OnEquipped`, `OnUnequipped` (DD's re-equip runs from the parent) and
  `LockDevice`, through its `HideOnEquipKeyword` property (set only on those six inventory records), and the
  Soul-Goo monitor puts it back 5 s after the last equip and on every game load (`GooBelt_SoulGooArmouredCatsuits`
  lists the six inventory and the six rendered catsuits, both of which carry `ArmorCuirass`). Both log `GooBelt: hid ...` and `GooBelt: restored ...`. Devious Interests' other check,
  `WornHasKeyword` on the worn catsuit for starting its strip events (`din_Main.psc:790`), still sees `ArmorCuirass`,
  so an armored catsuit counts as clothing for that trigger.

| Piece | DD source inventory, inventory/armature IDs | Armor | Weight | Inventory / rendered |
| --- | --- | --- | --- | --- |
| Heavy Black Soul-Goo Catsuit | Tight Ebonite/Latex, `A1001B/A1001D` | 49 | 40 | `GooBelt_SoulGooHeavyBlackCatsuit_Inventory` / `_Rendered` |
| Heavy Black Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D2C6/03D2C2` | 18 | 6 | `GooBelt_SoulGooHeavyBlackGloves_Inventory` / `_Rendered` |
| Heavy Black Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A20085/A20084` | 18 | 6 | `GooBelt_SoulGooHeavyBlackBoots_Inventory` / `_Rendered` |
| Heavy Black Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `03D859/03D854+20025B+200264+20026C` | 23 | 6 | `GooBelt_SoulGooHeavyBlackHood_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Catsuit | Tight Ebonite/Latex, `A10023/A10025` | 49 | 40 | `GooBelt_SoulGooHeavyRedCatsuit_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91A/03D8A7` | 18 | 6 | `GooBelt_SoulGooHeavyRedGloves_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200A4/A20096` | 18 | 6 | `GooBelt_SoulGooHeavyRedBoots_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `001843/00183E` | 23 | 6 | `GooBelt_SoulGooHeavyRedHood_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Catsuit | Tight Ebonite/Latex, `A10027/A10029` | 49 | 40 | `GooBelt_SoulGooHeavyWhiteCatsuit_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91E/03D8A9` | 18 | 6 | `GooBelt_SoulGooHeavyWhiteGloves_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200AC/A200A0` | 18 | 6 | `GooBelt_SoulGooHeavyWhiteBoots_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `05850A/05850C` | 23 | 6 | `GooBelt_SoulGooHeavyWhiteHood_Inventory` / `_Rendered` |
| Light Black Soul-Goo Catsuit | Tight Ebonite/Latex, `A1001B/A1001D` | 41 | 10 | `GooBelt_SoulGooLightBlackCatsuit_Inventory` / `_Rendered` |
| Light Black Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D2C6/03D2C2` | 12 | 3 | `GooBelt_SoulGooLightBlackGloves_Inventory` / `_Rendered` |
| Light Black Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A20085/A20084` | 12 | 3 | `GooBelt_SoulGooLightBlackBoots_Inventory` / `_Rendered` |
| Light Black Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `03D859/03D854+20025B+200264+20026C` | 17 | 4 | `GooBelt_SoulGooLightBlackHood_Inventory` / `_Rendered` |
| Light Red Soul-Goo Catsuit | Tight Ebonite/Latex, `A10023/A10025` | 41 | 10 | `GooBelt_SoulGooLightRedCatsuit_Inventory` / `_Rendered` |
| Light Red Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91A/03D8A7` | 12 | 3 | `GooBelt_SoulGooLightRedGloves_Inventory` / `_Rendered` |
| Light Red Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200A4/A20096` | 12 | 3 | `GooBelt_SoulGooLightRedBoots_Inventory` / `_Rendered` |
| Light Red Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `001843/00183E` | 17 | 4 | `GooBelt_SoulGooLightRedHood_Inventory` / `_Rendered` |
| Light White Soul-Goo Catsuit | Tight Ebonite/Latex, `A10027/A10029` | 41 | 10 | `GooBelt_SoulGooLightWhiteCatsuit_Inventory` / `_Rendered` |
| Light White Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91E/03D8A9` | 12 | 3 | `GooBelt_SoulGooLightWhiteGloves_Inventory` / `_Rendered` |
| Light White Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200AC/A200A0` | 12 | 3 | `GooBelt_SoulGooLightWhiteBoots_Inventory` / `_Rendered` |
| Light White Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `05850A/05850C` | 17 | 4 | `GooBelt_SoulGooLightWhiteHood_Inventory` / `_Rendered` |

Both classes use the same DD sources (the Tight Ebonite catsuit and long ballet boots, the catsuit gloves and the open hood), so
Heavy and Light look identical and differ only in their stats.

### Recipes

The 24 armored forge recipes and the Red and White belt recipes are unlocked by the global
`GooBelt_SoulGooArmorRecipesUnlocked`, which The Pure Goo Suit quest sets. Ingredients and counts:
[the-pure-goo-suit.md](../quests/the-pure-goo-suit.md#recipes). The Black belt's own recipe keeps its own global
(`GooBelt_SoulGooBeltRecipeUnlocked`, [The Pure Goo Belt](../quests/the-pure-goo-belt.md)). The Red and White belts are the
Black belt in DD's Red and White Ebonite (same Kind, keywords, scripts and properties; own names, description, world
model and armature) and are put-back covers like the Black belt.

### Tempering (optional)

Tempering is an optional installer choice, "Tempering support", selected by default (untick it to skip). It installs two files together:
`SKSE/Plugins/GooBeltNative.dll` and the light (ESL-flagged) recipe plugin `GooBelt - Tempering.esp` (masters `Skyrim.esm` and
`GooBelt.esp`; enable it after `GooBelt.esp`). It supports Skyrim SE 1.5.97 and AE 1.6.x (tested on 1.6.1170; not Skyrim VR) and needs the SKSE64 build for the game version and Address Library for SKSE Plugins. The DLL is built with CommonLibSSE (reverse-engineered Skyrim engine types and the SKSE plugin interface, linked in statically; players install nothing for it, and its license text ships beside the DLL, `GooBeltNative-THIRD-PARTY-NOTICES.txt`). Without the option
GooBelt.esp is unchanged and there are no temper recipes; the scripts detect the missing DLL and do nothing.

The plugin holds 24 recipes (`GooBelt_Temper_SoulGoo<Class><Color><Piece>`, its own FormIDs `0x000800-0x000817`): at an armor
workbench (`CraftingSmithingArmorTable`) for one Ebony Ingot, with vanilla's conditions for armor tempering (the item is not
enchanted, or the player has the Arcane Blacksmith perk). They improve the armored inventory record, as vanilla's do, and are always
available: no unlock global. The original Black pieces and Nicole's copies have no player armor to improve and no recipe.

The armor rating sits on the slotted rendered record, but the workbench improves the slotless inventory item (the game ignores
its rating), and DD replaces the rendered copy on every lock and unlock. The engine reads a worn item's temper only when the item is
equipped, so the mod keeps the two in step with four Papyrus natives from `GooBeltNative.dll` (probe results in
`docs/native-temper-probe.md`). The DLL has no threads, events or tasks of its own: it only answers Papyrus calls, and the scripts
decide when to call it:

- Natives (`Scripts/Source/GooBeltNative.psc`): `GetWornTemper(actor, item)` reads the temper (`ExtraHealth`, absent meaning 1.0) of the
  item's worn extra list; `CopyWornTemper(actor, inventory, rendered)` writes the inventory item's worn value onto the rendered copy's
  worn list (removing it for 1.0) and returns True only when the value changed; `SetWornTemper(actor, item, health)` writes a worn
  temper (removing it for 1.0; True when changed); `GetMaxTemper(actor, item)` reads the highest temper over all the item's inventory
  entries (1.0 when none); `GetVersion()` returns 1. No native equips anything.
- Sync rule, per actor and armored pair (`GooBelt_SoulGooPlayerAlias.SyncTemper`): first the worn inventory item is raised to the best
  known temper (its own, the highest among the actor's copies, and the actor's record, below). Then, when the pair has exactly one
  rendered copy and `CopyWornTemper` returns True, the script hides Devious Interests' ArmorCuirass keyword for an armored catsuit (as
  the equip script does), unequips the rendered copy quietly (`UnequipItemEx`), re-equips it (`EquipItemEx`, forced, silent) and polls
  until it is worn (one retry, then "temper re-equip failed" in the Papyrus log). No UD ignore-unequip guard is used: the rendered
  base has no UD or DD script (UD's handler sits on the inventory item). Both then match, so there is no loop. The 24 inventory items come from `GooBelt_FormIds.ArmoredSoulGooInventory`.
- Triggers: UD reporting a lock of a Soul-Goo piece on the player, a follower or Nicole (`GooBelt_SoulGooMonitorScript.OnUDDeviceLocked`; Nicole gets the temper sync but is never push-off blocked;
  the pass runs 1 s later so UD and DD can finish), the Crafting Menu closing (the player, 0.5 s later) and a game load
  (`OnPlayerLoadGame`; the player, 5 s later). Pending actors are kept in a StorageUtil list; one pass runs at a time, and a trigger
  arriving mid-pass makes the pass go round again.
- Jail: every player device record carries the engine Quest Item flag (`0x400`), so the vanilla jail never moves it into the
  crime faction's chest and DD NG's destroying branch (`zadEquipScript.psc:425-427`) never runs; the tempered, enchanted instance
  stays. Since 0.3.165 `GooBelt_EquipScript.OnContainerChanged` also moves a locked device that a modded jail puts into the chest
  straight back to the player as a fallback. The record below remains the fallback when a fresh copy was still given (the race with OnUnequipped), and the
  Warded repair keeps the best copy (`GooBeltNative.RemoveWeakestCopies`). Before 0.3.165: when the jail strips a locked quest device, DD NG's `zadEquipScript.OnUnequipped` ("Caught and prevented unauthorized
  removal attempt!", `zadEquipScript.psc` ~270-290) calls `EquipItem` on the inventory item when it is not equipped; the tempered
  copy has already left for the evidence chest, so the player gets a new untempered copy (reasoned from CK docs: Papyrus `EquipItem`
  adds the item when the actor has none). To survive that, the sync keeps a per-actor record of each piece's best temper (a StorageUtil
  float on the actor, `GooBelt_Temper_<inventory form>`) and restores it onto the worn copy. The record is cleared only by an
  authorized removal (`GooBelt_Utils.RemoveDeviceOnce`) or a Soul Key unlock (`GooBelt_DeviceRenderScript.unlockRestrain`), never on the jail or repair path
  (the repair's stale-entry cleanup also sends UD's unlocked event, so the event does not clear it). Other copies' temper (`GetMaxTemper`) counts only while a jail strip is recent
  or the Warded repair is pending, so a spare with a higher temper never promotes the worn piece. The Warded repair keeps the best copy with the DLL
  (otherwise the engine picks the copy it removes); the record brings the temper back afterwards.
- Guards: nothing happens without the DLL (`SKSE.GetPluginVersion("GooBeltNative")`, checked once per load; the Papyrus log may show
  unbound-native warnings), an actor without loaded 3D is skipped, and the pass waits while the Warded repair is in progress. The
  natives read the inventory without initializing it, take the extra-data list locks and keep no pointers. They run on Papyrus VM job
  threads (observed in a play test: several different thread ids, not the kDataLoaded one), the same context as SKSE's own
  `WornObject.SetItemHealthPercent` and `EquipItemEx` (same unlocked inventory walk and `ExtraHealth` edit); the remaining risk
  (reasoned, unverified) is another VM thread changing the same actor's inventory list mid-walk. The log is
  `GooBeltNative.log` in the SKSE log folder.

So the bonus applies a few seconds (the catsuit can take up to ~20 s) after a tempered piece locks, and after leaving the forge menu when a worn piece was improved; the
armor total rises then, not at the moment of tempering. The value persists in the save, so a reload needs no re-equip. The material
keywords stay off the inventory record so Matching Set cannot count a piece twice.

Accepted with the remaining caveats (TESTPLAN TM1-TM8; see `AGENTS.md` known caveats): the whole option as built (the probe covered one piece on the
player), the lock, menu and load triggers, followers and Nicole, that the Daedric and Dragon Armor perks double it (they key on
material keywords, which only the rendered record carries), and that tempering an enchanted piece needs Arcane Blacksmith.

## Mechanics

- All five Black pieces, and the armored pieces (which share every mechanic in this section), are inescapable, use the
  Soul Lock and are removed only with the Soul Key, like the Goo-Steel belt. They obey a Warded removal lockout (sealed) but
  never start or extend one, carry no ward charm (`ObeysWardedLockout` only). The belt is a put-back cover
  ([put-back](warded.md#covered-devices-are-put-back)); the catsuits are not chastity devices and cover nothing.
- **Primary keyword and slots.** Each rendered device's primary (UD/DD type) keyword and worn slots
  are those of its DD source: belt `zad_DeviousBelt` slot 49; catsuit `zad_DeviousSuit` slots 32, 34
  and 38 (no slot 58); gloves `zad_DeviousGloves` slot 33; boots `zad_DeviousBoots` slot 37; hood `zad_DeviousHood`
  slots 31, 41 and 43 (the hood keeps DD's `zad_PermitOral`; slot 41, Long Hair, is what hides an NPC's FaceGen hair, so the hoods link our own copies of DD's hood ArmorAddons with it added and the Circlet slot 42 removed, so circlets can be worn with the hood; slot 43, Ears, is taken as the vanilla hoods do). No two of our devices share a primary
  keyword or a slot, except the Soul-Goo belt and the other belts (slot 49), which never coexist.
- **Keyword blocking** works as for the belt: UD and DD refuse to lock a device whose primary
  keyword the wearer already wears (`UD_CustomDevice_EquipScript.psc:678`; DD `zadEquipScript.psc:181`),
  silent equips included. So while the catsuit is worn, other mods' arm cuffs and suits are refused
  too, and while the hood is worn, other mods' collars.
- **Not a chastity device.** The rendered catsuit carries no belt, bra, plug, piercing or harness keyword and does
  not occupy slot 49, 56 or 58, so UD does not count the wearer as belted: UD already makes plugs inaccessible under
  belts, harnesses and bras (`ActorBelted` reads a harness in slot 58; piercings use the belt/harness/bra keywords,
  and a naked nipple piercing gets 0.75 accessibility), and without those keywords the catsuit does not block them. The catsuit keeps `zad_DeviousSuit`, `zad_DeviousArmCuffs` (so other mods' arm cuffs are refused),
  `zad_Lockable`, `zad_QuestItem` and UD's device keyword. It renders only the Tight catsuit (`A1001D`). The monitor nevertheless pushes
  off other mods' chastity belts and bras (see below).
- **Chastity belts and bras, plugs, piercings, harnesses and corsets under the catsuit** are not refused by UD or by our equip
  script; the Soul-Goo monitor pushes off any that a trap, script or NPC locks on (see "Monitor"). The player can still equip them
  deliberately. DD's SexLab checks look for a belt in slot 49 (`zadBQ00.psc:815-858`).
- **Wearing the families together.** Our equip script overrides `CheckConflict` for our own
  devices only. A Soul-Goo, Goo-Steel or Warded device is not refused because of a keyword carried by
  another of our devices, with one exception: the Soul-Goo belt and the Goo-Steel, Warded and
  evolving belts refuse each other (one worn belt at a time). Devices from other mods are still
  refused as above. UD's equip filters (plug under a
  belt, piercing under a bra) still apply to other mods' devices.
- **Devices already worn** when a Soul-Goo piece is put on stay on; only new ones are blocked.
  Nothing is counted and no lockout starts.

## Monitor

A monitor quest (fallback ladder step 2) removes a device in a monitor-blocked category
that locks onto an actor (the player or a follower) while that actor wears the covering Soul-Goo piece (the Black piece or an armored Heavy or Light piece). **Nicole is never covered:** a device the player puts on her stays, whatever she wears (her own set and the other-mod devices are handled in [Nicole's ring](../quests/nicoles-ring.md#foreign-devices-on-nicole)):

- Triggers: UD's `UDEvent_DeviceLocked` (after UD registered the device) for UD devices, DD's
  `DDI_DeviceEquipped` for DD-only devices.
- Leaves alone (never removes) any device whose inventory or rendered form carries
  `zad_QuestItem` or `zad_BlockGeneric`, or a keyword in `UDCustomDeviceMain.UD_QuestKeywords`,
  and our own devices.
- Leaves alone a device the player caused: a DD inventory device the player equipped from the
  inventory or a container menu (the deliberate-equip stamp), and any device locked during the
  player's 60 real-second goo window after eating the Concentrated Black Goo (the player alias
  stamps the goo use). The whole window counts as the player's action: the Abadon outfit's regular
  chastity belt, plugs and corset harness and its Abadon-specific pieces are all left, and a device
  another actor happens to lock in the same window is left too. Outside the window devices are
  pushed off; UD's and DD's lock events do not name the locker, so only the window bounds the
  exemption.
- Leaves alone a device a worn put-back cover blocks: the put-back belts (Warded, Goo Evolution, Goo-Steel, Soul-Goo,
  the prototype Pure Goo belt, and the Red and White Soul-Goo belts) cover anal and vaginal plugs and vaginal piercings,
  and the bras (Warded, Goo-Steel) cover nipple piercings
  ([put-back](warded.md#covered-devices-are-put-back)). The cover owns the device, and its put-back would otherwise
  fight this monitor: the catsuit removes the plug, the belt re-locks it, the catsuit blocks that, and so on. The
  cover's goo barrier is why the Soul-Goo cannot reach it. A put-back already in progress is left alone too, because
  the cover strips its blocked keyword for a moment while it re-locks the device.
- Blocked categories: for the catsuit, heavy bondage (armbinders, yokes, elbow binders, straitjackets, pet suits),
  chastity belts and bras, anal and vaginal plugs, vaginal and nipple piercings, harnesses and corsets (DD's Plug (Pair) carries both plug keywords
  and is one removal); gloves, mittens; boots, hobble skirts and ankle shackles; hood, gags and blindfolds. The Soul-Goo
  never blocks the removal of a plug or piercing.
- Deliberate player equips are allowed: a DD inventory device (not ours) the player equips while the inventory or a
  container menu is open is not removed (the player alias stamps it with `OnObjectEquipped`; the stamp counts for 60 real
  seconds and is cleared on unlock). The equip succeeds whenever DD, UD and our own `CheckConflict` and the slots allow it
  (a plug under a belt stays refused by DD/UD itself; a pet suit is allowed). Traps, other mods' scripted locks and locks
  on other actors are still blocked, and a later scripted re-lock of the same device is blocked again.
- Removal: UD devices through `UDCDmain.getDeviceByInventory(...).unlockRestrain()` (the path that
  unregisters the device from UD's slot; an actor outside UD's slots, such as a follower, is looked up by the rendered item through `GooBelt_Utils.FindUdDevice`) after a short settle wait; DD-only devices through
  `libs.UnlockDevice(actor, inventory, rendered, keyword)`. The removed item stays in the player's
  inventory unless the device itself is destroy-on-remove (its
  `DestroyOnRemove` property or UD's "DOR" modifier, for example Abadon devices): the monitor
  unlocks without forcing destruction and leaves that decision to UD/DD's own unlock path. A stale UD entry afterward is cleaned with `getNPCSlot(actor).removeUnusedDevices`.
- The player sees "The Soul-Goo pushes the <device> off." once per removal; for another actor the notification reads
  "... off <actor name>." and shows only while that actor is loaded.
- A blocked device can be visible for a moment before it comes off.
- Skyrim resumes the Papyrus stacks saved in a save file, so a block pass that was draining the queue when the save was made
  resumes on load. `Setup` clears the monitor's state on every load and a generation counter makes the resumed pass stop at
  its next check (the trace "Soul-Goo block pass from before the load stopped").

The Soul-Goo catsuits cover nothing: they are not put-back covers, and plugs and piercings under a catsuit are as
removable as without one (UD's own rules, UD's belt and bra checks aside). The monitor pushes off those a non-player
source locks on, unless a worn belt or bra covers them (see above). The belt is a put-back cover ([put-back](warded.md#covered-devices-are-put-back)).

## Accepted side effects

- DD's catsuit sweat event and suit struggle animations fire for the catsuit (it is a DD suit).
- The hood carries `zad_DeviousCollar` without occupying slot 45, so DD's collar struggle
  animations play with the hood alone (`zadEventStruggle.psc:33,124`) and DD's slot-45 collar
  lookups return None (null-guarded where checked, e.g. `zadEventPostureCollar.psc:8-11`;
  other callers unverified).
