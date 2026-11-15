using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Black Soul-Goo set and armoured Soul-Goo sets (docs/spec/devices/soul-goo.md "Soul-Goo set" and docs/spec/devices/bondage-mode.md "Black Soul-Goo Panel Gag"). Slots, keywords, names and FormIDs are written out here
// independently of the builder. The world model paths are read from the DD source records the world models are
// copied from. The ArmorAddons are DD's own, linked, except the hoods': those link our copies of DD's with slot 41 added.
internal static class SoulGooVerifier
{
    private const int SoulLock = 0x7FE400;

    private static readonly FormKey[] BaseRenderedKeywords =
    [
        GameForms.MagicDisallowEnchanting,
        GameForms.VendorNoSale,
        GameForms.SexLabNoStrip,
    ];

    private sealed record Expectation(
        string Label,
        string EditorIdPrefix,
        FormKey InventoryId,
        FormKey RenderedId,
        string Name,
        string Description,
        FormKey SourceInventory,
        FormKey[] Armatures,
        FormKey DeviousKeyword,
        BipedObjectFlag RenderedSlot,
        string RenderScript,
        FormKey[] RenderedKeywords,
        FormKey? EnchantSlotKeyword,
        // The armoured pieces only; the defaults are the Black Soul-Goo pieces' clothing type, rating and weights.
        FormKey? ClassKeyword = null,
        ArmorType Type = ArmorType.Clothing,
        float Rating = 0f,
        float InventoryWeight = 1.5f,
        float RenderedWeight = 5f)
    {
        // The inventory record's enchant keywords: the slot keyword, plus the class keyword on armoured pieces.
        public FormKey[] EnchantKeywords =>
            EnchantSlotKeyword is { } slot ? (ClassKeyword is { } classKeyword ? [slot, classKeyword] : [slot]) : [];
    }

    // The keywords that make an inventory item enchantable or give it an armour class. Only the enchantable inventory
    // items carry them (and not MagicDisallowEnchanting); every other device record has none.
    private static readonly FormKey[] EnchantSlotKeywords =
    [
        GameForms.ArmorCuirass,
        GameForms.ArmorGauntlets,
        GameForms.ArmorBoots,
        GameForms.ArmorHelmet,
    ];

    private static readonly FormKey[] ClassKeywords = [GameForms.ArmorHeavy, GameForms.ArmorLight];

    // Material keywords of the vanilla Matching Set perks, indexed like ClassKeywords: only the 24 armoured rendered records
    // carry one (their own class's), never an inventory record or any other device.
    private static readonly FormKey[] MaterialKeywords = [GameForms.ArmorMaterialDaedric, GameForms.ArmorMaterialDragonscale];

    private static FormKey Dd(uint id) => new(GameForms.DeviousExpansion, id);

    private static readonly string[] Colours = ["Black", "Red", "White"];
    private static readonly string[] Pieces = ["Catsuit", "Gloves", "Boots", "Hood"];

    // Vanilla Daedric (heavy) and Dragonscale (light) cuirass, gauntlets, boots and helmet. Skyrim.esm is checked for
    // these numbers, so a wrong guess here fails the build.
    private static readonly (string Class, string VanillaPrefix, float[] Rating, float[] Weight)[] ArmourClasses =
    [
        ("Heavy", "ArmorDaedric", [49f, 18f, 18f, 23f], [50f, 6f, 10f, 15f]),
        ("Light", "ArmorDragonscale", [41f, 12f, 12f, 17f], [10f, 3f, 3f, 4f]),
    ];

    private static readonly string[] VanillaSuffixes = ["Cuirass", "Gauntlets", "Boots", "Helmet"];

    // DD Expansion inventory record and armatures per colour (Black, Red, White), per piece (Catsuit, Gloves, Boots,
    // Hood), written out here independently of ArmouredSoulGoo. Both classes use the same sources (the Tight Ebonite catsuit
    // and long ballet boots, the catsuit gloves and the open hood), so Heavy and Light look identical.
    private static readonly (uint Inventory, uint[] Armatures)[][] Sources =
    [
        [(0xA1001B, [0xA1001D]), (0xA10023, [0xA10025]), (0xA10027, [0xA10029])],
        [(0x03D2C6, [0x03D2C2]), (0x03D91A, [0x03D8A7]), (0x03D91E, [0x03D8A9])],
        [(0xA20085, [0xA20084]), (0xA200A4, [0xA20096]), (0xA200AC, [0xA200A0])],
        [(0x03D859, [0x03D854, 0x20025B, 0x200264, 0x20026C]), (0x001843, [0x00183E]), (0x05850A, [0x05850C])],
    ];

    private static readonly FormKey[] SlotKeywordByPiece = [GameForms.ArmorCuirass, GameForms.ArmorGauntlets, GameForms.ArmorBoots, GameForms.ArmorHelmet];

    private static readonly Expectation[] BlackExpectations =
    [
        new(
            "soul-goo belt", "GooBelt_SoulGooBelt", FormIds.SoulGooBeltInventory, FormIds.SoulGooBeltRendered,
            "Black Soul-Goo Chastity Belt",
            "Black goo charged with soul energy sets into a seamless belt, stopping any goo from entering under it and blocking plugs and piercings.",
            GameForms.SoulGooBeltInventorySource,
            [new(GameForms.DeviousExpansion, 0xA20020)],
            GameForms.ZadDeviousBelt, (BipedObjectFlag)0x80000, "GooBelt_BeltRenderScript",
            [
                GameForms.ZadDeviousBelt, GameForms.ZadLockable, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice,
                GameForms.ZadPlugAnal, GameForms.ZadPlugVaginal, GameForms.ZadPiercingsVaginal,
            ],
            null),
        new(
            "soul-goo catsuit", "GooBelt_SoulGooCatsuit", FormIds.SoulGooCatsuitInventory, FormIds.SoulGooCatsuitRendered,
            "Black Soul-Goo Catsuit",
            "A skin of soul-charged black goo that seals the wearer like a chastity belt and bra and keeps other restraints from closing on the body and arms.",
            GameForms.SoulGooCatsuitInventorySource,
            [new(GameForms.DeviousExpansion, 0xA1001D)],
            GameForms.ZadDeviousSuit, (BipedObjectFlag)0x10000114, "GooBelt_SoulGooRenderScript",
            [
                GameForms.ZadDeviousSuit, GameForms.ZadDeviousBelt, GameForms.ZadDeviousBra, GameForms.ZadPlugAnal,
                GameForms.ZadPlugVaginal, GameForms.ZadPiercingsVaginal, GameForms.ZadPiercingsNipple,
                GameForms.ZadDeviousArmCuffs, GameForms.ZadDeviousHarness, GameForms.ZadLockable, GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice,
            ],
            null),
        new(
            "soul-goo gloves", "GooBelt_SoulGooGloves", FormIds.SoulGooGlovesInventory, FormIds.SoulGooGlovesRendered,
            "Black Soul-Goo Gloves",
            "Soul-charged black goo gloves that keep other gloves and mittens off the wearer's hands.",
            GameForms.SoulGooGlovesInventorySource,
            [new(GameForms.DeviousExpansion, 0x03D2C2)],
            GameForms.ZadDeviousGloves, (BipedObjectFlag)0x8, "GooBelt_SoulGooRenderScript",
            [GameForms.ZadDeviousGloves, GameForms.ZadLockable, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice],
            null),
        new(
            "soul-goo boots", "GooBelt_SoulGooBoots", FormIds.SoulGooBootsInventory, FormIds.SoulGooBootsRendered,
            "Black Soul-Goo Ballet Boots",
            "Soul-charged black goo ballet boots that keep other boots, cuffs, hobbles and shackles off the wearer's legs.",
            GameForms.SoulGooBootsInventorySource,
            [new(GameForms.DeviousExpansion, 0x03D2D3)],
            GameForms.ZadDeviousBoots, (BipedObjectFlag)0x80, "GooBelt_SoulGooRenderScript",
            [
                GameForms.ZadDeviousBoots, GameForms.ZadDeviousLegCuffs, GameForms.ZadLockable, GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice,
            ],
            null),
        new(
            "soul-goo hood", "GooBelt_SoulGooHood", FormIds.SoulGooHoodInventory, FormIds.SoulGooHoodRendered,
            "Black Soul-Goo Hood",
            "A soul-charged black goo mask, open at the eyes and mouth, that keeps hoods, gags and blindfolds off.",
            GameForms.SoulGooHoodInventorySource,
            [new(GameForms.DeviousExpansion, 0x03D854), new(GameForms.DeviousExpansion, 0x20025B), new(GameForms.DeviousExpansion, 0x200264), new(GameForms.DeviousExpansion, 0x20026C)],
            GameForms.ZadDeviousHood, (BipedObjectFlag)0x2802, "GooBelt_SoulGooRenderScript",
            [
                GameForms.ZadDeviousHood, GameForms.ZadPermitOral, GameForms.ZadDeviousCollar, GameForms.ZadLockable, GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice,
            ],
            null),
    ];

    // Class (Heavy, Light), colour (Black, Red, White), piece (Catsuit, Gloves, Boots, Hood), in FormID order from 0x8C0.
    // Each armoured piece is the Black Soul-Goo piece of its type (devious keyword, slot, render script and rendered
    // keywords) with its own names, sources, armatures and armour stats.
    private static readonly Expectation[] ArmouredExpectations =
    [
        .. from classIndex in Enumerable.Range(0, 2)
           from colourIndex in Enumerable.Range(0, 3)
           from pieceIndex in Enumerable.Range(0, 4)
           select ArmouredExpectation(classIndex, colourIndex, pieceIndex),
    ];

    private static readonly Expectation[] Expectations = [.. BlackExpectations, .. ArmouredExpectations];

    private static Expectation ArmouredExpectation(int classIndex, int colourIndex, int pieceIndex)
    {
        var (className, _, rating, weight) = ArmourClasses[classIndex];
        var colour = Colours[colourIndex];
        var lowerColour = colour.ToLowerInvariant();
        var black = BlackExpectations[pieceIndex + 1];
        var (inventoryId, armatureIds) = Sources[pieceIndex][colourIndex];
        var pieceName = pieceIndex switch { 0 => "Catsuit", 1 => "Gloves", 2 => "Ballet Boots", _ => "Hood" };
        var index = (uint)((classIndex * 3 + colourIndex) * 4 + pieceIndex);
        return new Expectation(
            $"{className.ToLowerInvariant()} {lowerColour} soul-goo {Pieces[pieceIndex].ToLowerInvariant()}",
            $"GooBelt_SoulGoo{className}{colour}{Pieces[pieceIndex]}",
            new FormKey(GameForms.GooBelt, 0x8C0 + 2 * index),
            new FormKey(GameForms.GooBelt, 0x8C0 + 2 * index + 1),
            $"{className} {colour} Soul-Goo {pieceName}",
            // No description at all (a DESC may replace the enchantment text on the item card; reasoned, unverified).
            "",
            Dd(inventoryId),
            [.. armatureIds.Select(Dd)],
            black.DeviousKeyword,
            black.RenderedSlot,
            black.RenderScript,
            black.RenderedKeywords,
            SlotKeywordByPiece[pieceIndex],
            ClassKeywords[classIndex],
            classIndex == 0 ? ArmorType.HeavyArmor : ArmorType.LightArmor,
            rating[pieceIndex],
            weight[pieceIndex],
            0f);
    }

    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var sourcePath = Path.GetFullPath(GameForms.DeviousExpansionSource);
        if (!File.Exists(sourcePath))
        {
            context.Check($"DD Expansion source exists for the Soul-Goo checks: {sourcePath}", false);
            return;
        }

        var source = SkyrimMod.CreateFromBinary(sourcePath, SkyrimRelease.SkyrimSE);
        var removalToken = FormIds.RemovalToken;
        var deviceKeyword = FormIds.DeviceKeyword;

        foreach (var expected in Expectations)
        {
            var label = expected.Label;
            var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{expected.EditorIdPrefix}_Inventory");
            var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{expected.EditorIdPrefix}_Rendered");
            context.Check($"{label} inventory exists at {expected.InventoryId.ID:X6}", inventory?.FormKey == expected.InventoryId);
            context.Check($"{label} rendered exists at {expected.RenderedId.ID:X6}", rendered?.FormKey == expected.RenderedId);
            var sourceInventory = source.Armors.SingleOrDefault(armor => armor.FormKey == expected.SourceInventory);
            context.Check($"{label} DD source inventory {expected.SourceInventory} exists", sourceInventory is not null);
            if (inventory is null || rendered is null || sourceInventory is null)
            {
                continue;
            }

            context.Check($"{label} inventory name and description",
                inventory.Name?.String == expected.Name
                && (expected.Description.Length == 0 ? inventory.Description is null : inventory.Description?.String == expected.Description));
            context.Check($"{label} rendered has no name or description", rendered.Name is null && rendered.Description is null);
            context.Check($"{label} inventory value and weight", inventory.Value == 250 && inventory.Weight == expected.InventoryWeight);
            // The armoured rendered pieces weigh nothing: DD puts both records in the inventory, so the worn total is
            // the inventory record's (vanilla class) weight.
            context.Check($"{label} rendered value and weight", rendered.Value == 275 && rendered.Weight == expected.RenderedWeight);
            context.Check($"{label} inventory armor type and rating",
                inventory.BodyTemplate?.ArmorType == expected.Type && inventory.ArmorRating == expected.Rating);
            // The armoured rendered record carries the counted rating (the slotless inventory rating is ignored by the game).
            context.Check($"{label} rendered armor type and rating ({(expected.ClassKeyword is null ? "Clothing, 0" : "armour stats")})",
                rendered.BodyTemplate?.ArmorType == expected.Type && rendered.ArmorRating == expected.Rating);
            context.Check($"{label} inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
            context.Check($"{label} rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == expected.RenderedSlot);

            VerifyKeywords(context, label, inventory, rendered, expected, removalToken, deviceKeyword);
            if (expected.Label == "soul-goo catsuit")
            {
                context.Check($"{label} rendered has the harness keyword (it holds slot 58) and not the corset keyword",
                    context.HasKeyword(rendered, GameForms.ZadDeviousHarness) && !context.HasKeyword(rendered, GameForms.ZadDeviousCorset));
            }

            VerifyWorldModel(context, $"{label} inventory", inventory, sourceInventory);
            VerifyWorldModel(context, $"{label} rendered", rendered, sourceInventory);
            VerifyScripts(context, label, inventory, rendered, expected, removalToken);
            VerifyArmatures(context, label, rendered, expected, source, mod);
        }

        VerifyEnchantKeywords(context);
        VerifyRenderedLists(context);
        VerifyHideOnEquip(context);
        VerifyMonitor(context);
        // The Pure Goo Belt teaches the Black Soul-Goo belt recipe (PureGooBeltVerifier); no other Soul-Goo piece has one.
        context.Check("no Soul-Goo recipes except the Black Soul-Goo belt's",
            mod.ConstructibleObjects.Where(recipe => recipe.EditorID?.Contains("SoulGoo", StringComparison.Ordinal) == true)
                .Select(recipe => recipe.EditorID).SequenceEqual(["GooBelt_Recipe_SoulGooBelt"]));
    }

    // Every device record outside the 24 armoured pieces (their inventory records are enchantable, their rendered records carry the armour keywords) must stay un-enchantable, and the Skyrim.esm keywords the enchantability rests on must be the ones their
    // names claim.
    private static void VerifyEnchantKeywords(VerificationContext context)
    {
        var armouredRecords = Expectations
            .Where(expected => expected.EnchantSlotKeyword is not null)
            .SelectMany(expected => new[] { expected.InventoryId, expected.RenderedId })
            .ToHashSet();
        var devices = context.Mod.Armors.Where(armor => context.HasKeyword(armor, FormIds.DeviceKeyword)).ToList();
        context.Check("device armors found for the enchantability check", devices.Count > 0);
        foreach (var armor in devices.Where(armor => !armouredRecords.Contains(armor.FormKey)))
        {
            context.Check($"{armor.EditorID} keeps MagicDisallowEnchanting and has no slot or armour class keyword",
                context.HasKeyword(armor, GameForms.MagicDisallowEnchanting)
                && !EnchantSlotKeywords.Concat(ClassKeywords).Concat(MaterialKeywords).Any(keyword => context.HasKeyword(armor, keyword)));
        }

        var skyrimPath = Path.GetFullPath(GameForms.SkyrimSource);
        if (!File.Exists(skyrimPath))
        {
            context.Check($"Skyrim.esm exists for the keyword checks: {skyrimPath}", false);
            return;
        }

        var skyrim = SkyrimMod.CreateFromBinary(skyrimPath, SkyrimRelease.SkyrimSE);
        var expectedIds = new (FormKey Key, string EditorId)[]
        {
            (GameForms.MagicDisallowEnchanting, "MagicDisallowEnchanting"),
            (GameForms.VendorNoSale, "VendorNoSale"),
            (GameForms.ArmorHeavy, "ArmorHeavy"),
            (GameForms.ArmorLight, "ArmorLight"),
            (GameForms.ArmorMaterialDaedric, "ArmorMaterialDaedric"),
            (GameForms.ArmorMaterialDragonscale, "ArmorMaterialDragonscale"),
            (GameForms.ArmorCuirass, "ArmorCuirass"),
            (GameForms.ArmorGauntlets, "ArmorGauntlets"),
            (GameForms.ArmorBoots, "ArmorBoots"),
            (GameForms.ArmorHelmet, "ArmorHelmet"),
        };
        foreach (var (key, editorId) in expectedIds)
        {
            context.Check($"Skyrim.esm {key.ID:X6} is keyword {editorId}",
                skyrim.Keywords.Any(keyword => keyword.FormKey == key && keyword.EditorID == editorId));
        }

        // The armoured pieces' rating and weight are the vanilla class pieces' (Daedric heavy, Dragonscale light).
        foreach (var (className, vanillaPrefix, rating, weight) in ArmourClasses)
        {
            for (var piece = 0; piece < VanillaSuffixes.Length; piece++)
            {
                var vanillaId = $"{vanillaPrefix}{VanillaSuffixes[piece]}";
                var vanilla = skyrim.Armors.SingleOrDefault(armor => armor.EditorID == vanillaId);
                context.Check($"Skyrim.esm {vanillaId} has rating {rating[piece]} and weight {weight[piece]} ({className} {Pieces[piece].ToLowerInvariant()})",
                    vanilla is not null && vanilla.ArmorRating == rating[piece] && vanilla.Weight == weight[piece]);
            }
        }
    }

    // HideOnEquipKeyword (the equip script removes ArmorCuirass from the base form around equips so Devious Interests'
    // naked-time handler does not unequip the catsuit) is set exactly on the six armoured catsuit inventory records, to
    // ArmorCuirass, and the list of those records the monitor restores from holds them in order.
    private static void VerifyHideOnEquip(VerificationContext context)
    {
        var mod = context.Mod;
        var catsuits = ArmouredExpectations.Where((_, index) => index % 4 == 0).ToList();
        var withProperty = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => script.Properties.Any(property => property.Name == "HideOnEquipKeyword")) == true)
            .ToList();
        context.Check("HideOnEquipKeyword is set only on the six armoured catsuit inventory records",
            withProperty.Select(armor => armor.FormKey).Order().SequenceEqual(catsuits.Select(expectation => expectation.InventoryId).Order()));
        foreach (var armor in withProperty)
        {
            var script = context.Script(armor, "GooBelt_EquipScript");
            context.Check($"{armor.EditorID} HideOnEquipKeyword is ArmorCuirass (and the record carries it)",
                script is not null && context.ObjectProperty(script, "HideOnEquipKeyword") == GameForms.ArmorCuirass
                && context.HasKeyword(armor, GameForms.ArmorCuirass));
        }

        var list = mod.FormLists.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_SoulGooArmouredCatsuits");
        context.Check("GooBelt_SoulGooArmouredCatsuits exists at 000903 and holds the six armoured catsuit inventory records then the six rendered ones, in order",
            list?.FormKey == FormIds.SoulGooArmouredCatsuitsList
            && list.Items?.Select(item => item.FormKey).SequenceEqual(
                catsuits.Select(expectation => expectation.InventoryId).Concat(catsuits.Select(expectation => expectation.RenderedId))) == true);
    }

    // The four lists of rendered pieces: the Black Soul-Goo piece first, then the armoured ones in FormID order.
    private static void VerifyRenderedLists(VerificationContext context)
    {
        var lists = new (string EditorId, uint Id, int PieceIndex)[]
        {
            ("GooBelt_SoulGooCatsuitsRendered", 0x8F0, 0),
            ("GooBelt_SoulGooGlovesRendered", 0x8F1, 1),
            ("GooBelt_SoulGooBootsRendered", 0x8F2, 2),
            ("GooBelt_SoulGooHoodsRendered", 0x8F3, 3),
        };
        foreach (var (editorId, id, pieceIndex) in lists)
        {
            var list = context.Mod.FormLists.SingleOrDefault(candidate => candidate.EditorID == editorId);
            context.Check($"{editorId} exists at {id:X6}", list?.FormKey == new FormKey(GameForms.GooBelt, id));
            FormKey[] expected =
            [
                BlackExpectations[pieceIndex + 1].RenderedId,
                .. ArmouredExpectations.Where((_, index) => index % 4 == pieceIndex).Select(expectation => expectation.RenderedId),
            ];
            context.Check($"{editorId} holds the Black piece then the six armoured pieces' rendered records, in order",
                expected.Length == 7 && list?.Items?.Select(item => item.FormKey).SequenceEqual(expected) == true);
        }
    }

    private static void VerifyMonitor(VerificationContext context)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_SoulGooMonitor");
        context.Check("Soul-Goo monitor quest exists at 0008A8", quest?.FormKey == FormIds.SoulGooMonitor);
        if (quest is null)
        {
            return;
        }

        context.Check("Soul-Goo monitor is start-game enabled, run once, hidden, priority 0",
            quest.Flags == (Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce)
            && quest.Type == Quest.TypeEnum.None
            && quest.Priority == 0);
        context.Check("Soul-Goo monitor has no stages or objectives", quest.Stages.Count == 0 && quest.Objectives.Count == 0);
        context.Check("Soul-Goo monitor has one Player alias forced to PlayerRef",
            quest.Aliases.Count == 1 && quest.NextAliasID == 1
            && quest.Aliases[0].ID == 0 && quest.Aliases[0].Name == "Player"
            && quest.Aliases[0].ForcedReference.FormKey == GameForms.PlayerRef);

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_SoulGooMonitorScript");
        context.Check("Soul-Goo monitor script exists", script is not null);
        if (script is not null)
        {
            var links = new (string Name, FormKey Target)[]
            {
                ("libs", GameForms.DdLibsQuest),
                ("UDCDmain", new FormKey(GameForms.UnforgivingDevices, 0x15E73C)),
                ("GooBeltDeviceKeyword", FormIds.DeviceKeyword),
                ("WardedBeltRendered", FormIds.WardedBeltRendered),
                ("WardedBraRendered", FormIds.WardedBraRendered),
                ("EvolvingBeltRendered", FormIds.EvolvingBeltRendered),
                ("PureGooBeltRendered", FormIds.PureGooBeltRendered),
                ("SoulGooCatsuitList", FormIds.SoulGooCatsuitsRenderedList),
                ("SoulGooGlovesList", FormIds.SoulGooGlovesRenderedList),
                ("SoulGooBootsList", FormIds.SoulGooBootsRenderedList),
                ("SoulGooHoodList", FormIds.SoulGooHoodsRenderedList),
                ("ArmouredCatsuitList", FormIds.SoulGooArmouredCatsuitsList),
            };
            foreach (var (name, target) in links)
            {
                context.Check($"Soul-Goo monitor {name} link", context.ObjectProperty(script, name) == target);
            }

            context.Check("Soul-Goo monitor sets exactly those properties", script.Properties.Count == links.Length);
        }

        var aliasScript = quest.VirtualMachineAdapter?.Aliases.SingleOrDefault(candidate => candidate.Property.Alias == 0);
        context.Check("Soul-Goo monitor Player alias script",
            aliasScript is not null
            && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1
            && aliasScript.Scripts[0].Name == "GooBelt_SoulGooPlayerAlias"
            && quest.VirtualMachineAdapter?.Aliases.Count == 1);
    }

    private static void VerifyKeywords(
        VerificationContext context,
        string label,
        Armor inventory,
        Armor rendered,
        Expectation expected,
        FormKey removalToken,
        FormKey deviceKeyword)
    {
        var inventoryKeywords = DeviceChecks.InventoryKeywords(removalToken, deviceKeyword, expected.EnchantKeywords);
        context.Check($"{label} inventory keyword set",
            inventory.Keywords is not null
            && inventory.Keywords.Count == inventoryKeywords.Length
            && inventory.Keywords.Select(keyword => keyword.FormKey).ToHashSet().SetEquals(inventoryKeywords));
        // The armoured rendered record also carries the class keyword, the slot keyword and the material keyword (perks), and still MagicDisallowEnchanting.
        var expectedMaterial = expected.ClassKeyword is { } classKeyword ? MaterialKeywords[Array.IndexOf(ClassKeywords, classKeyword)] : (FormKey?)null;
        FormKey[] materialKeywords = expectedMaterial is { } material ? [material] : [];
        var renderedKeywords = BaseRenderedKeywords.Concat(expected.EnchantKeywords).Concat(materialKeywords).Concat(expected.RenderedKeywords).Append(deviceKeyword).ToArray();
        context.Check($"{label} rendered keyword set",
            rendered.Keywords is not null
            && rendered.Keywords.Count == renderedKeywords.Length
            && rendered.Keywords.Select(keyword => keyword.FormKey).ToHashSet().SetEquals(renderedKeywords));
        // Only the 24 armoured pieces are enchantable (the original Black Soul-Goo pieces are not, since 0.3.105), and only on the
        // inventory record: the rendered record and every other piece keep MagicDisallowEnchanting and no slot or class keyword. An enchantable
        // inventory item carries exactly one slot keyword and, if armoured, exactly its class keyword.
        var enchantable = expected.EnchantSlotKeyword is not null;
        context.Check($"{label} inventory is {(enchantable ? "" : "not ")}enchantable (carries {(enchantable ? "its slot keyword and not " : "")}MagicDisallowEnchanting)",
            enchantable
                ? expected.EnchantKeywords.All(keyword => context.HasKeyword(inventory, keyword))
                    && !context.HasKeyword(inventory, GameForms.MagicDisallowEnchanting)
                    && EnchantSlotKeywords.Count(keyword => context.HasKeyword(inventory, keyword)) == 1
                    && ClassKeywords.Count(keyword => context.HasKeyword(inventory, keyword)) == (expected.ClassKeyword is null ? 0 : 1)
                : context.HasKeyword(inventory, GameForms.MagicDisallowEnchanting)
                    && !EnchantSlotKeywords.Concat(ClassKeywords).Any(keyword => context.HasKeyword(inventory, keyword)));
        context.Check($"{label} rendered keeps MagicDisallowEnchanting and has {(enchantable ? "its slot and class keywords" : "no slot or armour class keyword")}",
            context.HasKeyword(rendered, GameForms.MagicDisallowEnchanting)
            && (enchantable
                ? expected.EnchantKeywords.All(keyword => context.HasKeyword(rendered, keyword))
                    && EnchantSlotKeywords.Count(keyword => context.HasKeyword(rendered, keyword)) == 1
                    && ClassKeywords.Count(keyword => context.HasKeyword(rendered, keyword)) == 1
                : !EnchantSlotKeywords.Concat(ClassKeywords).Any(keyword => context.HasKeyword(rendered, keyword))));
        context.Check($"{label} rendered has {(expectedMaterial is null ? "no material keyword" : "exactly its class's material keyword")}; inventory has none",
            MaterialKeywords.All(keyword => context.HasKeyword(rendered, keyword) == (keyword == expectedMaterial))
            && !MaterialKeywords.Any(keyword => context.HasKeyword(inventory, keyword)));
        context.Check($"{label} GooBelt_DeviceKeyword on inventory and rendered",
            context.HasKeyword(inventory, deviceKeyword) && context.HasKeyword(rendered, deviceKeyword));
    }

    // The world model is copied verbatim from the DD source: same paths and same alternate textures.
    private static void VerifyWorldModel(VerificationContext context, string label, Armor armor, IArmorGetter source)
    {
        foreach (var (gender, actual, sourceModel) in new[]
        {
            ("male", armor.WorldModel?.Male?.Model, source.WorldModel?.Male?.Model),
            ("female", armor.WorldModel?.Female?.Model, source.WorldModel?.Female?.Model),
        })
        {
            context.Check($"{label} {gender} world model path equals the DD source's",
                sourceModel?.File.GivenPath is { Length: > 0 } && actual?.File.GivenPath == sourceModel.File.GivenPath);
            context.Check($"{label} {gender} world model alternate textures equal the DD source's",
                AlternateTextures(actual?.AlternateTextures).SequenceEqual(AlternateTextures(sourceModel?.AlternateTextures)));
        }
    }

    private static string[] AlternateTextures(IEnumerable<IAlternateTextureGetter>? textures) =>
        [.. (textures ?? []).Select(texture => $"{texture.Name}@{texture.Index}={texture.NewTexture.FormKey}")];

    private static void VerifyScripts(
        VerificationContext context,
        string label,
        Armor inventory,
        Armor rendered,
        Expectation expected,
        FormKey removalToken)
    {
        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check($"{label} inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            context.Check($"{label} deviceInventory link", context.ObjectProperty(inventoryScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{label} deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
            context.Check($"{label} zad_DeviousDevice link", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == expected.DeviousKeyword);
            context.Check($"{label} libs link", context.ObjectProperty(inventoryScript, "libs") == GameForms.DdLibsQuest);
            context.Check($"{label} deviceName", context.StringProperty(inventoryScript, "deviceName") == expected.Name);
            context.Check($"{label} deviceKey is the Soul Key", context.ObjectProperty(inventoryScript, "deviceKey") == FormIds.SoulKey);
            context.Check($"{label} NumberOfKeysNeeded", context.IntProperty(inventoryScript, "NumberOfKeysNeeded") == 1);
            context.Check($"{label} DestroyOnRemove", context.BoolProperty(inventoryScript, "DestroyOnRemove") == false);
            context.Check($"{label} no GooProtectionQuest, WardedMonitor or WardedLockoutKeywords on the inventory script",
                inventoryScript.Properties.All(property => property.Name is not ("GooProtectionQuest" or "WardedMonitor" or "WardedLockoutKeywords")));
        }

        var renderedScript = context.Script(rendered, expected.RenderScript);
        context.Check($"{label} rendered VMAD script {expected.RenderScript}", renderedScript is not null);
        if (renderedScript is not null)
        {
            context.Check($"{label} rendered deviceInventory link", context.ObjectProperty(renderedScript, "deviceInventory") == inventory.FormKey);
            context.Check($"{label} rendered UD_DeviceKeyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == expected.DeviousKeyword);
            context.Check($"{label} rendered RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == removalToken);
            context.Check($"{label} rendered zad_deviceKey is the Soul Key", context.ObjectProperty(renderedScript, "zad_deviceKey") == FormIds.SoulKey);
            context.Check($"{label} one Soul Lock", context.IntListProperty(renderedScript, "UD_LockList")?.SequenceEqual([SoulLock]) == true);
            context.Check($"{label} Soul Lock name", context.StringListProperty(renderedScript, "UD_LockNameList")?.SequenceEqual(["Soul Lock"]) == true);
            context.Check($"{label} ObeysWardedLockout", context.BoolProperty(renderedScript, "ObeysWardedLockout") == true);
            context.Check($"{label} rendered has no WardedMonitor, WardedLockoutKeywords or evolution properties",
                renderedScript.Properties.All(property => property.Name is not ("WardedMonitor" or "WardedLockoutKeywords" or "ObeysEvolutionLock" or "EvolutionQuest")));
        }
    }

    // The rendered ARMOs link DD Expansion's own ARMAs, except the hoods: those link our copies (GooBelt.esp) of DD's hood
    // ARMAs with Long Hair and Ears (slots 41 and 43) added and Circlet (42) removed, and never DD's own.
    private static void VerifyArmatures(VerificationContext context, string label, Armor rendered, Expectation expected, SkyrimMod source, SkyrimMod mod)
    {
        foreach (var armature in expected.Armatures)
        {
            context.Check($"{label} DD source armature {armature} exists", source.ArmorAddons.Any(addon => addon.FormKey == armature));
        }

        var isHood = expected.DeviousKeyword == GameForms.ZadDeviousHood;
        if (!isHood)
        {
            context.Check($"{label} rendered armature links are DD's, in order",
                rendered.Armature.Select(link => link.FormKey).SequenceEqual(expected.Armatures));
            return;
        }

        const BipedObjectFlag hoodSlots = (BipedObjectFlag)0x2802;
        context.Check($"{label} rendered slots are exactly Hair, Long Hair and Ears (no Circlet)", rendered.BodyTemplate?.FirstPersonFlags == hoodSlots);
        context.Check($"{label} links none of DD's hood armatures directly",
            rendered.Armature.All(link => link.FormKey.ModKey == GameForms.GooBelt));
        context.Check($"{label} links one copy per DD armature, in order", rendered.Armature.Count == expected.Armatures.Length);
        for (var index = 0; index < Math.Min(rendered.Armature.Count, expected.Armatures.Length); index++)
        {
            var copy = mod.ArmorAddons.SingleOrDefault(addon => addon.FormKey == rendered.Armature[index].FormKey);
            var original = source.ArmorAddons.SingleOrDefault(addon => addon.FormKey == expected.Armatures[index]);
            context.Check($"{label} armature {index} copy is in GooBelt.esp", copy is not null);
            if (copy is null || original is null)
            {
                continue;
            }

            // Every copy takes slots 31, 41 and 43 like the vanilla hood ARMAs (0x2802), whatever DD's original carried, and never Circlet.
            var copyFlags = (uint?)copy.BodyTemplate?.FirstPersonFlags;
            context.Check($"{label} armature {copy.EditorID} has Hair, Long Hair and Ears and no Circlet",
                copyFlags is { } flags && (flags & 0x2802u) == 0x2802u && (flags & 0x1000u) == 0);
            context.Check($"{label} armature {copy.EditorID} is DD's 0x{(uint?)original.BodyTemplate?.FirstPersonFlags:X} plus slots 41 and 43, minus Circlet",
                original.BodyTemplate is { } originalTemplate && (((uint)originalTemplate.FirstPersonFlags | 0x2800) & ~0x1000u) == copyFlags);
            context.Check($"{label} armature {copy.EditorID} model paths equal DD's",
                copy.WorldModel?.Male?.File.GivenPath == original.WorldModel?.Male?.File.GivenPath
                && copy.WorldModel?.Female?.File.GivenPath == original.WorldModel?.Female?.File.GivenPath
                && copy.FirstPersonModel?.Male?.File.GivenPath == original.FirstPersonModel?.Male?.File.GivenPath
                && copy.FirstPersonModel?.Female?.File.GivenPath == original.FirstPersonModel?.Female?.File.GivenPath);
            context.Check($"{label} armature {copy.EditorID} races equal DD's",
                copy.Race.FormKey == original.Race.FormKey
                && copy.AdditionalRaces.Select(race => race.FormKey).SequenceEqual(original.AdditionalRaces.Select(race => race.FormKey)));
        }
    }
}
