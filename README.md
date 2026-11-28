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
- Skyrim's Dawnguard and Dragonborn DLC (included with SE/AE): some of Nicole's spells.

**Optional**

- Devious Curses: Guard visibility and the Warding Charm.
  Without Devious Curses the warded devices don't make sense.
- Fuz Ro D-oh: Wylandriah's and the guards' added lines are unvoiced. Without it those lines may skip or take a long time. Nicole's own lines are voiced and do not need it.
- KS Hairdos SSE (`KS Hairdo's.esp`): only for the installer's "KS Hairdos hair" option (step "Nicole's hair"), which installs the optional patch `GooBelt - KS Hair.esp` and gives Nicole the KS Hairdos hair "0Nomi". The default is "Vanilla hair". `GooBelt.esp` does not master it; the patch does.
- powerofthree's Papyrus Extender: puts back plugs and piercings removed from under the Warded belt or bra (for example by the Devious Curses Magic Key). Also needed, with Devious Interests, for the armored Soul-Goo catsuits to stay worn.
- Devious Interests (`DeviousInterests.esp`): detected at runtime; only changes how the armored Soul-Goo catsuits are kept on (with powerofthree's Papyrus Extender).
- Nether's Follower Framework (`nwsFollowerFramework.esp`): its Elope and Divorce options with Nicole. Without it neither happens.
- SexLab Romance (`SexLab Romance.esp`): only for the installer's voice option for its dialogue.
- Tempering support (installer option, SKSE plugin `GooBeltNative.dll`): needs the SKSE64 build for your game version and Address Library for SKSE Plugins; Skyrim SE 1.5.97 and AE 1.6.x, not VR. Built with CommonLibSSE, which is linked into the DLL (nothing to install; licenses in `SKSE/Plugins/GooBeltNative-THIRD-PARTY-NOTICES.txt`).
- Devious Lore (`Devious Lore.esp`): Nicole's voice for Devious Lore: optional installer choice, needs `Devious Lore.esp`.
- SexLab Romance (`SexLab Romance.esp`): Nicole's voice for SexLab Romance: optional installer choice, needs `SexLab Romance.esp`.
- Nether's Follower Framework (`nwsFollowerFramework.esp`): the Elope and Divorce paths with Nicole, which are detected at runtime. Nicole's voice for NFF: optional installer choice, needs `nwsFollowerFramework.esp`.
- Unforgiving Devices (required): its dialogue lines that Nicole speaks are voiced in the core install; there is no choice to make.

Load the mod after `Skyrim.esm`, `Dawnguard.esm`, `Dragonborn.esm`, `SexLab.esm`, `Devious Devices - Assets.esm`,
`Devious Devices - Integration.esm`, `Devious Devices - Expansion.esm` and `UnforgivingDevices.esp`
(its masters, in that order).

## Docs

- [`docs/spec/README.md`](docs/spec/README.md): quest stages, dialogue and FormIDs.
- [`packaging/TESTPLAN.txt`](packaging/TESTPLAN.txt): the shipped ~35-minute in-game smoke test; [`docs/testplan-full.txt`](docs/testplan-full.txt): the detailed regression plan with the console and debug commands.
- [`BUILDING.md`](BUILDING.md): building on Linux.
- [`CHANGELOG.md`](CHANGELOG.md): build history.

## AI use

The mod is **heavily AI-assisted**. However, writing and design are human.

- **By hand:** the design and gameplay decisions, the writing, the Creation Kit work
  (farmhouse, map marker, Nicole's appearance), play-testing and review.
- **By AI:**
  - the Mutagen record generator and all Papyrus scripts
  - the procedural Warded textures (code, not an image model)
  - the verifier, the build tooling and CI
  - the docs
