using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's Ring batch B6 (docs/spec/quests/nicoles-ring.md "NFF paths"): the Elope forcegreet package, topic and INFO, the two Divorce lines,
// the script wiring and the scripts' source. Literal IDs, lines and conditions, independent of the builder.
internal static partial class NicoleMarriageVerifier
{
    private static readonly string[] ElopeLines =
    [
        "That was rather sudden. I'm not complaining.",
        "But I still want what I asked for. Give me your hand.",
        "This one is just for us.",
        "There. It's sealed now. There's no clasp to look for.",
    ];

    private static readonly (string Property, uint Topic, string Name, string Line)[] DivorceLines =
    [
        ("DivorceLineOne", 0xAA6, "DivorceLineOne", "Then it's over. Hold out your hand."),
        ("DivorceLineTwo", 0xAA8, "DivorceLineTwo", "The ring comes off. My collar stays, and so do my decisions about everything else."),
    ];

    private static void VerifyNffPaths(VerificationContext context, Quest quest, FormKey nicole, string repoRoot)
    {
        VerifyElope(context, quest, nicole);
        VerifyDivorceLines(context, quest, nicole);
        VerifyNffScripts(context, repoRoot);
    }

    private static void VerifyElope(VerificationContext context, Quest quest, FormKey nicole)
    {
        var mod = context.Mod;
        var package = mod.Packages.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xAA2));
        context.Check("the Elope package is GooBelt_NicoleElopeForcegreetPackage at 000AA2, a copy of vanilla's 07D3A8 (same template 03C1C4), owned by the marriage quest",
            package?.EditorID == "GooBelt_NicoleElopeForcegreetPackage" && package.Type == Package.Types.Package
            && package.PackageTemplate.FormKeyNullable == new FormKey(Skyrim, 0x03C1C4) && package.OwnerQuest.FormKeyNullable == quest.FormKey);
        context.Check("the Elope package is MustComplete and OncePerDay (and offers no services)",
            package is not null && package.Flags.HasFlag(Package.Flag.MustComplete) && package.Flags.HasFlag(Package.Flag.OncePerDay)
            && !package.Flags.HasFlag(Package.Flag.OffersServices));
        var topicData = package?.Data.Values.OfType<PackageDataTopic>().ToList() ?? [];
        context.Check("the Elope package runs exactly our Elope topic 000AA3 (one topic entry)",
            topicData.Count == 1 && topicData[0].Topics.OfType<TopicReference>().Select(entry => entry.Reference.FormKey)
                .SequenceEqual([new FormKey(GooBelt, 0xAA3)]));
        var targets = package?.Data.Values.OfType<PackageDataTarget>().ToList() ?? [];
        context.Check("the Elope package targets the player (a single reference, 000014) like the vanilla forcegreet",
            targets.Count == 1 && targets[0].Type == PackageDataTarget.Types.SingleRef
            && targets[0].Target is IPackageTargetSpecificReferenceGetter reference && reference.Reference.FormKeyNullable == new FormKey(Skyrim, 0x14));
        context.Check("the Elope package's one condition is GetVMQuestVariable on the marriage state == 4 (eloped)",
            package is not null && package.Conditions.Select(condition => Describe(condition, nicole))
                .SequenceEqual(["GetVMQuestVariable GooBelt.esp:000A05 ::MarriageState_var == 4"]));
        var alias = quest.Aliases.SingleOrDefault(candidate => candidate.ID == 1);
        context.Check("Nicole's alias carries the Elope package and no other",
            alias is not null && alias.PackageData.Select(link => link.FormKey).SequenceEqual([new FormKey(GooBelt, 0xAA2)]));
        context.Check("exactly one package of ours is named GooBelt_NicoleElope...",
            mod.Packages.Count(candidate => candidate.EditorID?.StartsWith("GooBelt_NicoleElope", StringComparison.Ordinal) == true) == 1);

        var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xAA3));
        var branch = mod.DialogBranches.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, 0xAA5));
        context.Check("the Elope topic 000AA3 GooBelt_NicoleElopeTopic is a Topic-category Custom topic of the marriage quest in the blocking branch 000AA5",
            topic?.EditorID == "GooBelt_NicoleElopeTopic" && topic.Category == DialogTopic.CategoryEnum.Topic
            && topic.Subtype == DialogTopic.SubtypeEnum.Custom && topic.Quest.FormKeyNullable == quest.FormKey
            && topic.Branch.FormKeyNullable == new FormKey(GooBelt, 0xAA5)
            && branch?.Flags == DialogBranch.Flag.Blocking && branch.StartingTopic.FormKeyNullable == new FormKey(GooBelt, 0xAA3));
        var view = mod.DialogViews.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_NicoleMarriageView");
        context.Check("the marriage quest's view lists the Elope branch", view?.Branches.Any(link => link.FormKey == new FormKey(GooBelt, 0xAA5)) == true);
        var info = topic?.Responses.SingleOrDefault();
        context.Check("the Elope INFO 000AA4 GooBelt_NicoleElopeInfo: GetIsID Nicole and the eloped state only, Goodbye, the four lines in order",
            info is not null && info.FormKey == new FormKey(GooBelt, 0xAA4) && info.EditorID == "GooBelt_NicoleElopeInfo"
            && info.Conditions.Select(condition => Describe(condition, nicole))
                .SequenceEqual([IsNicole, "GetVMQuestVariable GooBelt.esp:000A05 ::MarriageState_var == 4"])
            && (info.Flags?.Flags ?? 0) == DialogResponses.Flag.Goodbye
            && info.Responses.Select(response => response.Text.String).SequenceEqual(ElopeLines)
            && info.Responses.Select(response => (int)response.ResponseNumber).SequenceEqual(Enumerable.Range(1, ElopeLines.Length))
            && info.LinkTo.Count == 0);
        context.Check("every Elope line is within the 150-character limit", ElopeLines.All(line => line.Length <= MaxLineLength));
        var fragment = info?.VirtualMachineAdapter as IDialogResponsesAdapterGetter;
        context.Check("the Elope INFO's fragment script is TIF_GooBelt_MarriageElope, run at the end, linked to the marriage quest",
            fragment?.Scripts.Count == 1 && fragment.Scripts[0].Name == "TIF_GooBelt_MarriageElope"
            && fragment.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_MarriageElope" && fragment.ScriptFragments.OnBegin is null
            && fragment.Scripts[0].Properties.OfType<IScriptObjectPropertyGetter>().Select(property => (property.Name, property.Object.FormKey))
                .SequenceEqual([("Marriage", quest.FormKey)]));
    }

    private static void VerifyDivorceLines(VerificationContext context, Quest quest, FormKey nicole)
    {
        var mod = context.Mod;
        foreach (var (property, topicId, name, line) in DivorceLines)
        {
            var topic = mod.DialogTopics.SingleOrDefault(candidate => candidate.FormKey == new FormKey(GooBelt, topicId));
            context.Check($"{property}: topic {topicId:X6} GooBelt_Nicole{name}Topic is a Miscellaneous topic of the marriage quest",
                topic?.EditorID == $"GooBelt_Nicole{name}Topic" && topic.Category == DialogTopic.CategoryEnum.Misc
                && topic.Quest.FormKeyNullable == quest.FormKey && topic.Branch.IsNull);
            var info = topic?.Responses.SingleOrDefault();
            context.Check($"{property}: one INFO {topicId + 1:X6} GooBelt_Nicole{name}Info, GetIsID Nicole only, saying \"{line}\"",
                info is not null && info.FormKey == new FormKey(GooBelt, topicId + 1) && info.EditorID == $"GooBelt_Nicole{name}Info"
                && info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual([IsNicole])
                && info.Responses.Select(response => response.Text.String).SequenceEqual([line])
                && line.Length <= MaxLineLength && info.LinkTo.Count == 0);
        }

        var marriage = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_NicoleMarriageScript");
        context.Check("the marriage script links the divorce lines and PlayerMarriedFaction 0C6472",
            marriage is not null && DivorceLines.All(entry => context.ObjectProperty(marriage, entry.Property) == new FormKey(GooBelt, entry.Topic))
            && context.ObjectProperty(marriage, "PlayerMarriedFaction") == new FormKey(Skyrim, 0x0C6472));
    }

    private static void VerifyNffScripts(VerificationContext context, string repoRoot)
    {
        string Read(string name)
        {
            var path = Path.Combine(repoRoot, "Scripts", "Source", $"{name}.psc");
            return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
        }

        var quest = Read("GooBelt_NicoleMarriageScript");
        context.Check("NFF is a soft dependency: the plugin name is resolved at runtime with Game.GetModByName(...) != 255 (never a master or a compile dependency)",
            quest.Contains("String Property NffPluginName = \"nwsFollowerFramework.esp\" AutoReadOnly", StringComparison.Ordinal)
            && quest.Contains("return Game.GetModByName(NffPluginName) != 255", StringComparison.Ordinal)
            && quest.Split("nwsFollowerFramework").Length == 2);
        context.Check("the elope check runs only from none or declined (our own wedding adds PlayerMarriedFaction while the state is engaged) and sets the eloped state",
            quest.Contains("if MarriageState == StateNone || MarriageState == StateDeclined\n            SetMarriageState(StateEloped)", StringComparison.Ordinal)
            && quest.Contains("loc_nicole.IsInFaction(PlayerMarriedFaction)", StringComparison.Ordinal));
        context.Check("the hooks: the tick calls CheckMarriage (a game load runs the tick) and the Player alias calls it on OnLocationChange",
            quest.Contains("    CheckMarriage()\n    ArmWeddingPoll()", StringComparison.Ordinal)
            && Read("GooBelt_NicoleMarriagePlayerAlias").Contains("Event OnLocationChange(Location akOldLoc, Location akNewLoc)", StringComparison.Ordinal)
            && Read("GooBelt_NicoleMarriagePlayerAlias").Contains("loc_quest.CheckMarriage()", StringComparison.Ordinal));
        context.Check("the divorce is detected only while married, with NFF installed, and is not re-entered (pending and running flags)",
            quest.Contains("elseif MarriageState == StateMarried && IsNffInstalled() && !_divorcePending && !_divorcing", StringComparison.Ordinal)
            && quest.Contains("if _divorcing || MarriageState != StateMarried", StringComparison.Ordinal)
            && quest.Contains("if _divorcePending\n        Divorce()", StringComparison.Ordinal));
        context.Check("the divorce steps: her two lines, RemoveRing (authorized), the choices cleared with the wards on, the controls revoked, the state none, her set re-applied",
            quest.Contains("SayBark(DivorceLineOne)", StringComparison.Ordinal) && quest.Contains("SayBark(DivorceLineTwo)", StringComparison.Ordinal)
            && quest.Contains("if !RemoveRing()", StringComparison.Ordinal)
            && quest.Contains("loc_controller.ClearNicoleChoices()", StringComparison.Ordinal)
            && quest.Contains("SetControlsUnlocked(False)", StringComparison.Ordinal)
            && quest.Contains("SetMarriageState(StateNone)\n    ReapplyNicoleSet()", StringComparison.Ordinal));
        var controller = Read("GooBelt_QuestController");
        var cleared = new[] { "GroupBelt", "GroupBra", "GroupArmCuffs", "GroupLegCuffs", "GroupCatsuit", "GroupGloves", "GroupBoots", "GroupHood" };
        context.Check("ClearNicoleChoices unsets every group's key and the wards key, then sets the wards back to 1",
            cleared.All(group => controller.Contains($"StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.RingCtlKey({group}))", StringComparison.Ordinal))
            && controller.Contains("StorageUtil.UnsetIntValue(loc_nicole, GooBelt_Utils.NicoleWardsKey())\n    StorageUtil.SetIntValue(loc_nicole, GooBelt_Utils.NicoleWardsKey(), 1)", StringComparison.Ordinal));
        var fragment = Read("TIF_GooBelt_MarriageElope");
        context.Check("the Elope fragment sets the married state and requests the ring lock",
            fragment.Contains("Marriage.SetMarriageState(Marriage.StateMarried)", StringComparison.Ordinal)
            && fragment.Contains("Marriage.RequestRingLock()", StringComparison.Ordinal));
    }
}
