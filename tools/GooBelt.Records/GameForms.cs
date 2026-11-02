using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

internal static class GameForms
{
    public static readonly ModKey GooBelt = ModKey.FromNameAndExtension("GooBelt.esp");
    public static readonly ModKey Skyrim = ModKey.FromNameAndExtension("Skyrim.esm");
    public static readonly ModKey SexLab = ModKey.FromNameAndExtension("SexLab.esm");
    public static readonly ModKey DeviousAssets = ModKey.FromNameAndExtension("Devious Devices - Assets.esm");
    public static readonly ModKey DeviousIntegration = ModKey.FromNameAndExtension("Devious Devices - Integration.esm");
    public static readonly ModKey DeviousExpansion = ModKey.FromNameAndExtension("Devious Devices - Expansion.esm");
    public static readonly ModKey UnforgivingDevices = ModKey.FromNameAndExtension("UnforgivingDevices.esp");

    public static readonly IReadOnlyList<ModKey> Masters =
    [
        Skyrim,
        SexLab,
        DeviousAssets,
        DeviousIntegration,
        UnforgivingDevices,
    ];

    public static readonly FormKey CraftingSmithingForge = Key(Skyrim, 0x00088105);
    public static readonly FormKey BlackSoulGem = Key(Skyrim, 0x0002E500);
    public static readonly FormKey IronIngot = Key(Skyrim, 0x0005ACE4);
    public static readonly FormKey DefaultRace = Key(Skyrim, 0x00000019);
    public static readonly FormKey ArmorClothingKeyword = Key(Skyrim, 0x000C27BD);
    public static readonly FormKey VendorItemArmorKeyword = Key(Skyrim, 0x000FF9FB);
    public static readonly FormKey SexLabNoStrip = Key(SexLab, 0x0002F16E);

    public static readonly FormKey ZadDeviousBelt = Key(DeviousAssets, 0x00003330);
    public static readonly FormKey ZadLockable = Key(DeviousAssets, 0x00003894);
    public static readonly FormKey ZadPlugAnal = Key(DeviousAssets, 0x0001DD7D);
    public static readonly FormKey ZadPlugVaginal = Key(DeviousAssets, 0x0001DD7C);
    public static readonly FormKey ZadPiercingsVaginal = Key(DeviousAssets, 0x00023E70);
    public static readonly FormKey BeltArmature = Key(DeviousAssets, 0x00000D63);
    // Source ArmorAddon for the custom texture; only read at build time, not linked by the ESP.
    public static readonly FormKey BeltLatexBlackArmature = Key(DeviousExpansion, 0x00058633);

    public static readonly FormKey ZadInventoryDevice = Key(DeviousIntegration, 0x0002B5F0);
    public static readonly FormKey ZadBlockGeneric = Key(DeviousIntegration, 0x000429FB);
    public static readonly FormKey ZadQuestItem = Key(DeviousIntegration, 0x0005AEA8);
    public static readonly FormKey DdLibsQuest = Key(DeviousIntegration, 0x0000F624);
    public static readonly FormKey SteelBeltInventory = Key(DeviousIntegration, 0x00009A7B);

    public static readonly FormKey UdInventoryDevice = Key(UnforgivingDevices, 0x001553DD);
    public static readonly FormKey UdUnforgivingDevice = Key(UnforgivingDevices, 0x0011A352);
    public static readonly FormKey ConcentratedGoo = Key(UnforgivingDevices, 0x001553DF);

    public static string DeviousExpansionSource =>
        Environment.GetEnvironmentVariable("GOOBELT_DD_SOURCE")
        ?? Path.Combine("..", "DeviousDevicesNG", "Devious Devices - Expansion.esm");
    public const string BeltModel = "Meshes/Devious/Devices/beltPadded_go.nif";
    public const string SoulKeyModel = "Meshes/Clutter/Key01.nif";
    // ArmorAddon model paths are relative to Data\Meshes; the source ARMA raw path is
    // Devious\Devices\beltPadded_1.nif (no Meshes\ prefix).
    public const string LatexBeltModel = @"Devious\Devices\beltPadded_1.nif";
    public static readonly FormKey LatexArmatureFormKey = Key(GooBelt, 0x00080D);
    // TextureSet paths are relative to Data\Textures: do NOT include a "textures\"
    // prefix, use backslashes, and match the on-disk case (Linux/Proton is case-sensitive).
    public const string LatexDiffusePath = @"goobelt\latex_2\belt_latex_d.dds";
    public const string LatexNormalPath = @"goobelt\latex_2\belt_latex_n.dds";
    public const string LatexEnvironmentPath = @"devious\cubemaps\zad_chitin_e.dds";
    public const string LatexEnvironmentMaskPath = @"devious\devices\Naaitsab\lustrous\beltPadded_ls_em.dds";

    public static FormKey Key(ModKey mod, uint id) => new(mod, id);
}
