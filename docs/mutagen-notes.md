# Mutagen and record-tool notes

Working notes for the records tool. The purpose is to stop rediscovering the same Mutagen and
Skyrim record behavior every session. Add a fact here only after a build, probe, or dump has
confirmed it; label anything else "reasoned, unverified".

## Environment

- .NET SDK pinned by `global.json` (installed at `~/.dotnet/dotnet` on this box); `dotnet` may not be on `PATH`.
- `Mutagen.Bethesda.Skyrim` 0.54.4. It requires net9/net10; net8 is incompatible.
- Records tool: `tools/GooBelt.Records` (`net10.0`).
- Game source: `GOOBELT_SKYRIM_SOURCE`; fallback `tools/deps/Skyrim.esm`, then `../Skyrim.esm`.
- Devious Devices source: `GOOBELT_DD_SOURCE`; fallback
  `tools/deps/DeviousDevicesNG/Devious Devices - Expansion.esm`.

## Records-tool commands

Build, quick-check, `NO_PACKAGE` and release-gate commands are in `BUILDING.md`.

```sh
# Focused record dump (omit the area list to print every section)
dotnet run --project tools/GooBelt.Records -- --dump-area npcs,packages build/GooBelt.esp
dotnet run --project tools/GooBelt.Records -- --dump [plugin]

# Regenerate Scripts/Source/GooBelt_FormIds.psc (the verifier fails when it is stale)
dotnet run --project tools/GooBelt.Records -- --write-papyrus-ids [path]

# Verify an ESP without rebuilding
dotnet run --project tools/GooBelt.Records -- --verify build/GooBelt.esp

# Validate the CK manual source (other source flags: assets/ck/README.md)
dotnet run --project tools/GooBelt.Records -- --verify-source assets/ck/GooBelt.esp
```

Use `--dump` only when debugging or when record-level detail is asked for; do not write ad-hoc
Mutagen projects or reload `Skyrim.esm` for routine checks.

`--dump-area` accepts a comma-separated subset of:

`quests`, `armors`, `armor-addons`, `textures`, `dialogue`, `npcs`, `factions`,
`voice-types`, `packages`, `locations`, `cells`, `globals`, `all`.

## Verified record behavior

- **ModKey/filename:** Mutagen refuses to write a plugin whose filename does not match its
  `ModKey`. The manual source must be named exactly `GooBelt.esp`.
- **TextureSet paths:** paths are relative to `Data\Textures`. Do not include a `textures\`
  prefix; use backslashes and match on-disk case (Linux/Proton is case-sensitive).
- **ARMO `WorldModel`:** this is the inventory-preview and ground model. ArmorAddon alternate
  textures do not carry to it, but an ARMO world model has its own `MO2S`/`MO4S` alternate
  textures (Mutagen `ArmorModel.Model.AlternateTextures`). Point it at DD's `_go` mesh and copy the
  alternate entries from DD's inventory ARMO, with `NewTexture` set to our texture set. Verified
  in vanilla, in DD's own records, and in game on 0.3.54. No patched NIF is needed.
- **NPC appearance:** Nicole has no template; appearance and race come from the source NPC plus
  her exported FaceGen files. The build owns voice, class, combat style, stats, flags, factions,
  spells/perks, AI, packages, outfit, scripts, and quest bindings.
- **Package data:** `Dump.cs` reads `IPackageDataBoolGetter`, `IPackageDataIntGetter`,
  `IPackageDataFloatGetter`, `IPackageDataObjectListGetter`, `IPackageDataLocationGetter`,
  `IPackageDataTargetGetter`, and `IPackageDataTopicGetter`. Use those interfaces when adding a
  package field to the dump.
- **Cell/ref inspection:** `ManualSource.AllCells(mod)` enumerates the mod's cells; the dump
  resolves base-record EditorIDs from `Skyrim.esm` only for cell output, so use
  `--dump-area cells` when you need refs and avoid it when you do not.
- **Alftand cells and refs (probed 2026-12-06):** `Skyrim.esm:056C1B` is `Alftand02`
  ("Alftand Animonculory", location `AlftandLocation` `018EE1`, shared with `Alftand01` `0152C3`,
  so `OnLocationChange` does not fire between them); the chest `0925B4`
  (`TreasDwarvenChestSmall`) is a *temporary* ref in it. The cell's persistent door back to
  `Alftand01` is `05704B` (`Alftand02To01Ref`, base `DweDoorLarge01Load`, destination `092809` in
  `0152C3`). `015D4A` is `AlftandMapMarker` on the surface. Temporary chests cannot keep a forced
  alias filled before their cell loads; persistent doors can.

- **MGEF defaults (0.3.98):** a `MagicEffect` added with `AddNew()` and the script-effect fields set has `HitShader`,
  `EnchantShader`, `CastingArt`, `HitEffectArt`, `HitVisuals`, `EnchantVisuals`, `EnchantArt`, `CastingLight`, `Projectile`,
  `Explosion` and `ImageSpaceModifier` all null (reflection over the properties of `GooBelt_BondageCombatEffect`);
  `--dump` has no MGEF area.

## Before depending on an API claim

Run the smallest probe that exercises it (a `--dump` of the relevant record, a one-file Mutagen
snippet under `/tmp/opencode`, or a build) before changing records or the verifier. If it is not
probed, record it here as "reasoned, unverified".
