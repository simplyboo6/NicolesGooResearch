using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static class BuildHelpers
{
    public static T WithFormKey<T>(this T record, FormKey key)
        where T : IMajorRecordInternal
    {
        record.FormKey = key;
        return record;
    }

    public static ScriptEntry Script(string name) => new()
    {
        Name = name,
        Flags = ScriptEntry.Flag.Local,
    };

    public static ScriptObjectProperty ObjectProperty(string name, FormKey key) => new()
    {
        Name = name,
        Object = new FormLink<ISkyrimMajorRecordGetter>(key),
    };

    public static ScriptStringProperty StringProperty(string name, string value) => new()
    {
        Name = name,
        Data = value,
    };

    public static ScriptIntProperty IntProperty(string name, int value) => new()
    {
        Name = name,
        Data = value,
    };

    public static ScriptFloatProperty FloatProperty(string name, float value) => new()
    {
        Name = name,
        Data = value,
    };

    public static ScriptBoolProperty BoolProperty(string name, bool value) => new()
    {
        Name = name,
        Data = value,
    };

    public static ScriptIntListProperty IntListProperty(string name, int value) => new()
    {
        Name = name,
        Data = new ExtendedList<int> { value },
    };

    public static ScriptStringListProperty StringListProperty(string name, string value) => new()
    {
        Name = name,
        Data = new ExtendedList<string> { value },
    };

    public static ScriptObjectListProperty ObjectListProperty(string name, IEnumerable<FormKey> keys)
    {
        var property = new ScriptObjectListProperty { Name = name };
        foreach (var key in keys)
        {
            property.Objects.Add(new ScriptObjectProperty { Object = new FormLink<ISkyrimMajorRecordGetter>(key) });
        }

        return property;
    }

    public static VirtualMachineAdapter Adapter(ScriptEntry script)
    {
        var adapter = new VirtualMachineAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(script);
        return adapter;
    }

    public static VirtualMachineAdapter Adapter(string scriptName, bool local = true)
    {
        var script = Script(scriptName);
        if (!local)
        {
            script.Flags = 0;
        }

        return Adapter(script);
    }

    public static QuestAdapter QuestAdapter(ScriptEntry script)
    {
        var adapter = new QuestAdapter { Version = 5, ObjectFormat = 2 };
        adapter.Scripts.Add(script);
        return adapter;
    }

    public static ContainerEntry ContainerEntry(FormKey item, short count) => new()
    {
        Item = new ContainerItem
        {
            Item = new FormLink<IItemGetter>(item),
            Count = count,
        },
    };

    /// <summary>
    /// A quest with the header every builder sets. Only the arguments given are written, so a quest that leaves a field at Mutagen's
    /// default keeps leaving it unset.
    /// </summary>
    public static Quest NewQuest(
        SkyrimMod mod,
        FormKey key,
        string editorId,
        string? name = null,
        string? description = null,
        Quest.TypeEnum? type = null,
        Quest.Flag? flags = null,
        byte? priority = null,
        uint? nextAliasId = null)
    {
        var quest = mod.Quests.AddNew().WithFormKey(key);
        quest.EditorID = editorId;
        quest.QuestFormVersion = 0;
        if (name is not null)
        {
            quest.Name = name;
        }

        if (description is not null)
        {
            quest.Description = description;
        }

        if (type is { } questType)
        {
            quest.Type = questType;
        }

        if (flags is { } questFlags)
        {
            quest.Flags = questFlags;
        }

        if (priority is { } questPriority)
        {
            quest.Priority = questPriority;
        }

        if (nextAliasId is { } aliasCount)
        {
            quest.NextAliasID = aliasCount;
        }

        return quest;
    }

    // Nicole's alias: may be disabled, and the quest runs without her.
    public static QuestAlias NicoleAlias(uint id) => new()
    {
        ID = id,
        Name = "Nicole",
        Type = QuestAlias.TypeEnum.Reference,
        Flags = QuestAlias.Flag.AllowDisabled | QuestAlias.Flag.Optional,
    };

    public static QuestAlias ForcedReference(int id, string name, FormKey reference) => new()
    {
        ID = (uint)id,
        Name = name,
        Type = QuestAlias.TypeEnum.Reference,
        ForcedReference = new FormLinkNullable<IPlacedGetter>(reference),
    };

    // A quest script property that points at one of the quest's own aliases.
    public static ScriptObjectProperty AliasProperty(FormKey quest, string name, int aliasId) => new()
    {
        Name = name,
        Object = new FormLink<ISkyrimMajorRecordGetter>(quest),
        Alias = (short)aliasId,
    };

    // An alias script: the script on the alias, reached through a property of the quest's own script.
    public static QuestFragmentAlias AliasScript(FormKey quest, string propertyName, int aliasId, string scriptName) => new()
    {
        Property = AliasProperty(quest, propertyName, aliasId),
        Version = 5,
        ObjectFormat = 2,
        Scripts = { Script(scriptName) },
    };

    /// <summary>
    /// A quest stage with one log entry. With <paramref name="hiddenWhenEmpty"/> a stage of empty text that does not complete the quest
    /// has no log entry at all (a hidden stage); otherwise the entry is written even when empty.
    /// </summary>
    public static QuestStage Stage(ushort index, string text, bool complete = false, bool hiddenWhenEmpty = true)
    {
        var stage = new QuestStage { Index = index };
        if (!hiddenWhenEmpty || !string.IsNullOrEmpty(text) || complete)
        {
            stage.LogEntries.Add(new QuestLogEntry
            {
                Entry = text,
                // Always set: Mutagen only writes the QSDT log entry header when Flags is non-null, and every
                // vanilla log entry has one.
                Flags = complete ? QuestLogEntry.Flag.CompleteQuest : 0,
            });
        }

        return stage;
    }

    public static QuestObjective Objective(ushort index, string text, int? targetAlias = null)
    {
        var objective = new QuestObjective { Index = index, DisplayText = text };
        if (targetAlias is not null)
        {
            objective.Targets.Add(new QuestObjectiveTarget { AliasID = targetAlias.Value });
        }

        return objective;
    }

    // The properties the Goo Evolution and The Pure Goo Belt quests share: DD and UD, the three cursed devices they fit (with the quest's
    // own belt records between them and the keywords that block them), then the keywords.
    public static void AddDeviceTestProperties(ScriptEntry script, params ScriptProperty[] questInventories)
    {
        script.Properties.Add(ObjectProperty("libs", GameForms.DdLibsQuest));
        script.Properties.Add(ObjectProperty("UDCDmain", GameForms.UdCustomDeviceQuest));
        script.Properties.Add(ObjectProperty("PlugAnalInventory", GameForms.UdCursedAnalPlugInventory));
        script.Properties.Add(ObjectProperty("PlugVaginalInventory", GameForms.UdCursedVaginalPlugInventory));
        script.Properties.Add(ObjectProperty("PiercingInventory", GameForms.UdJeweledClitoralPiercingInventory));
        foreach (var property in questInventories)
        {
            script.Properties.Add(property);
        }

        script.Properties.Add(ObjectProperty("PlugAnalKeyword", GameForms.ZadPlugAnal));
        script.Properties.Add(ObjectProperty("PlugVaginalKeyword", GameForms.ZadPlugVaginal));
        script.Properties.Add(ObjectProperty("PiercingKeyword", GameForms.ZadPiercingsVaginal));
        script.Properties.Add(ObjectProperty("BeltKeyword", GameForms.ZadDeviousBelt));
        script.Properties.Add(ObjectProperty("LockableKeyword", GameForms.ZadLockable));
    }
}
