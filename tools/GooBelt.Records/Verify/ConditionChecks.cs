using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Predicates over the conditions of a dialogue INFO or recipe, shared by the dialogue verifiers. Each one also checks the operator and
// value, never just that a condition of the right function exists.
internal static class ConditionChecks
{
    public static bool HasStage(IDialogResponsesGetter? info, FormKey? quest, CompareOperator op, float value) =>
        info?.Conditions.Any(condition => condition.Data is IGetStageConditionDataGetter stage && stage.Quest.Link.FormKey == quest
            && condition.CompareOperator == op && condition is IConditionFloatGetter { ComparisonValue: var found } && found == value) == true;

    public static bool HasRunning(IDialogResponsesGetter? info, FormKey quest, float value) =>
        info?.Conditions.Any(condition => condition.Data is IGetQuestRunningConditionDataGetter running && running.Quest.Link.FormKey == quest
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: var found } && found == value) == true;

    public static bool HasGlobal(IDialogResponsesGetter? info, FormKey global, float value) =>
        info?.Conditions.Any(condition => condition.Data is IGetGlobalValueConditionDataGetter found && found.Global.Link.FormKey == global
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: var number } && number == value) == true;

    public static bool IsSpokenBy(IDialogResponsesGetter? info, FormKey? npc) =>
        info?.Conditions.Any(condition => condition.Data is IGetIsIDConditionDataGetter id && id.Object.Link.FormKey == npc
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: 1 }) == true;

    // WornHasKeyword(zad_Lockable) on the player, compared with the given value.
    public static bool WearsRestraint(IDialogResponsesGetter? info, float value) =>
        info?.Conditions.Any(condition => condition.Data is IWornHasKeywordConditionDataGetter worn
            && worn.Keyword.Link.FormKey == GameForms.ZadLockable
            && worn.RunOnType == Condition.RunOnType.Reference && worn.Reference.FormKey == GameForms.PlayerRef
            && condition.CompareOperator == CompareOperator.EqualTo && condition is IConditionFloatGetter { ComparisonValue: var found } && found == value) == true;

    public static bool IsGoodbye(IDialogResponsesGetter? info) => info?.Flags?.Flags == DialogResponses.Flag.Goodbye;

    // Exactly one condition: GetGlobalValue(global) == 1 (the recipe unlock gate).
    public static bool IsOnlyGlobalGate(IReadOnlyList<Condition> conditions, FormKey? global) =>
        conditions.Count == 1
        && conditions[0] is ConditionFloat { CompareOperator: CompareOperator.EqualTo, ComparisonValue: 1 } condition
        && condition.Data is GetGlobalValueConditionData data
        && data.Global.Link.FormKey == global;
}
