# Manual CK residue

The definition of manual CK residue and the expected list are in `docs/spec/conventions.md` "Manual CK residue". This file
keeps the per-item workflow pointers. It is a maintainer document and is not shipped to players.
Open in-game checks for these items are in the "Open work" section of `PLAN.md`.

## Current residue

### 1. SEQ file — automated

`tools/GooBelt.Records` writes `build/seq/GooBelt.seq` from the plugin's Start Game Enabled quests,
and `tools/build-package.sh` requires and packages it. No SSEEdit/CK step is needed; if the quest
list changes, regenerate the plugin.

### 2. Exterior navmesh — conditional

Edits to the grid 37,10 navmesh are needed only if the farmhouse, stations or Nicole block NPC
pathing. Prefer adjusting placements or `L_NAVCUT` primitives; otherwise edit and finalize the
navmesh in CK (xEdit cannot generate a replacement). Workflow: `docs/ck-reference.md` (Navmesh).

### 3. Nicole appearance — exported face files

`assets/meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif` and
`assets/textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds` (lowercase, no TGA).
Nicole has no template, so the game needs these baked files, and they must match her head parts,
morphs, tints and weight exactly or the game shows a dark-face mismatch. After any face, head-part or
weight change, save the plugin in CK and copy the NIF and DDS from MO2 `overwrite/` to the paths
above: `docs/ck-nicole-face.md`.

### 4. Voice — not CK residue

Nicole's 108 response lines are voiced by generated `.fuz` files under
`assets/sound/voice/GooBelt.esp/GooBelt_NicoleVoice/`, made by `tools/generate-voice.sh` (`BUILDING.md`,
`tools/voice/README.md`); no CK voice step is required. The Wylandriah and guard lines this mod adds are still
unvoiced. Fuz Ro D-oh - Silent Voice is an accepted soft dependency that makes them readable and gives
responses a duration. Source:
[Fuz Ro D-oh](https://www.nexusmods.com/skyrimspecialedition/mods/15109).

### 5. Farmhouse placement — manual source

The exterior cell, placed references, furniture, lighting, clutter, interior cell, doors, navmesh and
map marker are authored in `assets/ck/GooBelt.esp` and copied into the generated ESP by the build;
there are no generated placeholder coordinates to copy back into code. Only the journal and Nicole
refs are code-enforced; the three code-visible stubs stay. Layout and flags: `assets/ck/README.md`;
how-to and repairs: `docs/ck-reference.md`.
