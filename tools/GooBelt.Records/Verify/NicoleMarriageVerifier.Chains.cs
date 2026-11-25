using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The force-greet chains: a force-greet plays only the first line of an INFO, so the post-wedding greeting (02E118), the children variant (003D71)
// and the Elope INFO say one line each and chain the rest through InvisibleContinue and a link, like vanilla's 003D71 to 003D72. Literal IDs,
// lines, flags and links, independent of the builder. The lines are literals: static fields of the other partial files have no defined
// initialization order relative to these.
internal static partial class NicoleMarriageVerifier
{
    private sealed record ChainEntry(string Topic, string Info, string EditorStem, string Line);

    private static readonly ChainEntry[] PostWeddingChain =
    [
        new("GooBelt.esp:000AAA", "GooBelt.esp:000AAB", "MarriagePostWeddingLine2", "This one is just for us."),
        new("GooBelt.esp:000AAC", "GooBelt.esp:000AAD", "MarriagePostWeddingLine3", "There. It's sealed now. There's no clasp to look for."),
        new("GooBelt.esp:000AAE", "GooBelt.esp:000AAF", "MarriagePostWeddingLine4", "Married. It feels less like an experiment than I thought it would. Where are we living, then?"),
    ];

    private static readonly ChainEntry[] ChildrenChain =
    [
        new("GooBelt.esp:000AB1", "GooBelt.esp:000AB2", "MarriageChildrenLine2", "This one is just for us."),
        new("GooBelt.esp:000AB3", "GooBelt.esp:000AB4", "MarriageChildrenLine3", "There. It's sealed now. There's no clasp to look for."),
        new("GooBelt.esp:000AB5", "GooBelt.esp:000AB6", "MarriageChildrenLine4", "This is the happiest day of my life. Where shall we live?"),
    ];

    private static readonly ChainEntry[] ElopeChain =
    [
        new("GooBelt.esp:000AB8", "GooBelt.esp:000AB9", "ElopeLine2", "But I still want what I asked for. Give me your hand."),
        new("GooBelt.esp:000ABA", "GooBelt.esp:000ABB", "ElopeLine3", "This one is just for us."),
        new("GooBelt.esp:000ABC", "GooBelt.esp:000ABD", "ElopeLine4", "There. It's sealed now. There's no clasp to look for."),
    ];

    private static void VerifyForceGreetChains(VerificationContext context, FormKey nicole)
    {
        var mod = context.Mod;
        var quest = new FormKey(GooBelt, 0xA05);
        var elopeState = "GetVMQuestVariable GooBelt.esp:000A05 ::MarriageState_var == 4";
        var marriageProperty = Object("Marriage", "GooBelt.esp:000A05");
        // The first line's gate, which every chained line repeats (FIN stage 10, not 5, so it holds through the speech: the house choice sets 10 afterward).
        string[] postWeddingGate = [$"GetStageDone {Wedding} 100 == 1", $"GetStageDone {Wedding} 200 == 0", $"GetStageDone {Fin} 10 == 0", Alias0, NoChildOnPlayer];
        string[] childrenGate = ["GetInFaction " + AdoptionFaction + " == 1" + PlayerRunOn, $"GetStageDone {Wedding} 100 == 1", $"GetStageDone {Wedding} 200 == 0",
            $"GetStageDone {Fin} 10 == 0", Alias0];

        // Each chain: the force-greeted INFO's topic, its INFO, the chain's branch and entries, the flags and links of the last INFO and the
        // fragment's place (the first INFO for the marriage greeting, which must lock the ring as early as before; the last for the Elope).
        VerifyChain(context, nicole, "post-wedding greeting 02E118", SkyrimId("2E118"), "GooBelt.esp:000A27", "GooBelt.esp:000AB0", PostWeddingChain,
            0, [.. WeddingGreetingLinks(includeOwn: true), Farmhouse], "TIF_GooBelt_MarriageGreeting", fragmentOnFirst: true, marriageProperty, quest,
            postWeddingGate);
        VerifyChain(context, nicole, "children variant 003D71", HearthId("3D71"), "GooBelt.esp:000A28", "GooBelt.esp:000AB7", ChildrenChain,
            DialogResponses.Flag.InvisibleContinue, [HearthId("3D72")], "TIF_GooBelt_MarriageGreeting", fragmentOnFirst: true, marriageProperty, quest, childrenGate);
        VerifyChain(context, nicole, "Elope", "GooBelt.esp:000AA3", "GooBelt.esp:000AA4", "GooBelt.esp:000ABE", ElopeChain,
            DialogResponses.Flag.Goodbye, [], "TIF_GooBelt_MarriageElope", fragmentOnFirst: false, marriageProperty, quest, elopeState);

        // Every INFO reachable from a force-greeted topic (the post-wedding greeting, the children variant's first topic and the Elope topic)
        // has exactly one response, because only the first would play.
        var topics = mod.DialogTopics.ToDictionary(topic => Describe(topic.FormKey));
        var pending = new Queue<string>([SkyrimId("2E118"), HearthId("3D71"), "GooBelt.esp:000AA3"]);
        var seen = new HashSet<string>();
        var infoCount = 0;
        var multiResponse = new List<string>();
        while (pending.TryDequeue(out var key))
        {
            if (!seen.Add(key) || !topics.TryGetValue(key, out var topic))
            {
                continue;
            }

            foreach (var info in topic.Responses)
            {
                infoCount++;
                if (info.Responses.Count != 1)
                {
                    multiResponse.Add($"{info.EditorID} ({info.Responses.Count})");
                }

                foreach (var link in info.LinkTo)
                {
                    pending.Enqueue(Describe(link.FormKey));
                }
            }
        }

        context.Check($"every INFO reachable from a force-greeted topic of ours (02E118, 003D71, the Elope topic) has exactly one response ({infoCount} INFOs seen)"
            + (multiResponse.Count > 0 ? $": {string.Join(", ", multiResponse)}" : string.Empty), infoCount > 0 && multiResponse.Count == 0);
    }

    private static void VerifyChain(
        VerificationContext context, FormKey nicole, string name, string firstTopicKey, string firstInfoKey, string branchKey, ChainEntry[] chain,
        DialogResponses.Flag lastFlags, string[] lastLinks, string script, bool fragmentOnFirst, string property, FormKey quest, params string[] firstConditions)
    {
        var mod = context.Mod;
        var firstTopic = mod.DialogTopics.SingleOrDefault(topic => Describe(topic.FormKey) == firstTopicKey);
        var first = firstTopic?.Responses.SingleOrDefault(info => Describe(info.FormKey) == firstInfoKey);
        var firstLine = first?.Responses.SingleOrDefault()?.Text.String;
        context.Check($"{name}: the force-greeted INFO {firstInfoKey} has one response, InvisibleContinue, and links only to the first chained topic {chain[0].Topic}",
            first is not null && first.Responses.Count == 1 && first.Responses[0].ResponseNumber == 1
            && (first.Flags?.Flags ?? 0) == DialogResponses.Flag.InvisibleContinue
            && first.LinkTo.Select(link => Describe(link.FormKey)).SequenceEqual([chain[0].Topic])
            && firstConditions.All(condition => first.Conditions.Select(item => Describe(item, nicole)).Contains(condition)));
        context.Check($"{name}: the force-greeted INFO says the speech's first line",
            firstLine == (name.StartsWith("Elope", StringComparison.Ordinal) ? ElopeLines[0] : RingLines[0]));

        var branch = mod.DialogBranches.SingleOrDefault(candidate => Describe(candidate.FormKey) == branchKey);
        context.Check($"{name}: chain branch {branchKey} is a plain (flags none) player branch of the marriage quest, starting at {chain[0].Topic}",
            branch is not null && branch.Category == DialogBranch.CategoryType.Player && (branch.Flags ?? 0) == 0
            && branch.Quest.FormKey == quest && branch.StartingTopic.FormKeyNullable is { } start && Describe(start) == chain[0].Topic);

        var lastIndex = chain.Length - 1;
        for (var index = 0; index <= lastIndex; index++)
        {
            var entry = chain[index];
            var last = index == lastIndex;
            var topic = mod.DialogTopics.SingleOrDefault(candidate => Describe(candidate.FormKey) == entry.Topic);
            context.Check($"{name}: chained topic {entry.Topic} GooBelt_Nicole{entry.EditorStem}Topic is a Topic/CUST topic of the marriage quest in {branchKey}",
                topic?.EditorID == $"GooBelt_Nicole{entry.EditorStem}Topic" && topic.Category == DialogTopic.CategoryEnum.Topic
                && topic.Subtype == DialogTopic.SubtypeEnum.Custom && topic.SubtypeName.Type == "CUST" && topic.Quest.FormKeyNullable == quest
                && topic.Branch.FormKeyNullable is { } topicBranch && Describe(topicBranch) == branchKey && topic.Responses.Count == 1);
            var info = topic?.Responses.SingleOrDefault();
            var expectedLinks = last ? lastLinks : [chain[index + 1].Topic];
            var expectedFlags = last ? lastFlags : DialogResponses.Flag.InvisibleContinue;
            context.Check($"{name}: chained INFO {entry.Info} GooBelt_Nicole{entry.EditorStem}Info: the exact gate [Nicole, {string.Join("; ", firstConditions)}] with FIN's love interest alias 0 swapped for our Nicole alias 1, one response \"{entry.Line}\", "
                + $"flags {expectedFlags}, links [{string.Join(", ", expectedLinks.Take(3))}{(expectedLinks.Length > 3 ? ", ..." : string.Empty)}] ({expectedLinks.Length})",
                info is not null && Describe(info.FormKey) == entry.Info && info.EditorID == $"GooBelt_Nicole{entry.EditorStem}Info"
                && info.Conditions.Select(condition => Describe(condition, nicole)).SequenceEqual([IsNicole, .. firstConditions.Select(condition => condition == Alias0 ? NicoleAlias : condition)])
                && info.Responses.Count == 1 && info.Responses[0].ResponseNumber == 1 && info.Responses[0].Text.String == entry.Line
                && entry.Line.Length <= MaxLineLength && (info.Flags?.Flags ?? 0) == expectedFlags
                && info.LinkTo.Select(link => Describe(link.FormKey)).SequenceEqual(expectedLinks));
            var adapter = info?.VirtualMachineAdapter as IDialogResponsesAdapterGetter;
            if (last && !fragmentOnFirst)
            {
                var fragmentScript = adapter?.Scripts.SingleOrDefault();
                context.Check($"{name}: only the last INFO {entry.Info} carries the fragment {script}, at the end, with Marriage = the marriage quest",
                    fragmentScript?.Name == script && adapter?.ScriptFragments?.OnEnd?.ScriptName == script && adapter.ScriptFragments.OnBegin is null
                    && fragmentScript.Properties.OfType<ScriptObjectProperty>().Select(Describe).SequenceEqual([property]));
            }
            else
            {
                context.Check($"{name}: chained INFO {entry.Info} has no fragment", adapter is null);
            }
        }

        if (!fragmentOnFirst)
        {
            context.Check($"{name}: the force-greeted INFO has no fragment (the speech finishes first)", first?.VirtualMachineAdapter is null);
        }
    }
}
