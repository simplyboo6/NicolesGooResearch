using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Goo Evolution records other than dialogue (docs/spec/quests/goo-evolution.md "Goo Evolution quest"): the quest, the evolving belt and
// the quest lock wiring, the analysis spell and the threshold global.
// Expectations are written out independently of the builder.
internal static class EvolutionVerifier
{
    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        VerifyQuest(context);
        VerifyThresholdGlobal(context);
        VerifyEvolvingBelt(context);
        VerifyQuestLockWiring(context);
        VerifyAnalysisSpell(context);
        VerifyConjureSpell(context);
        VerifyNoForcegreets(context);
        VerifyNicoleSet(context);
        context.Check("Devious Curses is still not a master",
            !mod.ModHeader.MasterReferences.Any(reference => reference.Master == GameForms.DeviousCurses));
    }

    private static void VerifyQuest(VerificationContext context)
    {
        var mod = context.Mod;
        var quest = mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_GooEvolution");
        context.Check("Goo Evolution quest exists", quest is not null);
        if (quest is null)
        {
            return;
        }

        context.Check("Goo Evolution is not start-game-enabled", !quest.Flags.HasFlag(Quest.Flag.StartGameEnabled));
        context.Check("Goo Evolution is a side quest", quest.Type == Quest.TypeEnum.SideQuest);

        var stages = quest.Stages.ToDictionary(stage => (int)stage.Index);
        context.Check("Goo Evolution stages are 10, 20, 30, 40, 50 and 100", stages.Keys.OrderBy(index => index).SequenceEqual([10, 20, 30, 40, 50, 100]));
        string? Log(int stage) => stages.TryGetValue(stage, out var found) ? found.LogEntries.SingleOrDefault()?.Entry?.String : null;
        context.Check("stage 10 (fitting) is hidden", stages.TryGetValue(10, out var fitting) && fitting.LogEntries.Count == 0);
        context.Check("stages 20, 30, 40, 50 and 100 each have a non-empty log entry", new[] { 20, 30, 40, 50, 100 }.All(stage => !string.IsNullOrWhiteSpace(Log(stage))));
        context.Check("only stage 100 completes the quest",
            quest.Stages.Where(stage => stage.LogEntries.Any(entry => entry.Flags?.HasFlag(QuestLogEntry.Flag.CompleteQuest) == true))
                .Select(stage => (int)stage.Index).SequenceEqual([100]));

        var objectives = quest.Objectives.ToDictionary(objective => (int)objective.Index, objective => (QuestObjective?)objective);
        context.Check("Goo Evolution objectives are 20, 30, 40 and 50", objectives.Keys.OrderBy(index => index).SequenceEqual([20, 30, 40, 50]));
        context.Check("objective 20 targets alias 0",
            objectives.TryGetValue(20, out var talk) && talk is { } t20 && t20.Targets.Select(target => target.AliasID).SequenceEqual([0]));
        context.Check("objective 30 has no marker",
            objectives.TryGetValue(30, out var explore) && explore is { } t30 && t30.Targets.Count == 0);
        context.Check("objective 40 targets alias 0",
            objectives.TryGetValue(40, out var back) && back is { } t40 && t40.Targets.Select(target => target.AliasID).SequenceEqual([0]));

        context.Check("objective 50 targets alias 0",
            objectives.TryGetValue(50, out var result) && result is { } t50 && t50.Targets.Select(target => target.AliasID).SequenceEqual([0]));

        context.Check("every Goo Evolution objective has display text", quest.Objectives.All(objective => !string.IsNullOrWhiteSpace(objective.DisplayText?.String)));
        context.Check("Goo Evolution has two aliases", quest.Aliases.Count == 2 && quest.NextAliasID == 2);
        var nicoleAlias = quest.Aliases.SingleOrDefault(alias => alias.ID == 0);
        context.Check("alias 0 is Nicole, forced to her placed reference", nicoleAlias?.Name == "Nicole" && nicoleAlias.ForcedReference.FormKeyNullable == ManualIds.NicoleRef);
        context.Check("the Nicole alias carries no packages (the player starts both talks)", nicoleAlias is not null && nicoleAlias.PackageData.Count == 0);
        var playerAlias = quest.Aliases.SingleOrDefault(alias => alias.ID == 1);
        context.Check("alias 1 is the player", playerAlias?.Name == "Player" && playerAlias.ForcedReference.FormKeyNullable == GameForms.PlayerRef);

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_EvolutionQuestScript");
        context.Check("Goo Evolution quest script exists", script is not null);
        if (script is not null)
        {
            foreach (var (name, expected) in new (string, FormKey)[]
            {
                ("libs", GameForms.DdLibsQuest),
                ("UDCDmain", GameForms.UdCustomDeviceQuest),
                ("PlugAnalInventory", GameForms.UdCursedAnalPlugInventory),
                ("PlugVaginalInventory", GameForms.UdCursedVaginalPlugInventory),
                ("PiercingInventory", GameForms.UdJeweledClitoralPiercingInventory),
                ("EvolvingBeltInventory", FormIds.EvolvingBeltInventory),
                ("WardedBeltInventory", FormIds.WardedBeltInventory),
                ("PlugAnalKeyword", GameForms.ZadPlugAnal),
                ("PlugVaginalKeyword", GameForms.ZadPlugVaginal),
                ("PiercingKeyword", GameForms.ZadPiercingsVaginal),
                ("BeltKeyword", GameForms.ZadDeviousBelt),
                ("LockableKeyword", GameForms.ZadLockable),
                ("ThresholdOverride", FormIds.EvolutionThresholdOverride),
                ("WardedRecipesUnlocked", FormIds.WardedRecipesUnlocked),
                ("AnalysisSpell", FormIds.AnalysisSpell),
                ("GooProtection", FormIds.GooProtectionQuest),
            })
            {
                context.Check($"Goo Evolution script {name} link", context.ObjectProperty(script, name) == expected);
            }

            var aliasProperty = script.Properties.OfType<ScriptObjectProperty>().SingleOrDefault(property => property.Name == "NicoleAlias");
            context.Check("Goo Evolution NicoleAlias is bound to alias 0", aliasProperty is not null && aliasProperty.Object.FormKey == quest.FormKey && aliasProperty.Alias == 0);
        }

        var aliasScript = quest.VirtualMachineAdapter?.Aliases.SingleOrDefault();
        context.Check("Goo Evolution has one alias script, on the player alias",
            quest.VirtualMachineAdapter?.Aliases.Count == 1
            && aliasScript?.Property.Alias == 1
            && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1
            && aliasScript.Scripts[0].Name == "GooBelt_EvolutionPlayerAlias");
    }

    private static void VerifyThresholdGlobal(VerificationContext context)
    {
        var global = context.Mod.Globals.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_EvolutionThresholdOverride");
        context.Check("threshold override global exists as an int defaulting to 0", global is IGlobalIntGetter { Data: 0 });
    }

    private static void VerifyEvolvingBelt(VerificationContext context)
    {
        var mod = context.Mod;
        var evolvingInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_EvolvingBelt_Inventory");
        var evolvingRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_EvolvingBelt_Rendered");
        var gooInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Inventory");
        var gooRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_GooResistant_Rendered");
        context.Check("evolving belt records exist", evolvingInventory is not null && evolvingRendered is not null);
        if (evolvingInventory is null || evolvingRendered is null || gooInventory is null || gooRendered is null)
        {
            return;
        }

        context.Check("evolving belt has a name and description", !string.IsNullOrWhiteSpace(evolvingInventory.Name?.String) && !string.IsNullOrWhiteSpace(evolvingInventory.Description?.String));
        context.Check("evolving belt shares the Goo-Steel armature", evolvingRendered.Armature.Select(link => link.FormKey).SequenceEqual(gooRendered.Armature.Select(link => link.FormKey)));
        context.Check("evolving belt inventory model matches the Goo-Steel belt's",
            evolvingInventory.WorldModel?.Female?.Model?.File.GivenPath == gooInventory.WorldModel?.Female?.Model?.File.GivenPath
            && evolvingInventory.WorldModel?.Female?.Model?.AlternateTextures?.Select(entry => entry.NewTexture.FormKey)
                .SequenceEqual(gooInventory.WorldModel?.Female?.Model?.AlternateTextures?.Select(entry => entry.NewTexture.FormKey) ?? []) == true);
        context.Check("evolving belt has no recipe", mod.ConstructibleObjects.All(recipe => recipe.CreatedObject.FormKey != evolvingInventory.FormKey));
        context.Check("evolving belt is the Soul Lock belt, with the Goo-Steel rendered keywords",
            (evolvingRendered.Keywords ?? []).Select(link => link.FormKey).Order().SequenceEqual((gooRendered.Keywords ?? []).Select(link => link.FormKey).Order()));

        var inventoryScript = context.Script(evolvingInventory, "GooBelt_EquipScript");
        context.Check("evolving belt inventory does not advance Goo Protection",
            inventoryScript is not null && inventoryScript.Properties.All(property => property.Name is not ("GooProtectionQuest" or "WardedMonitor" or "WardedLockoutKeywords")));
        var renderedScript = context.Script(evolvingRendered, "GooBelt_BeltRenderScript");
        context.Check("evolving belt rendered obeys the evolution lock", renderedScript is not null && context.BoolProperty(renderedScript, "ObeysEvolutionLock") == true);
        context.Check("evolving belt rendered links the Goo Evolution quest", renderedScript is not null && context.ObjectProperty(renderedScript, "EvolutionQuest") == FormIds.GooEvolutionQuest);
    }

    // ObeysEvolutionLock belongs to exactly the evolving belt and the Warded belt; EvolutionQuest to
    // the evolving belt alone. The Goo-Steel belt, bra, collar and cuffs must never carry either.
    private static void VerifyQuestLockWiring(VerificationContext context)
    {
        var mod = context.Mod;
        var lockedEditorIds = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "ObeysEvolutionLock") == true) == true)
            .Select(armor => armor.EditorID)
            .Order()
            .ToList();
        context.Check("ObeysEvolutionLock is true on exactly the evolving and Warded belt rendered records",
            lockedEditorIds.SequenceEqual(["GooBelt_EvolvingBelt_Rendered", "GooBelt_WardedBelt_Rendered"]));
        context.Check("ObeysEvolutionLock is only ever set on belt render scripts",
            mod.Armors.All(armor => armor.VirtualMachineAdapter?.Scripts.All(script => context.BoolProperty(script, "ObeysEvolutionLock") is null || script.Name == "GooBelt_BeltRenderScript") != false));
        var questLinked = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.ObjectProperty(script, "EvolutionQuest") is not null) == true)
            .Select(armor => armor.EditorID)
            .ToList();
        context.Check("EvolutionQuest is set only on the evolving belt rendered record", questLinked.SequenceEqual(["GooBelt_EvolvingBelt_Rendered"]));
    }

    private static void VerifyAnalysisSpell(VerificationContext context)
    {
        var mod = context.Mod;
        var effect = mod.MagicEffects.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_AnalysisEffect");
        var spell = mod.Spells.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_AnalysisSpell");
        context.Check("analysis effect uses the Script archetype with no script",
            effect?.Archetype is MagicEffectArchetype { Type: MagicEffectArchetype.TypeEnum.Script } && effect.VirtualMachineAdapter is null);
        context.Check("analysis effect keeps the vanilla source's hit visuals and needs no projectile",
            effect is not null && (!effect.HitEffectArt.IsNull || !effect.HitShader.IsNull) && effect.Projectile.IsNull);
        context.Check("analysis effect is fire-and-forget, delivered to the target actor",
            effect?.CastType == CastType.FireAndForget && effect.TargetType == TargetType.TargetActor);
        context.Check("analysis effect has no keywords", effect?.Keywords is null or { Count: 0 });
        context.Check("analysis spell is a fire-and-forget spell delivered to the target actor", spell?.CastType == CastType.FireAndForget && spell.TargetType == TargetType.TargetActor);
        context.Check("analysis spell has one effect, the analysis effect, at magnitude 0",
            spell?.Effects.Count == 1
            && spell.Effects[0].BaseEffect.FormKeyNullable == effect?.FormKey
            && spell.Effects[0].Data?.Magnitude == 0f
            && spell.Effects[0].Data?.Duration == 0);
        context.Check("analysis spell costs nothing", spell?.BaseCost == 0);
    }

    private static void VerifyConjureSpell(VerificationContext context)
    {
        var mod = context.Mod;
        var effect = mod.MagicEffects.SingleOrDefault(candidate => candidate.FormKey == FormIds.ConjureEffect);
        var spell = mod.Spells.SingleOrDefault(candidate => candidate.FormKey == FormIds.ConjureSpell);
        context.Check("conjure effect is a harmless Script-archetype effect with no script",
            effect?.EditorID == "GooBelt_ConjureEffect"
            && effect.Archetype is MagicEffectArchetype { Type: MagicEffectArchetype.TypeEnum.Script }
            && effect.VirtualMachineAdapter is null);
        context.Check("conjure effect keeps the conjuration hit visual and has no projectile",
            effect is not null && (!effect.HitEffectArt.IsNull || !effect.HitShader.IsNull) && effect.Projectile.IsNull);
        context.Check("conjure effect is fire-and-forget, delivered to the target actor",
            effect?.CastType == CastType.FireAndForget && effect.TargetType == TargetType.TargetActor);
        context.Check("conjure effect has no keywords", effect?.Keywords is null or { Count: 0 });
        context.Check("conjure spell is a zero-cost target-actor spell with one zero-magnitude effect",
            spell?.CastType == CastType.FireAndForget && spell.TargetType == TargetType.TargetActor
            && spell.BaseCost == 0 && spell.Effects.Count == 1
            && spell.Effects[0].BaseEffect.FormKeyNullable == effect?.FormKey
            && spell.Effects[0].Data?.Magnitude == 0f && spell.Effects[0].Data?.Duration == 2);
        var scriptPath = Path.Combine(VerifyPaths.RepoRoot(), "Scripts", "Source", "GooBelt_EvolutionQuestScript.psc");
        var utilsPath = Path.Combine(VerifyPaths.RepoRoot(), "Scripts", "Source", "GooBelt_Utils.psc");
        var script = File.Exists(scriptPath) ? File.ReadAllText(scriptPath) : string.Empty;
        var utils = File.Exists(utilsPath) ? File.ReadAllText(utilsPath) : string.Empty;
        context.Check("Goo Evolution plays the shared conjuration effect and the helper targets the actor explicitly",
            script.Contains("GooBelt_Utils.CastConjureEffect(loc_player)", StringComparison.Ordinal)
            && !script.Contains("EvolveExplosion", StringComparison.Ordinal)
            && utils.Contains("Spell Function ConjureSpell()", StringComparison.Ordinal)
            && utils.Contains("loc_spell.Cast(akActor, akActor)", StringComparison.Ordinal));
    }

    private static void VerifyNoForcegreets(VerificationContext context)
    {
        var mod = context.Mod;
        context.Check("the force-greet packages are gone", !mod.Packages.Any(package => package.EditorID?.StartsWith("GooBelt_Evolution", StringComparison.Ordinal) == true));
        var nicole = mod.Npcs.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_Nicole");
        context.Check("Nicole's routine is exactly her four packages",
            nicole is not null && nicole.Packages.Select(link => link.FormKey).SequenceEqual(
                [FormIds.NicoleWorkForgePackage, FormIds.NicoleWorkSmelterPackage, FormIds.NicoleRelaxPackage, FormIds.NicoleSleepPackage]));
    }

    // Nicole's set: the controller links her own twenty-six pairs, and her script does not name the Goo-Steel belt.
    private static void VerifyNicoleSet(VerificationContext context)
    {
        var mod = context.Mod;
        var main = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection");
        var controller = main?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        context.Check("the quest controller links Goo Evolution", controller is not null && context.ObjectProperty(controller, "GooEvolution") == FormIds.GooEvolutionQuest);
        context.Check("the quest controller links UD's main script (Nicole's authorized removals)",
            controller is not null && context.ObjectProperty(controller, "UDCDmain") == GameForms.UdCustomDeviceQuest);
        // Nicole wears her own devices: the controller links all twenty-six pairs, one inventory and one rendered record each.
        foreach (var (piece, index) in SuitDevicesVerifier.NicolePieceNames.Select((name, index) => (name, index)))
        {
            var inventory = new FormKey(GameForms.GooBelt, SuitDevicesVerifier.NicoleInventoryId(index));
            var rendered = new FormKey(GameForms.GooBelt, SuitDevicesVerifier.NicoleInventoryId(index) + 1u);
            context.Check($"quest controller Nicole{piece} links her own pair ({inventory.ID:X6}, {rendered.ID:X6})",
                controller is not null
                && context.ObjectProperty(controller, $"Nicole{piece}Inventory") == inventory
                && context.ObjectProperty(controller, $"Nicole{piece}Rendered") == rendered
                && mod.Armors.Any(armor => armor.FormKey == inventory && armor.EditorID == $"GooBelt_Nicole{piece}_Inventory")
                && mod.Armors.Any(armor => armor.FormKey == rendered && armor.EditorID == $"GooBelt_Nicole{piece}_Rendered"));
        }

        var nicoleRef = mod.Cells.SelectMany(block => block.SubBlocks).SelectMany(subBlock => subBlock.Cells)
            .Concat(mod.Worldspaces.SelectMany(worldspace => worldspace.SubCells).SelectMany(block => block.Items).SelectMany(subBlock => subBlock.Items))
            .SelectMany(cell => cell.Persistent.Concat(cell.Temporary))
            .OfType<IPlacedNpcGetter>()
            .SingleOrDefault(reference => reference.EditorID == ManualIds.NicoleRefEditorId);
        var nicoleScript = nicoleRef?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_NicoleScript");
        context.Check("Nicole's script only links Goo Protection",
            nicoleScript is not null && nicoleScript.Properties.Select(property => property.Name).SequenceEqual(["GooProtection"]));
    }
}
