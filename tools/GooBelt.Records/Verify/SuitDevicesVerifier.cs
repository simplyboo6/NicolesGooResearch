using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// The suit devices: the player's quest-only spare suit (docs/spec/quests/the-pure-goo-suit.md "The player's suit") and Nicole's own
// twenty-six pairs ("Nicole's worn pieces"). Expectations are written out independently of the builder: literal FormIDs, names and
// source EditorIDs.
internal static class SuitDevicesVerifier
{
    private const string SpareDescription = "Nicole's spare suit of pure goo, shaped with a soul gem. Only she can open it.";

    // Spare piece, its Black source's EditorID prefix and FormID of its inventory record (the rendered record is one above).
    private static readonly (string Prefix, string Name, string Source, uint Id)[] Spare =
    [
        ("GooBelt_SpareCatsuit", "Nicole's Spare Soul-Goo Catsuit", "GooBelt_SoulGooCatsuit", 0x965),
        ("GooBelt_SpareGloves", "Nicole's Spare Soul-Goo Gloves", "GooBelt_SoulGooGloves", 0x967),
        ("GooBelt_SpareBoots", "Nicole's Spare Soul-Goo Ballet Boots", "GooBelt_SoulGooBoots", 0x969),
        ("GooBelt_SpareHood", "Nicole's Spare Soul-Goo Hood", "GooBelt_SoulGooHood", 0x96B),
    ];

    // NicolePiece order (FormID order from 000971, then 000A86 for the next two and 000AC2 for the last nine, an inventory then a rendered record per piece): the piece name, the source's EditorID
    // prefix and the source's name. Red, Light Black and Light White pieces are the armored Light ones, whose class, material and slot keywords Nicole's copies omit.
    private static readonly (string Piece, string Source, string SourceName, bool Armoured)[] Nicole =
    [
        ("GooSteelBelt", "GooBelt_GooResistant", "Goo-Steel Chastity Belt", false),
        ("WardedBelt", "GooBelt_WardedBelt", "Warded Goo-Steel Chastity Belt", false),
        ("WardedBra", "GooBelt_WardedBra", "Warded Goo-Steel Chastity Bra", false),
        ("WardedCollar", "GooBelt_WardedCollar", "Warded Goo-Steel Collar", false),
        ("WardedArmCuffs", "GooBelt_WardedArmCuffs", "Warded Goo-Steel Cuffs (Arms)", false),
        ("WardedLegCuffs", "GooBelt_WardedLegCuffs", "Warded Goo-Steel Cuffs (Legs)", false),
        ("BlackCatsuit", "GooBelt_SoulGooCatsuit", "Black Soul-Goo Catsuit", false),
        ("BlackGloves", "GooBelt_SoulGooGloves", "Black Soul-Goo Gloves", false),
        ("BlackBoots", "GooBelt_SoulGooBoots", "Black Soul-Goo Ballet Boots", false),
        ("BlackHood", "GooBelt_SoulGooHood", "Black Soul-Goo Hood", false),
        ("RedCatsuit", "GooBelt_SoulGooLightRedCatsuit", "Light Red Soul-Goo Catsuit", true),
        ("RedGloves", "GooBelt_SoulGooLightRedGloves", "Light Red Soul-Goo Gloves", true),
        ("RedBoots", "GooBelt_SoulGooLightRedBoots", "Light Red Soul-Goo Ballet Boots", true),
        // Batch B5: after the ring's records, at 000A86 to 000A89 (NicoleInventoryId).
        ("SoulGooBelt", "GooBelt_SoulGooBelt", "Black Soul-Goo Chastity Belt", false),
        ("GooSteelBra", "GooBelt_GooSteelBra", "Goo-Steel Chastity Bra", false),
        // Color round: the Light armored pieces of the chosen set, at 000AC2 to 000AD3 (NicoleInventoryId).
        ("LightBlackCatsuit", "GooBelt_SoulGooLightBlackCatsuit", "Light Black Soul-Goo Catsuit", true),
        ("LightBlackGloves", "GooBelt_SoulGooLightBlackGloves", "Light Black Soul-Goo Gloves", true),
        ("LightBlackBoots", "GooBelt_SoulGooLightBlackBoots", "Light Black Soul-Goo Ballet Boots", true),
        ("LightBlackHood", "GooBelt_SoulGooLightBlackHood", "Light Black Soul-Goo Hood", true),
        ("LightWhiteCatsuit", "GooBelt_SoulGooLightWhiteCatsuit", "Light White Soul-Goo Catsuit", true),
        ("LightWhiteGloves", "GooBelt_SoulGooLightWhiteGloves", "Light White Soul-Goo Gloves", true),
        ("LightWhiteBoots", "GooBelt_SoulGooLightWhiteBoots", "Light White Soul-Goo Ballet Boots", true),
        ("LightWhiteHood", "GooBelt_SoulGooLightWhiteHood", "Light White Soul-Goo Hood", true),
        ("LightRedHood", "GooBelt_SoulGooLightRedHood", "Light Red Soul-Goo Hood", true),
        // Her Soul-Goo belt in her Color's Red and White, at 000ADC to 000ADF after the gags (NicoleInventoryId).
        ("SoulGooBeltRed", "GooBelt_SoulGooBeltRed", "Red Soul-Goo Chastity Belt", false),
        ("SoulGooBeltWhite", "GooBelt_SoulGooBeltWhite", "White Soul-Goo Chastity Belt", false),
    ];

    // The FormID of a piece's inventory record by its index in Nicole: the first thirteen run on from 000971, the next two from 000A86, the next nine from 000AC2, the last two (after the gags) from 000ADC.
    internal static uint NicoleInventoryId(int index) =>
        index < 13 ? 0x971u + 2u * (uint)index
        : index < 15 ? 0xA86u + 2u * (uint)(index - 13)
        : index < 24 ? 0xAC2u + 2u * (uint)(index - 15)
        : 0xADCu + 2u * (uint)(index - 24);

    internal static IEnumerable<string> NicolePieceNames => Nicole.Select(entry => entry.Piece);
    internal static IEnumerable<string> SpareRenderedEditorIds => Spare.Select(entry => $"{entry.Prefix}_Rendered");
    // Her twenty-six own pieces: the Nicole-only devices (NicoleOnly, no Locks section).
    internal static IEnumerable<string> NicolePieceRenderedEditorIds => Nicole.Select(entry => $"GooBelt_Nicole{entry.Piece}_Rendered");
    // Everything she wears: the twenty-six pieces and the three large ball gags she shares with the player (bondage mode), which are
    // ordinary player-facing devices, so they are in the sets of the checks that are about what she wears but not in the Nicole-only ones.
    internal static IEnumerable<string> NicoleRenderedEditorIds => NicolePieceRenderedEditorIds.Concat(BondageVerifier.GagRenderedEditorIds);

    // Properties that belong only to the player-facing devices' wiring (quests, Warded and evolution locks, menus, bondage ties).
    private static readonly string[] ForbiddenOnNicole =
    [
        "GooProtectionQuest", "WardedMonitor", "WardedLockoutKeywords", "ObeysWardedLockout", "ObeysEvolutionLock", "EvolutionQuest",
        "ObeysPureGooLock", "PureGooQuest", "ObeysPureGooSuitLock", "HasWardedMenu", "WardedLockoutMsg", "UD_SpecialMenuInteraction",
        "UD_SpecialMenuInteractionWH", "TiesArms", "HideOnEquipKeyword", "RequiresBondageMode", "UD_LockList", "UD_LockNameList",
    ];

    public static void Verify(VerificationContext context)
    {
        VerifySpareSuit(context);
        VerifyNicoleDevices(context);
    }

    private static HashSet<FormKey> Keywords(IArmorGetter? armor) => (armor?.Keywords ?? []).Select(link => link.FormKey).ToHashSet();

    private static bool Declares(ScriptEntry? script, string name) => script?.Properties.Any(property => property.Name == name) == true;

    private static void VerifySpareSuit(VerificationContext context)
    {
        var mod = context.Mod;
        foreach (var (prefix, name, sourcePrefix, id) in Spare)
        {
            var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{prefix}_Inventory");
            var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{prefix}_Rendered");
            var sourceInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{sourcePrefix}_Inventory");
            var sourceRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{sourcePrefix}_Rendered");
            context.Check($"{prefix} records exist at {id:X6} and {id + 1:X6}",
                inventory?.FormKey == new FormKey(GameForms.GooBelt, id) && rendered?.FormKey == new FormKey(GameForms.GooBelt, id + 1));
            if (inventory is null || rendered is null || sourceInventory is null || sourceRendered is null)
            {
                continue;
            }

            context.Check($"{prefix} inventory name and description", inventory.Name?.String == name && inventory.Description?.String == SpareDescription);
            context.Check($"{prefix} rendered is nameless like every rendered device", rendered.Name?.String == sourceRendered.Name?.String);
            context.Check($"{prefix} inventory and rendered keywords equal the Black piece's",
                Keywords(inventory).SetEquals(Keywords(sourceInventory)) && Keywords(rendered).SetEquals(Keywords(sourceRendered)));
            context.Check($"{prefix} slots, armor type and armatures equal the Black piece's",
                inventory.BodyTemplate?.FirstPersonFlags == sourceInventory.BodyTemplate?.FirstPersonFlags
                && rendered.BodyTemplate?.FirstPersonFlags == sourceRendered.BodyTemplate?.FirstPersonFlags
                && rendered.BodyTemplate?.ArmorType == sourceRendered.BodyTemplate?.ArmorType
                && rendered.Armature.Select(link => link.FormKey).SequenceEqual(sourceRendered.Armature.Select(link => link.FormKey)));
            context.Check($"{prefix} inventory model matches the Black piece's",
                inventory.WorldModel?.Female?.Model?.File.GivenPath == sourceInventory.WorldModel?.Female?.Model?.File.GivenPath);
            context.Check($"{prefix} inventory is playable (it goes into the player's inventory)", !inventory.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable));

            var sourceScript = sourceRendered.VirtualMachineAdapter?.Scripts.Single();
            var script = rendered.VirtualMachineAdapter?.Scripts.SingleOrDefault();
            context.Check($"{prefix} rendered uses the Black piece's render script", script is not null && script.Name == sourceScript?.Name);
            if (script is null)
            {
                continue;
            }

            context.Check($"{prefix} rendered has no Locks section (no UD_LockList or UD_LockNameList) and refuses the Soul Key",
                !Declares(script, "UD_LockList") && !Declares(script, "UD_LockNameList") && context.BoolProperty(script, "KeyUnlockable") == false);
            context.Check($"{prefix} rendered obeys the Pure Goo Suit quest lock and the Warded lockout, and starts no lockout",
                context.BoolProperty(script, "ObeysPureGooSuitLock") == true && context.BoolProperty(script, "ObeysWardedLockout") == true
                && script.Properties.All(property => property.Name is not ("IsWarded" or "WardedMonitor" or "WardedLockoutKeywords" or "NicoleOnly")));
            var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
            context.Check($"{prefix} inventory has no quest, ward-charm or lockout wiring",
                inventoryScript is not null && inventoryScript.Properties.All(property => property.Name is not ("GooProtectionQuest" or "WardedMonitor" or "WardedLockoutKeywords" or "RequiresBondageMode")));
            context.Check($"{prefix} is in no recipe",
                mod.ConstructibleObjects.All(recipe => recipe.CreatedObject.FormKey != inventory.FormKey && recipe.Items?.All(entry => entry.Item.Item.FormKey != inventory.FormKey) != false));
        }

        context.Check("ObeysPureGooSuitLock is set only on the four spare suit rendered records",
            mod.Armors
                .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "ObeysPureGooSuitLock") == true) == true)
                .Select(armor => armor.EditorID ?? "")
                .Order()
                .SequenceEqual(SpareRenderedEditorIds.Order()));
        context.Check("UD_LockList is absent on exactly the rendered records of the spare suit, Nicole's devices, her ring, the implant, the Autonomous belt and the Autonomous pet suit among ours that lack it",
            mod.Armors
                .Where(armor => armor.EditorID?.EndsWith("_Rendered", StringComparison.Ordinal) == true && armor.VirtualMachineAdapter is not null
                    && armor.VirtualMachineAdapter.Scripts.Any(script => script.Properties.Any(property => property.Name == "UD_LockList")) == false)
                .Select(armor => armor.EditorID ?? "")
                .Order()
                .SequenceEqual(SpareRenderedEditorIds.Concat(NicolePieceRenderedEditorIds)
                    .Append("GooBelt_NicoleRing_Rendered").Append("GooBelt_Implant_Rendered")
                    .Append("GooBelt_AutonomousBelt_Rendered").Append("GooBelt_AutonomousPetSuit_Rendered")
                    .Append("GooBelt_AutonomousBra_Rendered").Append("GooBelt_AutonomousCollar_Rendered")
                    .Append("GooBelt_AutonomousArmCuffs_Rendered").Append("GooBelt_AutonomousLegCuffs_Rendered")
                    .Append("GooBelt_AutonomousGenitalPiercing_Rendered").Append("GooBelt_AutonomousNipplePiercing_Rendered")
                    .Append("GooBelt_AutonomousPlugVaginal_Rendered").Append("GooBelt_AutonomousPlugAnal_Rendered").Order()));

        // The spare piece is in the four rendered lists exactly like the Black piece of its type (the list order is in SoulGooVerifier).
        foreach (var (editorId, index) in new[] { ("GooBelt_SoulGooCatsuitsRendered", 0), ("GooBelt_SoulGooGlovesRendered", 1), ("GooBelt_SoulGooBootsRendered", 2), ("GooBelt_SoulGooHoodsRendered", 3) })
        {
            var list = mod.FormLists.SingleOrDefault(candidate => candidate.EditorID == editorId);
            context.Check($"{editorId} contains the spare suit's rendered piece",
                list?.Items?.Any(item => item.FormKey == new FormKey(GameForms.GooBelt, Spare[index].Id + 1)) == true);
        }

        context.Check("no spare suit or Nicole record is in the Pure Goo Belt's, Warded or any other list than the four Soul-Goo rendered lists",
            mod.FormLists
                .Where(list => list.EditorID is not ("GooBelt_SoulGooCatsuitsRendered" or "GooBelt_SoulGooGlovesRendered" or "GooBelt_SoulGooBootsRendered" or "GooBelt_SoulGooHoodsRendered"))
                .All(list => list.Items?.All(item => item.FormKey.ID is < 0x965 or (> 0x98A and < 0xAC2) or > 0xAD3) != false));
    }

    private static void VerifyNicoleDevices(VerificationContext context)
    {
        var mod = context.Mod;
        for (var index = 0; index < Nicole.Length; index++)
        {
            var (piece, sourcePrefix, sourceName, armoured) = Nicole[index];
            var prefix = $"GooBelt_Nicole{piece}";
            var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{prefix}_Inventory");
            var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{prefix}_Rendered");
            var sourceInventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{sourcePrefix}_Inventory");
            var sourceRendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{sourcePrefix}_Rendered");
            var inventoryId = NicoleInventoryId(index);
            context.Check($"Nicole's {piece} records exist at {inventoryId:X6} and {inventoryId + 1:X6}",
                inventory?.FormKey == new FormKey(GameForms.GooBelt, inventoryId) && rendered?.FormKey == new FormKey(GameForms.GooBelt, inventoryId + 1));
            if (inventory is null || rendered is null || sourceInventory is null || sourceRendered is null)
            {
                continue;
            }

            var label = $"Nicole's {piece}";
            context.Check($"{label} inventory name is \"Nicole's {sourceName}\" and the source is named {sourceName}",
                inventory.Name?.String == $"Nicole's {sourceName}" && sourceInventory.Name?.String == sourceName);
            context.Check($"{label} rendered is nameless like every rendered device", rendered.Name?.String == sourceRendered.Name?.String);

            // The copy keeps every zad and UD keyword of its source. The armored Red pieces swap the enchanting keywords for
            // MagicDisallowEnchanting on the inventory record and drop the class, material and slot keywords on the rendered one.
            HashSet<FormKey> expectedInventory = Keywords(sourceInventory);
            HashSet<FormKey> expectedRendered = Keywords(sourceRendered);
            if (armoured)
            {
                var armourOnly = new[]
                {
                    GameForms.ArmorLight, GameForms.ArmorMaterialDragonscale, GameForms.ArmorCuirass, GameForms.ArmorGauntlets, GameForms.ArmorBoots,
                    GameForms.ArmorHelmet,
                };
                expectedInventory = [.. expectedInventory.Where(keyword => !armourOnly.Contains(keyword)), GameForms.MagicDisallowEnchanting];
                expectedRendered = [.. expectedRendered.Where(keyword => !armourOnly.Contains(keyword))];
            }

            context.Check($"{label} inventory keywords equal the source's (plus zad_QuestItem)",
                Keywords(inventory).SetEquals(expectedInventory) && Keywords(inventory).Contains(GameForms.ZadQuestItem));
            context.Check($"{label} rendered keywords equal the source's (plus zad_QuestItem)",
                Keywords(rendered).SetEquals(expectedRendered) && Keywords(rendered).Contains(GameForms.ZadQuestItem));
            context.Check($"{label} slots, armor type, rating and armatures equal the source's",
                inventory.BodyTemplate?.FirstPersonFlags == sourceInventory.BodyTemplate?.FirstPersonFlags
                && rendered.BodyTemplate?.FirstPersonFlags == sourceRendered.BodyTemplate?.FirstPersonFlags
                && rendered.BodyTemplate?.ArmorType == sourceRendered.BodyTemplate?.ArmorType
                && rendered.ArmorRating == sourceRendered.ArmorRating
                && rendered.Armature.Count > 0
                && rendered.Armature.Select(link => link.FormKey).SequenceEqual(sourceRendered.Armature.Select(link => link.FormKey)));
            context.Check($"{label} models equal the source's",
                inventory.WorldModel?.Female?.Model?.File.GivenPath == sourceInventory.WorldModel?.Female?.Model?.File.GivenPath
                && rendered.WorldModel?.Female?.Model?.File.GivenPath == sourceRendered.WorldModel?.Female?.Model?.File.GivenPath);
            context.Check($"{label} inventory and rendered records are playable (she shows them in her inventory and trade menu)",
                !inventory.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable) && !rendered.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable));

            var sourceScript = sourceRendered.VirtualMachineAdapter?.Scripts.Single();
            var script = rendered.VirtualMachineAdapter?.Scripts.SingleOrDefault();
            context.Check($"{label} rendered uses its source's render script", script is not null && script.Name == sourceScript?.Name);
            if (script is not null)
            {
                context.Check($"{label} rendered is sealed against every actor: NicoleOnly, no key route, no Locks section",
                    context.BoolProperty(script, "NicoleOnly") == true && context.BoolProperty(script, "KeyUnlockable") == false
                    && !Declares(script, "UD_LockList") && !Declares(script, "UD_LockNameList"));
                context.Check($"{label} rendered has no quest, Warded, lockout, menu or tie-up wiring and no ward charm",
                    script.Properties.All(property => !ForbiddenOnNicole.Contains(property.Name) || property.Name is "KeyUnlockable"));
            }

            var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
            context.Check($"{label} inventory has the equip script with no quest, Warded, lockout or hide-keyword wiring",
                inventoryScript is not null && inventoryScript.Properties.All(property => !ForbiddenOnNicole.Contains(property.Name)));
            context.Check($"{label} is in no recipe and no form list",
                mod.ConstructibleObjects.All(recipe => recipe.CreatedObject.FormKey != inventory.FormKey && recipe.Items?.All(entry => entry.Item.Item.FormKey != inventory.FormKey) != false)
                && mod.FormLists.All(list => list.Items?.All(item => item.FormKey != inventory.FormKey && item.FormKey != rendered.FormKey) != false));
        }

        context.Check("NicoleOnly is set only on Nicole's twenty-six own rendered records (the gags are shared with the player)",
            mod.Armors
                .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "NicoleOnly") == true) == true)
                .Select(armor => armor.EditorID ?? "")
                .Order()
                .SequenceEqual(NicolePieceRenderedEditorIds.Order()));
        context.Check("no armor in the plugin is flagged non-playable (Nicole's pieces are visible in her inventory and trade menu)",
            mod.Armors.All(armor => !armor.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable)));
    }
}
