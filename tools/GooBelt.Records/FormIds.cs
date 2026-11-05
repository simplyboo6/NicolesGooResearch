using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

/// <summary>
/// Stable FormIDs owned by GooBelt.esp. Keep these values in sync with
/// <see cref="FormIdManifest"/>; the verifier fails if a record moves.
/// </summary>
internal static class FormIds
{
    public const uint Phase1Start = 0x000800;
    public const uint Phase1End = 0x00080D;
    public const uint Phase2Start = 0x00080E;
    public const uint Phase2End = 0x000851;
    public const uint ShackPartStart = 0x000814;
    public const uint ShackPartEnd = 0x00082D;
    public const uint NextFree = 0x000854;

    public static readonly FormKey RemovalToken = Id(0x000800);
    public static readonly FormKey DeviceKeyword = Id(0x000801);
    public static readonly FormKey SoulKey = Id(0x000802);
    public static readonly FormKey GooResistantInventory = Id(0x000803);
    public static readonly FormKey GooResistantRendered = Id(0x000804);
    public static readonly FormKey LesserWardingInventory = Id(0x000805);
    public static readonly FormKey LesserWardingRendered = Id(0x000806);
    public static readonly FormKey GreaterWardingInventory = Id(0x000807);
    public static readonly FormKey GreaterWardingRendered = Id(0x000808);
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
    public static readonly FormKey Forge = Id(0x00082E);
    public static readonly FormKey Smelter = Id(0x00082F);
    public static readonly FormKey EnchantingTable = Id(0x000830);
    public static readonly FormKey Desk = Id(0x000831);
    public static readonly FormKey JournalRef = Id(0x000832);
    public static readonly FormKey NicoleRef = Id(0x000833);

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

    public static FormKey ShackPart(int index)
    {
        var maxIndex = (int)(ShackPartEnd - ShackPartStart);
        if (index < 0 || index > maxIndex)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index),
                index,
                $"Shack part index must be between 0 and {maxIndex}.");
        }

        return Id(ShackPartStart + (uint)index);
    }

    private static FormKey Id(uint id) => new(GameForms.GooBelt, id);
}
