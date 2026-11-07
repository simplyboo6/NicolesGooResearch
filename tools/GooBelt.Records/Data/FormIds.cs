using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

/// <summary>
/// Stable FormIDs owned by the generator. Manual scene refs are tracked in
/// <see cref="ManualIds"/>; keep these values in sync with <see cref="FormIdManifest"/>.
/// </summary>
internal static class FormIds
{
    public const uint Phase1Start = 0x000800;
    public const uint Phase1End = 0x00080D;
    public const uint Phase2Start = 0x00080E;
    public const uint Phase2End = 0x00086B;
    public const uint NextFree = 0x00086C;

    public static readonly FormKey RemovalToken = Id(0x000800);
    public static readonly FormKey DeviceKeyword = Id(0x000801);
    public static readonly FormKey SoulKey = Id(0x000802);
    public static readonly FormKey GooResistantInventory = Id(0x000803);
    public static readonly FormKey GooResistantRendered = Id(0x000804);
    public static readonly FormKey WardedBeltInventory = Id(0x000805);
    public static readonly FormKey WardedBeltRendered = Id(0x000806);
    public static readonly FormKey WardedBraInventory = Id(0x000807);
    public static readonly FormKey WardedBraRendered = Id(0x000808);
    public static readonly FormKey InitQuest = Id(0x000809);
    public static readonly FormKey BeltRecipe = Id(0x00080A);
    public static readonly FormKey LatexTextureSet = Id(0x00080C);
    public static readonly FormKey LatexArmature = Id(0x00080D);

    public static readonly FormKey VisibleDd = Id(0x00080E);
    public static readonly FormKey BeltRecipeUnlocked = Id(0x00080F);
    public static readonly FormKey Journal = Id(0x000810);
    public static readonly FormKey Nicole = Id(0x000811);
    public static readonly FormKey GooProtectionQuest = Id(0x000812);
    public static readonly FormKey GuardMonitor = Id(0x000813);

    public static readonly FormKey GuardQuestionBranch = Id(0x000834);
    public static readonly FormKey GuardQuestionTopic = Id(0x000835);
    public static readonly FormKey GuardQuestionInfo = Id(0x000836);
    public static readonly FormKey WylandriahTopic = Id(0x000837);
    public static readonly FormKey WylandriahBranch = Id(0x000838);
    public static readonly FormKey WylandriahInfo = Id(0x000839);
    public static readonly FormKey GuardMonitorView = Id(0x00083A);
    public static readonly FormKey NicoleKeyTopic = Id(0x00083B);
    public static readonly FormKey NicoleBranch = Id(0x00083C);
    public static readonly FormKey NicoleKeyInfo = Id(0x00083D);
    public static readonly FormKey NicoleBeltTopic = Id(0x00083E);
    public static readonly FormKey NicoleBeltBranch = Id(0x00083F);
    public static readonly FormKey NicoleBeltInfo = Id(0x000840);
    public static readonly FormKey NicoleEatGooTopic = Id(0x000841);
    public static readonly FormKey NicoleEatGooInfo = Id(0x000842);
    public static readonly FormKey NicoleLaterTopic = Id(0x000843);
    public static readonly FormKey NicoleLaterInfo = Id(0x000844);
    public static readonly FormKey NicoleGooDoneTopic = Id(0x000845);
    public static readonly FormKey NicoleGooDoneBranch = Id(0x000846);
    public static readonly FormKey NicoleGooDoneInfo = Id(0x000847);
    public static readonly FormKey NicoleCheckInTopic = Id(0x000848);
    public static readonly FormKey NicoleCheckInInfo = Id(0x000849);
    public static readonly FormKey NicoleCheckInBranch = Id(0x00084A);
    public static readonly FormKey NicoleResearchTopic = Id(0x00084B);
    public static readonly FormKey NicoleResearchInfo = Id(0x00084C);
    public static readonly FormKey NicoleResearchBranch = Id(0x00084D);
    public static readonly FormKey NicoleKeyLoreTopic = Id(0x00084E);
    public static readonly FormKey NicoleKeyLoreInfo = Id(0x00084F);
    public static readonly FormKey NicoleKeyLoreBranch = Id(0x000850);
    public static readonly FormKey GooProtectionView = Id(0x000851);
    public static readonly FormKey NicoleClass = Id(0x000852);
    public static readonly FormKey NicoleCombatStyle = Id(0x000853);
    public static readonly FormKey NicoleHouseFaction = Id(0x000854);
    // 0x000855 was the former code-owned house location; the record now lives in the CK
    // source at a manual-range FormID, so the code-owned ID stays retired.

    public static readonly FormKey BraRecipeUnlocked = Id(0x000856);
    public static readonly FormKey GooSteelBraInventory = Id(0x000857);
    public static readonly FormKey GooSteelBraRendered = Id(0x000858);
    public static readonly FormKey BraRecipe = Id(0x000859);
    public static readonly FormKey BraLatexTextureSet = Id(0x00085A);
    public static readonly FormKey BraLatexArmature = Id(0x00085B);
    public static readonly FormKey NicoleBraTopic = Id(0x00085C);
    public static readonly FormKey NicoleBraBranch = Id(0x00085D);
    public static readonly FormKey NicoleBraInfo = Id(0x00085E);

    public static readonly FormKey NicoleWorkForgePackage = Id(0x00085F);
    public static readonly FormKey NicoleWorkSmelterPackage = Id(0x000860);
    public static readonly FormKey NicoleRelaxPackage = Id(0x000861);
    public static readonly FormKey NicoleSleepPackage = Id(0x000862);

    public static readonly FormKey WardedCollarInventory = Id(0x000863);
    public static readonly FormKey WardedCollarRendered = Id(0x000864);
    public static readonly FormKey WardedBeltTextureSet = Id(0x000865);
    public static readonly FormKey WardedBeltArmature = Id(0x000866);
    public static readonly FormKey WardedBraTextureSet = Id(0x000867);
    public static readonly FormKey WardedBraArmature = Id(0x000868);
    public static readonly FormKey WardedCollarTextureSet = Id(0x000869);
    public static readonly FormKey WardedCollarArmature = Id(0x00086A);

    public static readonly FormKey WardedMonitor = Id(0x00086B);

    private static FormKey Id(uint id) => new(GameForms.GooBelt, id);
}
