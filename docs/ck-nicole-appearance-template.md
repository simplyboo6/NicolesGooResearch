# Nicole's appearance: using a vanilla Nord female preset

This guide explains how Nicole's appearance works in Creation Kit (CK) and what to do if you want
to change it. It is written for someone who has never used CK before.

Nicole is `GooBelt_Nicole` (`0x000811`) in the tracked manual source
`assets/ck/GooBelt.esp`. Instead of a custom face, she uses a vanilla Nord female preset as her
**Template Data** with **Use Traits** ticked. Nothing is exported or packaged for her face: the
preset's own model and texture files live inside `Skyrim.esm`.

## What this pass does

- Nicole uses the vanilla preset `NordFemalePreset09` (`Skyrim.esm:0x10AB8D`) as her template.
- **Use Traits** is ticked, so the runtime borrows the preset's race, gender, height, weight,
  voice, death item, sounds, animation, and Character Gen data.
- No facegen NIF or DDS is generated, exported, or packaged. The preset's files ship inside
  `Skyrim.esm`'s BSA.
- Nicole's **Speed Mult** is 100, so she moves at the normal speed rather than standing frozen.

## Find Nicole in CK

1. Open the **Object Window** (`View → Object Window`).
2. Go to **Actors → Actor → Actor**.
3. Expand **Nord → Female** and select `GooBelt_Nicole`.
4. Double-click her to open the NPC dialog.

The exact tree depends on the CK build, but the path normally reads
**Object Window → Actors → Actor → Actor → Nord → Female → GooBelt_Nicole**.

## Set the Template Data

1. In the NPC dialog, open the **Traits** tab.
2. Find **Template Data**.
3. Set **Template** to `NordFemalePreset09` (`Skyrim.esm:0x10AB8D`).
4. Tick **Use Traits**.
5. Leave every other `Use ...` flag unticked: **Use Stats**, **Use Factions**, **Use
   SpellList**, **Use AI Data**, **Use AI Packages**, **Use Base Data**, **Use Inventory**, and
   **Use Script** must all stay off.
6. Do not tick **Is CharGen Face Preset** on Nicole. That flag belongs on presets, not on the
   NPC that uses one.

## Check the Stats tab

1. Open the **Stats** tab.
2. Set **Speed Mult** to `100`.

CK warns when Speed Mult is 0 because a value of 0 freezes the NPC in place. The scale is a
percentage: `100` is normal speed, `50` is half speed, and `0` means she cannot move at all.

Only **Use Traits** is ticked, not **Use Stats**. That matters: with **Use Stats** off, the
**Speed Mult** field on Nicole's own record is the value the game uses. If **Use Stats** were
ticked, the preset's stats would win and the Speed Mult field on Nicole would be ignored.

## What is inherited at runtime

With **Use Traits** ticked, Nicole inherits these from `NordFemalePreset09`:

| Inherited | Detail |
|---|---|
| Race | Nord (`Skyrim.esm:0x00013746`) |
| Gender | Female |
| Height and weight | The preset's values |
| Voice | Overridden to `FemaleSultry` by the build (see below) |
| Death item | The preset's death item |
| Sounds | The preset's sound set |
| Animation | The preset's animation set |
| Character Gen parts | Head parts, hair, eyes, and brows |
| Character Gen morphs | Face shape sliders |
| Character Gen tints | Skin tone and warpaint/tint layers |

CK will not save changes to **Character Gen Morphs** while **Use Traits** is ticked. That is
expected, not a bug: the morph values come from the preset and CK is protecting the template
relationship. Change the preset instead if you want a different face.

## Why there is no facegen

A custom NPC normally needs a `FaceGeom` NIF and a `FaceTint` DDS exported from CK. Nicole does
not, because her appearance comes entirely from a vanilla preset. `NordFemalePreset09` already
has its facegen files inside `Skyrim.esm`'s BSA, and the game loads them directly.

As a result, the build does not generate, stage, or package any `FaceGeom`/`FaceTint` files for
Nicole. There is nothing to lose when the manual source is rebuilt.

## Runtime voice

The vanilla `NordFemalePreset` records carry `MaleEvenToned` (`Skyrim.esm:0x00013AD2`) in
`Skyrim.esm`. Because **Use Traits** is active, that would become Nicole's runtime voice. The
build therefore adds an override of the selected `NordFemalePreset` record in `GooBelt.esp` with
its Voice Type set to `FemaleSultry` (`Skyrim.esm:0x00013AE0`). Nicole's own NPC record is also
set to `FemaleSultry`, so incidental spoken lines use a female voice.

If you swap to a template that is not one of the ten `NordFemalePreset` records, the build does
not override that template's voice; pick a female-voiced template or stay with a Nord female
preset. Custom dialogue is unvoiced and relies on Fuz Ro D-oh either way.

## Swap presets safely

1. In the **Traits** tab, open the **Template** dropdown.
2. Pick another `NordFemalePreset` entry.
3. Keep **Use Traits** ticked.
4. Leave the other `Use ...` flags unticked.
5. Press `Ctrl+S` to save `assets/ck/GooBelt.esp`.
6. Rebuild once with `tools/build-package.sh <version>`.

The verifier deliberately does not pin the template, so a different Nord female preset is
allowed. The build overrides whichever `NordFemalePreset` you select, giving it the female
`FemaleSultry` voice in the output plugin. Keep the speed and gameplay fields on Nicole's own
record unchanged.

## What NOT to touch

- **Is CharGen Face Preset**: leave it unticked on Nicole.
- **FormID `0x000811`**: do not delete or recreate the NPC.
- The placed reference `GooBelt_NicoleRef`: keep it persistent and initially disabled.
- Code-owned tabs and fields:
  - class and combat style;
  - stats other than Speed Mult;
  - AI data and AI packages;
  - factions;
  - inventory;
  - spells and perks;
  - outfit;
  - scripts.

Code applies those after the source is merged, so CK edits there are either overwritten or
ignored.

## Verification

First check the record:

```sh
dotnet run --project tools/GooBelt.Records -- --dump assets/ck/GooBelt.esp
```

The Nicole entry should show `template=10AB8D:Skyrim.esm templateFlags=Traits ... speed=100`.
The output also contains an override of `NordFemalePreset09` with `voice=013AE0:Skyrim.esm`
(FemaleSultry).

Then validate the source and build once:

```sh
dotnet run --project tools/GooBelt.Records -- --verify-source
tools/build-package.sh <version>
```

## In-game checklist

- Nicole renders with the preset face, with no dark or gray face.
- She moves normally rather than standing still.
- Her dialogue plays.
- Save and reload; the face, movement, and dialogue still work.

## Troubleshooting

| Symptom | Check |
|---|---|
| CK still warns about speed | Set **Stats → Speed Mult** to `100` on Nicole's base record, not on the placed reference, and make sure **Use Stats** is not ticked. |
| Character Gen Morphs changes will not save | Expected while **Use Traits** is ticked. Change the preset or accept the preset's morphs. |
| Wrong face | Confirm the **Template** is the preset you chose and that the source was saved and rebuilt. |
| Nicole will not move | Check that **Speed Mult** is not `0`. |

## House map marker note

`--repair-house-marker` is unrelated to Nicole's appearance. It only repairs the house map-marker
binding, and you only need it if the location's marker link regresses. For that repair see
`docs/ck-map-marker.md`; for the source layout and FormID rules see `assets/ck/README.md`.
