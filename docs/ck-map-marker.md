# Adding the farmhouse map marker in Creation Kit

This guide adds the visible, fast-travelable map marker for Nicole's farmhouse. It covers the
Creation Kit (CK) side only: placing the marker, setting its name and flags, and saving the tracked
manual source.

The house location record is now source-owned: `GooBelt_NicoleHouseLocation` is authored in
`assets/ck/GooBelt.esp` at a manual FormID (currently `0x002B94`). Both the exterior cell at
Tamriel grid 37,10 and the interior cell `GooBeltNicoleHouseInterior` link it, and the location's
`WorldLocationMarkerRef` is already bound to the placed marker `GooBelt_NicoleHouseMapMarker`
(`0x002630`). Do not create a second Location record; edit the existing one if a change is
needed.

## What you are creating

| Property | Value |
|---|---|
| Record type | Placed object reference using the vanilla `MapMarker` base object |
| Base object | `MapMarker` from `Skyrim.esm` (`0x00000010`) |
| EditorID | `GooBelt_NicoleHouseMapMarker` |
| Name on the map | `Nicole's Farmhouse` |
| Marker type | `Farm` |
| Flags | `Visible` and `Can Travel To` |
| Persistent | Yes |
| Initially disabled | No |

A single map marker reference provides both the map waypoint and the fast-travel destination. The
location record only needs to point at this reference; do not create a second marker for fast
travel.

## Before you start

- Commit or stash the repo first. The only file this guide should change is
  `assets/ck/GooBelt.esp`.
- Use the same CK/MO2 setup you use for the rest of the farmhouse work.
- Only `Skyrim.esm` is needed as a master. Do not add another master for the marker.
- Do not delete or recreate `GooBelt_JournalRef` or `GooBelt_NicoleRef`.
- The source already contains `GooBelt_NicoleHouseLocation`, and both cells link it. The
  location's `WorldLocationMarkerRef` is bound to `GooBelt_NicoleHouseMapMarker`.
- Do not move or rename vanilla persistent references. To place a new marker, drag the base
  object from the Object Window or use Copy/Paste (`Ctrl+C`/`Ctrl+V`) to create a new reference.
  Do not use `Ctrl+M` on a vanilla XMarker or another vanilla persistent reference: it moves the
  original record and can break other cells and quests.

## 1. Open the source plugin

1. Launch Creation Kit.
2. Choose **File → Data...**.
3. Tick `Skyrim.esm`.
4. Select `assets/ck/GooBelt.esp`, click **Set as Active File**, then **OK**.
5. Save only `GooBelt.esp`. If CK offers to save `Skyrim.esm`, decline.

## 2. Open the exterior cell

1. Open **Cell View**.
2. Set **Worldspace** to `Tamriel`.
3. Select the wilderness cell at grid **37,10** (`0000B474`).
4. In the Render Window, locate the farmhouse, the exterior door, the forge, and the smelter. The
   marker belongs just outside the door, on the flat ground between the two crafting stations.

The known positions are:

| Object | Position (X, Y, Z) |
|---|---|
| Exterior door reference | `153800.61, 43005.434, -13748.541` |
| Exterior arrival point from the interior door | `153777.88, 43041.156, -13748.541` |
| Forge | `153891.77, 43412.652, -13762.515` |
| Smelter | `153274.72, 43022.24, -13764.813` |
| Suggested marker start | `153773.9, 43105.0, -13748.541` |

The suggested marker start is roughly one pace beyond the exterior arrival point, away from the
house and between the forge and smelter. Treat it as a starting point, not a rule: place the
marker by eye and then drop it to the ground.

## 3. Place the map marker

1. Open the **Object Window** (`View → Object Window`).
2. Go to **WorldObjects** and search for `MapMarker`. Depending on the CK build it appears under
   **WorldObjects → MapMarker** or **WorldObjects → Static**.
3. Confirm the selected base object is the vanilla `MapMarker` from `Skyrim.esm`
   (`0x00000010`). Do not use `XMarkerHeading`, a new static, or another mod's marker base.
4. Drag `MapMarker` into the Render Window.
5. Move it to the flat ground just outside the exterior door, between the forge and the smelter.
   For the initial placement, double-click the reference and type the suggested position from the
   table above.
6. Press `F` to drop the marker onto the ground. The map marker is invisible in the world, so use
   the top-down view (`T`) and the forge/smelter positions to judge the placement.
7. Do not scale the marker. Leave its rotation at zero unless the arrival direction needs changing.

## 4. Configure the marker reference

1. Double-click the placed marker to open its reference dialog.
2. Set **EditorID** to `GooBelt_NicoleHouseMapMarker`.
3. Open the **Map Marker** tab.
4. Tick **Visible**.
5. Tick **Can Travel To**.
6. Set the name to `Nicole's Farmhouse`.
7. Set the type to `Farm`.
8. On the reference dialog, tick **Persistent Reference**. A map marker must stay loaded so it can
   be used from the world map.
9. Make sure **Initially Disabled** is not ticked.
10. Click **OK**.

The marker's flags should now be `Visible | Can Travel To` (`3`). That is the usual combination
for a marker that should appear on the map and be selectable for fast travel.

## 5. Check the placement

Before saving:

1. Press `T` for a top-down view and confirm the marker is:
   - just outside the exterior door;
   - further from the house than the door's exterior arrival point;
   - between the forge and the smelter;
   - not inside the forge, smelter, house, or a rock.
2. Check the marker is on the flat ground and not floating above it. Select it and press `F` again
   if needed.
3. Confirm the marker is persistent and enabled in the reference dialog.
4. Do not move the exterior door or change its teleport destination as part of this step.

## 6. Save the source

1. Press `Ctrl+S`.
2. Confirm CK saves `assets/ck/GooBelt.esp` and does not save `Skyrim.esm`.
3. In a terminal, check the change:

   ```sh
   git status --short
   git diff --stat -- assets/ck/GooBelt.esp
   ```

   Only `assets/ck/GooBelt.esp` should change for this step.

## 7. Build and verify

Validate the manual source first:

```sh
dotnet run --project tools/GooBelt.Records -- --verify-source
```

Then build one package with the next version number:

```sh
GOOBELT_SKYRIM_SOURCE="/mnt/NVME2/SteamLibrary/steamapps/common/Skyrim Special Edition/Data/Skyrim.esm" \
  tools/build-package.sh 0.3.37
```

The build manifest must report `PASS` and the same 13 PEX files as before. Adding a placed
reference should not change the script count.

To inspect the marker after the build:

```sh
dotnet run --project tools/GooBelt.Records -- --dump build/GooBelt.esp
```

Look for `GooBelt_NicoleHouseMapMarker` in the grid 37,10 or persistent-cell output. It should show
base `00000010:Skyrim.esm`, the persistent flag, and the expected position.

## 8. Source binding and repair

The binding is authored in the source: `GooBelt_NicoleHouseLocation` already points its
`WorldLocationMarkerRef` at `GooBelt_NicoleHouseMapMarker`, and both cells link the location.
Nothing in the generator creates or rebinds the location.

If the marker link regresses, run:

```sh
dotnet run --project tools/GooBelt.Records -- --repair-house-marker
```

That command binds the location to `GooBelt_NicoleHouseMapMarker` and removes a moved override
of the vanilla XMarker `Skyrim.esm:0x000FB1D0` if one exists in the source.

The marker record must still:

1. be the single placed reference with EditorID `GooBelt_NicoleHouseMapMarker`;
2. be persistent and carry the `MapMarker` data;
3. have the name `Nicole's Farmhouse`, the type `Farm`, and flags that include `Visible` and
   `Can Travel To`.

The binding lives in the source so the scene stays visually editable without adding another
code-owned FormID.

## 9. In-game checkpoint

- Open the world map and confirm **Nicole's Farmhouse** appears with the farm icon.
- Click the marker and confirm fast travel is available.
- Fast travel there and confirm you arrive just outside the exterior door, between the forge and
  smelter, on the ground.
- Confirm you do not arrive inside the house, inside a station, or above the terrain.
- Walk through the door and back out to confirm the door still works normally.

If the marker is present but fast travel is unavailable, check the **Can Travel To** flag and the
source binding; run `--repair-house-marker` if the link regressed. If the marker is missing from
the map, check **Visible**, the marker type, and whether the saved source was rebuilt into the
output.
