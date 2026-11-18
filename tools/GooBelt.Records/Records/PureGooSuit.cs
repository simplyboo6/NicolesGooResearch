using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

// The Pure Goo Suit (docs/spec/quests/the-pure-goo-suit.md): the quest with its ruin, boss and map-marker aliases, the list of
// hold locations, the companion-state global and Nicole's follow and wait packages. The dialogue is in DialoguePureGooSuit.cs.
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

    // The nine Skyrim holds; a ruin must be inside one of them, which keeps Solstheim (its own root location) out.
    public static FormList BuildHolds(SkyrimMod mod)
    {
        var list = new FormList(FormIds.PureGooSuitHolds, SkyrimRelease.SkyrimSE)
        {
            EditorID = "GooBelt_PureGooSuitHolds",
            Items = [.. GameForms.HoldLocations.Select(hold => new FormLink<ISkyrimMajorRecordGetter>(hold))],
        };
        mod.FormLists.Add(list);
        return list;
    }

    // Both packages are gated by the companion-state global, so with state 0 neither applies and Nicole's own schedule runs.
    public static (Package Follow, Package Wait) BuildPackages(SkyrimMod mod, SkyrimMod skyrim)
    {
        var follow = Copy(skyrim, GameForms.PlayerFollowerPackage, FormIds.PureGooSuitFollowPackage, "GooBelt_PureGooSuitFollowPackage");
        SetStateCondition(follow, StateFollow);
        mod.Packages.Add(follow);

        var wait = Copy(skyrim, GameForms.SandboxPackageSource, FormIds.PureGooSuitWaitPackage, "GooBelt_PureGooSuitWaitPackage");
        SetStateCondition(wait, StateWait);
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

    public static Quest BuildQuest(SkyrimMod mod, GlobalInt state, FormList holds, Package follow, Package wait)
    {
        var quest = mod.Quests.AddNew().WithFormKey(FormIds.PureGooSuitQuest);
        quest.EditorID = "GooBelt_PureGooSuit";
        quest.QuestFormVersion = 0;
        quest.Name = "The Pure Goo Suit";
        quest.Description = "Nicole wants to field-test her Black Soul-Goo suit, and has offered to come with me and clear a Nordic ruin.";
        quest.Type = Quest.TypeEnum.SideQuest;
        // No Run Once flag: Stop() then Start() refills the aliases and picks a new ruin.
        quest.Flags = 0;
        quest.Priority = 50;
        quest.NextAliasID = 5;

        var script = BuildHelpers.Script("GooBelt_PureGooSuitQuestScript");
        script.Properties.Add(AliasProperty("NicoleAlias", NicoleAliasId));
        script.Properties.Add(AliasProperty("Ruin", RuinAliasId));
        script.Properties.Add(AliasProperty("Boss", BossAliasId));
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
        adapter.Aliases.Add(AliasScript("Player", PlayerAliasId, "GooBelt_PureGooSuitPlayerAlias"));
        adapter.Aliases.Add(AliasScript("Boss", BossAliasId, "GooBelt_PureGooSuitBossAlias"));
        quest.VirtualMachineAdapter = adapter;

        quest.Stages.Add(Stage(10, "Nicole came with me to test her Black Soul-Goo suit by clearing <Alias=Ruin>. I should kill its leader."));
        quest.Stages.Add(Stage(50, "The leader of <Alias=Ruin> is dead. I should talk to Nicole about how the suit held up."));
        quest.Stages.Add(Stage(60, "The suit kept Nicole safe, but it has no armor. She went home to improve it, and I should visit her in a few days."));
        quest.Stages.Add(Stage(70, "Nicole should have finished her research by now. I should go and check on her."));
        quest.Stages.Add(Stage(100, "Nicole is wearing a new armored Red Soul-Goo suit, and her findings taught me how to craft the armored Soul-Goo pieces.", complete: true));

        quest.Objectives.Add(Objective(10, "Clear the draugr in <Alias=Ruin>", BossAliasId));
        // Shown by the quest script while Nicole waits at the ruin; it is a script state, not a stage, because stages only move forward.
        quest.Objectives.Add(Objective(20, "Return to Nicole at <Alias=Ruin>", NicoleAliasId));
        quest.Objectives.Add(Objective(50, "Talk to Nicole", NicoleAliasId));
        // No marker: she is at home on her normal schedule and the player finds her the way they always do.
        quest.Objectives.Add(Objective(60, "Visit Nicole in a few days", targetAlias: null));
        quest.Objectives.Add(Objective(70, "I wonder how Nicole's doing. I should go and check on her.", NicoleAliasId));

        quest.Aliases.Add(new QuestAlias
        {
            ID = (uint)PlayerAliasId,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(GameForms.PlayerRef),
        });
        var nicoleAlias = new QuestAlias
        {
            ID = (uint)NicoleAliasId,
            Name = "Nicole",
            Type = QuestAlias.TypeEnum.Reference,
            Flags = QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional,
        };
        nicoleAlias.PackageData.Add(new FormLink<IPackageGetter>(follow.FormKey));
        nicoleAlias.PackageData.Add(new FormLink<IPackageGetter>(wait.FormKey));
        quest.Aliases.Add(nicoleAlias);

        // Find Matching Location: a Nordic ruin picked at random from the nine holds, reserved so no other quest uses it.
        var ruinAlias = new QuestAlias
        {
            ID = (uint)RuinAliasId,
            Name = "Ruin",
            Type = QuestAlias.TypeEnum.Location,
            // StoresText: without it the objective and log text show "[...]" for <Alias=Ruin> (seen in 0.3.117); vanilla CR05 and DLC1RH03 set it.
            Flags = QuestAlias.Flag.ReservesLocationOrReference | QuestAlias.Flag.StoresText,
        };
        ruinAlias.Conditions.Add(KeywordCondition(GameForms.LocSetNordicRuin));
        ruinAlias.Conditions.Add(KeywordCondition(GameForms.LocTypeClearable));
        ruinAlias.Conditions.Add(RefTypeCondition(GameForms.LocRefTypeBoss));
        ruinAlias.Conditions.Add(HoldsCondition(holds.FormKey));
        foreach (var excluded in GameForms.ExcludedRuinLocations)
        {
            ruinAlias.Conditions.Add(NotEditorLocationCondition(excluded));
        }

        quest.Aliases.Add(ruinAlias);
        // Required (no Optional flag) so the quest fails to start without a boss and a marker, as in CR05 and DLC1RH03.
        quest.Aliases.Add(FromRuin(BossAliasId, "Boss", GameForms.LocRefTypeBoss));
        quest.Aliases.Add(FromRuin(MarkerAliasId, "RuinMarker", GameForms.MapMarkerRefType));
        return quest;
    }

    // The quest's Nicole alias is forced to her placed reference once the manual source has been applied.
    public static void BindNicole(Quest quest, FormKey nicoleRef) =>
        quest.Aliases.Single(alias => alias.ID == NicoleAliasId).ForcedReference = new FormLinkNullable<IPlacedGetter>(nicoleRef);

    private static QuestAlias FromRuin(int id, string name, FormKey refType) => new()
    {
        ID = (uint)id,
        Name = name,
        Type = QuestAlias.TypeEnum.Reference,
        Location = new LocationAliasReference
        {
            AliasID = RuinAliasId,
            RefType = new FormLinkNullable<ILocationReferenceTypeGetter>(refType),
        },
    };

    private static ScriptObjectProperty AliasProperty(string name, int aliasId) => new()
    {
        Name = name,
        Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.PureGooSuitQuest),
        Alias = (short)aliasId,
    };

    private static QuestFragmentAlias AliasScript(string propertyName, int aliasId, string scriptName) => new()
    {
        Property = new ScriptObjectProperty
        {
            Name = propertyName,
            Object = new FormLink<ISkyrimMajorRecordGetter>(FormIds.PureGooSuitQuest),
            Alias = (short)aliasId,
        },
        Version = 5,
        ObjectFormat = 2,
        Scripts = { BuildHelpers.Script(scriptName) },
    };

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

    private static void SetStateCondition(Package package, int state)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, FormIds.PureGooSuitCompanionState);
        package.Conditions.Add(new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = state });
    }

    private static void SetBool(Package package, int index, bool value)
    {
        if (!package.Data.TryGetValue((sbyte)index, out var data) || data is not PackageDataBool boolean)
        {
            throw new InvalidDataException($"Package {package.EditorID} has no bool data at index {index}.");
        }

        boolean.Data = value;
    }

    private static ConditionFloat KeywordCondition(FormKey keyword)
    {
        var data = new LocationHasKeywordConditionData();
        data.Keyword = new FormLinkOrIndex<IKeywordGetter>(data, keyword);
        return new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = 1 };
    }

    private static ConditionFloat RefTypeCondition(FormKey refType)
    {
        var data = new LocationHasRefTypeConditionData();
        data.LocationReferenceType = new FormLinkOrIndex<ILocationReferenceTypeGetter>(data, refType);
        return new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = 1 };
    }

    private static ConditionFloat HoldsCondition(FormKey holds)
    {
        var data = new GetInCurrentLocFormListConditionData();
        data.FormList = new FormLinkOrIndex<IFormListGetter>(data, holds);
        return new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = 1 };
    }

    private static ConditionFloat NotEditorLocationCondition(FormKey location)
    {
        var data = new GetIsEditorLocationConditionData();
        data.Location = new FormLinkOrIndex<ILocationGetter>(data, location);
        return new ConditionFloat { Data = data, CompareOperator = CompareOperator.EqualTo, ComparisonValue = 0 };
    }

    private static QuestStage Stage(ushort index, string text, bool complete = false)
    {
        var stage = new QuestStage { Index = index };
        stage.LogEntries.Add(new QuestLogEntry
        {
            Entry = text,
            // Always set: Mutagen only writes the QSDT log entry header when Flags is non-null.
            Flags = complete ? QuestLogEntry.Flag.CompleteQuest : 0,
        });
        return stage;
    }

    private static QuestObjective Objective(ushort index, string text, int? targetAlias)
    {
        var objective = new QuestObjective { Index = index, DisplayText = text };
        if (targetAlias is { } alias)
        {
            objective.Targets.Add(new QuestObjectiveTarget { AliasID = alias });
        }

        return objective;
    }
}
