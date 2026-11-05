namespace GooBelt.Records;

/// <summary>
/// Checked-in snapshot of every code-owned FormID. Manual scene records are tracked in
/// <see cref="ManualIds"/>; this separation lets the verifier catch accidental ID drift.
/// </summary>
internal static class FormIdManifest
{
    public static readonly IReadOnlyDictionary<string, uint> Expected = new Dictionary<string, uint>
    {
        ["GooBelt_RemovalToken"] = 0x000800,
        ["GooBelt_DeviceKeyword"] = 0x000801,
        ["GooBelt_SoulKey"] = 0x000802,
        ["GooBelt_GooResistant_Inventory"] = 0x000803,
        ["GooBelt_GooResistant_Rendered"] = 0x000804,
        ["GooBelt_LesserWarding_Inventory"] = 0x000805,
        ["GooBelt_LesserWarding_Rendered"] = 0x000806,
        ["GooBelt_GreaterWarding_Inventory"] = 0x000807,
        ["GooBelt_GreaterWarding_Rendered"] = 0x000808,
        ["GooBelt_InitQuest"] = 0x000809,
        ["GooBelt_Recipe_Belt"] = 0x00080A,
        ["GooBelt_LatexBlackTS"] = 0x00080C,
        ["GooBelt_LatexBlackAA"] = 0x00080D,
        ["GooBelt_VisibleDD"] = 0x00080E,
        ["GooBelt_BeltRecipeUnlocked"] = 0x00080F,
        ["GooBelt_Journal"] = 0x000810,
        ["GooBelt_Nicole"] = 0x000811,
        ["GooProtection"] = 0x000812,
        ["GooBelt_GuardMonitor"] = 0x000813,
        ["GooBelt_GuardQuestionBranch"] = 0x000834,
        ["GooBelt_GuardQuestionTopic"] = 0x000835,
        ["GooBelt_GuardQuestionInfo"] = 0x000836,
        ["GooBelt_WylandriahTopic"] = 0x000837,
        ["GooBelt_WylandriahBranch"] = 0x000838,
        ["GooBelt_WylandriahInfo"] = 0x000839,
        ["GooBelt_GuardMonitorView"] = 0x00083A,
        ["GooBelt_NicoleKeyTopic"] = 0x00083B,
        ["GooBelt_NicoleBranch"] = 0x00083C,
        ["GooBelt_NicoleKeyInfo"] = 0x00083D,
        ["GooBelt_NicoleBeltTopic"] = 0x00083E,
        ["GooBelt_NicoleBeltBranch"] = 0x00083F,
        ["GooBelt_NicoleBeltInfo"] = 0x000840,
        ["GooBelt_NicoleEatGooTopic"] = 0x000841,
        ["GooBelt_NicoleEatGooInfo"] = 0x000842,
        ["GooBelt_NicoleLaterTopic"] = 0x000843,
        ["GooBelt_NicoleLaterInfo"] = 0x000844,
        ["GooBelt_NicoleGooDoneTopic"] = 0x000845,
        ["GooBelt_NicoleGooDoneBranch"] = 0x000846,
        ["GooBelt_NicoleGooDoneInfo"] = 0x000847,
        ["GooBelt_NicoleCheckInTopic"] = 0x000848,
        ["GooBelt_NicoleCheckInInfo"] = 0x000849,
        ["GooBelt_NicoleCheckInBranch"] = 0x00084A,
        ["GooBelt_NicoleResearchTopic"] = 0x00084B,
        ["GooBelt_NicoleResearchInfo"] = 0x00084C,
        ["GooBelt_NicoleResearchBranch"] = 0x00084D,
        ["GooBelt_NicoleKeyLoreTopic"] = 0x00084E,
        ["GooBelt_NicoleKeyLoreInfo"] = 0x00084F,
        ["GooBelt_NicoleKeyLoreBranch"] = 0x000850,
        ["GooBelt_GooProtectionView"] = 0x000851,
        ["GooBelt_NicoleClass"] = 0x000852,
        ["GooBelt_NicoleCombatStyle"] = 0x000853,
    };
}
