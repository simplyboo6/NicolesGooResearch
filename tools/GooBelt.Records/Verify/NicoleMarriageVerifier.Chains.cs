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
        var elopeState = "GetGlobalValue GooBelt.esp:000ABF == 4";
        var marriageProperty = Object("Marriage", "GooBelt.esp:000A05");
        // The first line's gate, which every chained line repeats (FIN stage 10, not 5, so it holds through the speech: the house choice sets 10 afterward).
        string[] postWeddingGate = [$"GetStageDone {Wedding} 100 == 1", $"GetStageDone {Wedding} 200 == 0", $"GetStageDone {Fin} 10 == 0", Alias0, NoChildOnPlayer];
        string[] childrenGate = ["GetInFaction " + AdoptionFaction + " == 1" + PlayerRunOn, $"GetStageDone {Wedding} 100 == 1", $"GetStageDone {Wedding} 200 == 0",
            $"GetStageDone {Fin} 10 == 0", Alias0];

        // Each chain: the force-greeted INFO's topic, its INFO, the chain's branch and entries, the flags and links of the last INFO and the
        // fragment's place (the first INFO for the marriage greeting, which must lock the ring as early as before; the last for the Elope).
        VerifyChain(context, nicole, "post-wedding greeting 02E118", SkyrimId("2E118"), "GooBelt.esp:000A27", "GooBelt.esp:000AB0", PostWeddingChain,
            0, [.. WeddingGreetingLinks(), Farmhouse], "TIF_GooBelt_MarriageGreeting", fragmentOnFirst: true, marriageProperty, quest,
            2, postWeddingGate);
        VerifyNoHouseInfo(context, nicole, postWeddingGate, marriageProperty);
        VerifyChain(context, nicole, "children variant 003D71", HearthId("3D71"), "GooBelt.esp:000A28", "GooBelt.esp:000AB7", ChildrenChain,
            DialogResponses.Flag.InvisibleContinue, [HearthId("3D72")], "TIF_GooBelt_MarriageGreeting", fragmentOnFirst: true, marriageProperty, quest, 1, childrenGate);
        VerifyChain(context, nicole, "Elope", "GooBelt.esp:000AA3", "GooBelt.esp:000AA4", "GooBelt.esp:000ABE", ElopeChain,
            DialogResponses.Flag.Goodbye, [], "TIF_GooBelt_MarriageElope", fragmentOnFirst: false, marriageProperty, quest, 1, elopeState);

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
        DialogResponses.Flag lastFlags, string[] lastLinks, string script, bool fragmentOnFirst, string property, FormKey quest, int lastTopicInfos, params string[] firstConditions)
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
                && topic.Branch.FormKeyNullable is { } topicBranch && Describe(topicBranch) == branchKey && topic.Responses.Count == (last ? lastTopicInfos : 1));
            // The post-wedding chain's last topic also holds the no-house INFO, ahead of this one (VerifyNoHouseInfo).
            var info = topic?.Responses.LastOrDefault();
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

    // The post-wedding greeting's last line for a player who owns no house: ahead of the has-house line in PostWeddingLine4Topic, a goodbye with no
    // links and the farmhouse fragment (FIN stage 10 only), gated like the chained lines and on owning none of the 28 houses the choices test.
    private static void VerifyNoHouseInfo(VerificationContext context, FormKey nicole, string[] gate, string marriageProperty)
    {
        var topic = context.Mod.DialogTopics.SingleOrDefault(candidate => Describe(candidate.FormKey) == PostWeddingChain[2].Topic);
        var info = topic?.Responses.FirstOrDefault();
        const string line = "Married. It feels less like an experiment than I thought it would. Until you have a home of your own, I'll stay on at the farmhouse.";
        context.Check("the no-house INFO 000AED GooBelt_NicoleMarriagePostWeddingLine4NoHouseInfo is first in PostWeddingLine4Topic, ahead of the has-house INFO 000AAF",
            topic is not null && topic.Responses.Select(candidate => Describe(candidate.FormKey)).SequenceEqual(["GooBelt.esp:000AED", PostWeddingChain[2].Info])
            && info?.EditorID == "GooBelt_NicoleMarriagePostWeddingLine4NoHouseInfo");
        context.Check("the no-house INFO says the one spec line, is a goodbye, has no links and is not an InvisibleContinue",
            info is not null && info.Responses.Count == 1 && info.Responses[0].ResponseNumber == 1 && info.Responses[0].Text.String == line
            && line.Length <= MaxLineLength && info.Flags?.Flags == DialogResponses.Flag.Goodbye && info.LinkTo.Count == 0);
        var adapter = info?.VirtualMachineAdapter as IDialogResponsesAdapterGetter;
        var script = adapter?.Scripts.SingleOrDefault();
        context.Check("the no-house INFO runs the farmhouse fragment TIF_GooBelt_MarriageFarmhouse at the end of the line with only FIN = RelationshipMarriageFIN",
            script?.Name == "TIF_GooBelt_MarriageFarmhouse" && adapter?.ScriptFragments?.OnEnd?.ScriptName == "TIF_GooBelt_MarriageFarmhouse"
            && adapter.ScriptFragments.OnBegin is null && script.Properties.Count == 1
            && script.Properties.OfType<ScriptObjectProperty>().Select(Describe).SequenceEqual([Object("FIN", Fin)]));

        var conditions = info?.Conditions.Select(condition => Describe(condition, nicole)).ToList() ?? [];
        var chainGate = new[] { IsNicole }.Concat(gate.Select(condition => condition == Alias0 ? NicoleAlias : condition)).ToList();
        var owns = conditions.Skip(chainGate.Count).ToList();
        string[] expectedOwns =
        [
            .. new[] { "Whiterun", "Riften", "Markarth", "Windhelm", "Solitude" }.Select(label => Var(HousePurchase, $"::{label}HouseVar_var", "==", 0)),
            .. new[] { "Falkreath", "Hjaalmarch", "Pale" }.Select(label => Var(Adoptable, $"::BYOHAdoption_PlayerOwns_BYOH{label}_var", "==", 0)),
            .. Enumerable.Range(1, 20).Select(number => Var(CcHouses, $"PlayerOwns_CCHouse{number:00}", "==", 0)),
        ];
        context.Check("the no-house INFO has the chained lines' gate (Nicole, wedding done, FIN stage 10 not done, our Nicole alias, no child)",
            conditions.Take(chainGate.Count).SequenceEqual(chainGate));
        context.Check("the no-house INFO then has exactly 28 ownership == 0 conditions (five cities, three homesteads, 20 CC houses), all ANDed",
            owns.Count == 28 && owns.OrderBy(item => item, StringComparer.Ordinal).SequenceEqual(expectedOwns.OrderBy(item => item, StringComparer.Ordinal))
            && info!.Conditions.Skip(chainGate.Count).All(condition => (condition.Flags & Condition.Flag.OR) == 0));
    }
}
