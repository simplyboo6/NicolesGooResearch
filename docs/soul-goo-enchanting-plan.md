# Soul-Goo set: enchanting facts and the open tempering design

Status: the armored Heavy and Light sets, their enchanting and their forge recipes are built; only tempering (improvement at a
workbench) is open. Authoritative text: `docs/spec/devices/soul-goo.md` ("Enchanting", "Armored sets", "Recipes"), `PLAN.md`
verified facts, TESTPLAN EN1-EN8, AR1-AR9, DI1.

## Open: tempering

With the armor rating on the rendered copy, a workbench improvement would land on the slotless inventory instance, which the
game ignores, and it would not carry over: DD replaces the rendered copy on every unlock and relock. Plan: add temper COBJ
recipes plus a script that copies the inventory item's improvement onto the worn rendered copy (SKSE
`WornObject.SetItemHealthPercent` by slot). Reading the inventory instance's improvement from script is reasoned,
unverified and needs an in-game probe first. Rejected: giving the inventory item a spare biped slot, because DD and UD
occupy most spare slots, another device in that slot would knock ours off, and DD would re-equip it in a loop.

## Facts the design rests on

- **Enchant options are keyword-gated.** Every learnable `EnchArmor*Base` ENCH in Skyrim.esm has a worn-restriction
  FLST of item keywords, e.g. Fortify Health lists `ArmorCuirass`, `ClothingBody`, `ArmorShield`, `ClothingNecklace`,
  `ClothingRing`; Muffle lists `ArmorBoots`, `ClothingFeet`. An item with none of these keywords has nothing to offer.
  Keyword IDs: `ArmorCuirass 0x06C0EC`, `ClothingBody 0x0A8657`, `ArmorLight 0x06BBD3`, `ArmorHeavy 0x06BBD2`.
- **Armor type does not affect enchantability.** Clothing is enchantable. `ArmorType` and `ArmorHeavy`/`ArmorLight`
  only matter for skill, perks and the weight class.
- **DD keeps the inventory device equipped while locked** (`DeviousDevicesNG/dist/scripts/source/zadEquipScript.psc:232-235`
  equips both inventory and rendered), so an enchantment on the slotless inventory item applies while worn.
- **The enchantment lives on one inventory instance.** Destroy-on-remove, `AddItem` base-form swaps and UD `unlockRestrain`
  with destroy drop it, and `EquipItem(baseForm)` may pick an unenchanted duplicate. Trapped in Rubber requires *Equip
  Enchantment Fix* (Nexus 42839) because script-equipped enchantments can fail to apply.
- **How Trapped in Rubber does it.** It does not support user enchanting: its catsuits keep `MagicDisallowEnchanting` and
  carry a fixed `EITM tir_RubberSuitArmor` on the inventory item (armor rating via enchantment, `DNAM 0`).
- **Tight colors in DD NG (Expansion.esm).**
  - Catsuits: black/red/white only, Ebonite `zadNG_CatsuitLatex{Black,Red,White}_ID` (`A1001B`/`A10023`/`A10027`)
    and Leather `zadNG_CatsuitLeather*` (`A10003`/`A1000B`/`A1000D`), each with an `(Open)` version; the armored sets use
    the Ebonite ones for both classes.
  - Ballet boots: Tight black/red/white, Ebonite and Leather, long and short (e.g. `zadNG_BalletBootsEboniteRed_ID A200A4`).
    Tight pony boots also exist in the same three colors.
  - Gloves: `zadx_catsuit_gloves_*` in all 16 colors. There is no Tight glove.
  - Hood `zadx_hood_rubber_openeyesmouth_*`: black, red, white, transparent.
  - So black/red/white is the only fully matching set.
