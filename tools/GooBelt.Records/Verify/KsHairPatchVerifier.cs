using System.Text;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Checks the optional KS Hair patch beside the main plugin, and the KS FaceGen export that goes with it.
internal static class KsHairPatchVerifier
{
    // The EditorIDs of the head parts as they appear in the NIFs (FaceGen embeds the part's mesh/EditorID); constants because the
    // KS plugin is never read offline. They catch a stale export (a face made before the hair or base face changed).
    private const string KsHairNifMarker = "0Nomi";
    private const string VanillaHairNifMarker = "HairFemaleNord17";
    private const string FaceGeomPath = "meshes/actors/character/facegendata/facegeom/GooBelt.esp/00000811.nif";
    private const string FaceTintPath = "textures/actors/character/facegendata/facetint/GooBelt.esp/00000811.dds";
    private const string KsAssetsRelativePath = "assets/optional/ks-hair";

    public static void Verify(VerificationContext context, string mainPluginPath, string repoRoot)
    {
        var builtNicole = context.Mod.Npcs.SingleOrDefault(npc => npc.FormKey == FormIds.Nicole);
        var patchPath = KsHairPatch.PathBeside(mainPluginPath);
        var patchExists = File.Exists(patchPath);
        context.Check($"KS Hair patch exists beside the plugin ({GameForms.KsHairPatch.FileName})", patchExists);
        if (patchExists && builtNicole is not null)
        {
            VerifyPatch(context, patchPath, builtNicole);
        }

        VerifyFaceGen(context, repoRoot);
    }

    private static void VerifyPatch(VerificationContext context, string patchPath, Npc builtNicole)
    {
        var patch = SkyrimMod.CreateFromBinary(patchPath, SkyrimRelease.SkyrimSE);
        var majorRecords = patch.EnumerateMajorRecords().ToList();
        context.Check("KS patch has exactly one major record", majorRecords.Count == 1);
        context.Check("KS patch's only record is an NPC override of Nicole",
            majorRecords.Count == 1 && majorRecords[0] is Npc && majorRecords[0].FormKey == FormIds.Nicole);
        context.Check("KS patch adds no new records", patch.EnumerateMajorRecords().All(record => record.FormKey.ModKey != GameForms.KsHairPatch));

        var masters = patch.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        context.Check("KS patch masters Skyrim.esm", masters.Contains(GameForms.Skyrim));
        context.Check("KS patch has no Update.esm master", !masters.Any(master => master.FileName == "Update.esm"));
        var tail = masters.TakeLast(2).ToList();
        context.Check("KS patch's last two masters are GooBelt.esp then KS Hairdo's.esp",
            tail.Count == 2 && tail[0] == GameForms.GooBelt && tail[1] == GameForms.KsHairdos);
        var shared = masters.SkipLast(2).ToList();
        context.Check("KS patch's other masters are in GameForms.Masters, in its relative order",
            shared.SequenceEqual(GameForms.Masters.Where(shared.Contains)) && shared.All(GameForms.Masters.Contains));

        var patchNicole = patch.Npcs.SingleOrDefault(npc => npc.FormKey == FormIds.Nicole);
        context.Check("KS patch has Nicole", patchNicole is not null);
        if (patchNicole is null)
        {
            return;
        }

        var expected = builtNicole.DeepCopy();
        KsHairPatch.SwapHair(expected);
        context.Check("KS patch's Nicole equals the built Nicole with only the hair swapped", patchNicole.Equals(expected));

        context.Check("KS patch's Nicole has the KS hair exactly once",
            patchNicole.HeadParts.Count(part => part.FormKey == GameForms.NicoleKsHair) == 1);
        context.Check("KS patch's Nicole has no vanilla hair",
            patchNicole.HeadParts.All(part => part.FormKey != GameForms.NicoleVanillaHair));
        context.Check("KS patch's Nicole keeps the head part count", patchNicole.HeadParts.Count == builtNicole.HeadParts.Count);
        context.Check("KS patch's Nicole keeps her race", patchNicole.Race.FormKey == builtNicole.Race.FormKey);
        context.Check("KS patch's Nicole keeps her hair color", patchNicole.HairColor.FormKey == builtNicole.HairColor.FormKey);
        context.Check("KS patch HEDR record count matches the file",
            HeaderFix.ReadRecordCount(patchPath) == HeaderFix.CountRecordsAndGroups(patchPath));
    }

    private static void VerifyFaceGen(VerificationContext context, string repoRoot)
    {
        var ksNif = Path.Combine(repoRoot, KsAssetsRelativePath, FaceGeomPath);
        var ksTint = Path.Combine(repoRoot, KsAssetsRelativePath, FaceTintPath);
        var baseNif = Path.Combine(repoRoot, "assets", FaceGeomPath);
        context.Check("KS FaceGen NIF exists", File.Exists(ksNif));
        context.Check("KS FaceGen tint exists", File.Exists(ksTint));
        if (File.Exists(ksNif))
        {
            var bytes = File.ReadAllBytes(ksNif);
            context.Check($"KS FaceGen NIF embeds {KsHairNifMarker}", Contains(bytes, KsHairNifMarker));
            context.Check($"KS FaceGen NIF does not embed {VanillaHairNifMarker}", !Contains(bytes, VanillaHairNifMarker));
        }

        context.Check("Core FaceGen NIF exists", File.Exists(baseNif));
        if (File.Exists(baseNif))
        {
            context.Check($"Core FaceGen NIF embeds {VanillaHairNifMarker}", Contains(File.ReadAllBytes(baseNif), VanillaHairNifMarker));
        }
    }

    private static bool Contains(byte[] bytes, string text) =>
        bytes.AsSpan().IndexOf(Encoding.ASCII.GetBytes(text)) >= 0;
}
