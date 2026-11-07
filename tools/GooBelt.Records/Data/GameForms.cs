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
    public static readonly FormKey NicoleClassSource = Key(Skyrim, 0x0001317A);
    public static readonly FormKey NicoleCombatStyleSource = Key(Skyrim, 0x0003BE1C);
    // Concrete vanilla routines copied and retargeted by the generator. Alvor's work package
    // uses the SandboxWorking template, which includes work furniture; the sleep and eat
    // packages use the matching vanilla templates.
    public static readonly FormKey NicoleWorkPackageSource = Key(Skyrim, 0x0001CB07); // AlvorWork8x12
    public static readonly FormKey NicoleEatPackageSource = Key(Skyrim, 0x0001CB09); // AlvorSigridDortheEat20x1
    public static readonly FormKey NicoleSleepPackageSource = Key(Skyrim, 0x000350FB); // AlvorSleepPackage
    public static readonly FormKey SandboxWorkingTemplate = Key(Skyrim, 0x000604EE);
    public static readonly FormKey EatPackageTemplate = Key(Skyrim, 0x00019714);
    public static readonly FormKey SleepPackageTemplate = Key(Skyrim, 0x00019717);
    public static readonly FormKey NicoleRace = Key(Skyrim, 0x00013746); // NordRace
    public static readonly FormKey NicoleVoice = Key(Skyrim, 0x00013AE0);
    public static readonly FormKey MageRobesOutfit = Key(Skyrim, 0x000E9AC4);
    public static readonly FormKey MapMarker = Key(Skyrim, 0x00000010);

    // Empty wilderness cell immediately northwest of Yngol Barrow, grid 37,10.
    public static readonly FormKey HouseCell = Key(Skyrim, 0x0000B474);
    public static readonly FormKey JournalInventoryArt = Key(Skyrim, 0x000B7E3D);
    public static readonly FormKey Gold = Key(Skyrim, 0x0000000F);
    public static readonly FormKey ArmorClothingKeyword = Key(Skyrim, 0x000C27BD);
    public static readonly FormKey VendorItemArmorKeyword = Key(Skyrim, 0x000FF9FB);
    public static readonly FormKey SexLabNoStrip = Key(SexLab, 0x0002F16E);

    public static readonly FormKey ZadDeviousBelt = Key(DeviousAssets, 0x00003330);
    public static readonly FormKey ZadDeviousBra = Key(DeviousAssets, 0x00003DFA);
    public static readonly FormKey ZadDeviousCollar = Key(DeviousAssets, 0x00003DF7);
    public static readonly FormKey ZadLockable = Key(DeviousAssets, 0x00003894);
    public static readonly FormKey ZadPlugAnal = Key(DeviousAssets, 0x0001DD7D);
    public static readonly FormKey ZadPlugVaginal = Key(DeviousAssets, 0x0001DD7C);
    public static readonly FormKey ZadPiercingsVaginal = Key(DeviousAssets, 0x00023E70);
    public static readonly FormKey ZadPiercingsNipple = Key(DeviousAssets, 0x0000CA39);
    // Source ArmorAddon for the custom texture; only read at build time, not linked by the ESP.
    public static readonly FormKey BeltLatexBlackArmature = Key(DeviousExpansion, 0x00058633);
    public static readonly FormKey BraLatexBlackArmature = Key(DeviousExpansion, 0x0012D3);
    // zadx_cuffs_Padded_Collar_ls_BlackAA: one "cuffsPaddedCollar" alternate texture at index 0.
    public static readonly FormKey CollarLatexBlackArmature = Key(DeviousExpansion, 0x001850);
    // DD's Lustrous Black inventory ARMOs: build-time sources for the world model path and its
    // ARMO alternate textures (MO2S/MO4S), not linked by the ESP.
    public static readonly FormKey BeltLatexBlackInventory = Key(DeviousExpansion, 0x058630);
    public static readonly FormKey BraLatexBlackInventory = Key(DeviousExpansion, 0x058626);
    public static readonly FormKey CollarLatexBlackInventory = Key(DeviousExpansion, 0x001856);

    public static readonly FormKey ZadInventoryDevice = Key(DeviousIntegration, 0x0002B5F0);
    public static readonly FormKey ZadBlockGeneric = Key(DeviousIntegration, 0x000429FB);
    public static readonly FormKey ZadQuestItem = Key(DeviousIntegration, 0x0005AEA8);
    public static readonly FormKey DdLibsQuest = Key(DeviousIntegration, 0x0000F624);
    public static readonly FormKey SteelBeltInventory = Key(DeviousIntegration, 0x00009A7B);
    public static readonly FormKey SteelBraInventory = Key(DeviousIntegration, 0x0001775A);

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
    public const string BraModel = @"goobelt\braPadded_go_black.nif";
    public const string WardedBeltModel = @"goobelt\beltPadded_go_warded.nif";
    public const string WardedBraModel = @"goobelt\braPadded_go_warded.nif";
    public const string CollarModel = @"goobelt\collarPadded_go_warded.nif";
    public const string SoulKeyModel = @"Clutter\Key01.nif";
    public const string JournalModel = @"Clutter\Books\JournalLowPoly01.nif";
    // ArmorAddon model paths are relative to Data\Meshes; the source ARMA raw path is
    // Devious\Devices\beltPadded_1.nif (no Meshes\ prefix).
    public const string LatexBeltModel = @"Devious\Devices\beltPadded_1.nif";
    public const string LatexBraModel = @"Devious\Devices\braPadded_1.nif";
    public const string LatexCollarModel = @"Devious\Devices\cuffsPaddedCollar_1.nif";
    // TextureSet paths are relative to Data\Textures: do NOT include a "textures\"
    // prefix, use backslashes, and match the on-disk case (Linux/Proton is case-sensitive).
    public const string LatexDiffusePath = @"goobelt\latex_2\belt_latex_d.dds";
    public const string LatexNormalPath = @"goobelt\latex_2\belt_latex_n.dds";
    public const string LatexEnvironmentPath = @"goobelt\latex_2\zad_chitin_e_001.dds";
    public const string LatexEnvironmentMaskPath = @"goobelt\latex_2\belt_latex_em.dds";
    public const string BraLatexDiffusePath = @"goobelt\latex_2\bra_latex_d.dds";
    public const string BraLatexNormalPath = @"goobelt\latex_2\bra_latex_n.dds";
    public const string BraLatexEnvironmentMaskPath = @"goobelt\latex_2\bra_latex_em.dds";
    // Warded texture sets: one constant per slot so each can be repointed in one place.
    public const string WardedBeltDiffusePath = @"goobelt\warded1\belt_wards_d.dds";
    public const string WardedBeltNormalPath = @"goobelt\warded1\belt_wards_n.dds";
    public const string WardedBeltEnvironmentMaskPath = @"goobelt\warded1\belt_wards_em.dds";
    public const string WardedBeltEnvironmentPath = LatexEnvironmentPath;
    public const string WardedBraDiffusePath = @"goobelt\warded1\bra_wards_d.dds";
    public const string WardedBraNormalPath = @"goobelt\warded1\bra_wards_n.dds";
    public const string WardedBraEnvironmentMaskPath = @"goobelt\warded1\bra_wards_em.dds";
    public const string WardedBraEnvironmentPath = LatexEnvironmentPath;
    public const string WardedCollarDiffusePath = @"goobelt\warded1\collar_ward_d.dds";
    public const string WardedCollarNormalPath = @"goobelt\warded1\collar_ward_n.dds";
    public const string WardedCollarEnvironmentMaskPath = @"goobelt\warded1\collar_ward_em.dds";
    public const string WardedCollarEnvironmentPath = LatexEnvironmentPath;

    public static FormKey Key(ModKey mod, uint id) => new(mod, id);
}
