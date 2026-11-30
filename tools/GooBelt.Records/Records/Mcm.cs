using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;
using static GooBelt.Records.BuildHelpers;

namespace GooBelt.Records;

// The SkyUI MCM quest and its Debug-page confirmation messages (docs/spec/mcm.md).
internal static class Mcm
{
    public static void Build(SkyrimMod mod)
    {
        var quest = NewQuest(
            mod, FormIds.McmQuest, "GooBelt_MCM", name: "Nicole's Goo Research",
            type: Quest.TypeEnum.None, flags: Quest.Flag.StartGameEnabled, priority: 0, nextAliasId: 1);

        var script = BuildHelpers.Script("GooBelt_MCMConfigScript");
        script.Properties.Add(ObjectProperty("EvolutionThresholdOverride", FormIds.EvolutionThresholdOverride));
        script.Properties.Add(ObjectProperty("PureGooThresholdOverride", FormIds.PureGooThresholdOverride));
        script.Properties.Add(ObjectProperty("InitQuest", FormIds.InitQuest));
        script.Properties.Add(ObjectProperty("ImplantRendered", FormIds.ImplantRendered));
        script.Properties.Add(ObjectProperty("ImplantInventory", FormIds.ImplantInventory));
        script.Properties.Add(ObjectProperty("Marriage", FormIds.NicoleMarriageQuest));
        script.Properties.Add(ObjectProperty("ConfirmRemoveRing", FormIds.McmRemoveRingMsg));
        script.Properties.Add(ObjectProperty("ConfirmInstallRing", FormIds.McmInstallRingMsg));

        var adapter = QuestAdapter(script);
        var ticker = AliasScript(FormIds.McmQuest, "Player", 0, "GooBelt_ImplantTickerScript");
        ticker.Scripts[0].Properties.Add(ObjectProperty("ImplantRendered", FormIds.ImplantRendered));
        adapter.Aliases.Add(ticker);
        quest.VirtualMachineAdapter = adapter;

        quest.Aliases.Add(ForcedReference(0, "Player", GameForms.PlayerRef));

        var remove = new Message(FormIds.McmRemoveRingMsg, mod.SkyrimRelease) { EditorID = "GooBelt_MCMRemoveRingMsg" };
        remove.Description = "Remove Nicole's Ring? The ring is destroyed and the marriage state is unchanged.";
        remove.Flags = Message.Flag.MessageBox;
        remove.MenuButtons.Add(new MessageButton { Text = "Yes" });
        remove.MenuButtons.Add(new MessageButton { Text = "No" });
        mod.Messages.Add(remove);

        var install = new Message(FormIds.McmInstallRingMsg, mod.SkyrimRelease) { EditorID = "GooBelt_MCMInstallRingMsg" };
        install.Description = "Install Nicole's Ring? This uses the post-wedding fit and may re-hire Nicole.";
        install.Flags = Message.Flag.MessageBox;
        install.MenuButtons.Add(new MessageButton { Text = "Yes" });
        install.MenuButtons.Add(new MessageButton { Text = "No" });
        mod.Messages.Add(install);
    }
}
