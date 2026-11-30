using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Condition builders shared by recipes, packages and dialogue. Dialogue conditions that run on a reference name it explicitly: in
// dialogue the default subject is the speaking NPC.
internal static class Conditions
{
    // GetGlobalValue(global) compared with a literal.
    public static ConditionFloat GlobalCondition(FormKey global, CompareOperator op, float value)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, global);
        return new ConditionFloat { Data = data, CompareOperator = op, ComparisonValue = value };
    }

    public static ConditionFloat SimpleCondition(ConditionData data, CompareOperator op, float value) =>
        new() { Data = data, CompareOperator = op, ComparisonValue = value };

    // GetIsID: the speaking NPC (or the object) is this one.
    public static ConditionFloat SubjectIsCondition(FormKey objectKey)
    {
        var data = new GetIsIDConditionData();
        data.Object = new FormLinkOrIndex<IReferenceableObjectGetter>(data, objectKey);
        return SimpleCondition(data, CompareOperator.EqualTo, 1);
    }

    public static ConditionFloat InFactionCondition(FormKey faction, float value = 1)
    {
        var data = new GetInFactionConditionData();
        data.Faction = new FormLinkOrIndex<IFactionGetter>(data, faction);
        return SimpleCondition(data, CompareOperator.EqualTo, value);
    }

    public static ConditionFloat StageCondition(FormKey quest, CompareOperator op, float value)
    {
        var data = new GetStageConditionData();
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, quest);
        return SimpleCondition(data, op, value);
    }

    public static ConditionFloat QuestRunningCondition(FormKey quest, float value)
    {
        var data = new GetQuestRunningConditionData();
        data.Quest = new FormLinkOrIndex<IQuestGetter>(data, quest);
        return SimpleCondition(data, CompareOperator.EqualTo, value);
    }

    // WornHasKeyword on the player.
    public static ConditionFloat PlayerWearsKeywordCondition(FormKey keyword, CompareOperator op, float value)
    {
        var data = new WornHasKeywordConditionData
        {
            RunOnType = Condition.RunOnType.Reference,
            Reference = new FormLink<ISkyrimMajorRecordGetter>(GameForms.PlayerRef),
        };
        data.Keyword = new FormLinkOrIndex<IKeywordGetter>(data, keyword);
        return SimpleCondition(data, op, value);
    }

    // GetItemCount on the player compared with a literal.
    public static ConditionFloat PlayerItemCountCondition(FormKey item, CompareOperator op, float value)
    {
        var data = new GetItemCountConditionData
        {
            RunOnType = Condition.RunOnType.Reference,
            Reference = new FormLink<ISkyrimMajorRecordGetter>(GameForms.PlayerRef),
        };
        data.ItemOrList = new FormLinkOrIndex<IItemOrListGetter>(data, item);
        return SimpleCondition(data, op, value);
    }

    // GetItemCount >= 1 on the player.
    public static ConditionFloat PlayerHasItemCondition(FormKey item)
    {
        var data = new GetItemCountConditionData
        {
            RunOnType = Condition.RunOnType.Reference,
            Reference = new FormLink<ISkyrimMajorRecordGetter>(GameForms.PlayerRef),
        };
        data.ItemOrList = new FormLinkOrIndex<IItemOrListGetter>(data, item);
        return SimpleCondition(data, CompareOperator.GreaterThanOrEqualTo, 1);
    }

    // GetGlobalValue(GameDaysPassed) < <global>, with the right-hand side a global rather than a literal.
    public static ConditionGlobal GameDaysBeforeGlobalCondition(FormKey global) =>
        GameDaysGlobalCondition(global, CompareOperator.LessThan);

    // GetGlobalValue(GameDaysPassed) compared with another global.
    public static ConditionGlobal GameDaysGlobalCondition(FormKey global, CompareOperator op)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, GameForms.GameDaysPassed);
        return new ConditionGlobal
        {
            Data = data,
            CompareOperator = op,
            ComparisonValue = new FormLink<IGlobalGetter>(global),
        };
    }
}
