using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static class World
{
    internal sealed record ShackRefs(PlacedObject JournalRef, PlacedNpc NicoleRef);

    public static ShackRefs BuildStaticShack(
        SkyrimMod mod,
        SkyrimMod skyrim,
        Book journal,
        Npc nicole,
        Quest main,
        Items.BeltSet belts)
    {
        var cellKey = GameForms.ShackCell;
        var cell = skyrim.ToImmutableLinkCache()
            .ResolveContext<ICell, ICellGetter>(cellKey)
            .GetOrAddAsOverride(mod);

        PlacedObject PlaceObject(FormKey baseKey, string editorId, FormKey formKey, float x, float y, float z, float angleZ = 0, bool persistent = false)
        {
            var placed = new PlacedObject(mod)
            {
                EditorID = editorId,
                Base = new FormLinkNullable<IPlaceableObjectGetter>(baseKey),
                Placement = new Placement
                {
                    Position = new P3Float(x, y, z),
                    Rotation = new P3Float(0, 0, angleZ),
                },
            };
            placed.WithFormKey(formKey);
            (persistent ? cell.Persistent : cell.Temporary).Add(placed);
            return placed;
        }

        // Copy Anise's Cabin's modular exterior shell: walls, roof, frames, and
        // the wall/door piece. The basement interior is in AnisesCabin01 and is
        // deliberately not copied.
        var anise = skyrim.EnumerateMajorRecords<ICellGetter>()
            .Single(source => source.EditorID == "AnisesCabinExterior01");
        var shellRefs = anise.Temporary
            .OfType<IPlacedObjectGetter>()
            .Select(reference => new
            {
                Reference = reference,
                Base = skyrim.EnumerateMajorRecords()
                    .FirstOrDefault(record => record.FormKey == reference.Base.FormKeyNullable),
            })
            .Where(pair => pair.Base?.EditorID?.StartsWith("Shack", StringComparison.Ordinal) == true)
            .Where(pair => pair.Reference.Placement is not null)
            .ToList();
        var sourceOrigin = new P3Float(
            shellRefs.Average(pair => pair.Reference.Placement!.Position.X),
            shellRefs.Average(pair => pair.Reference.Placement!.Position.Y),
            shellRefs.Average(pair => pair.Reference.Placement!.Position.Z));
        const float targetX = 153600;
        const float targetY = 43008;
        const float targetZ = -13900;
        var shellIndex = 0;
        foreach (var pair in shellRefs)
        {
            var sourcePlacement = pair.Reference.Placement!;
            var placed = new PlacedObject(mod)
            {
                EditorID = $"GooBelt_ShackPart_{shellIndex:00}_{pair.Base!.EditorID}",
                Base = new FormLinkNullable<IPlaceableObjectGetter>(pair.Base.FormKey),
                Placement = new Placement
                {
                    Position = new P3Float(
                        targetX + sourcePlacement.Position.X - sourceOrigin.X,
                        targetY + sourcePlacement.Position.Y - sourceOrigin.Y,
                        targetZ + sourcePlacement.Position.Z - sourceOrigin.Z),
                    Rotation = new P3Float(
                        sourcePlacement.Rotation.X,
                        sourcePlacement.Rotation.Y,
                        sourcePlacement.Rotation.Z),
                },
            };
            placed.WithFormKey(FormIds.ShackPart(shellIndex));
            cell.Temporary.Add(placed);
            shellIndex++;
        }

        PlaceObject(GameForms.ForgeFurniture, "GooBelt_Forge", FormIds.Forge, 153750, 43100, -13900, 90);
        PlaceObject(GameForms.SmelterFurniture, "GooBelt_Smelter", FormIds.Smelter, 153450, 43100, -13900, 90);
        PlaceObject(GameForms.EnchantingFurniture, "GooBelt_EnchantingTable", FormIds.EnchantingTable, 153750, 42800, -13900, 180);
        PlaceObject(GameForms.DeskStatic, "GooBelt_Desk", FormIds.Desk, 153500, 42800, -13900, 180);
        var journalRef = PlaceObject(journal.FormKey, "GooBelt_JournalRef", FormIds.JournalRef, 153500, 42800, -13825, 180, persistent: true);
        // OnRead is an ObjectReference event; put the script on the placed book
        // reference rather than the Book base to avoid a base-type bind failure.
        journalRef.VirtualMachineAdapter = BuildHelpers.Adapter("GooBelt_JournalScript");
        var journalScript = journalRef.VirtualMachineAdapter.Scripts.Single(script => script.Name == "GooBelt_JournalScript");
        journalScript.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", main.FormKey));

        var nicoleRef = new PlacedNpc(mod)
        {
            EditorID = "GooBelt_NicoleRef",
            Base = new FormLinkNullable<INpcGetter>(nicole.FormKey),
            Placement = new Placement
            {
                Position = new P3Float(153650, 43100, -13900),
                Rotation = new P3Float(0, 0, 180),
            },
            MajorRecordFlagsRaw = 0x800, // InitiallyDisabled; enabled at stage 40.
        };
        nicoleRef.WithFormKey(FormIds.NicoleRef);
        nicoleRef.VirtualMachineAdapter = BuildHelpers.Adapter("GooBelt_NicoleScript");
        var nicoleRefScript = nicoleRef.VirtualMachineAdapter.Scripts.Single(script => script.Name == "GooBelt_NicoleScript");
        nicoleRefScript.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", main.FormKey));
        nicoleRefScript.Properties.Add(BuildHelpers.ObjectProperty("GooBeltInventory", belts.GooResistantInventory.FormKey));
        nicoleRefScript.Properties.Add(BuildHelpers.ObjectProperty("GooBeltRendered", belts.GooResistantRendered.FormKey));
        cell.Persistent.Add(nicoleRef);

        return new ShackRefs(journalRef, nicoleRef);
    }
}
