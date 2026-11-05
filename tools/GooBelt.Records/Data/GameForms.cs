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
    public static readonly ModKey DeviousCurses = ModKey.FromNameAndExtension("Devious Curses.esp");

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
    public static readonly FormKey DefaultRace = Key(Skyrim, 0x00000019);
    public static readonly FormKey Player = Key(Skyrim, 0x00000007);
    public static readonly FormKey IsGuardFaction = Key(Skyrim, 0x00086EEE);
    // Vanilla guard dialogue conditions use the dialogue-only faction, not IsGuardFaction.
    public static readonly FormKey GuardDialogueFaction = Key(Skyrim, 0x0002BE3B);
    public static readonly FormKey Wylandriah = Key(Skyrim, 0x00019DEF);
    public static readonly FormKey WylandriahRef = Key(Skyrim, 0x00019DF0);
    public static readonly FormKey NicoleTemplate = Key(Skyrim, 0x000D4FF9);
    public static readonly FormKey NicoleClassSource = Key(Skyrim, 0x0001317A);
    public static readonly FormKey NicoleCombatStyleSource = Key(Skyrim, 0x0003BE1C);
    public static readonly FormKey NicoleSandboxPackage = Key(Skyrim, 0x0009361E);
    public static readonly FormKey NicoleRace = Key(Skyrim, 0x00013748);
    public static readonly FormKey NicoleVoice = Key(Skyrim, 0x00013ADD);
    public static readonly FormKey MageRobesOutfit = Key(Skyrim, 0x000E9AC4);

    public static readonly FormKey ForgeFurniture = Key(Skyrim, 0x000CAE0B);
    public static readonly FormKey SmelterFurniture = Key(Skyrim, 0x0009C6CE);
    public static readonly FormKey EnchantingFurniture = Key(Skyrim, 0x000BAD0D);
    public static readonly FormKey DeskStatic = Key(Skyrim, 0x00024CB9);
    // Empty wilderness cell immediately northwest of Yngol Barrow, grid 37,10.
    public static readonly FormKey ShackCell = Key(Skyrim, 0x0000B474);
    public static readonly FormKey JournalInventoryArt = Key(Skyrim, 0x000B7E3D);
    public static readonly FormKey Gold = Key(Skyrim, 0x0000000F);
    public static readonly FormKey ArmorClothingKeyword = Key(Skyrim, 0x000C27BD);
    public static readonly FormKey VendorItemArmorKeyword = Key(Skyrim, 0x000FF9FB);
    public static readonly FormKey SexLabNoStrip = Key(SexLab, 0x0002F16E);

    public static readonly FormKey ZadDeviousBelt = Key(DeviousAssets, 0x00003330);
    public static readonly FormKey ZadLockable = Key(DeviousAssets, 0x00003894);
    public static readonly FormKey ZadPlugAnal = Key(DeviousAssets, 0x0001DD7D);
    public static readonly FormKey ZadPlugVaginal = Key(DeviousAssets, 0x0001DD7C);
    public static readonly FormKey ZadPiercingsVaginal = Key(DeviousAssets, 0x00023E70);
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

    // Prefer the shared build-input folder: tools/deps is where the pinned checkouts and
    // a copied Skyrim.esm live, so one copy serves every build. ../Skyrim.esm keeps the
    // older sibling-checkout layout working. The relative candidates resolve from the
    // working directory, which is the repo root; tools/build-package.sh cds there before
    // dotnet run, and BuildOptions.FromEnvironment is the only consumer.
    public static string SkyrimSource
    {
        get
        {
            var configured = Environment.GetEnvironmentVariable("GOOBELT_SKYRIM_SOURCE");
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured;
            }
            var shared = Path.Combine("tools", "deps", "Skyrim.esm");
            return File.Exists(shared) ? shared : Path.Combine("..", "Skyrim.esm");
        }
    }

    // Same fallback order as SkyrimSource: the shared tools/deps copy first, then the
    // sibling layout the pinned DeviousDevicesNG checkout used to sit in.
    public static string DeviousExpansionSource
    {
        get
        {
            var configured = Environment.GetEnvironmentVariable("GOOBELT_DD_SOURCE");
            if (!string.IsNullOrWhiteSpace(configured))
            {
                return configured;
            }
            var shared = Path.Combine("tools", "deps", "DeviousDevicesNG", "Devious Devices - Expansion.esm");
            return File.Exists(shared)
                ? shared
                : Path.Combine("..", "DeviousDevicesNG", "Devious Devices - Expansion.esm");
        }
    }
    // Model.File is a raw MODL path relative to Data\Meshes; do not add "Meshes\".
    public const string BeltModel = @"goobelt\beltPadded_go_black.nif";
    public const string SoulKeyModel = @"Clutter\Key01.nif";
    public const string JournalModel = @"Clutter\Books\JournalLowPoly01.nif";
    // ArmorAddon model paths are relative to Data\Meshes; the source ARMA raw path is
    // Devious\Devices\beltPadded_1.nif (no Meshes\ prefix).
    public const string LatexBeltModel = @"Devious\Devices\beltPadded_1.nif";
    // TextureSet paths are relative to Data\Textures: do NOT include a "textures\"
    // prefix, use backslashes, and match the on-disk case (Linux/Proton is case-sensitive).
    public const string LatexDiffusePath = @"goobelt\latex_2\belt_latex_d.dds";
    public const string LatexNormalPath = @"goobelt\latex_2\belt_latex_n.dds";
    public const string LatexEnvironmentPath = @"goobelt\latex_2\zad_chitin_e_001.dds";
    public const string LatexEnvironmentMaskPath = @"goobelt\latex_2\belt_latex_em.dds";

    public static FormKey Key(ModKey mod, uint id) => new(mod, id);
}
