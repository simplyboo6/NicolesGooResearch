# Soul-Goo set

Five Black items (a sixth, the panel gag, is in [panel gag](bondage-mode.md#black-soul-goo-panel-gag-bondage-mode-part-1)) built from Devious Devices NG's Black Ebonite devices, for any gender. Their rendered
records link DD's own ArmorAddons in `Devious Devices - Expansion.esm` (a master), so meshes,
textures and footsteps are DD's, with no copies and no shipped files (user decision 2026-11-13). For now they are
obtained only with `player.additem`: no recipe, quest or vendor (user decision 2026-11-13). Six armored Heavy and Light sets in
Black, Red and White follow this table ("Armored sets", 0.3.103), and bondage mode's arm restraints come in Red and White to match
the worn catsuit ([bondage mode, "Colors"](bondage-mode.md#colors-03104)). Everything below that says "the catsuit", "the gloves", "the boots" or "the hood" applies to
the Black piece and to every armored piece of that type, unless it says otherwise.

| Item | DD source (inventory, `Devious Devices - Expansion.esm`) | Blocks by keyword | Blocks by monitor | Inventory / rendered EditorID |
| --- | --- | --- | --- | --- |
| **Black Soul-Goo Chastity Belt** | `zadNG_beltEboniteBlack_ID` `A2001E` | Same as the Goo-Steel belt: anal and vaginal plugs, vaginal piercings | none | `GooBelt_SoulGooBelt_Inventory` / `_Rendered` |
| **Black Soul-Goo Catsuit** | `zadNG_CatsuitLatexBlack_ID` `A1001B` | suits, belts, bras, harnesses, corsets (via UD's harness check), anal and vaginal plugs, vaginal and nipple piercings, arm cuffs | heavy bondage (armbinders, yokes, elbow binders, straitjackets) | `GooBelt_SoulGooCatsuit_Inventory` / `_Rendered` |
| **Black Soul-Goo Gloves** | `zadx_catsuit_gloves_black_Inventory` `03D2C6` | gloves | bondage mittens | `GooBelt_SoulGooGloves_Inventory` / `_Rendered` |
| **Black Soul-Goo Ballet Boots** | `zadx_catsuit_balletboots_black_Inventory` `03D2D4` | boots, leg cuffs | hobble skirts, ankle shackles | `GooBelt_SoulGooBoots_Inventory` / `_Rendered` |
| **Black Soul-Goo Hood** | `zadx_hood_rubber_openeyesmouth_black_Inventory` `03D859` ("Black Ebonite Mask (Open)") | hoods, collars (its mask has a collar-like band) | gags, blindfolds | `GooBelt_SoulGooHood_Inventory` / `_Rendered` |

## Enchanting (0.3.105)

Only the 24 armored Heavy and Light pieces (below) are enchantable by the player at an arcane enchanter. The
original Black Soul-Goo catsuit, gloves, ballet boots and hood are not: since 0.3.105 their inventory records carry
`MagicDisallowEnchanting` again and no clothing keyword, like every other device (0.3.102 had made them enchantable;
a play-test showed enchanting works both worn and unworn, the enchantment appears under Active Effects and survives
a re-lock, and the user then decided the originals "just count as normal restraints"). The armored inventory records
drop `MagicDisallowEnchanting` and carry the vanilla armor slot keyword, which the enchanter's worn-restriction lists
match. DD equips the inventory item as well as the rendered one while the device is locked, so the enchantment applies
while worn. The rendered records, the belt and every other device keep `MagicDisallowEnchanting`. The armored
inventory records carry no description, because a DESC may replace the enchantment text on the item card and in the
enchanter (reasoned, unverified; TESTPLAN EN8).

## Armored sets (0.3.103)

Six armored sets, Heavy and Light in Black, Red and White, each a catsuit, gloves, ballet boots and hood (24
devices, 48 ARMO records). Every piece behaves like the Black Soul-Goo piece of its type (same device keywords,
slots, `GooBelt_SoulGooRenderScript`, Soul Lock and Soul Key, `ObeysWardedLockout`, blocking, put-back cover and
lock-suppression for the catsuits), and adds armor stats and an enchantable inventory item, which the Black pieces do
not have. The Black Soul-Goo pieces above are unchanged. Obtained only with `player.additem` for now (no recipes).

- **Inventory record** (the one DD keeps equipped while locked, slotless): `HeavyArmor` or `LightArmor`, the armor rating
  and weight of the vanilla class piece (Heavy: Daedric; Light: Dragonscale; read from Skyrim.esm and asserted by the
  verifier), so the item card shows the rating and the carried weight is the vanilla weight. It carries `ArmorHeavy` `06BBD2`
  or `ArmorLight` `06BBD3` and the vanilla slot keyword (`ArmorCuirass` `06C0EC`, `ArmorGauntlets` `06C0EF`, `ArmorBoots`
  `06C0ED`, `ArmorHelmet` `06C0EE`) in place of `MagicDisallowEnchanting`, which is what makes it enchantable. No `Clothing*`
  keyword, no material keyword, no `EITM`, no description. The game ignores the armor rating of a slotless record (verified in
  game on 0.3.105: the item card shows the rating, the inventory armor total stays 0), so the rating here is for the card
  only and is never counted twice.
- **Rendered record** (slotted; the Black piece's record plus): the same `HeavyArmor`/`LightArmor` type, the same rating, and
  the class and slot keywords, so the game counts the rating and perks that check item or worn keywords (Juggernaut, Agile
  Defender, Well Fitted, Custom Fit) see it, and (0.3.108) the material keyword of the matching stats: `ArmorMaterialDaedric`
  `06BBD4` on Heavy, `ArmorMaterialDragonscale` `06BBD6` on Light. Vanilla Matching Set needs four worn pieces with one such
  material keyword and the pieces had none; only the rendered record carries it (Matching Set counts worn apparel and the rendered
  record is the counted armor), so it cannot be double-counted or affect enchanting. The Black originals and every other device
  have none. A material keyword may also gate smithing improvement perks when tempering recipes come later. It keeps `MagicDisallowEnchanting` (the enchanter lists only the
  inventory record) and weighs 0, so the worn total equals the vanilla weight (DD puts both records in the inventory). Both
  records are playable (no NonPlayable flag), the rendered one nameless with the default race like DD's own; nothing there
  should stop the game counting the rating; verified in game on 0.3.106/0.3.107: the inventory armor total rises with the pieces
  locked on, Heavy/Light Armor skill XP is gained when hit, and Well Fitted, Custom Fit, Juggernaut and Agile Defender raise the
  armor value. Matching Set did not before the material keyword (TESTPLAN AR3, to test on 0.3.108).
- Every catsuit rendered record (Black, armored, spare and Nicole's) carries DD's `zad_NoHide` keyword (Integration `0x043F84`), and so do all 13 of Nicole's own device renders, so DD NG's device hider never hides
  the catsuit (or any of her devices): with DD's default filters a worn armor in slot 32 hides slots 49, 51, 56 and 58, and the catsuit holds both 32 and 58. The player's belts, bras and
  piercings worn under it are still hidden according to DD's hider settings.
- The monitors recognize the pieces through four form lists (`GooBelt_SoulGooCatsuitsRendered`,
  `GooBelt_SoulGooGlovesRendered`, `GooBelt_SoulGooBootsRendered`, `GooBelt_SoulGooHoodsRendered`), each holding the Black rendered piece first, then the six armored ones, then the rendered piece of Nicole's Spare Soul-Goo set from The Pure Goo Suit (0.3.118; the player's quest-only copy of the Black piece). Every catsuit in `GooBelt_SoulGooCatsuitsRendered` is a
  put-back cover and a lock-suppression cover.
- Red and white hoods have no Argonian, Khajiit or Orc armatures in DD, so those races get the default mesh.
- **Devious Interests compatibility.** Devious Interests' naked-time handler (`din_PlayerScript.psc:65-73`,
  `OnObjectEquipped`) waits 0.5 s after an equip and unequips the item when its base form has `ClothingBody` or
  `ArmorCuirass`, and DD re-equips a quest item, which looped. The armored catsuits keep `ArmorCuirass` permanently
  (Matching Set, Well Fitted, enchanting), but `GooBelt_EquipScript` removes it from the base form with PO3
  (`RemoveKeywordOnForm`), only when `DeviousInterests.esp` is loaded (`Game.GetModByName`, looked up once per load; without
  it the keyword is never touched), at the start of `OnEquipped`, `OnUnequipped` (DD's re-equip runs from the parent) and
  `LockDevice`, through its `HideOnEquipKeyword` property (set only on those six inventory records), and the
  Soul-Goo monitor puts it back 5 s after the last equip and on every game load (`GooBelt_SoulGooArmouredCatsuits`
  lists the six inventory and the six rendered catsuits, both of which carry `ArmorCuirass` since 0.3.106). Both log `GooBelt: hid ...` and `GooBelt: restored ...`. Devious Interests' other check,
  `WornHasKeyword` on the worn catsuit for starting its strip events (`din_Main.psc:790`), still sees `ArmorCuirass`,
  so an armored catsuit counts as clothing for that trigger, by user decision.
- The rendered record's rating, skill XP and perks other than Matching Set are verified in game (above); the fixed armor
  enchantment fallback (as Trapped in Rubber) is not needed.

| Piece | DD source inventory, inventory/armature IDs | Armor | Weight | Inventory / rendered |
| --- | --- | --- | --- | --- |
| Heavy Black Soul-Goo Catsuit | Tight Ebonite/Latex, `A1001B/A1001D` | 49 | 50 | `GooBelt_SoulGooHeavyBlackCatsuit_Inventory` / `_Rendered` |
| Heavy Black Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D2C6/03D2C2` | 18 | 6 | `GooBelt_SoulGooHeavyBlackGloves_Inventory` / `_Rendered` |
| Heavy Black Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A20085/A20084` | 18 | 10 | `GooBelt_SoulGooHeavyBlackBoots_Inventory` / `_Rendered` |
| Heavy Black Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `03D859/03D854+20025B+200264+20026C` | 23 | 15 | `GooBelt_SoulGooHeavyBlackHood_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Catsuit | Tight Ebonite/Latex, `A10023/A10025` | 49 | 50 | `GooBelt_SoulGooHeavyRedCatsuit_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91A/03D8A7` | 18 | 6 | `GooBelt_SoulGooHeavyRedGloves_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200A4/A20096` | 18 | 10 | `GooBelt_SoulGooHeavyRedBoots_Inventory` / `_Rendered` |
| Heavy Red Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `001843/00183E` | 23 | 15 | `GooBelt_SoulGooHeavyRedHood_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Catsuit | Tight Ebonite/Latex, `A10027/A10029` | 49 | 50 | `GooBelt_SoulGooHeavyWhiteCatsuit_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Gloves | `zadx_catsuit_gloves`, `03D91E/03D8A9` | 18 | 6 | `GooBelt_SoulGooHeavyWhiteGloves_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Ballet Boots | Tight Ebonite long ballet boots, `A200AC/A200A0` | 18 | 10 | `GooBelt_SoulGooHeavyWhiteBoots_Inventory` / `_Rendered` |
| Heavy White Soul-Goo Hood | `zadx_hood_rubber_openeyesmouth`, `05850A/05850C` | 23 | 15 | `GooBelt_SoulGooHeavyWhiteHood_Inventory` / `_Rendered` |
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
Heavy and Light look identical and differ only in their stats (user decision, 0.3.107; 0.3.103-0.3.106 used the Tight Leather
catsuit and boots for Light).

### Recipes (0.3.116)

The 24 armored forge recipes (`GooBelt_Recipe_SoulGoo<Class><Color><Piece>`, `0x000930`-`0x000947`)
are built and unlocked by the global `GooBelt_SoulGooArmorRecipesUnlocked` (`0x00092F`), which The Pure
Goo Suit quest sets. Ingredients and counts: [the-pure-goo-suit.md](../quests/the-pure-goo-suit.md#recipes).
Tempering is still deferred (below).

### Planned: crafting

The forge recipes are built ("Recipes (0.3.116)" above); tempering is not. The user's design: crafted at the forge from several Concentrated Black Goo (the count scaled by item
size), a filled black soul gem and Ebonite ingots, with more ingots for the Heavy variant. Red variants also need a
Red Mountain Flower, white variants Tundra Cotton.

Improvement (tempering) is deferred to the crafting batch (user decision). With the armor rating on the rendered
copy, a workbench improvement would land on the slotless inventory instance, which the game ignores, and it would not
carry over: DD replaces the rendered copy on every unlock and relock. Plan: when the forge recipes go in, add temper
COBJ recipes plus a script that copies the inventory item's improvement onto the worn rendered copy (SKSE
`WornObject.SetItemHealthPercent` by slot). Reading the inventory instance's improvement from script is reasoned,
unverified and needs an in-game probe first. Rejected: giving the inventory item a spare biped slot, because DD and UD
occupy most spare slots, another device in that slot would knock ours off, and DD would re-equip it in a loop.

## Mechanics

- All five Black pieces, and the armored pieces (which share every mechanic in this section), are inescapable, use the
  Soul Lock and are removed only with the Soul Key, like the Goo-Steel belt. They obey a Warded removal lockout (sealed) but
  never start or extend one, carry no ward charm (`ObeysWardedLockout` only). The belt and every Soul-Goo catsuit (the Black
  one and the Heavy and Light ones in all colors, the entries of `GooBelt_SoulGooCatsuitsRendered`) are put-back covers
  ([put-back](warded.md#covered-devices-are-put-back)); lock-suppression (Covered devices, below) is only needed for a nipple piercing under a Soul-Goo catsuit with no bra; UD
  already makes plugs and piercings unreachable under the belts, the Warded bra and the catsuit.
- **Primary keyword and slots.** Each rendered device's primary (UD/DD type) keyword and worn slots
  are those of its DD source: belt `zad_DeviousBelt` slot 49; catsuit `zad_DeviousSuit` slots 32, 34
  and 38 plus slot 58 (below); gloves `zad_DeviousGloves` slot 33; boots `zad_DeviousBoots` slot 37; hood `zad_DeviousHood`
  slots 31, 41 and 43 (the hood keeps DD's `zad_PermitOral`; slot 41, Long Hair, is what hides an NPC's FaceGen hair, so the hoods link our own copies of DD's hood ArmorAddons with it added and the Circlet slot 42 removed, so circlets can be worn with the hood; slot 43, Ears, is taken as the vanilla hoods do). No two of our devices share a primary
  keyword or a slot, except the Soul-Goo belt and the other belts (slot 49), which never coexist.
- **Keyword blocking** works as for the belt: UD and DD refuse to lock a device whose primary
  keyword the wearer already wears (`UD_CustomDevice_EquipScript.psc:678`; DD `zadEquipScript.psc:181`),
  silent equips included. So while the catsuit is worn, other mods' cuffs, belts and bras are refused
  too, and while the hood is worn, other mods' collars.
- **Catsuit as chastity belt and bra.** The rendered catsuit carries `zad_DeviousBelt` (DD's
  masturbation and sex blocks, UD's plug filter) and `zad_DeviousBra`, like UD's Punisher Suit. It
  does not occupy slot 49 or 56, so it can be worn with any of our belts and bras.
- **Catsuit in slot 58.** The catsuit also occupies slot 58, DD's shared
  harness and corset slot (`zadLibs.psc:612-655`), and carries `zad_DeviousHarness` (not
  `zad_DeviousCorset`), so other harnesses are refused by keyword and corsets by UD's `EquipFilterCorset`, which refuses a
  corset while `zad_DeviousHarness` is worn (`UD_CustomDevice_EquipScript.psc:482`; plain DD corsets are unverified, reasoned,
  unverified; user decision 2026-11-14). It renders only the Tight catsuit
  (`A1001D`); no harness or corset model is shown in slot 58 (user decision 2026-11-13).
  Slot 58 is what makes the harness keyword safe: UD's `ActorBelted` looks up the device in slot 58
  whenever a harness keyword is worn (`UDCustomDeviceMain.psc:2218-2238`), and finds the catsuit,
  so the wearer counts as belted (plugs stay unreachable) with or without one of our belts. A slot
  cannot be shared, so the catsuit refuses to go on while another mod's device is in slot 58 ("The
  Soul-Goo cannot close over the <device>."), the one exception to "devices already worn stay on".
- **Plugs and piercings under the catsuit** are unreachable through UD's own belt/harness/bra checks; the mod only adds
  a cover for a nipple piercing when no bra is worn (see "Covered devices" below). DD's SexLab checks still look for a belt in slot 49
  (`zadBQ00.psc:815-858`).
- **Wearing the families together.** Our equip script overrides `CheckConflict` for our own
  devices only. A Soul-Goo, Goo-Steel or Warded device is not refused because of a keyword carried by
  another of our devices, with one exception: the Soul-Goo belt and the Goo-Steel, Warded and
  evolving belts refuse each other (one worn belt at a time). Devices from other mods are still
  refused as above. UD's equip filters (plug under a
  belt, piercing under a bra) still apply to other mods' devices.
- **Devices already worn** when a Soul-Goo piece is put on stay on (except slot 58 for the catsuit,
  above); only new ones are blocked.
  Nothing is counted and no lockout starts.

## Monitor

A monitor quest (fallback ladder step 2, `PLAN.md`) removes a device in a monitor-blocked category
that locks onto any actor (the player, Nicole in her own Soul-Goo outfit, a follower) while that actor wears the covering Soul-Goo piece (the Black piece, an armored Heavy or Light piece or Nicole's own copy of that type):

- Triggers: UD's `UDEvent_DeviceLocked` (after UD registered the device) for UD devices, DD's
  `DDI_DeviceEquipped` for DD-only devices.
- Leaves alone (never removes) any device whose inventory or rendered form carries
  `zad_QuestItem` or `zad_BlockGeneric`, or a keyword in `UDCustomDeviceMain.UD_QuestKeywords`,
  and our own devices. The covered-device cover below stays player-only (its saved state is keyed per rendered form).
- Deliberate player equips are allowed: a DD inventory device (not ours) the player equips while the inventory or a
  container menu is open is not removed (the player alias stamps it with `OnObjectEquipped`; the stamp counts for 30 real
  seconds and is cleared on unlock). The equip succeeds whenever DD, UD and our own `CheckConflict` and the slots allow it
  (a plug under a belt stays refused by DD/UD itself; a pet suit is allowed). Traps, other mods' scripted locks and locks
  on other actors are still blocked, and a later scripted re-lock of the same device is blocked again.
- Removal: UD devices through `UDCDmain.getDeviceByInventory(...).unlockRestrain()` (the path that
  unregisters the device from UD's slot; an actor outside UD's slots, such as Nicole, is looked up by the rendered item through `GooBelt_Utils.FindUdDevice`) after a short settle wait; DD-only devices through
  `libs.UnlockDevice(actor, inventory, rendered, keyword)`. The removed item stays in the player's
  inventory (user decision 2026-11-13) unless the device itself is destroy-on-remove (its
  `DestroyOnRemove` property or UD's "DOR" modifier, for example Abadon devices): the monitor
  unlocks without forcing destruction and leaves that decision to UD/DD's own unlock path. A stale UD entry afterward is cleaned with `getNPCSlot(actor).removeUnusedDevices`.
- The player sees "The Soul-Goo pushes the <device> off." once per removal; for another actor the notification reads
  "... off <actor name>." and shows only while that actor is loaded.
- A blocked device can be visible for a moment before it comes off.

## Covered devices

- UD's own checks make plugs and piercings unreachable under our devices: a plug is inaccessible while the wearer is
  belted (`UD_CustomPlug_RenderScript.psc:101-108`; our belts carry the belt keyword and the catsuit's harness keyword
  in slot 58 counts as belted), and a piercing is inaccessible under a belt, harness or bra keyword
  (`UD_CustomPiercing_RenderScript.psc:47`, `UD_CustomDevice_RenderScript.psc:1180-1184`). Accessibility 0 already
  blocks struggle, cut, key and lockpick, so the Warded belt and bra, the Goo Evolution belt and the Prototype
  Soul-Goo Chastity Belt need no cover from the mod.
- The one gap is a **nipple piercing under a Soul-Goo catsuit with no bra** (UD gives 0.75 for a suit,
  `UD_CustomPiercing_RenderScript.psc:56-57`). There the mod sets every lock's accessibility to 0 and the struggle and cut
  values (`UD_durability_damage_base` and `UD_CutChance`) to 0. The original values are stored and restored when the
  catsuit comes off or any bra is worn, and re-applied after a re-lock (a new device instance starts fresh).
- This stops the wearer alone. A free-handed helper or telekinesis still reaches the locks; that is
  UD's own rule and is accepted.
- The put-back rule ([put-back](warded.md#covered-devices-are-put-back)) also works while any Soul-Goo catsuit is worn, and each is itself a cover:
  the re-lock strips the blocked keyword from every worn cover carrying it, and restores them all.

## Accepted side effects

- DD's catsuit sweat event and suit struggle animations fire for the catsuit (it is a DD suit).
- The hood carries `zad_DeviousCollar` without occupying slot 45, so DD's collar struggle
  animations play with the hood alone (`zadEventStruggle.psc:33,124`) and DD's slot-45 collar
  lookups return None (null-guarded where checked, e.g. `zadEventPostureCollar.psc:8-11`;
  other callers unverified).
- Removing the catsuit resets the wearer's arousal exposure rate while a belt is still worn (UD
  `removeDevice` resets it for any device with belt or bra keywords). Cosmetic.
