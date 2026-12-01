using System.Buffers.Binary;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal sealed class VerificationContext(SkyrimMod mod)
{
    public SkyrimMod Mod { get; } = mod;
    public int Checks { get; private set; }
    public List<string> Failures { get; } = [];

    public void Check(string description, bool condition)
    {
        Checks++;
        if (!condition)
        {
            Failures.Add(description);
        }
    }

    public ScriptEntry? Script(Armor armor, string name) =>
        armor.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == name);

    public FormKey? ObjectProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == name)?.Object.FormKey;

    public string? StringProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptStringProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    public int? IntProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptIntProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    public float? FloatProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptFloatProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    public bool? BoolProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptBoolProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    public IReadOnlyList<int>? IntListProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptIntListProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    public IReadOnlyList<string>? StringListProperty(ScriptEntry script, string name) =>
        script.Properties.OfType<ScriptStringListProperty>().SingleOrDefault(property => property.Name == name)?.Data;

    public bool HasKeyword(Armor armor, FormKey keyword) =>
        armor.Keywords?.Any(candidate => candidate.FormKey == keyword) == true;

    public bool HasItem(ConstructibleObject recipe, FormKey item, short count) =>
        recipe.Items?.Any(entry => entry.Item.Item.FormKey == item && entry.Item.Count == count) == true;

    // Checks the response count and that no line is empty, not the wording (docs/spec/ owns the text).
    public bool HasResponseLines(IDialogTopicGetter? topic, int expectedCount) =>
        HasResponseLines(topic?.Responses.SingleOrDefault(), expectedCount);

    public bool HasResponseLines(IDialogResponsesGetter? info, int expectedCount)
    {
        var responses = info?.Responses;
        return responses is not null
            && responses.Count == expectedCount
            && responses.All(response => !string.IsNullOrWhiteSpace(response.Text.String));
    }

    public bool SameBranches(IEnumerable<FormKey> actual, params FormKey[] expected)
    {
        var keys = actual.ToList();
        return keys.Count == expected.Length && keys.ToHashSet().SetEquals(expected);
    }

    public bool SameFormKeys(IEnumerable<FormKey> actual, IEnumerable<FormKey> expected)
    {
        var actualKeys = actual.ToList();
        var expectedKeys = expected.ToList();
        return actualKeys.Count == expectedKeys.Count && actualKeys.ToHashSet().SetEquals(expectedKeys);
    }
}

internal static class EspVerifier
{
    public static (int Checks, IReadOnlyList<string> Failures) Verify(string path)
    {
        var mod = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);
        var context = new VerificationContext(mod);

        FormIdAudit.Verify(context);
        VerifyMasters(context);
        VerifyRecordCounts(context);
        ContentVerifier.Verify(context, path);
        DialogueVerifier.Verify(context);
        EvolutionVerifier.Verify(context);
        PureGooBeltVerifier.Verify(context);
        PureGooSuitVerifier.Verify(context, VerifyPaths.RepoRoot());
        NicoleCommentaryVerifier.Verify(context);
        NicoleFollowerVerifier.Verify(context, VerifyPaths.RepoRoot());
        NicoleMarriageVerifier.Verify(context, VerifyPaths.RepoRoot());
        ImplantVerifier.Verify(context, VerifyPaths.RepoRoot());
        AutonomousMasterVerifier.Verify(context, VerifyPaths.RepoRoot());
        McmVerifier.Verify(context, VerifyPaths.RepoRoot());
        McmTextVerifier.Verify(context, VerifyPaths.RepoRoot());
        SuitDevicesVerifier.Verify(context);
        TrappedVerifier.Verify(context);
        SoulGooVerifier.Verify(context);
        SoulGooRecipesVerifier.Verify(context);
        BondageVerifier.Verify(context);
        DeviceChecks.VerifyQuestItemFlags(context);
        WardedMenuVerifier.Verify(context);
        ScriptPropertyVerifier.Verify(context, VerifyPaths.RepoRoot());
        PapyrusFormIdsVerifier.Verify(context, VerifyPaths.RepoRoot());
        VoiceVerifier.Verify(context, VerifyPaths.RepoRoot());
        VerifySeq(context, path);
        KsHairPatchVerifier.Verify(context, path, VerifyPaths.RepoRoot());
        TemperingPatchVerifier.Verify(context, path);
        context.Check(
            "HEDR record count matches the file",
            HeaderFix.ReadRecordCount(path) == HeaderFix.CountRecordsAndGroups(path));

        return (context.Checks, context.Failures);
    }

    private static void VerifyMasters(VerificationContext context)
    {
        var masters = context.Mod.ModHeader.MasterReferences.Select(reference => reference.Master).ToList();
        foreach (var expected in GameForms.Masters)
        {
            context.Check($"master {expected} is present", masters.Contains(expected));
        }

        context.Check("Skyrim.esm appears exactly once", masters.Count(master => master == GameForms.Skyrim) == 1);
        context.Check("DD Expansion is a master (the Soul-Goo rendered armors link its ArmorAddons)", masters.Contains(GameForms.DeviousExpansion));
        context.Check("masters are in load order", masters.SequenceEqual(GameForms.Masters));
    }

    private static void VerifyRecordCounts(VerificationContext context)
    {
        var mod = context.Mod;
        context.Check("190 armor records (96, plus the four spare suit pairs, Nicole's twenty-six pairs, the three shared gag pairs, the Red and White Soul-Goo belt pairs, Nicole's ring pair, the implant pair, the Autonomous belt pair and the Autonomous pet suit pair)", mod.Armors.Count == 190);
        context.Check("nine form lists (four rendered-piece lists, two catsuit color lists, the restraint list, the gag list, the armored catsuit inventories)", mod.FormLists.Count == 9);
        context.Check("sixteen armor addon records (seven, plus six Soul-Goo hood copies, the ring's empty one, the implant's empty one and the Autonomous bra's slot 51 copy)", mod.ArmorAddons.Count == 16);
        context.Check("seven texture set records", mod.TextureSets.Count == 7);
        context.Check("no DD 000D62 override", mod.TextureSets.All(textureSet => textureSet.FormKey != GameForms.DdBeltTextureSetOverride));
        context.Check("five keyword records (the removal token, the device keyword, the ring's device type and the implant's device type)", mod.Keywords.Count == 5);
        context.Check("one key record", mod.Keys.Count == 1);
        context.Check("seventeen quest records (ten, plus the three commentary quests, Nicole's follower quest, the marriage quest, the MCM and the Autonomous Master controller)", mod.Quests.Count == 17);
        context.Check("thirty-four constructible object records (eight, plus the 24 armored Soul-Goo recipes and the Red and White Soul-Goo belt recipes)", mod.ConstructibleObjects.Count == 34);
        context.Check("one journal book", mod.Books.Count == 1);
        context.Check("one Autonomous Master pet mark activator", mod.Activators.Count(activator => activator.EditorID == "GooBelt_AutonomousPetMark") == 1);
        context.Check("Nicole NPC record appears once", mod.Npcs.Count(npc => npc.EditorID == "GooBelt_Nicole") == 1);
        context.Check("Nicole is the only NPC record, with no vanilla NPC overrides", mod.Npcs.Count == 1);
        context.Check("eighteen globals (the eleven of the belt and quests, the three the marriage script mirrors and the four Autonomous gear pending globals)", mod.Globals.Count == 18);
        context.Check("165 dialogue topics (29, plus nine for The Pure Goo Suit, the dismiss topic override, the fallback topic, the three commentary topics, the 27 of Nicole's follower quest, the four of the marriage proposal, the farmhouse choice, the kids topic the 70 marriage topic overrides and the one ring conversation topic, the six device-control barks, the Elope topic, the two divorce lines and the nine chained force-greet topics)", mod.DialogTopics.Count == 165);
        context.Check("two spell records (the analysis spell and the bondage combat ability)", mod.Spells.Count == 2);
        context.Check("two magic effect records (the analysis effect and the bondage combat effect)", mod.MagicEffects.Count == 2);
        context.Check("seven package records (Nicole's four routines, The Pure Goo Suit's follow and wait packages and the Elope forcegreet)", mod.Packages.Count == 7);
        context.Check("one outfit record (Nicole's empty outfit)", mod.Outfits.Count == 1);
        context.Check("one worldspace override", mod.Worldspaces.Count == 1);
        context.Check("Devious Curses is not a master", !mod.ModHeader.MasterReferences.Select(reference => reference.Master).Contains(GameForms.DeviousCurses));
        context.Check("header form version is 1.71", mod.ModHeader.Stats.Version == 1.71f);
        context.Check("TES4 record FormID is zero", mod.ModHeader.FormID == 0);
    }

    private static void VerifySeq(VerificationContext context, string espPath)
    {
        var seqPath = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(espPath))!, "seq", "GooBelt.seq");
        context.Check("SEQ file exists", File.Exists(seqPath));
        if (!File.Exists(seqPath))
        {
            return;
        }

        var bytes = File.ReadAllBytes(seqPath);
        var expected = context.Mod.Quests
            .Where(quest => quest.Flags.HasFlag(Quest.Flag.StartGameEnabled))
            .Select(quest => ((uint)GameForms.Masters.Count << 24) | (quest.FormKey.ID & 0x00FFFFFFu))
            .ToArray();
        context.Check("SEQ has nine SGE quests (the five monitors, Nicole's follower quest, the marriage quest, the MCM and the Autonomous Master controller)", expected.Length == 9 && bytes.Length == expected.Length * 4);
        if (bytes.Length != expected.Length * 4)
        {
            return;
        }

        var actual = new uint[expected.Length];
        for (var i = 0; i < actual.Length; i++)
        {
            actual[i] = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(i * 4, 4));
        }

        context.Check("SEQ entries match SGE quests", expected.SequenceEqual(actual));
        context.Check("SEQ contains the Soul-Goo monitor 0008A8",
            actual.Contains(((uint)GameForms.Masters.Count << 24) | FormIds.SoulGooMonitor.ID));
        context.Check("SEQ contains the bondage monitor 0008AD",
            actual.Contains(((uint)GameForms.Masters.Count << 24) | FormIds.BondageMonitor.ID));
    }
}
