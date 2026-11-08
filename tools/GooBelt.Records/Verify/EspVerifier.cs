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

    public bool ResponsesMatch(IDialogTopicGetter? topic, params string[] expected) =>
        ResponsesMatch(topic?.Responses.SingleOrDefault(), expected);

    public bool ResponsesMatch(IDialogResponsesGetter? info, params string[] expected)
    {
        var responses = info?.Responses;
        return responses is not null
            && responses.Count == expected.Length
            && responses.Select(response => response.Text.String).SequenceEqual(expected);
    }

    public bool SameBranches(IEnumerable<FormKey> actual, params FormKey[] expected)
    {
        var keys = actual.ToList();
        return keys.Count == expected.Length && keys.ToHashSet().SetEquals(expected);
    }

    public bool SkillWeight(Class? record, Skill skill, byte expected) =>
        record is not null && record.SkillWeights.TryGetValue(skill, out var weight) && weight == expected;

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
        TrappedVerifier.Verify(context);
        ScriptPropertyVerifier.Verify(context, ContentVerifier.RepoRoot());
        VerifySeq(context, path);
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
        context.Check("DD Expansion is not a master (its records are build-time sources only)", !masters.Contains(GameForms.DeviousExpansion));
        context.Check("masters are in load order", masters.SequenceEqual(GameForms.Masters));
    }

    private static void VerifyRecordCounts(VerificationContext context)
    {
        var mod = context.Mod;
        context.Check("sixteen armor records", mod.Armors.Count == 16);
        context.Check("seven armor addon records", mod.ArmorAddons.Count == 7);
        context.Check("seven texture set records", mod.TextureSets.Count == 7);
        context.Check("no DD 000D62 override", mod.TextureSets.All(textureSet => textureSet.FormKey != new FormKey(GameForms.DeviousExpansion, 0x000D62)));
        context.Check("two keyword records", mod.Keywords.Count == 2);
        context.Check("one key record", mod.Keys.Count == 1);
        context.Check("six quest records", mod.Quests.Count == 6);
        context.Check("seven constructible object records", mod.ConstructibleObjects.Count == 7);
        context.Check("one journal book", mod.Books.Count == 1);
        context.Check("Nicole NPC record appears once", mod.Npcs.Count(npc => npc.EditorID == "GooBelt_Nicole") == 1);
        context.Check("Nicole is the only NPC record, with no vanilla NPC overrides", mod.Npcs.Count == 1);
        context.Check("six globals", mod.Globals.Count == 6);
        context.Check("nineteen dialogue topics", mod.DialogTopics.Count == 19);
        context.Check("one spell record (the analysis spell)", mod.Spells.Count == 1);
        context.Check("one magic effect record (the analysis effect)", mod.MagicEffects.Count == 1);
        context.Check("four package records (Nicole's routines, no force-greets)", mod.Packages.Count == 4);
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
        context.Check("SEQ has three SGE quests", bytes.Length == 12);
        if (bytes.Length != 12)
        {
            return;
        }

        var expected = context.Mod.Quests
            .Where(quest => quest.Flags.HasFlag(Quest.Flag.StartGameEnabled))
            .Select(quest => ((uint)GameForms.Masters.Count << 24) | (quest.FormKey.ID & 0x00FFFFFFu))
            .ToArray();
        var actual = new uint[3];
        for (var i = 0; i < 3; i++)
        {
            actual[i] = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(i * 4, 4));
        }

        context.Check("SEQ entries match SGE quests", expected.SequenceEqual(actual));
    }
}
