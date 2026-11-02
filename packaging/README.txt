Goo Resistant Chastity Belt — Phase 1 test build @VERSION@
======================================================

Install: add this archive/folder in MO2 and enable it after:
  Skyrim.esm
  SexLab.esm
  Devious Devices - Assets.esm
  Devious Devices - Integration.esm
  Devious Devices - Expansion.esm   (assets only; not a master)
  UnforgivingDevices.esp

Contents:
  GooBelt.esp
  Scripts/GooBelt_InitScript.pex
  Scripts/GooBelt_BeltRenderScript.pex
  Scripts/GooBelt_EquipScript.pex
  textures/goobelt/latex_2/belt_latex_d.dds
  textures/goobelt/latex_2/belt_latex_n.dds

This build uses a **non-global** texture: GooBelt now has its own
TextureSet `GooBelt_LatexBlackTS` and female-only ArmorAddon
`GooBelt_LatexBlackAA` (copied from DD `058633`, including the
`beltPadded:1`/`beltPadded:2` alternate-texture entries). It does **not**
override DD `000D62`, so DD's Black Lustrous belt keeps DD's texture.
FormIDs 000803-00080B are unchanged from 0.1.14; the new TS/ARMA are
00080C/00080D. This build deep-copies DD 058633 and remaps only its two alternate textures.
ArmorAddon model paths are relative to `Data\Meshes`: the source path is
`Devious\Devices\beltPadded_1.nif` (do not add a `Meshes\` prefix).

Full test plan: TESTPLAN.txt
Log: .../Documents/My Games/Skyrim Special Edition/Logs/Script/Papyrus.0.log

Quick smoke test
----------------
1. In console: help "Goo Resistant Chastity Belt"
   player.additem <FormID from help> 1
   Equip the belt. It should render in the custom black latex texture.
2. Also equip DD's Black Lustrous Chastity Belt (Padded); it should keep its
   normal DD black appearance, NOT the GooBelt texture.
3. Try struggle / cut / lockpick. None should be usable; durability should not drop.
4. help "Soul Key"; player.additem <FormID> 1. Use the key unlock in the device menu.
5. Forge recipes: Steel Chastity Belt (Padded) + Concentrated Black Goo -> belt;
   Black Soul Gem + Iron Ingot -> Soul Key.
6. With the belt on, trigger Abadon goo and Purified Goo. Anal/vaginal plugs and
   vaginal piercings should be blocked; nipple piercings should still be possible.
7. Save, reload, and confirm the belt is still locked and the Soul Key still removes it.
8. Check Papyrus.log for GooBelt errors.

Notes:
- The belt is a quest device tagged with zad_QuestItem; normal DD/UD removal is refused.
- The token is registered with UD by GooBelt_InitScript shortly after load.
- DD MCM "Debug -> Remove All Devices" is expected to remove the belt (debug path).
- This is a loose test build; FOMOD packaging is Phase 4.
