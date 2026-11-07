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
}
