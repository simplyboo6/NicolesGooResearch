using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class Dump
{
    private static readonly string[] AreaNames =
    [
        "quests", "armors", "armor-addons", "textures", "dialogue", "npcs", "factions",
        "voice-types", "packages", "locations", "cells", "globals", "all",
    ];

    // The dump prints section headers verbatim; map them to the area names accepted by
    // --dump-area so the filter does not need to know the record-printing code.
    private static readonly IReadOnlyDictionary<string, string> SectionAreas = new Dictionary<string, string>
    {
        ["QUESTS"] = "quests",
        ["ARMORS"] = "armors",
        ["ARMOR ADDONS"] = "armor-addons",
        ["TEXTURE SETS"] = "textures",
        ["DIALOGUE"] = "dialogue",
        ["DIALOG BRANCHES"] = "dialogue",
        ["DIALOG VIEWS"] = "dialogue",
        ["NPCS"] = "npcs",
        ["FACTIONS"] = "factions",
        ["VOICE TYPES"] = "voice-types",
        ["PACKAGES"] = "packages",
        ["LOCATIONS"] = "locations",
        ["CELLS / REFS"] = "cells",
        ["GLOBALS / BOOKS / RECIPES"] = "globals",
    };

    public static bool TryParseAreas(string value, out IReadOnlySet<string>? areas, out string? error)
    {
        var parsed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var part in value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var normalized = part.ToLowerInvariant();
            if (normalized == "all")
            {
                areas = null;
                error = null;
                return true;
            }
            if (!AreaNames.Contains(normalized))
            {
                areas = null;
                error = $"unknown dump area '{part}'; valid: {string.Join(", ", AreaNames)}";
                return false;
            }
            parsed.Add(normalized);
        }

        if (parsed.Count == 0)
        {
            areas = null;
            error = "no dump areas given";
            return false;
        }

        areas = parsed;
        error = null;
        return true;
    }

    private static bool On(IReadOnlySet<string>? areas, string area) =>
        areas is null || areas.Contains(area);

    public static void Run(string path, IReadOnlySet<string>? areas)
    {
        if (areas is null)
        {
            RunAll(path, null);
            return;
        }

        var output = Console.Out;
        using var buffer = new StringWriter();
        Console.SetOut(buffer);
        try
        {
            RunAll(path, areas);
        }
        finally
        {
            Console.SetOut(output);
        }

        var enabled = true;
        foreach (var line in buffer.ToString().Split('\n'))
        {
            var text = line.TrimEnd('\r');
            if (SectionAreas.TryGetValue(text, out var area))
            {
                enabled = areas.Contains(area);
            }
            if (enabled)
            {
                output.WriteLine(text);
            }
        }
    }

    private static void RunAll(string path, IReadOnlySet<string>? areas)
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
            foreach (var (gender, model) in new[] { ("male", armor.WorldModel?.Male?.Model), ("female", armor.WorldModel?.Female?.Model) })
            {
                foreach (var alternate in model?.AlternateTextures ?? [])
                {
                    Console.WriteLine($"      {gender} alt: name={alternate.Name} index={alternate.Index} texture={alternate.NewTexture.FormKeyNullable?.ToString() ?? "none"}");
                }
            }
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
        Console.WriteLine("NPCS");
        foreach (var npc in mod.Npcs.OrderBy(npc => npc.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {npc.EditorID}  {npc.FormKey}  name={npc.Name}  voice={npc.Voice.FormKeyNullable}  race={npc.Race.FormKeyNullable}  class={npc.Class.FormKeyNullable}  combat={npc.CombatStyle.FormKeyNullable}  template={npc.Template.FormKeyNullable} templateFlags={npc.Configuration.TemplateFlags}  speed={npc.Configuration.SpeedMultiplier}  packages=[{string.Join(",", npc.Packages.Select(link => link.FormKey))}]  flags={npc.Configuration.Flags}");
            foreach (var faction in npc.Factions)
            {
                Console.WriteLine($"    faction {faction.Faction.FormKey} rank={faction.Rank}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("FACTIONS");
        foreach (var faction in mod.Factions.OrderBy(faction => faction.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {faction.EditorID}  {faction.FormKey}  name={faction.Name}  flags={faction.Flags}");
            foreach (var rank in faction.Ranks)
            {
                Console.WriteLine($"    rank {rank.Number}: {rank.Title?.Male}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("VOICE TYPES");
        foreach (var voiceType in mod.VoiceTypes.OrderBy(voiceType => voiceType.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {voiceType.EditorID}  {voiceType.FormKey}");
        }

        Console.WriteLine();
        Console.WriteLine("PACKAGES");
        foreach (var package in mod.Packages.OrderBy(package => package.EditorID, StringComparer.Ordinal))
        {
            var procedures = string.Join(
                ",",
                package.ProcedureTree
                    .Select(branch => branch.ProcedureType)
                    .Where(type => !string.IsNullOrWhiteSpace(type)));
            Console.WriteLine($"  {package.EditorID}  {package.FormKey}  type={package.Type} template={package.PackageTemplate.FormKeyNullable} ownerQuest={package.OwnerQuest.FormKeyNullable} flags={package.Flags} speed={package.PreferredSpeed} schedule={package.ScheduleHour}:{package.ScheduleMinute:D2}/{package.ScheduleDurationInMinutes}m procedures={procedures} conditions={package.Conditions.Count}");
            foreach (var condition in package.Conditions)
            {
                Console.WriteLine($"    cond {Describe(condition)}");
            }

            foreach (var (index, data) in package.Data.OrderBy(entry => entry.Key))
            {
                Console.WriteLine($"    data[{index}] {data.GetType().Name} name={data.Name} flags={data.Flags} {DescribePackageData(data)}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("LOCATIONS");
        foreach (var location in mod.Locations.OrderBy(location => location.EditorID, StringComparer.Ordinal))
        {
            Console.WriteLine($"  {location.EditorID}  {location.FormKey}  name={location.Name}  marker={location.WorldLocationMarkerRef.FormKeyNullable}");
        }

        if (On(areas, "cells"))
        {
            Console.WriteLine();
            Console.WriteLine("CELLS / REFS");
            var allCells = ManualSource.AllCells(mod).ToList();
            var baseNames = ResolveBaseNames(mod, allCells);
            var printedCells = new HashSet<FormKey>();
            foreach (var world in mod.Worldspaces.OrderBy(world => world.EditorID, StringComparer.Ordinal))
            {
                foreach (var cell in world.SubCells.SelectMany(block => block.Items).SelectMany(subBlock => subBlock.Items))
                {
                    printedCells.Add(cell.FormKey);
                    PrintCell($"world {world.EditorID}", cell, baseNames);
                }
            }

            foreach (var cell in allCells.Where(cell => printedCells.Add(cell.FormKey)))
            {
                PrintCell(cell.Flags.HasFlag(Cell.Flag.IsInteriorCell) ? "interior" : "exterior", cell, baseNames);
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

    private static void PrintCell(string kind, ICellGetter cell, IReadOnlyDictionary<FormKey, string> baseNames)
    {
        var grid = cell.Grid is null ? string.Empty : $" grid={cell.Grid.Point.X},{cell.Grid.Point.Y}";
        Console.WriteLine($"  {kind} {cell.EditorID} {cell.FormKey} name={cell.Name}{grid} flags={cell.Flags} owner={cell.Owner.FormKeyNullable} light={cell.LightingTemplate.FormKeyNullable} image={cell.ImageSpace.FormKeyNullable} acoustic={cell.AcousticSpace.FormKeyNullable} location={cell.Location.FormKeyNullable} landscape={cell.Landscape is not null} navmesh={cell.NavigationMeshes.Count}");
        foreach (var reference in cell.Persistent.Concat(cell.Temporary))
        {
            var persistent = cell.Persistent.Any(candidate => candidate.FormKey == reference.FormKey);
            var baseKey = BaseKey(reference);
            var baseName = baseKey is not null && baseNames.TryGetValue(baseKey.Value, out var name) ? $" ({name})" : string.Empty;
            var teleport = reference is IPlacedObjectGetter { TeleportDestination: { } destination }
                ? $" teleport={destination.Door.FormKeyNullable}->{destination.Position}"
                : string.Empty;
            var placement = reference switch
            {
                IPlacedObjectGetter { Placement: { } objPlacement } => $" pos={objPlacement.Position} rot={objPlacement.Rotation}",
                IPlacedNpcGetter { Placement: { } npcPlacement } => $" pos={npcPlacement.Position} rot={npcPlacement.Rotation}",
                _ => string.Empty,
            };
            Console.WriteLine($"    {(persistent ? "PERSIST" : "temp   ")} {reference.GetType().Name} {reference.EditorID} {reference.FormKey}{placement} base={baseKey?.ToString() ?? "none"}{baseName} flags={reference.MajorRecordFlagsRaw}{teleport}");
        }
    }

    private static FormKey? BaseKey(IPlacedGetter reference) => reference switch
    {
        IPlacedNpcGetter npc => npc.Base.FormKeyNullable,
        IPlacedObjectGetter obj => obj.Base.FormKeyNullable,
        _ => null,
    };

    private static IReadOnlyDictionary<FormKey, string> ResolveBaseNames(SkyrimMod mod, IReadOnlyList<ICellGetter> cells)
    {
        var names = new Dictionary<FormKey, string>();
        if (!mod.ModHeader.MasterReferences.Any(reference => reference.Master == GameForms.Skyrim)
            || !File.Exists(GameForms.SkyrimSource))
        {
            return names;
        }

        var wanted = cells
            .SelectMany(cell => cell.Persistent.Concat(cell.Temporary))
            .Select(BaseKey)
            .Where(key => key is not null && key.Value.ModKey == GameForms.Skyrim)
            .Select(key => key!.Value)
            .ToHashSet();
        var skyrim = SkyrimMod.CreateFromBinary(GameForms.SkyrimSource, SkyrimRelease.SkyrimSE);
        foreach (var record in skyrim.EnumerateMajorRecords().Where(record => wanted.Contains(record.FormKey)))
        {
            if (record.EditorID is not null)
            {
                names[record.FormKey] = record.EditorID;
            }
        }

        return names;
    }

    private static string DescribePackageData(IAPackageDataGetter data) => data switch
    {
        IPackageDataBoolGetter boolean => $"bool={boolean.Data}",
        IPackageDataIntGetter integer => $"int={integer.Data}",
        IPackageDataFloatGetter number => $"float={number.Data}",
        IPackageDataObjectListGetter list => $"objectlist={list.Data}",
        IPackageDataLocationGetter location => $"location={DescribeLocation(location.Location)}",
        IPackageDataTargetGetter target => $"targetType={target.Type} target={DescribePackageTarget(target.Target)}",
        IPackageDataTopicGetter topic => $"topics={topic.Topics.Count} [{string.Join(", ", topic.Topics.Select(entry => entry is ITopicReferenceGetter reference ? reference.Reference.FormKey.ToString() : entry.GetType().Name))}]",
        _ => data.GetType().Name,
    };

    private static string DescribeLocation(ILocationTargetRadiusGetter location) =>
        $"radius={location.Radius} target={DescribeLocationTarget(location.Target)}";

    private static string DescribeLocationTarget(IALocationTargetGetter target) => target switch
    {
        ILocationTargetGetter reference => $"ref={reference.Link.FormKeyNullable}",
        ILocationCellGetter cell => $"cell={cell.Link.FormKeyNullable}",
        ILocationObjectIdGetter objectId => $"object={objectId.Link.FormKeyNullable}",
        _ => target.GetType().Name,
    };

    private static string DescribePackageTarget(IAPackageTargetGetter target) => target switch
    {
        IPackageTargetSpecificReferenceGetter reference => $"ref={reference.Reference.FormKeyNullable}",
        IPackageTargetLinkedReferenceGetter linked => $"keyword={linked.Keyword.FormKeyNullable}",
        _ => target.GetType().Name,
    };

    private static string Describe(IConditionGetter condition)
    {
        var value = condition switch
        {
            IConditionFloatGetter number => number.ComparisonValue.ToString(),
            IConditionGlobalGetter global => $"global {global.ComparisonValue.FormKey}",
            _ => null,
        };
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
