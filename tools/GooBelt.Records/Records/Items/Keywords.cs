using System.Drawing;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static partial class Items
{
    internal sealed record KeywordSet(Keyword RemovalToken, Keyword DeviceKeyword);

    public static KeywordSet BuildKeywords(SkyrimMod mod)
    {
        var removalToken = mod.Keywords.AddNew().WithFormKey(FormIds.RemovalToken);
        removalToken.EditorID = "GooBelt_RemovalToken";
        removalToken.Color = Color.Black;

        var deviceKeyword = mod.Keywords.AddNew().WithFormKey(FormIds.DeviceKeyword);
        deviceKeyword.EditorID = "GooBelt_DeviceKeyword";
        deviceKeyword.Color = Color.Black;

        return new KeywordSet(removalToken, deviceKeyword);
    }

    public static Key BuildSoulKey(SkyrimMod mod)
    {
        var soulKey = mod.Keys.AddNew().WithFormKey(FormIds.SoulKey);
        soulKey.EditorID = "GooBelt_SoulKey";
        soulKey.Name = "Soul Key";
        soulKey.Model = new Model { File = GameForms.SoulKeyModel };
        soulKey.Value = 500;
        soulKey.Weight = 0f;
        soulKey.ObjectBounds = new ObjectBounds();
        return soulKey;
    }
}
