using Mutagen.Bethesda;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class Dump
{
    public static void Run(string path)
    {
        var mod = SkyrimMod.CreateFromBinary(path, SkyrimRelease.SkyrimSE);

        Console.WriteLine($"Plugin: {mod.ModKey}");
        Console.WriteLine($"Header: FormVersion={mod.ModHeader.Stats.Version} NumRecords={mod.ModHeader.Stats.NumRecords}");
        Console.WriteLine($"Masters: {string.Join(", ", mod.ModHeader.MasterReferences.Select(reference => reference.Master))}");
        Console.WriteLine();

        Console.WriteLine("QUESTS");
        foreach (var quest in mod.Quests.OrderBy(quest => quest.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {quest.EditorID}  {quest.FormKey}  flags={quest.Flags}  type={quest.Type}  formVersion={quest.QuestFormVersion}");
            foreach (var stage in quest.Stages.OrderBy(stage => stage.Index))
            {
                var log = string.Join(" | ", stage.LogEntries.Select(entry => entry.Entry?.String).Where(text => !string.IsNullOrWhiteSpace(text)));
                var flags = stage.LogEntries.Select(entry => entry.Flags.ToString()).Where(flag => flag != "None");
                Console.WriteLine($"    stage {stage.Index}: {log}{(flags.Any() ? $" [{string.Join(", ", flags)}]" : string.Empty)}");
            }

            foreach (var objective in quest.Objectives.OrderBy(objective => objective.Index))
            {
                var target = objective.Targets.FirstOrDefault()?.AliasID;
                Console.WriteLine($"    objective {objective.Index}: {objective.DisplayText?.String}{(target is null ? string.Empty : $" (alias {target})")}");
            }

            foreach (var alias in quest.Aliases.OrderBy(alias => alias.ID))
            {
                var forced = alias.ForcedReference.FormKeyNullable;
                Console.WriteLine($"    alias {alias.ID} {alias.Name}: flags={alias.Flags} forced={forced?.ToString() ?? "none"}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("ARMORS");
        foreach (var armor in mod.Armors.OrderBy(armor => armor.FormKey.ID))
        {
            Console.WriteLine($"  {armor.EditorID}  {armor.FormKey}  name={armor.Name}");
            Console.WriteLine($"    world: male={armor.WorldModel?.Male?.Model?.File.GivenPath ?? "none"} female={armor.WorldModel?.Female?.Model?.File.GivenPath ?? "none"}");
            Console.WriteLine($"    flags={armor.BodyTemplate?.FirstPersonFlags}");
            Console.WriteLine($"    armatures={string.Join(", ", armor.Armature.Select(link => link.FormKey))}");
            Console.WriteLine($"    scripts={string.Join(", ", armor.VirtualMachineAdapter?.Scripts.Select(script => script.Name) ?? [])}");
        }

        Console.WriteLine();
        Console.WriteLine("ARMOR ADDONS");
        foreach (var addon in mod.ArmorAddons.OrderBy(addon => addon.FormKey.ID))
        {
            Console.WriteLine($"  {addon.EditorID}  {addon.FormKey}");
            Console.WriteLine($"    world: male={addon.WorldModel?.Male?.File.GivenPath ?? "none"} female={addon.WorldModel?.Female?.File.GivenPath ?? "none"}");
            var female = addon.WorldModel?.Female;
            Console.WriteLine($"    femaleData={female?.Data?.Length ?? 0} alternateTextures={female?.AlternateTextures?.Count ?? 0}");
            foreach (var alternate in female?.AlternateTextures ?? [])
            {
                Console.WriteLine($"      alt: name={alternate.Name} index={alternate.Index} texture={alternate.NewTexture.FormKeyNullable?.ToString() ?? "none"}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("TEXTURE SETS");
        foreach (var textureSet in mod.TextureSets.OrderBy(textureSet => textureSet.FormKey.ID))
        {
            Console.WriteLine($"  {textureSet.EditorID}  {textureSet.FormKey}");
            Console.WriteLine($"    diffuse={textureSet.Diffuse?.GivenPath ?? "none"}");
            Console.WriteLine($"    normal={textureSet.NormalOrGloss?.GivenPath ?? "none"}");
            Console.WriteLine($"    envMask={textureSet.EnvironmentMaskOrSubsurfaceTint?.GivenPath ?? "none"}");
            Console.WriteLine($"    environment={textureSet.Environment?.GivenPath ?? "none"}");
        }

        Console.WriteLine();
        Console.WriteLine("DIALOGUE");
        foreach (var topic in mod.DialogTopics.OrderBy(topic => topic.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {topic.EditorID}  {topic.FormKey}");
            Console.WriteLine($"    name: {topic.Name}");
            Console.WriteLine($"    quest={topic.Quest.FormKeyNullable?.ToString() ?? "none"} branch={topic.Branch.FormKeyNullable?.ToString() ?? "none"} category={topic.Category} subtype={topic.SubtypeName}");

            foreach (var info in topic.Responses)
            {
                Console.WriteLine($"    INFO {info.FormKey} flags={info.Flags?.Flags}");
                foreach (var condition in info.Conditions)
                {
                    Console.WriteLine($"      cond: {Describe(condition)}");
                }

                foreach (var response in info.Responses)
                {
                    Console.WriteLine($"      line {response.ResponseNumber}: {response.Text}");
                }

                if (info.LinkTo.Count > 0)
                {
                    Console.WriteLine($"      links: {string.Join(", ", info.LinkTo.Select(link => link.FormKey))}");
                }

                var fragments = info.VirtualMachineAdapter?.ScriptFragments;
                if (fragments?.OnBegin is { } begin)
                {
                    Console.WriteLine($"      onBegin: {begin.ScriptName}.{begin.FragmentName}");
                }

                if (fragments?.OnEnd is { } end)
                {
                    Console.WriteLine($"      onEnd: {end.ScriptName}.{end.FragmentName}");
                }
            }
        }

        Console.WriteLine();
        Console.WriteLine("DIALOG BRANCHES");
        foreach (var branch in mod.DialogBranches.OrderBy(branch => branch.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {branch.EditorID}  {branch.FormKey}  quest={branch.Quest.FormKey} start={branch.StartingTopic.FormKeyNullable?.ToString() ?? "none"} category={branch.Category} flags={branch.Flags}");
        }

        Console.WriteLine();
        Console.WriteLine("DIALOG VIEWS");
        foreach (var view in mod.DialogViews.OrderBy(view => view.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {view.EditorID}  {view.FormKey}  quest={view.Quest.FormKey}");
            foreach (var branch in view.Branches)
            {
                Console.WriteLine($"    -> {branch.FormKey}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("GLOBALS / BOOKS / RECIPES");
        foreach (var global in mod.Globals.OrderBy(global => global.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  GLOB {global.EditorID}  {global.FormKey}  value={GlobalValue(global)}");
        }

        foreach (var book in mod.Books.OrderBy(book => book.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  BOOK {book.EditorID}  {book.FormKey}  name={book.Name}  text={book.BookText?.String?.Length ?? 0} chars");
        }

        foreach (var recipe in mod.ConstructibleObjects.OrderBy(recipe => recipe.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  COBJ {recipe.EditorID}  {recipe.FormKey}  creates={recipe.CreatedObject.FormKey} x{recipe.CreatedObjectCount}  conditions={recipe.Conditions.Count}");
        }
    }

    private static string Describe(Condition condition)
    {
        var value = (condition as ConditionFloat)?.ComparisonValue;
        return condition.Data switch
        {
            GetStageConditionData stage => $"GetStage {stage.Quest.Link.FormKey} {condition.CompareOperator} {value}",
            GetIsIDConditionData id => $"GetIsID {id.Object.Link.FormKey} {condition.CompareOperator} {value}",
            GetGlobalValueConditionData global => $"GetGlobalValue {global.Global.Link.FormKey} {condition.CompareOperator} {value}",
            GetInFactionConditionData faction => $"GetInFaction {faction.Faction.Link.FormKey} {condition.CompareOperator} {value}",
            null => $"{condition.CompareOperator} {value}",
            _ => $"{condition.Data.GetType().Name} {condition.CompareOperator} {value}",
        };
    }

    private static string GlobalValue(IGlobalGetter global) => global switch
    {
        GlobalInt value => value.Data?.ToString() ?? "none",
        GlobalFloat value => value.Data?.ToString("0.###") ?? "none",
        GlobalShort value => value.Data?.ToString() ?? "none",
        _ => "?",
    };
}
