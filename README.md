# Nicole's Goo Research

A devious Skyrim SE/AE add-on for **Devious Devices NG** and **Unforgiving Devices**.

## Features

- **New special devices.** Designed to keep you safe when delving ruins.
- **New quests.** Start by speaking to a guard while wearing restraints, or Wylandriah in Riften.

For spoilers and additional information check [`docs/spec/README.md`](docs/spec/README.md). 


## Acknowledgements
* Mutagen - This provides a programmatic way to build mods. Without this the mod would not have been possible with the time I have.
* Unforgiving Devices - A mod that brought me back to Skyrim adult mods and provides an excellent API to build upon.
* Qwen3-TTS (Alibaba Qwen team, Apache-2.0) - Nicole's synthetic voice is designed from a text description with the VoiceDesign model and spoken with the Base model. No real person's voice is cloned.
* Devious Devices and Devious Cursed Loot - The base mod and quests provided by this mod have been a massive inspiration.

## Requirements

**Required**

- Skyrim SE/AE with SKSE64. Address Library for SKSE Plugins is needed by the optional Tempering plugin, and Devious Devices NG and Unforgiving Devices normally need it too.
- PapyrusUtil.
- SexLab.
- Devious Devices NG, plus the Devious Devices SE/AE 5.2 assets (the Goo-Steel and Warded items
  use its Lustrous textures and `_go` meshes; the mod ships no Devious Devices files).
  `Devious Devices - Expansion.esm` must be the Devious Devices NG version: the Black Soul-Goo
  items use its Black Ebonite devices. Unforgiving Devices masters it too.
- Unforgiving Devices.
- Fuz Ro D-oh: silent lines for the guards and Wylandriah. Their added dialogue lines have no voice files and need it to play. Nicole's own lines are voiced.
- Skyrim's Dawnguard, HearthFires and Dragonborn DLC (included with SE/AE): the Dawnguard commentary, Nicole's Dragonborn spells, and the adoption and house topics of the marriage (HearthFires).

**Optional**

- Devious Curses: Guard visibility and the Warding Charm.
  Without Devious Curses the warded devices don't make sense.
- KS Hairdos SSE (`KS Hairdo's.esp`): only for the installer's "KS Hairdos hair" option (step "Nicole's hair"), which installs the optional patch `GooBelt - KS Hair.esp` and gives Nicole the KS Hairdos hair "0Nomi". The default is "Vanilla hair". `GooBelt.esp` does not master it; the patch does.
- powerofthree's Papyrus Extender: puts back plugs and piercings removed from under the Warded belt or bra (for example by the Devious Curses Magic Key). Also needed, with Devious Interests, for the armored Soul-Goo catsuits to stay worn.
- Devious Interests (`DeviousInterests.esp`): detected at runtime; only changes how the armored Soul-Goo catsuits are kept on (with powerofthree's Papyrus Extender).
- Tempering support (installer option, SKSE plugin `GooBeltNative.dll`): needs the SKSE64 build for your game version and Address Library for SKSE Plugins; Skyrim SE 1.5.97 and AE 1.6.x, not VR. Built with CommonLibSSE, which is linked into the DLL (nothing to install; licenses in `SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt`).
- Nether's Follower Framework (`nwsFollowerFramework.esp`): detected at runtime; its Elope and Divorce options with Nicole (without it neither happens), and the installer's voice option for Nicole's NFF lines.
- Devious Lore (`Devious Lore.esp`): only for the installer's voice option for Nicole's Devious Lore lines.
- SexLab Romance (`SexLab Romance.esp`): only for the installer's voice option for Nicole's SexLab Romance lines.

Nicole's own lines and her lines for Unforgiving Devices dialogue are optional installer voice choices on the "Nicole's voice" page (Core voice and Unforgiving Devices); Devious Lore, SexLab Romance and NFF have matching choices there too. Unchecking a choice only omits its voice files.

Load the mod after `Skyrim.esm`, `Dawnguard.esm`, `HearthFires.esm`, `Dragonborn.esm`, `SexLab.esm`, `Devious Devices - Assets.esm`,
`Devious Devices - Integration.esm`, `Devious Devices - Expansion.esm` and `UnforgivingDevices.esp`
(its masters, in that order).

## Docs

- [`docs/spec/README.md`](docs/spec/README.md): quest stages, dialogue and FormIDs.
- [`packaging/TESTPLAN.txt`](packaging/TESTPLAN.txt): the shipped ~35-minute in-game smoke test; [`docs/testplan-full.txt`](docs/testplan-full.txt): the detailed regression plan with the console and debug commands.
- [`BUILDING.md`](BUILDING.md): building on Linux.
- Version and build history: git commit messages (`git log`, `git show`).

## AI use

The mod is **heavily AI-assisted**. However, writing and design are human.

- **By hand:** the design and gameplay decisions, the writing, the Creation Kit work
  (farmhouse, map marker, Nicole's appearance), play-testing and review.
- **By AI:**
  - the Mutagen record generator and all Papyrus scripts
  - the procedural Warded textures (code, not an image model)
  - the verifier, the build tooling and CI
  - the docs

## License

Nicole's Goo Research is released under the [MIT License](LICENSE).

The license covers this repository's own work. It does not cover:

- Skyrim, Devious Devices, Unforgiving Devices, Devious Curses or any other mod this one needs. None of their files are included.
- The third-party libraries linked into the optional `GooBeltNative.dll`, which keep their own licenses (`native/THIRD-PARTY-NOTICES.txt`, shipped as `SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt`).
- The compile-only stubs in `Scripts/Compat/`, which only restate other mods' and the base game's script signatures so this mod compiles. They are never packaged.
