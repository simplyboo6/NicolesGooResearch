using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

/// <summary>Runs the key-record checks, then each device, quest and packaging verifier in turn.</summary>
internal static class ContentVerifier
{
    public static void Verify(VerificationContext context, string path)
    {
        var mod = context.Mod;
        var removalToken = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_RemovalToken");
        var deviceKeyword = mod.Keywords.SingleOrDefault(keyword => keyword.EditorID == "GooBelt_DeviceKeyword");
        var soulKey = mod.Keys.SingleOrDefault(key => key.EditorID == "GooBelt_SoulKey");
        context.Check("GooBelt_RemovalToken exists", removalToken is not null);
        context.Check("GooBelt_DeviceKeyword exists", deviceKeyword is not null);
        context.Check("GooBelt_SoulKey exists", soulKey is not null);
        context.Check("Soul Key has a name", !string.IsNullOrWhiteSpace(soulKey?.Name?.String));
        context.Check("Soul Key raw model path", soulKey?.Model?.File.GivenPath == GameForms.SoulKeyModel);

        if (removalToken is null || deviceKeyword is null || soulKey is null)
        {
            return;
        }

        GooSteelVerifier.VerifyBeltAndBra(context, path, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);
        WardedVerifier.Verify(context, path, removalToken.FormKey, deviceKeyword.FormKey, soulKey.FormKey);

        PackagingVerifier.VerifyNoDdCopies(context, path);

        GooSteelVerifier.VerifyInitQuest(context, removalToken.FormKey);

        var (beltRecipe, braRecipe) = GooSteelVerifier.VerifyRecipes(context);
        GooProtectionVerifier.Verify(context, beltRecipe, braRecipe, soulKey);
        context.Check("no Soul Key recipe", !mod.ConstructibleObjects.Any(recipe => recipe.EditorID == "GooBelt_Recipe_SoulKey"));
    }
}
