# Plan: user-enchantable Soul-Goo set, then craftable heavy/light variants

Status (0.3.106): the enchanting work is built and superseded by the decisions below; only crafting (and tempering) remains. Authoritative
text: `docs/spec/devices/soul-goo.md` ("Enchanting", "Armoured sets"), `PLAN.md` verified facts, TESTPLAN EN1-EN8, AR1-AR9, DI1. History kept here.

## Goal

1. Done, final scope (0.3.105): only the 24 armoured Heavy and Light pieces are enchantable by the player at an enchanter;
   the original Black Soul-Goo catsuit, gloves, boots and hood are not (user decision after the 0.3.102 play-test).
2. Done (0.3.103-0.3.106): the armoured Heavy and Light sets in black, red and white, obtained with `player.additem`. The
   armour stats are on the slotted rendered records, because the game ignores a slotless record's rating (verified 0.3.105).
3. Later: crafting recipes and tempering (see the last section).

## Verified facts (recon, 2026-11-14)

- **Our generator adds `MagicDisallowEnchanting` to every device.** `tools/GooBelt.Records/Data/GameForms.cs:69`
  names `Skyrim.esm 0x0C27BD` `ArmorClothingKeyword`, but in Skyrim.esm `0x0C27BD` is `MagicDisallowEnchanting`
  (`ArmorClothing` is `0x06BBE8`). `Records/Items.cs:963` (inventory) and `Items.cs:1026` (rendered) add it to every
  item; `Verify/SoulGooVerifier.cs:15` and `Verify/ContentVerifier.cs:1171-1223` assert it.
  `VendorItemArmorKeyword` (`0x0FF9FB`, `GameForms.cs:70`) is really `VendorNoSale`. It's harmless but also mislabelled.
- **Enchant options are keyword-gated.** Every learnable `EnchArmor*Base` ENCH in Skyrim.esm has a worn-restriction
  FLST of item keywords, e.g. Fortify Health → `ArmorCuirass`, `ClothingBody`, `ArmorShield`, `ClothingNecklace`,
  `ClothingRing`; Muffle → `ArmorBoots`, `ClothingFeet`. An item with none of these keywords has nothing to offer.
  Keyword IDs: `ArmorCuirass 0x06C0EC`, `ClothingBody 0x0A8657`, `ArmorLight 0x06BBD3`, `ArmorHeavy 0x06BBD2`.
- **Armour type does not affect enchantability.** Clothing is enchantable. `ArmorType` and `ArmorHeavy`/`ArmorLight`
  only matter for skill, perks and the weight class. All our items are currently `ArmorType.Clothing`,
  `ArmorRating = 0` (`Items.cs` `SetArmorBase`).
- **DD keeps the inventory device equipped while locked** (`DeviousDevicesNG/dist/scripts/source/zadEquipScript.psc:232-235`
  equips both inventory and rendered). So an enchantment on the slotless inventory item applies while worn.
- **How Trapped in Rubber does it.** It doesn't support user enchanting. Its catsuits keep `MagicDisallowEnchanting` and
  carry a fixed `EITM tir_RubberSuitArmor` on the inventory item (armour rating via enchantment, `DNAM 0`). The
  "enchantable while unequipped" item is `tir_StarterRubberSuit` (slotless, no keywords), which its equip script
  swaps for the real device.
- **Tight colours in DD NG (Expansion.esm).**
  - Catsuits: black/red/white only, Ebonite `zadNG_CatsuitLatex{Black,Red,White}_ID` (`A1001B`/`A10023`/`A10027`)
    and Leather `zadNG_CatsuitLeather*` (`A10003`/`A1000B`/`A1000D`), each with an `(Open)` version (the armoured sets use
    the Ebonite ones for both classes since 0.3.107).
  - Ballet boots: Tight black/red/white, Ebonite and Leather, long and short (e.g. `zadNG_BalletBootsEboniteRed_ID A200A4`).
    The current Soul-Goo boots use `zadx_catsuit_balletboots_black`, not the Tight one. Tight pony boots also exist in
    the same three colours.
  - Gloves: `zadx_catsuit_gloves_*` in all 16 colours. There's no Tight glove.
  - Hood `zadx_hood_rubber_openeyesmouth_*`: black, red, white, transparent.
  - So black/red/white is the only fully matching set.

## Unknowns to probe in-game first (resolved: the enchanter lists the slotless item, worn and unworn enchanting works, the
## enchantment shows in Active Effects and survives a re-lock; the armour rating of a slotless record is ignored)

1. Does the enchanting menu list armour with **no biped slots** (DD inventory devices have `BOD2 = 0`)?
2. Do a slotless item's armour rating and skill XP count? TIR's choice of an enchantment for the rating hints they may not.
3. What happens if a **worn, locked** device is enchanted? The enchanter replaces the instance, which may set off DD's
   `OnUnequipped` re-equip and quest-item handling.

Probe: a throwaway dev build where one Soul-Goo inventory item has `MagicDisallowEnchanting` removed and `ArmorCuirass`
added; check the enchanter with it unworn, then worn. Alternative quick check: `player.additem` TIR's
`tir_StarterRubberSuit` and see whether it is listed.

## Batch 1: enchantable set (built 0.3.102; scope narrowed to the armoured pieces in 0.3.105)

- Fix the mislabelled constants. Rename `ArmorClothingKeyword` to `MagicDisallowEnchanting` and add a real `ArmorClothing`.
  Decide per device whether the disallow keyword stays: keep it on rendered items and on everything outside the Soul-Goo
  set unless decided otherwise.
- Soul-Goo inventory items: drop `MagicDisallowEnchanting`, add slot-category keywords (catsuit `ClothingBody`/`ArmorCuirass`,
  gloves `ClothingHands`/`ArmorGauntlets`, boots `ClothingFeet`/`ArmorBoots`, hood `ClothingHead`/`ArmorHelmet`). No `EITM`.
- Update the verifiers to match. If probe 3 is bad, block enchanting while worn: keep the disallow keyword on the worn
  path, or document "enchant before locking".
- **Risks to handle:**
  - The enchantment lives on that one inventory instance. Destroy-on-remove, `AddItem` base-form swaps (evolution, colour
    changes) and UD `unlockRestrain` with destroy will drop it.
  - `EquipItem(baseForm)` may pick an unenchanted duplicate.
  - TIR requires *Equip Enchantment Fix* (Nexus 42839) because script-equipped enchantments can fail to apply; consider
    listing it as a requirement.

## Batch 2: heavy/light variants in red/black/white (built 0.3.103-0.3.106, minus crafting)

- New device records per colour × weight class, built on the Tight catsuit, Tight ballet boots, catsuit gloves and
  open hood of that colour. (Decided 0.3.107: Heavy and Light use the same Tight Ebonite models; the class differs only in stats.)
- Heavy/light: `BodyTemplate.ArmorType` Heavy/Light plus `ArmorHeavy`/`ArmorLight`, with armour keywords
  (`ArmorCuirass` etc.). Put the rating on whichever record probe 2 shows counts.
- Crafting recipes (COBJ), with workbench and materials still to be designed. New FormIDs go in `Data/FormIds.cs`, ranges
  in `docs/spec/conventions.md`.

## Improvement (tempering), deferred to crafting

Improvement (tempering) is deferred to the crafting batch (user decision). With the armour rating on the rendered
copy, a workbench improvement would land on the slotless inventory instance, which the game ignores, and it would not
carry over: DD replaces the rendered copy on every unlock and relock. Plan: when the forge recipes go in, add temper
COBJ recipes plus a script that copies the inventory item's improvement onto the worn rendered copy (SKSE
`WornObject.SetItemHealthPercent` by slot). Reading the inventory instance's improvement from script is reasoned,
unverified and needs an in-game probe first. Rejected: giving the inventory item a spare biped slot, because DD and UD
occupy most spare slots, another device in that slot would knock ours off, and DD would re-equip it in a loop.
