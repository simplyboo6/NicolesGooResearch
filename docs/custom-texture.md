# Custom belt texture — research and handoff

Date: 2026-11-02. Scope: replace DD's Lustrous Black padded-belt texture with a custom
smooth black latex texture. **Superseded 2026-11-07, then 0.3.55:** the shipped belt and bra
name DD's own Lustrous Black files and the mod ships no copies; see the first section below.

## Current shipped base (2026-11-07, revised 0.3.55)

**0.3.55:** the mod no longer ships copies of DD's Lustrous Black maps, the `latex_2` folder or
any ground NIF. `GooBelt_LatexBlackTS` (`00080C`) and `GooBelt_BraLatexBlackTS` (`00085A`) name
DD's own files, exactly as DD's records do (belt TS `000D62`, bra TS `05862A`):

- Belt: `devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds`, `beltPadded_ls_n.dds`,
  `beltPadded_ls_em.dds`; environment `devious\cubemaps\zad_chitin_e.dds`.
- Bra: `braPadded_ls_black_d.dds`, `braPadded_ls_n.dds`, `braPadded_ls_em.dds`, same environment.

The mod therefore requires an installed Devious Devices that contains
`textures\devious\devices\Naaitsab\lustrous\`. It still never replaces DD's own TextureSets, so
DD's items are unaffected. The Warded sets use mod-owned textures under `goobelt\warded1\`.

**Ground/inventory models:** the earlier statement that a patched NIF copy is required was wrong.
ArmorAddon alternates do not carry to the ARMO `WorldModel`, but ARMO world models have their own
`MO2S`/`MO4S` alternate textures (Mutagen `ArmorModel.Model.AlternateTextures`), as DD's own
Lustrous inventory items use. Each ARMO points at DD's `*_go.nif` and copies the entries from DD's
inventory record (verified in vanilla, in DD's records and in game on 0.3.54).

The text below this section is history from before 0.3.55.

## Superseded: copied-maps base (2026-11-07 to 0.3.54)

The belt and bra shipped DD's **Lustrous Black** maps, copied into the mod's own texture paths so
they can be customised later without touching DD:

- Belt source: `zadx_chastitybelt_ls_blackTS` (`000D62:Devious Devices - Expansion.esm`).
- Bra source: `zadx_chastitybra_ls_blackTS` (`05862A:Devious Devices - Expansion.esm`).
- Files copied from **Devious Devices upscaled** (the override winning in the MO2 load order):
  2048×2048 DXT5 12-mip diffuse, 1024×1024 DXT5 11-mip normal, 1024×1024 DXT1 11-mip env mask.
- `assets/textures/goobelt/latex_2/zad_chitin_e_001.dds` stays byte-identical to DD NG's
  `devious\cubemaps\zad_chitin_e.dds` (256×256 cubemap), which both Lustrous TS records use.

| Mod asset | Source (upscaled Lustrous Black) |
| --- | --- |
| `belt_latex_d.dds` | `beltPadded_ls_black_d.dds` |
| `belt_latex_n.dds` | `beltPadded_ls_n.dds` |
| `belt_latex_em.dds` | `beltPadded_ls_em.dds` |
| `bra_latex_d.dds` | `braPadded_ls_black_d.dds` |
| `bra_latex_n.dds` | `braPadded_ls_n.dds` |
| `bra_latex_em.dds` | `braPadded_ls_em.dds` |

Records, ground NIFs, and texture paths are unchanged (`GooBelt_LatexBlackTS` `00080C` /
`GooBelt_LatexBlackAA` `00080D`; `GooBelt_BraLatexBlackTS` `00085A` /
`GooBelt_BraLatexBlackAA` `00085B`). Only the DDS contents changed, so the ESP hash is
unchanged. Do not repoint the records at DD's shared `Naaitsab/lustrous` paths or edit those
files: that would retexture every DD Lustrous Black item.

### Future customisation (obsolete since 0.3.55; the files no longer exist)

Edit the six files in `assets/textures/goobelt/latex_2/` in place (GIMP, ImageMagick, or
texconv), keep the names and paths, and rebuild with `tools/build-package.sh <version>`. Keep
the formats and dimensions: diffuse/normal DXT5 (the normal alpha is the gloss mask), env mask
DXT1, with the same resolution and mip count. The TS/ARMA records and both ground NIFs pick the
files up automatically.

## Assumption

The belt is **female-only by design** (user decision 2026-11-02). The current rendered
model uses DD Expansion's `zadx_chastitybelt_Padded_ls_BlackAA` (`058633`), which has
only a female worn model. Male wearers will not render the belt. Do not change this
without an explicit request; the alternative is DD's unisex ebonite belt (`A20020`) or
a custom ArmorAddon with both genders.

## Current asset facts (verified)

- Rendered model: `Meshes/Devious/Devices/beltPadded_1.nif` (same padded mesh as the
  steel belt).
- ArmorAddon: `zadx_chastitybelt_Padded_ls_BlackAA` — `058633:Devious Devices -
  Expansion.esm`.
- Alternate texture names/indexes: `beltPadded:1` (index 1) and `beltPadded:2`
  (index 0), both pointing at TextureSet `000D62:Devious Devices - Expansion.esm`
  (`zadx_chastitybelt_ls_blackTS`).
- TextureSet `000D62` raw paths (relative to `Data\Textures`; **no** `textures\` prefix):
  - Diffuse `devious\devices\Naaitsab\lustrous\beltPadded_ls_black_d.dds`
  - Normal `devious\devices\Naaitsab\lustrous\beltPadded_ls_n.dds`
  - Environment mask/subsurface `devious\devices\Naaitsab\lustrous\beltPadded_ls_em.dds` (TX02)
  - Environment `devious\cubemaps\zad_chitin_e.dds` (TX05)
- Base DD files: 1024×1024, 11 mips; diffuse/emissive DXT1, normal DXT5.
  The installed "Devious Devices upscaled" replaces the diffuse with 2048×2048 DXT5.
- Normal map is tangent-space **DirectX** (green/Y inverted; flat = 128,128,255),
  DXT5; its alpha is the gloss/specular mask.
- The NIF default texture paths *do* include `textures\` (`textures\devious\devices\beltPadded_d.dds`);
  that is normal for NIF `BSShaderTextureSet` paths. TextureSet paths do **not**.

## What a custom texture needs

Target 2048×2048 (matches the upscaled setup):

| Map | Format | Colour space | Mipmaps | Notes |
| --- | --- | --- | --- | --- |
| Diffuse/albedo | BC1 if opaque, BC3/BC7 for quality | sRGB | 12 | no baked lighting |
| Normal + gloss | BC3/DXT5 (safe) or BC7 | linear | 12 | DirectX Y-; alpha = gloss/spec |
| Environment | reuse `zad_chitin_e.dds` | linear/sRGB | as supplied | cubemap; drives the shine |
| Environment mask (optional) | BC1/BC4 | linear | 12 | only if using `_em` |

Latex look: near-black diffuse, smooth normal with seams/creases only, high gloss in
the normal alpha, and the chitin cubemap for reflections. Do not bake highlights into
the diffuse.

## Application path (does not edit DD)

1. Put custom files under `textures/goobelt/latex_2/` in this mod. The environment mask
   and chitin cubemap are copied to `belt_latex_em.dds` and `zad_chitin_e_001.dds` so the
   package is self-contained.
2. Generate a `TextureSet` `GooBelt_LatexBlackTS` with `Diffuse`
   (`goobelt\latex_2\belt_latex_d.dds`), `NormalOrGloss`
   (`goobelt\latex_2\belt_latex_n.dds`), `EnvironmentMaskOrSubsurfaceTint`
   (`goobelt\latex_2\belt_latex_em.dds`) and `Environment`
   (`goobelt\latex_2\zad_chitin_e_001.dds`). Paths are relative to `Data\Textures`;
   never prefix them with `textures\`, never use forward slashes, and match the
   on-disk case (Linux/Proton is case-sensitive).
3. Generate an `ArmorAddon` `GooBelt_LatexBlackAA` copied from `058633` (female model,
   `beltPadded_1.nif`). The source has **empty `SkinTexture`** and puts the texture set
   in the **WorldModel.Female.Model.AlternateTextures** entries `beltPadded:1` (index 1)
   and `beltPadded:2` (index 0). Copy those entries and point both at the new
   TextureSet; keep the male model empty. Setting only `SkinTexture` will not work.
4. Point the rendered belt's `Armature` at the new ArmorAddon.
5. (Superseded: use ARMO world-model alternate textures, see above.) Generate a custom ground model `goobelt\beltPadded_go_black.nif` from DD's
   `beltPadded_go.nif` and remap its four `BSShaderTextureSet` paths to the custom
   assets. The ARMO `WorldModel` (inventory preview and dropped model) cannot use
   ArmorAddon alternate textures, so a NIF copy was assumed to be required (wrong; see the 0.3.55 note
   above). Both the inventory and
   rendered armors use this ground model.
6. Never replace DD's `000D62` TextureSet or the DD texture path in the final mod; that
   retextures every DD Lustrous Black item. Use it only as a diagnostic.

The ground-model texture paths are length-preserving replacements because the NIF stores
them as length-prefixed `SizedString` values. `tools/patch-belt-ground-model.py` performs
the replacement and rejects any path pair whose byte lengths differ.

A Mutagen spike has already written and re-read a TextureSet plus an ArmorAddon with
custom alternate textures successfully; the generator can create these records when
the custom art is ready.

## Root cause and final non-global build (0.1.14/0.1.17)

**Root cause found in the records (2026-11-02):** our custom `000D62` override used
`textures/goobelt/...` and `Textures/devious/...`. A TextureSet path is already relative
to `Data\Textures`, so the game looked for `Data\Textures\textures\...` (and, on
Linux, wrong case). DD's own `000D62`, Nye's Latex Pack 2's TextureSets and the files on
disk all use paths relative to `Textures` (DD: `devious\devices\...`; Nye:
`NyesLatexPack2\...` with the file at `textures/NyesLatexPack/...`). This also explains
why the reference-path diagnostic made **both** DD's and our belt purple: our "reference"
paths still had the prefix/case error. 0.1.14 sets:
`goobelt\latex_2\belt_latex_{d,n}.dds`, `devious\devices\Naaitsab\lustrous\beltPadded_ls_em.dds`
and `devious\cubemaps\zad_chitin_e.dds`.

The generated Gemini art (research artifact, not committed)
was processed as follows:

- Diffuse brightened ×3.6: mean 4.35/255 versus the reference 4.43/255 (still near-black).
- `assets/textures/goobelt/latex_2/belt_latex_d.dds`: 2048×2048 DXT5, 12 mips.
  (0.1.10 re-exported the diffuse as DXT5; the final file is the DXT5 work copy.)
- Normal RGB + gloss alpha: 2048×2048 DXT5, 12 mips, in
  `assets/textures/goobelt/latex_2/belt_latex_n.dds`. The generated gloss is a
  binary UV mask (material islands = white), so the result is **uniform high gloss**
  on the belt, not a varying roughness map.
- **0.1.14 global diagnostic succeeded in-game:** both DD's and GooBelt rendered black,
  proving the path fix and the custom DDS (it deliberately used the global `000D62`
  override). Package `build/GooBelt-Phase1-Test-0.1.14.zip` (SHA-256 `356b7657...`).
- **0.1.15/0.1.16 were invisible:** 0.1.15 copied the source ARMA field-by-field and did not render; 0.1.16 incorrectly changed the ARMA model path to `Meshes/Devious/Devices/beltPadded_1.nif`. ArmorAddon model paths are relative to `Data\Meshes`, and the source raw path is `Devious\Devices\beltPadded_1.nif` (no `Meshes\`). 0.1.17 deep-copies DD `058633` and remaps only the alternate textures; the ARMA should now render.
- **0.1.17 is the final non-global build:** custom `GooBelt_LatexBlackTS` (00080C) and
  female-only `GooBelt_LatexBlackAA` (00080D) deep-copied from DD `058633`, preserving the
  source `Model.Data` (12 bytes) and `WorldModel.Female.Model.AlternateTextures`
  (`beltPadded:1` index 1, `beltPadded:2` index 0). No `000D62` override; DD's belt keeps
  DD's texture. `GenderedItem<Model>` constructor order is **male, female**. FormIDs
  000803-00080A are unchanged from 0.1.14 (TS/ARMA added after existing records), so the
  existing save should still resolve the belt forms.
- Rebuild: `tools/build-package.sh 0.1.17` (last archive SHA-256 `60ad33fc...`); verifier
  `PASS: 231 checks`; ESP `2c2e3bf...`. Older 0.1.4-0.1.13 packages are historical.
- Packaging: `tools/build-package.sh` generates the ESP, compiles scripts, stages templates/assets, zips, and verifies the archive ESP hash. The 0.1.13 archive once shipped the old 0.1.12 ESP; the script prevents that.


## Tooling on this machine

- **GIMP 3.0.4** with the built-in `file-dds` plugin: paint/edit, BC1/BC2/BC3/BC4/BC5
  save (BC7 decode only), mipmaps. Best for UV work and DXT5 normal-map touch-up.
  For BC7 export use `gimp-dds-tools` (texconv-backed) or texconv directly.
- **ImageMagick 7.1.1** (`convert`): tested writing valid mipmapped DXT1/DXT5 DDS
  (`-define dds:compression=dxt1|dxt5 -define dds:mipmaps=12`). Good for batch/procedural
  work, less control over normal-map colour-space flags.
- **texconv** (Microsoft DirectXTex) under Wine: recommended if BC7 and explicit
  `-srgbi`/`-srgbo` / `-m 12` control are needed. Not installed yet; download the
  Windows release and run with the existing Wine prefix.
- Not installed: Pillow, `nvcompress`, `compressonatorcli`, `toktx`.

## Reference pack for an image model

Generated under `build/texture-research/reference/` during research (not committed; derived from the
installed DD textures, do not commit). A neutral-named pack is zipped as
`build/texture-research/latex-material-reference.zip`:

- `reference/uv_reference.png` — brightened ×8 to reveal UV islands/seams; use this as
  the structural reference.
- `reference/dark_reference.png` — true near-black diffuse.
- `reference/normal_reference.png` — existing normal/gloss reference.
- `reference/env_reference.png` — environment mask reference.
- `TEXTURE-PROMPT.txt` — neutral prompt (no mod-specific or explicit context).

The prompt is deliberately neutral so general image models will accept it. It asks for
a black latex material atlas for a fantasy clothing/armor gear item, not the specific
garment. If the model accepts only one image, use `uv_reference.png`.

Prompt for the image model:

> Create a 2048×2048 game-ready material texture atlas for a black latex/rubber panel
> used on a fantasy clothing/armor gear item.
>
> Use the attached reference only as a UV/layout and seam guide: preserve the existing
> UV island placement, panel seams, strap/plate proportions and openings exactly. Do
> not add, remove, move or reshape straps or hardware.
>
> Style: smooth, deep black latex with a soft satin sheen; near-black base (#050506),
> subtle micro-grain, smooth broad highlight gradients, crisp panel seams, very light
> edge wear. No dirt, scratches, leather grain, metal, text or logos. Do not bake
> lighting, shadows or reflections into the diffuse.
>
> Output a flat albedo/diffuse texture, 2048×2048 sRGB PNG. If possible, also produce a
> matching tangent-space normal map (DirectX, Y-negative/green inverted, flat neutral
> 128,128,255, no baked lighting) and a grayscale gloss map (white = glossy latex,
> black = matte seams).
>
> Negative prompt: text, logos, watermarks, baked lighting, shadows, reflections,
> metallic, leather grain, dirt, scratches, extra straps, changed UV layout, blurry,
> low resolution, cropped.
>
> Delivery: return one ZIP named exactly `latex-material-textures.zip` containing
> `latex_material_d.png`, `latex_material_n.png` (or a height/bump fallback),
> `latex_material_g.png` and a short `README.txt`. The ZIP is the deliverable; do not
> return only inline images. If your interface cannot zip, create the folder and
> compress it to that ZIP before replying; if that is impossible, say which step
> failed and provide the PNGs as a fallback.

If the model cannot produce a correct normal map, give us a height/bump or grayscale
gloss image instead; the normal map can be generated from it with GIMP/texconv.

## Goo-Steel Chastity Bra (2026-11-06, historical)

> The shipped bra now uses the Lustrous Black maps in **Current shipped base** above. This
> section records the abandoned 0.3.45 generated-art path.

The bra uses the **Steel Chastity Bra (Padded)** textures as the Gemini/`agy` input, matching
how the belt was produced. Do not transform the Lustrous Black bra set.

Source records/assets:

- Base ingredient: `zad_braPaddedInventory` (`01775A:Devious Devices - Integration.esm`).
- ARMA template: `zadx_chastitybra_Padded_LS_BlackAA` (`0012D3:Devious Devices - Expansion.esm`),
  used only for its female-only model and `braPadded` index-0 alternate texture.
- Worn model: `Devious\Devices\braPadded_1.nif`.
- Ground model: `Devious\Devices\braPadded_go.nif`.
- Texture source: `textures\devious\devices\braPadded_d/n/em.dds` from the Steel Chastity Bra
  (Padded); prefer the highest-resolution installed variants.

`agy` (Antigravity CLI) is the current local CLI; the old `gemini` CLI is ineligible. The
**diffuse** is the only map that needs a Gemini/`agy` transform; the source Steel Chastity Bra
(Padded) normal and gloss/env mask are authoritative. Asking the model for a fresh gloss map
produced a high-gloss white mask (mean 0.574 versus the belt's 0.057) and a silver-looking bra.
Do not ask Gemini for the gloss map.

Normal maps are data textures, not beauty renders. Image models often return a black textured
object on a purple field instead of a normal map. Use the source Steel Chastity Bra (Padded)
normal map and do not rely on Gemini for normals; the source normal already has the correct UV
layout and gloss alpha.

Prepare reference PNGs:

```bash
mkdir -p build/texture-research/bra/source build/texture-research/bra/manual-output
convert "…/Devious Devices upscaled/textures/devious/devices/braPadded_d.dds" build/texture-research/bra/source/braPadded_d.png
convert "…/Devious Devices for SE-AE-VR/textures/devious/devices/braPadded_n.dds" build/texture-research/bra/source/braPadded_n.png
convert "…/Devious Devices upscaled/textures/devious/devices/braPadded_em.dds" build/texture-research/bra/source/braPadded_em.png
```

Write the manual prompt to `build/texture-research/bra/MANUAL-PROMPT.txt`: matte near-black
goo-steel latex, source UV/seam preservation, and an explicit instruction **not** to generate a
gloss/environment mask. Then run:

```bash
agy --model gemini-3.8-flash-high --effort high --mode accept-edits \
  --dangerously-skip-permissions --add-dir "$PWD" \
  --print="Read build/texture-research/bra/MANUAL-PROMPT.txt and follow it exactly. Use the Steel Chastity Bra (Padded) reference PNGs in build/texture-research/bra/source/. Use the image generator. Save the diffuse (and optional normal) under build/texture-research/bra/manual-output/ exactly as specified. Do NOT generate or save a gloss/environment mask. Verify each output with identify and report dimensions and file paths."
```

Convert the diffuse and reuse the source normal/gloss. Note that `-alpha off` must come **before**
`-resize`, otherwise ImageMagick premultiplies the normal RGB by the gloss alpha and darkens it:

```bash
convert build/texture-research/bra/manual-output/bra_latex_d.png \
  -define dds:compression=dxt5 -define dds:mipmaps=12 assets/textures/goobelt/latex_2/bra_latex_d.dds
convert build/texture-research/bra/source/braPadded_n.png -alpha off -resize 2048x2048 \
  \( build/texture-research/bra/source/braPadded_em.png -resize 2048x2048 \) \
  -compose CopyOpacity -composite \
  -define dds:compression=dxt5 -define dds:mipmaps=12 assets/textures/goobelt/latex_2/bra_latex_n.dds
convert build/texture-research/bra/source/braPadded_em.png -resize 1024x1024 \
  -define dds:compression=dxt1 -define dds:mipmaps=11 assets/textures/goobelt/latex_2/bra_latex_em.dds
```

Copy `braPadded_go.nif` to `assets/meshes/goobelt/braPadded_go_black.nif` and patch it with
`tools/patch-bra-ground-model.py`. The four equal-length replacements are:

- `textures\devious\devices\braPadded_d.dds` → `textures\goobelt\latex_2\bra_latex_d.dds`
- `textures\devious\devices\braPadded_n.dds` → `textures\goobelt\latex_2\bra_latex_n.dds`
- `textures\devious\devices\braPadded_em.dds` → `textures\goobelt\latex_2\bra_latex_em.dds`
- `textures\devious\cubemaps\zad_shinydull_e.dds` → `textures\goobelt\latex_2\zad_chitin_e_001.dds`

Final records: `GooBelt_BraLatexBlackTS` (`00085A`) and `GooBelt_BraLatexBlackAA` (`00085B`).
Do not override DD's own bra texture globally.

## Programmatic steel-to-latex conversion (historical, 2026-11-06)

This pipeline produced the 0.3.45 Goo-Steel bra textures. It is no longer the shipped asset
base (see **Current shipped base** above); `tools/convert-goo-latex-textures.py` was deleted in
0.3.55. The Goo-Steel belt textures were the style reference and
the original Steel Chastity Bra (Padded) maps were the target. Point `--target-*` at the maps of
a different steel device to reuse it.

Example (the current bra inputs are in `build/texture-research/matched-latex/source/target/`):

```bash
python3 tools/convert-goo-latex-textures.py \
  --reference-d assets/textures/goobelt/latex_2/belt_latex_d.dds \
  --reference-n assets/textures/goobelt/latex_2/belt_latex_n.dds \
  --reference-em assets/textures/goobelt/latex_2/belt_latex_em.dds \
  --target-d path/to/steel_d.dds \
  --target-n path/to/steel_n.dds \
  --target-em path/to/steel_em.dds \
  --output-dir build/texture-research/device \
  --prefix device_latex --write-dds
```

Transformations:

- **Diffuse:** flat reference-interior colour plus a tiny amount of reference-interior noise
  (default). The tool samples the belt's interior mean/noise from the reference diffuse and
  fills the target UV islands with that material; this removes the steel texture and matches the
  belt's smooth, nearly single-colour latex. `--diffuse-mode tone` keeps the older blur +
  per-channel tone-map mode.
- **Normal:** the target normal RGB is flattened to the reference belt normal's covered-region
  mean/std-dev (the belt normal is much flatter than the steel source). The covered-region
  alpha/gloss is flattened to the reference belt normal's nonzero median (230/255 for the
  current belt); background alpha stays 0. `--normal-rgb keep` disables the RGB flattening.
- **Env/gloss:** luminance mean/max map to the reference belt env, then multiplied by
  `--env-scale`. The default `0.30` is the current bra setting: 40% darker, then a further 50%
  darker than the matched reference. Use `--env-scale 1.0` for a closer belt match on future
  devices, or adjust per device.

The tool writes PNGs and, with `--write-dds`, DXT5/DXT5/DXT1 DDS files with the correct mip
counts. The normal DDS is composed in two steps so ImageMagick does not premultiply and darken
the normal RGB.

The earlier Gemini/`agy` path was abandoned for the 0.3.45 generated assets: it produced a
high-gloss white env mask and unreliable normals. The prompt notes above are retained as
research history only. The generated steel-to-latex look was itself superseded in `0.3.46` by
the DD Lustrous Black base.

Historical generated-art build: `0.3.45` (verifier PASS 688, 15 PEX). Lustrous Black build:
`0.3.46` (verifier PASS 688, 15 PEX; same ESP hash as `0.3.45`).

## Sources consulted

- Beyond Skyrim Arcane University, DDS data format / BC1/BC3/BC7 and mipmaps:
  https://wiki.beyondskyrim.org/wiki/Arcane_University:DDS_Data_Format
- Beyond Skyrim Arcane University, baking / DirectX Y-, MikkTSpace:
  https://wiki.beyondskyrim.org/wiki/Arcane_University:Baking
- Creation Kit wiki, Model Data / alternate textures:
  https://skyrimck.uesp.net/wiki/Model_Data
- Creation Kit wiki, Texture Sets workshop:
  https://tesalliance.org/forums/index.php?/topic/6866-guest-workshop-texture-sets/
- True PBR texture slots / sRGB vs linear:
  https://modding.wiki/en/skyrim/developers/community-shaders/true-pbr-home
- GIMP DDS tools:
  https://github.com/MK-HATERS/gimp-dds-tools
