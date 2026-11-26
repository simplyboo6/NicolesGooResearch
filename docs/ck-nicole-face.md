# Nicole's appearance: exported face

This guide explains how Nicole's face works and what to do after changing it in Creation Kit
(CK). It keeps its old filename because other docs link to it.

Nicole is `GooBelt_Nicole` in the tracked manual source `assets/ck/GooBelt.esp`.
She has **no template** and no template flags. Her head parts, morphs and tints live on her own
record. They started as `NordFemalePreset09` (`Skyrim.esm:0x10AB8D`); since 0.3.146 she has
`HairFemaleNord17` (`0x0EAA74`), `HairColor04HoneyBlond` (`0x0A042E`) and the
`SkinHeadFemaleNord` head texture (`0x03B522`), with her own morphs and tints.

## Why she needs face files

An NPC without a template needs baked FaceGen files: a `FaceGeom` NIF and a `FaceTint` DDS named
after her FormID. A preset template does not avoid that: 0 of the 200 vanilla presets have
FaceGen files in the BSAs, and only 1 of 1602 vanilla NPCs with Use Traits pointing directly at an
NPC targets a preset.

If the files are missing or stale (do not match the head parts, morphs, tints or weight), the
game shows a dark-face mismatch.

## Tracked files

Both are lowercase and tracked in git; `build-package.sh` fails if either is missing:

- `assets/meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif`
- `assets/textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds`

Do not copy the `.tga` that CK also writes; the game does not use it.

## Exporting after a face change

1. Edit Nicole in CK (Object Window, Actors, Actor, select `GooBelt_Nicole`), then save the
   plugin.
2. Saving the plugin in CK writes the face files to MO2 `overwrite/` only while CKPE's
   `bDisableAutoFaceGen=false` (`[FaceGen]` in `CreationKitPlatformExtended.toml` in the game
   folder). On 2026-11-26 it was `true` and a save wrote no face files; after setting it to
   `false` the next export wrote both files to `overwrite/` (whether from a save or `Ctrl+F4`
   was not recorded). The 2026-11-07 note that a save wrote them despite `true` is unexplained.
3. To export without saving, select Nicole in the Object Window first and press `Ctrl+F4`. On
   this KDE desktop KWin intercepts it as the global "Switch to Desktop 4" shortcut; unbind that
   shortcut to use the hotkey.
4. Copy (do not move) from `overwrite/`:
   - `meshes/actors/character/FaceGenData/FaceGeom/GooBelt.esp/00000811.NIF` to the NIF path
     above, with a lowercase `.nif` name;
   - `Textures/Actors/Character/FaceGenData/FaceTint/GooBelt.esp/00000811.dds` to the DDS path
     above.
5. Rebuild once with `tools/build-package.sh <version>`, then delete the copies in MO2
   `overwrite/` once the new package is installed, so they do not mask a later package.

Any face, head-part or weight change requires re-copying both files.

## KS Hair look

The optional KS Hairdos option (`GooBelt - KS Hair.esp`, FOMOD folder `10 KS Hair`) ships its own FaceGen pair in
`assets/optional/ks-hair/`, which overwrites the Core pair at install. Re-export whenever Nicole's base face changes:

1. Run the build, then load the generated `build/GooBelt - KS Hair.esp` in CK together with `KS Hairdo's.esp`.
2. Select Nicole and press `Ctrl+F4`.
3. Copy both files from the MO2 `overwrite/` folder (CK writes them under a `GooBelt - KS Hair.esp/` folder) into
   `assets/optional/ks-hair/`, under the `GooBelt.esp/` folder names: `meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif`
   (lowercase `.nif`) and `textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds`. The game looks FaceGen up under the
   NPC's origin plugin (`GooBelt.esp`), so these are the correct names.
4. Delete the exported files from `overwrite/`.

The build verifier checks that the KS NIF embeds `0Nomi` and not `HairFemaleNord17` (and the Core NIF the reverse), which catches a stale export.

## Stats and what code owns

**Speed Mult** must be `100` on Nicole's own record (`0` freezes her). Do not delete or recreate
the NPC, and keep `GooBelt_NicoleRef` persistent and initially disabled. Code owns
class, combat style, stats other than Speed Mult, AI data and packages, factions, inventory,
spells/perks, outfit, scripts and her voice (`GooBelt_NicoleVoice`, `0x9A3`); CK edits to
those are overwritten.

## Verification

```sh
dotnet run --project tools/GooBelt.Records -- --verify-source
tools/build-package.sh <version>
```

`--verify-source` rejects a template on Nicole, and the build verifier checks she has no template,
no template flags and has head parts. Neither can tell whether the face files are stale; check
that in game.

## In-game checklist

- Nicole renders with a normal Nord face: no dark or gray face, no tint mismatch.
- She moves normally and her dialogue plays.
- Save and reload; the face, movement and dialogue still work.

## Troubleshooting

| Symptom | Check |
|---|---|
| Dark or gray face | The NIF/DDS are stale or missing: re-save in CK and re-copy both from `overwrite/`. |
| `Ctrl+F4` does nothing | KWin's "Switch to Desktop 4" shortcut; unbind it, with Nicole selected in the Object Window. |
| Nicole will not move | Check that **Speed Mult** is not `0`. |

For the house map-marker repair see `docs/ck-reference.md`; for the source layout and FormID
rules see `assets/ck/README.md`.
