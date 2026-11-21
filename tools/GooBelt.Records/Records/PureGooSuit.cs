using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using static GooBelt.Records.BuildHelpers;

namespace GooBelt.Records;

// The Pure Goo Suit (docs/spec/quests/the-pure-goo-suit.md): the quest with its Yngol Barrow, boss and map-marker aliases, the companion-state global and Nicole's follow and wait packages. The dialogue is in DialoguePureGooSuit.cs.
internal static class PureGooSuit
{
    // Alias IDs, shared by the quest, the packages and the quest script's alias properties.
    internal const int PlayerAliasId = 0;
    internal const int NicoleAliasId = 1;
    internal const int RuinAliasId = 2;
    internal const int BossAliasId = 3;
    internal const int MarkerAliasId = 4;

    // Companion states held in GooBelt_PureGooSuitCompanionState: the package conditions and the quest script both use them.
    internal const int StateNone = 0;
    internal const int StateFollow = 1;
    internal const int StateWait = 2;

    // How close to the ruin's map marker the waiting Nicole sandboxes, in game units.
    private const uint WaitRadius = 512;
    // Data indexes of the Sandbox package template (Mutagen reads them from the copied vanilla package).
    private const int SandboxAllowEating = 1;
    private const int SandboxAllowSleeping = 3;

    public static GlobalInt BuildCompanionState(SkyrimMod mod)
    {
        // 0 = Nicole keeps her own schedule, 1 = follows the player, 2 = waits at the ruin; written only by the quest script.
        var state = new GlobalInt(mod) { EditorID = "GooBelt_PureGooSuitCompanionState", Data = StateNone };
        state.WithFormKey(FormIds.PureGooSuitCompanionState);
        mod.Globals.Add(state);
        return state;
    }

    // Both packages are gated by the companion-state global, so with state 0 neither applies and Nicole's own schedule runs.
    public static (Package Follow, Package Wait) BuildPackages(SkyrimMod mod, SkyrimMod skyrim)
    {
        var follow = Copy(skyrim, GameForms.PlayerFollowerPackage, FormIds.PureGooSuitFollowPackage, "GooBelt_PureGooSuitFollowPackage");
        follow.Conditions.Add(Conditions.GlobalCondition(FormIds.PureGooSuitCompanionState, CompareOperator.EqualTo, StateFollow));
        mod.Packages.Add(follow);

        var wait = Copy(skyrim, GameForms.SandboxPackageSource, FormIds.PureGooSuitWaitPackage, "GooBelt_PureGooSuitWaitPackage");
        wait.Conditions.Add(Conditions.GlobalCondition(FormIds.PureGooSuitCompanionState, CompareOperator.EqualTo, StateWait));
        // Sandbox near the RuinMarker alias; the package must be owned by the quest for the alias to resolve.
        if (!wait.Data.TryGetValue(0, out var data) || data is not PackageDataLocation location)
        {
            throw new InvalidDataException("The Sandbox package source has no location data at index 0.");
        }

        location.Location.Target = new LocationFallback
        {
            Type = LocationTargetRadius.LocationType.AliasForReference,
            Data = MarkerAliasId,
        };
        location.Location.Radius = WaitRadius;
        // She waits, so no meals or naps at the ruin.
        SetBool(wait, SandboxAllowEating, false);
        SetBool(wait, SandboxAllowSleeping, false);
        mod.Packages.Add(wait);
        return (follow, wait);
    }

    public static Quest BuildQuest(SkyrimMod mod, GlobalInt state, Package follow, Package wait)
    {
        // No Run Once flag: Stop() then Start() refills the aliases, so the quest can run again.
        var quest = NewQuest(
            mod, FormIds.PureGooSuitQuest, "GooBelt_PureGooSuit", name: "The Pure Goo Suit",
            description: "Nicole wants to field-test her Black Soul-Goo suit, and has offered to come with me to Yngol Barrow.",
            type: Quest.TypeEnum.SideQuest, flags: 0, priority: 50, nextAliasId: 5);

        var script = BuildHelpers.Script("GooBelt_PureGooSuitQuestScript");
        script.Properties.Add(AliasProperty(FormIds.PureGooSuitQuest, "NicoleAlias", NicoleAliasId));
        script.Properties.Add(AliasProperty(FormIds.PureGooSuitQuest, "Ruin", RuinAliasId));
        script.Properties.Add(AliasProperty(FormIds.PureGooSuitQuest, "Boss", BossAliasId));
        script.Properties.Add(BuildHelpers.ObjectProperty("CompanionState", state.FormKey));
        script.Properties.Add(BuildHelpers.ObjectProperty("RecipeUnlocked", FormIds.SoulGooArmorRecipesUnlocked));
        script.Properties.Add(BuildHelpers.ObjectProperty("PotentialFollowerFaction", GameForms.PotentialFollowerFaction));
        script.Properties.Add(BuildHelpers.ObjectProperty("GooProtection", FormIds.GooProtectionQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("UDCDmain", GameForms.UdCustomDeviceQuest));
        script.Properties.Add(BuildHelpers.ObjectProperty("LockableKeyword", GameForms.ZadLockable));
        script.Properties.Add(BuildHelpers.ObjectProperty("SpareCatsuitInventory", FormIds.SpareCatsuitInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("SpareGlovesInventory", FormIds.SpareGlovesInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("SpareBootsInventory", FormIds.SpareBootsInventory));
        script.Properties.Add(BuildHelpers.ObjectProperty("SpareHoodInventory", FormIds.SpareHoodInventory));
        var adapter = BuildHelpers.QuestAdapter(script);
        adapter.Aliases.Add(AliasScript(FormIds.PureGooSuitQuest, "Player", PlayerAliasId, "GooBelt_PureGooSuitPlayerAlias"));
        adapter.Aliases.Add(AliasScript(FormIds.PureGooSuitQuest, "Boss", BossAliasId, "GooBelt_PureGooSuitBossAlias"));
        quest.VirtualMachineAdapter = adapter;

        quest.Stages.Add(Stage(10, "Nicole came with me to test her Black Soul-Goo suit at <Alias=Ruin>. I should defeat its guardian."));
        quest.Stages.Add(Stage(50, "The guardian of <Alias=Ruin> is dead. I should talk to Nicole about how the suit held up."));
        quest.Stages.Add(Stage(60, "The suit kept Nicole safe, but it has no armor. She went home to improve it, and I should visit her in a few days."));
        quest.Stages.Add(Stage(70, "Nicole should have finished her research by now. I should go and check on her."));
        quest.Stages.Add(Stage(100, "Nicole is wearing a new armored Red Soul-Goo suit, and her findings taught me how to craft the armored Soul-Goo pieces.", complete: true));

        quest.Objectives.Add(Objective(10, "Defeat the guardian of <Alias=Ruin>", BossAliasId));
        // Shown by the quest script while Nicole waits at the ruin; it is a script state, not a stage, because stages only move forward.
        quest.Objectives.Add(Objective(20, "Return to Nicole at <Alias=Ruin>", NicoleAliasId));
        quest.Objectives.Add(Objective(50, "Talk to Nicole", NicoleAliasId));
        // No marker: she is at home on her normal schedule and the player finds her the way they always do.
        quest.Objectives.Add(Objective(60, "Visit Nicole in a few days", targetAlias: null));
        quest.Objectives.Add(Objective(70, "I wonder how Nicole's doing. I should go and check on her.", NicoleAliasId));

        quest.Aliases.Add(ForcedReference(PlayerAliasId, "Player", GameForms.PlayerRef));
        var nicoleAlias = NicoleAlias((uint)NicoleAliasId);
        nicoleAlias.PackageData.Add(new FormLink<IPackageGetter>(follow.FormKey));
        nicoleAlias.PackageData.Add(new FormLink<IPackageGetter>(wait.FormKey));
        quest.Aliases.Add(nicoleAlias);

        // Yngol Barrow is forced (the user's decision), and none of the three aliases reserves anything: vanilla's dunYngolBarrowQST
        // starts on the player's first entry and its location alias lacks AllowReserved, so a reservation would keep it from starting.
        quest.Aliases.Add(new QuestAlias
        {
            ID = (uint)RuinAliasId,
            Name = "Ruin",
            Type = QuestAlias.TypeEnum.Location,
            // StoresText: without it the objective and log text show "[...]" for <Alias=Ruin> (seen in 0.3.117); vanilla CR05 and DLC1RH03 set it.
            Flags = QuestAlias.Flag.StoresText,
            SpecificLocation = new FormLinkNullable<ILocationGetter>(GameForms.YngolBarrowLocation),
        });
        // Yngol's Shade, the only Boss-ref-type reference in the barrow.
        quest.Aliases.Add(ForcedReference(BossAliasId, "Boss", GameForms.YngolBarrowBoss));
        quest.Aliases.Add(ForcedReference(MarkerAliasId, "RuinMarker", GameForms.YngolBarrowMapMarker));
        return quest;
    }

    // The quest's Nicole alias is forced to her placed reference once the manual source has been applied.
    public static void BindNicole(Quest quest, FormKey nicoleRef) =>
        quest.Aliases.Single(alias => alias.ID == NicoleAliasId).ForcedReference = new FormLinkNullable<IPlacedGetter>(nicoleRef);

    private static Package Copy(SkyrimMod skyrim, FormKey sourceKey, FormKey targetKey, string editorId)
    {
        var source = skyrim.Packages.SingleOrDefault(package => package.FormKey == sourceKey)
            ?? throw new InvalidDataException($"Vanilla package source {sourceKey} is missing.");
        var package = source.DeepCopy();
        package.WithFormKey(targetKey);
        package.EditorID = editorId;
        package.Conditions.Clear();
        // Alias data (the wait location) resolves through the owning quest.
        package.OwnerQuest = new FormLinkNullable<IQuestGetter>(FormIds.PureGooSuitQuest);
        return package;
    }

    private static void SetBool(Package package, int index, bool value)
    {
        if (!package.Data.TryGetValue((sbyte)index, out var data) || data is not PackageDataBool boolean)
        {
            throw new InvalidDataException($"Package {package.EditorID} has no bool data at index {index}.");
        }

        boolean.Data = value;
    }
}
