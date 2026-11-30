using System.Drawing;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static partial class Items
{
    public static void BuildKeywords(SkyrimMod mod)
    {
        var removalToken = mod.Keywords.AddNew().WithFormKey(FormIds.RemovalToken);
        removalToken.EditorID = "GooBelt_RemovalToken";
        removalToken.Color = Color.Black;

        var deviceKeyword = mod.Keywords.AddNew().WithFormKey(FormIds.DeviceKeyword);
        deviceKeyword.EditorID = "GooBelt_DeviceKeyword";
        deviceKeyword.Color = Color.Black;

        // Nicole's ring is a device of this "type", which is the zad_DeviousDevice property of its equip script and never a keyword on
        // the armor: a real zad_Devious* type would block or swap real devices (spec "The ring").
        var deviousRing = mod.Keywords.AddNew().WithFormKey(FormIds.DeviousRing);
        deviousRing.EditorID = "GooBelt_DeviousRing";
        deviousRing.Color = Color.Black;

        // The implant's device type, like the ring's: the equip script's zad_DeviousDevice and the render script's UD_DeviceKeyword,
        // never a keyword on the armor, so it blocks and swaps nothing.
        var deviousImplant = mod.Keywords.AddNew().WithFormKey(FormIds.DeviousImplant);
        deviousImplant.EditorID = "GooBelt_DeviousImplant";
        deviousImplant.Color = Color.Black;

        // Marks the Autonomous Master's summoned gear so its equip script can let our own belt/bra and their separate
        // plugs/piercings coexist without letting foreign devices through.
        var autonomousGear = mod.Keywords.AddNew().WithFormKey(FormIds.AutonomousGearKeyword);
        autonomousGear.EditorID = "GooBelt_AutonomousGear";
        autonomousGear.Color = Color.Black;
    }

    public static void BuildSoulKey(SkyrimMod mod)
    {
        var soulKey = mod.Keys.AddNew().WithFormKey(FormIds.SoulKey);
        soulKey.EditorID = "GooBelt_SoulKey";
        soulKey.Name = "Soul Key";
        soulKey.Model = new Model { File = GameForms.SoulKeyModel };
        soulKey.Value = 500;
        soulKey.Weight = 0f;
        soulKey.ObjectBounds = new ObjectBounds();
    }
}
