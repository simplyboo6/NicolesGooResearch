using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The SkyUI MCM (docs/spec/mcm.md). Expectations are written out independently of the builder.
internal static class McmVerifier
{
    private static readonly FormKey McmQuestKey = new(GameForms.GooBelt, 0xAF7);
    private static readonly FormKey RemoveRing = new(GameForms.GooBelt, 0xAF8);
    private static readonly FormKey InstallRing = new(GameForms.GooBelt, 0xAF9);

    public static void Verify(VerificationContext context, string repoRoot)
    {
        var mod = context.Mod;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.FormKey == McmQuestKey);
        context.Check("the MCM quest exists at 000AF7 as GooBelt_MCM",
            quest?.EditorID == "GooBelt_MCM" && quest.Flags.HasFlag(Quest.Flag.StartGameEnabled)
            && quest.Type == Quest.TypeEnum.None && quest.Stages.Count == 0 && quest.Objectives.Count == 0);
        if (quest is null)
        {
            return;
        }

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_MCMConfigScript");
        context.Check("the MCM carries GooBelt_MCMConfigScript",
            script is not null && quest.VirtualMachineAdapter!.Scripts.Count == 1);
        if (script is not null)
        {
            context.Check("the MCM links the two threshold globals, the init quest, the implant, the marriage quest and both confirmations",
                context.ObjectProperty(script, "EvolutionThresholdOverride") == FormIds.EvolutionThresholdOverride
                && context.ObjectProperty(script, "PureGooThresholdOverride") == FormIds.PureGooThresholdOverride
                && context.ObjectProperty(script, "InitQuest") == FormIds.InitQuest
                && context.ObjectProperty(script, "ImplantRendered") == FormIds.ImplantRendered
                && context.ObjectProperty(script, "ImplantInventory") == FormIds.ImplantInventory
                && context.ObjectProperty(script, "Marriage") == FormIds.NicoleMarriageQuest
                && context.ObjectProperty(script, "ConfirmRemoveRing") == RemoveRing
                && context.ObjectProperty(script, "ConfirmInstallRing") == InstallRing);
        }

        var alias = quest.Aliases.SingleOrDefault(candidate => candidate.ID == 0);
        context.Check("the MCM has the forced player alias for the one-second implant ticker",
            alias?.Name == "Player" && alias.ForcedReference.FormKeyNullable == GameForms.PlayerRef);
        var aliasScript = quest.VirtualMachineAdapter?.Aliases
            .SingleOrDefault(candidate => candidate.Property.Alias == 0)?.Scripts
            .SingleOrDefault(candidate => candidate.Name == "GooBelt_ImplantTickerScript");
        context.Check("the MCM player alias carries GooBelt_ImplantTickerScript linked to the implant rendered record",
            aliasScript is not null && context.ObjectProperty(aliasScript, "ImplantRendered") == FormIds.ImplantRendered);

        VerifyConfirmation(context, RemoveRing, "GooBelt_MCMRemoveRingMsg");
        VerifyConfirmation(context, InstallRing, "GooBelt_MCMInstallRingMsg");
        VerifySource(context, repoRoot);
    }

    private static void VerifyConfirmation(VerificationContext context, FormKey key, string editorId)
    {
        var message = context.Mod.Messages.SingleOrDefault(candidate => candidate.FormKey == key);
        if (message is null)
        {
            context.Check($"the MCM confirmation {editorId} exists as a two-button message box", false);
            return;
        }

        context.Check($"the MCM confirmation {editorId} exists as a two-button message box",
            message.EditorID == editorId && message.Flags.HasFlag(Message.Flag.MessageBox)
            && message.MenuButtons.Select(button => button.Text?.String).SequenceEqual(["Yes", "No"]));
    }

    private static void VerifySource(VerificationContext context, string repoRoot)
    {
        var path = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_MCMConfigScript.psc");
        var ticker = Path.Combine(repoRoot, "Scripts", "Source", "GooBelt_ImplantTickerScript.psc");
        context.Check("the MCM config and ticker sources exist",
            File.Exists(path) && File.Exists(ticker));
        if (!File.Exists(path) || !File.Exists(ticker))
        {
            return;
        }

        var source = File.ReadAllText(path);
        var tick = File.ReadAllText(ticker);
        context.Check("the MCM initializes its four pages in OnConfigInit",
            source.Contains("Event OnConfigInit()\n    ModName = \"Nicole's Goo Research\"\n    InitPages()", StringComparison.Ordinal));
        context.Check("the MCM has the Implant, Autonomous Master, Quests and Debug pages as translation keys",
            source.Contains("Pages[0] = \"$GooBelt_Page_Implant\"", StringComparison.Ordinal)
            && source.Contains("Pages[1] = \"$GooBelt_Page_AutonomousMaster\"", StringComparison.Ordinal)
            && source.Contains("Pages[2] = \"$GooBelt_Page_Quests\"", StringComparison.Ordinal)
            && source.Contains("Pages[3] = \"$GooBelt_Page_Debug\"", StringComparison.Ordinal));
        context.Check("the Autonomous Master page has the linger setting, status, early release, belt and Pet suit removal and both debug actions",
            source.Contains("AutonomousPetLingerMinutes", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_ReleaseContractEarly", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_RemoveBelt", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_RemovePetSuit", StringComparison.Ordinal)
            && source.Contains("_oidAutonomousRemovePetSuit", StringComparison.Ordinal)
            && source.Contains("AutonomousPetSuitInventory()", StringComparison.Ordinal)
            && source.Contains("AutonomousPetSuitRendered()", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_EndContractDebug", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_CompleteContractDebug", StringComparison.Ordinal)
            && source.Contains("Autonomous()", StringComparison.Ordinal));
        var menuAcceptStart = source.IndexOf("Event OnOptionMenuAccept", StringComparison.Ordinal);
        var menuAcceptEnd = menuAcceptStart < 0 ? -1 : source.IndexOf("EndEvent", menuAcceptStart, StringComparison.Ordinal);
        var menuAccept = menuAcceptStart >= 0 && menuAcceptEnd > menuAcceptStart
            ? source[menuAcceptStart..menuAcceptEnd] : "";
        context.Check("the Autonomous Master page selects a debug task and queues it only from the trigger button",
            source.Contains("$GooBelt_Header_TasksDebug", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_TaskToTrigger", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_TriggerTask", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_CancelTask", StringComparison.Ordinal)
            && source.Contains("TaskOptions()", StringComparison.Ordinal)
            && source.Contains("SetConfigInt(\"AutonomousDebugTask\"", StringComparison.Ordinal)
            && source.Contains("_oidAutonomousTriggerTask", StringComparison.Ordinal)
            && source.Contains("QueueDebugTask(DebugTaskIndex())", StringComparison.Ordinal)
            && source.Contains("QueueDebugCancel(", StringComparison.Ordinal)
            && !menuAccept.Contains("QueueDebugTask(", StringComparison.Ordinal));
        context.Check("MCM clickable actions show In Progress and disable themselves while deferred work is pending",
            source.Contains("MarkOptionInProgress(", StringComparison.Ordinal)
            && source.Contains("SetTextOptionValue(a_option, \"$GooBelt_Value_InProgress\")", StringComparison.Ordinal)
            && source.Contains("SetOptionFlags(a_option, OPTION_FLAG_DISABLED)", StringComparison.Ordinal)
            && source.Contains("DisableAutonomousDebugActions()", StringComparison.Ordinal)
            && source.Contains("PendingDebugAction()", StringComparison.Ordinal)
            && source.Contains("HasActiveEvent()", StringComparison.Ordinal)
            && !source.Contains("elseif loc_ab.HasActiveEvent()\n                _oidAutonomousTriggerTask", StringComparison.Ordinal)
            && source.Contains("QueueDebugEnd()", StringComparison.Ordinal)
            && source.Contains("QueueDebugComplete()", StringComparison.Ordinal)
            && source.Contains("AddRemovalAction(", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Value_NotWorn", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Value_InProgress", StringComparison.Ordinal));
        context.Check("the MCM exposes both Nicole waits and the lockout tunables",
            source.Contains("NicoleReturnDays", StringComparison.Ordinal)
            && source.Contains("PureGooResearchDays", StringComparison.Ordinal)
            && source.Contains("WardedLockoutMinDays", StringComparison.Ordinal)
            && source.Contains("WardedLockoutMaxDays", StringComparison.Ordinal)
            && source.Contains("WardedLockoutCapDays", StringComparison.Ordinal));
        context.Check("the Debug page has both ring actions and the Dwemer Implant install/stop/remove",
            source.Contains("$GooBelt_Label_RemoveNicolesRing", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_InstallNicolesRing", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_InstallDwemerImplant", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_StopDwemerImplant", StringComparison.Ordinal)
            && source.Contains("$GooBelt_Label_RemoveDwemerImplant", StringComparison.Ordinal));
        context.Check("MCM removals and installs are queued and processed after the menu closes",
            source.Contains("EnqueueRemoval", StringComparison.Ordinal)
            && source.Contains("ProcessPendingRemovals", StringComparison.Ordinal)
            && source.Contains("ProcessPendingActions", StringComparison.Ordinal)
            && source.Contains("McmInstallImplantKey()", StringComparison.Ordinal)
            && source.Contains("McmInstallRingKey()", StringComparison.Ordinal)
            && source.Contains("Marriage.RequestRingLock()", StringComparison.Ordinal)
            && !source.Contains("Marriage.LockRing()", StringComparison.Ordinal)
            && source.Contains("Marriage.RemoveRing()", StringComparison.Ordinal)
            && source.Contains("Utility.IsInMenuMode()", StringComparison.Ordinal)
            && tick.Contains("ProcessPendingActions()", StringComparison.Ordinal));
        context.Check("the ticker calls the implant's FastTick every second and re-registers on load",
            tick.Contains("FastTick()", StringComparison.Ordinal)
            && tick.Contains("RegisterForSingleUpdate(1.0)", StringComparison.Ordinal)
            && tick.Contains("OnPlayerLoadGame()", StringComparison.Ordinal)
            && tick.Contains("GetItemCount(ImplantRendered) > 0", StringComparison.Ordinal)
            && tick.Contains("DwemerControlMonitor()", StringComparison.Ordinal)
            && tick.Contains("IsRunning()", StringComparison.Ordinal));
    }
}
