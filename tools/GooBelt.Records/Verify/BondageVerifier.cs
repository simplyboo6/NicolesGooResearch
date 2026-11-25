using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Bondage mode: the Soul-Goo panel gag and its monitor (batch A), and the arm restraints, the invisible binding and the
// restraints' menu (batch B). Slots, keywords and FormIDs are written out here independently of the builder; the world
// models are read from the DD source records they are copied from.
internal static class BondageVerifier
{
    private static readonly FormKey GagInventoryId = FormIds.SoulGooGagInventory;
    private static readonly FormKey GagRenderedId = FormIds.SoulGooGagRendered;
    private static readonly FormKey MonitorId = FormIds.BondageMonitor;
    private static readonly FormKey GagKeyword = GameForms.ZadDeviousGag;
    private static readonly FormKey PanelKeyword = GameForms.ZadDeviousGagPanel;
    private static readonly FormKey LockableKeyword = GameForms.ZadLockable;
    private static readonly FormKey GagArmature = GameForms.SoulGooGagArmature;
    private static readonly FormKey GagEnchantment = GameForms.SoulGooGagEnchantment;
    private static readonly FormKey PanelGagMenu = GameForms.UdPanelGagSpecialMsg;
    private static readonly FormKey GagSource = GameForms.SoulGooGagInventorySource;

    private static readonly FormKey HeavyBondageKeyword = GameForms.ZadDeviousHeavyBondage;
    private static readonly FormKey ArmbinderKeyword = GameForms.ZadDeviousArmbinder;
    private static readonly FormKey BoxbinderKeyword = GameForms.ZadDeviousBoxbinder;
    private static readonly FormKey ButterflyKeyword = GameForms.ZadDeviousButterfly;
    private static readonly FormKey HideHandsKeyword = GameForms.ZadHideHands;
    private static readonly FormKey HideArmsKeyword = GameForms.ZadHideArms;
    private static readonly FormKey NoHideKeyword = GameForms.ZadNoHide;
    private static readonly FormKey InventoryDeviceKeyword = GameForms.ZadInventoryDevice;
    private static readonly FormKey UdInvisibleHeavyBondageKeyword = GameForms.UdInvisibleHeavyBondage;
    private static readonly FormKey HeavyBondageEnchantment = GameForms.HeavyBondageEnchantment;
    private static readonly FormKey ButterflyEnchantment = GameForms.SoulGooButterflyEnchantment;
    private static readonly FormKey RestraintMenuId = FormIds.BondageSpecialMsg;
    private static readonly FormKey RedCatsuitsId = FormIds.SoulGooRedCatsuitsRenderedList;
    private static readonly FormKey WhiteCatsuitsId = FormIds.SoulGooWhiteCatsuitsRenderedList;
    private static readonly FormKey RestraintListId = FormIds.BondageRestraintsList;

    // One entry per arm restraint: editor ID prefix, inventory and rendered IDs, DD source inventory (null for the binding),
    // ARMA (null for the binding), enchantment, extra keywords beyond heavy bondage and armbinder, and the device type.
    private sealed record Restraint(
        string Prefix,
        FormKey InventoryId,
        FormKey RenderedId,
        FormKey? Source,
        FormKey? Armature,
        FormKey Enchantment,
        FormKey[] ExtraKeywords,
        string Type);

    private static readonly Restraint[] Restraints =
    [
        new("GooBelt_SoulGooArmbinder", FormIds.SoulGooArmbinderInventory, FormIds.SoulGooArmbinderRendered, GameForms.SoulGooArmbinderInventorySource, GameForms.SoulGooArmbinderArmature,
            HeavyBondageEnchantment, [HideHandsKeyword], "Armbinder"),
        new("GooBelt_SoulGooBoxbinder", FormIds.SoulGooBoxbinderInventory, FormIds.SoulGooBoxbinderRendered, GameForms.SoulGooBoxbinderInventorySource, GameForms.SoulGooBoxbinderArmature,
            HeavyBondageEnchantment, [BoxbinderKeyword, HideHandsKeyword], "Boxbinder"),
        new("GooBelt_SoulGooButterfly", FormIds.SoulGooButterflyInventory, FormIds.SoulGooButterflyRendered, GameForms.SoulGooButterflyInventorySource, GameForms.SoulGooButterflyArmature,
            ButterflyEnchantment, [ButterflyKeyword, HideArmsKeyword], "Butterfly binder"),
        new("GooBelt_SoulGooBinding", FormIds.SoulGooBindingInventory, FormIds.SoulGooBindingRendered, null, null,
            HeavyBondageEnchantment, [UdInvisibleHeavyBondageKeyword, NoHideKeyword], "Binding"),
        // The Red and White restraints: with DD's own red and white source and armature from the builder's BondageColours table.
        new("GooBelt_SoulGooRedArmbinder", FormIds.BondageColourInventory(ArmourColour.Red, BondageKind.Armbinder), FormIds.BondageColourRendered(ArmourColour.Red, BondageKind.Armbinder), BondageColours.SourceInventory(ArmourColour.Red, BondageKind.Armbinder), BondageColours.Armature(ArmourColour.Red, BondageKind.Armbinder),
            HeavyBondageEnchantment, [HideHandsKeyword], "Armbinder"),
        new("GooBelt_SoulGooRedBoxbinder", FormIds.BondageColourInventory(ArmourColour.Red, BondageKind.Boxbinder), FormIds.BondageColourRendered(ArmourColour.Red, BondageKind.Boxbinder), BondageColours.SourceInventory(ArmourColour.Red, BondageKind.Boxbinder), BondageColours.Armature(ArmourColour.Red, BondageKind.Boxbinder),
            HeavyBondageEnchantment, [BoxbinderKeyword, HideHandsKeyword], "Boxbinder"),
        new("GooBelt_SoulGooRedButterfly", FormIds.BondageColourInventory(ArmourColour.Red, BondageKind.Butterfly), FormIds.BondageColourRendered(ArmourColour.Red, BondageKind.Butterfly), BondageColours.SourceInventory(ArmourColour.Red, BondageKind.Butterfly), BondageColours.Armature(ArmourColour.Red, BondageKind.Butterfly),
            ButterflyEnchantment, [ButterflyKeyword, HideArmsKeyword], "Butterfly binder"),
        new("GooBelt_SoulGooWhiteArmbinder", FormIds.BondageColourInventory(ArmourColour.White, BondageKind.Armbinder), FormIds.BondageColourRendered(ArmourColour.White, BondageKind.Armbinder), BondageColours.SourceInventory(ArmourColour.White, BondageKind.Armbinder), BondageColours.Armature(ArmourColour.White, BondageKind.Armbinder),
            HeavyBondageEnchantment, [HideHandsKeyword], "Armbinder"),
        new("GooBelt_SoulGooWhiteBoxbinder", FormIds.BondageColourInventory(ArmourColour.White, BondageKind.Boxbinder), FormIds.BondageColourRendered(ArmourColour.White, BondageKind.Boxbinder), BondageColours.SourceInventory(ArmourColour.White, BondageKind.Boxbinder), BondageColours.Armature(ArmourColour.White, BondageKind.Boxbinder),
            HeavyBondageEnchantment, [BoxbinderKeyword, HideHandsKeyword], "Boxbinder"),
        new("GooBelt_SoulGooWhiteButterfly", FormIds.BondageColourInventory(ArmourColour.White, BondageKind.Butterfly), FormIds.BondageColourRendered(ArmourColour.White, BondageKind.Butterfly), BondageColours.SourceInventory(ArmourColour.White, BondageKind.Butterfly), BondageColours.Armature(ArmourColour.White, BondageKind.Butterfly),
            ButterflyEnchantment, [ButterflyKeyword, HideArmsKeyword], "Butterfly binder"),
    ];

    // The restraint records of all colors: the Black three, the Red and White three each, and the invisible binding.
    private static readonly string[] RestraintPrefixes = [.. Restraints.Select(restraint => restraint.Prefix)];

    public static void Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_SoulGooGag_Inventory");
        var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == "GooBelt_SoulGooGag_Rendered");
        context.Check("gag inventory exists at 0008AB", inventory?.FormKey == GagInventoryId);
        context.Check("gag rendered exists at 0008AC", rendered?.FormKey == GagRenderedId);
        context.Check("gag rendered does not carry zad_InventoryDevice", rendered is null || !context.HasKeyword(rendered, InventoryDeviceKeyword));
        if (inventory is not null && rendered is not null)
        {
            VerifyArmors(context, inventory, rendered);
        }

        // Key unlocking is disabled on the gag, the nine colored restraints and the binding, the four spare suit pieces and Nicole's
        // twenty-seven devices (twenty-four pieces and three gags), and nowhere else.
        context.Check("KeyUnlockable is set (false) only on the gag, the nine colored restraints, the binding, the spare suit and Nicole's devices (rendered records)",
            mod.Armors.Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "KeyUnlockable") == false) == true)
                .Select(armor => armor.EditorID ?? "")
                .Order()
                .SequenceEqual(new[] { "GooBelt_SoulGooGag_Rendered" }.Concat(RestraintPrefixes.Select(prefix => $"{prefix}_Rendered"))
                    .Concat(SuitDevicesVerifier.SpareRenderedEditorIds).Concat(SuitDevicesVerifier.NicoleRenderedEditorIds).Append("GooBelt_NicoleRing_Rendered").Order()));
        context.Check("KeyUnlockable is declared on exactly those 43 records",
            mod.Armors.Count(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => script.Properties.Any(property => property.Name == "KeyUnlockable")) == true) == 43);
        context.Check("gag is in no recipe of ours",
            !mod.ConstructibleObjects.Any(recipe => recipe.CreatedObject.FormKeyNullable == GagInventoryId
                || recipe.Items?.Any(entry => entry.Item.Item.FormKey == GagInventoryId) == true));
        context.Check("gag is in no leveled list of ours",
            !mod.LeveledItems.Any(list => list.Entries?.Any(entry => entry.Data?.Reference.FormKey == GagInventoryId || entry.Data?.Reference.FormKey == GagRenderedId) == true));

        VerifyMonitor(context);
        VerifyCombatAbility(context);
        VerifyRestraints(context);
        VerifyColourLists(context);
        VerifyBondageFlags(context);
    }

    // The bondage-only equip flag is set on the gag and the ten restraints' inventories and nowhere else; TiesArms on the Warded
    // arm cuffs alone.
    private static void VerifyBondageFlags(VerificationContext context)
    {
        var mod = context.Mod;
        string[] expected = ["GooBelt_SoulGooGag_Inventory", .. RestraintPrefixes.Select(prefix => $"{prefix}_Inventory")];
        var flagged = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => script.Properties.Any(property => property.Name == "RequiresBondageMode")) == true)
            .ToList();
        context.Check("RequiresBondageMode is set only on the gag, the nine colored restraints and the binding inventories, all true",
            flagged.Select(armor => armor.EditorID ?? "").Order().SequenceEqual(expected.Order())
            && flagged.All(armor => armor.VirtualMachineAdapter!.Scripts.All(script => context.BoolProperty(script, "RequiresBondageMode") != false)));

        var ties = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => script.Properties.Any(property => property.Name == "TiesArms")) == true)
            .ToList();
        context.Check("TiesArms is set (true) only on the Warded arm cuffs rendered record",
            ties.Count == 1
            && ties[0].EditorID == "GooBelt_WardedArmCuffs_Rendered"
            && context.BoolProperty(context.Script(ties[0], "GooBelt_CuffsRenderScript")!, "TiesArms") == true);
    }

    // The color of bondage mode comes from the worn catsuit: the Red and White lists hold the Heavy then Light catsuit of
    // that color (Black is the default, so it has no list), and the restraint list holds every arm restraint of every
    // color and the binding, inventory then rendered, Black then Red then White.
    private static void VerifyColourLists(VerificationContext context)
    {
        var mod = context.Mod;
        // Rendered catsuits of the armored sets: class (Heavy 0, Light 1), color (Black 0, Red 1, White 2), piece 0.
        FormKey Catsuit(ArmourClass armourClass, ArmourColour colour) => FormIds.ArmouredRendered(armourClass, colour, ArmourPiece.Catsuit);
        var catsuitLists = new (string EditorId, FormKey Id, FormKey[] Members)[]
        {
            ("GooBelt_SoulGooRedCatsuitsRendered", RedCatsuitsId, [Catsuit(ArmourClass.Heavy, ArmourColour.Red), Catsuit(ArmourClass.Light, ArmourColour.Red)]),
            ("GooBelt_SoulGooWhiteCatsuitsRendered", WhiteCatsuitsId, [Catsuit(ArmourClass.Heavy, ArmourColour.White), Catsuit(ArmourClass.Light, ArmourColour.White)]),
        };
        foreach (var (editorId, id, members) in catsuitLists)
        {
            var list = mod.FormLists.SingleOrDefault(candidate => candidate.EditorID == editorId);
            context.Check($"{editorId} exists at {id.ID:X6} and holds the Heavy then Light catsuit of its color",
                list?.FormKey == id && list.Items?.Select(item => item.FormKey).SequenceEqual(members) == true);
        }

        var restraints = new List<FormKey>();
        foreach (var colourPrefix in new[] { "", "Red", "White" })
        {
            foreach (var kind in new[] { "Armbinder", "Boxbinder", "Butterfly" })
            {
                var prefix = $"GooBelt_SoulGoo{colourPrefix}{kind}";
                restraints.Add(mod.Armors.Single(armor => armor.EditorID == $"{prefix}_Inventory").FormKey);
                restraints.Add(mod.Armors.Single(armor => armor.EditorID == $"{prefix}_Rendered").FormKey);
            }
        }

        restraints.Add(mod.Armors.Single(armor => armor.EditorID == "GooBelt_SoulGooBinding_Inventory").FormKey);
        restraints.Add(mod.Armors.Single(armor => armor.EditorID == "GooBelt_SoulGooBinding_Rendered").FormKey);
        var restraintList = mod.FormLists.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_BondageRestraints");
        context.Check("GooBelt_BondageRestraints exists at 000902 and holds the 20 arm restraint records (Black, Red, White, then the binding)",
            restraintList?.FormKey == RestraintListId && restraints.Count == 20
            && restraintList.Items?.Select(item => item.FormKey).SequenceEqual(restraints) == true);
        context.Check("the panel gag has no Red or White version (DD has no armature for them)",
            mod.Armors.Count(armor => armor.EditorID?.Contains("SoulGoo", StringComparison.Ordinal) == true && armor.EditorID.Contains("Gag", StringComparison.Ordinal)) == 2);
    }

    private static void VerifyRestraints(VerificationContext context)
    {
        var mod = context.Mod;
        var sourcePath = Path.GetFullPath(GameForms.DeviousExpansionSource);
        var expansion = File.Exists(sourcePath) ? SkyrimMod.CreateFromBinary(sourcePath, SkyrimRelease.SkyrimSE) : null;

        foreach (var restraint in Restraints)
        {
            var name = restraint.Prefix;
            var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{name}_Inventory");
            var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{name}_Rendered");
            context.Check($"{name} inventory exists at {restraint.InventoryId.ID:X6}", inventory?.FormKey == restraint.InventoryId);
            context.Check($"{name} rendered exists at {restraint.RenderedId.ID:X6}", rendered?.FormKey == restraint.RenderedId);
            if (inventory is null || rendered is null)
            {
                continue;
            }

            var nameless = restraint.Source is null;
            if (nameless)
            {
                context.Check($"{name} inventory and rendered are nameless",
                    string.IsNullOrEmpty(inventory.Name?.String) && string.IsNullOrEmpty(rendered.Name?.String));
                context.Check($"{name} has no ARMA and no world model",
                    rendered.Armature.Count == 0 && inventory.WorldModel is null && rendered.WorldModel is null);
            }
            else
            {
                context.Check($"{name} inventory has a name and the rendered record none",
                    !string.IsNullOrWhiteSpace(inventory.Name?.String) && string.IsNullOrEmpty(rendered.Name?.String));
                context.Check($"{name} rendered armature is exactly DD's {restraint.Armature!.Value.ID:X6}",
                    rendered.Armature.Select(link => link.FormKey).SequenceEqual([restraint.Armature.Value]));
                var source = expansion?.Armors.SingleOrDefault(armor => armor.FormKey == restraint.Source!.Value);
                context.Check($"DD source {restraint.Source!.Value} exists", source is not null);
                if (source is not null)
                {
                    foreach (var (label, armor) in new[] { ("inventory", inventory), ("rendered", rendered) })
                    {
                        context.Check($"{name} {label} world model path equals the DD source's",
                            source.WorldModel?.Female?.Model?.File.GivenPath is { Length: > 0 } path
                            && armor.WorldModel?.Female?.Model?.File.GivenPath == path);
                    }
                }
            }

            context.Check($"{name} rendered enchantment is {restraint.Enchantment.ID:X6}", rendered.ObjectEffect.FormKeyNullable == restraint.Enchantment);
            // Devious Interests re-locks a removed zad_InventoryDevice item alone, which orphans the rendered record.
            context.Check($"{name} rendered does not carry zad_InventoryDevice", !context.HasKeyword(rendered, InventoryDeviceKeyword));
            context.Check($"{name} rendered slot mask is 0x10000 (slot 46)", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x10000);
            FormKey[] keywords =
            [
                HeavyBondageKeyword, ArmbinderKeyword, LockableKeyword, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice, FormIds.DeviceKeyword,
                .. restraint.ExtraKeywords,
            ];
            context.Check($"{name} rendered keywords include heavy bondage, armbinder, lockable, quest item, UD device, ours and its own",
                keywords.All(keyword => context.HasKeyword(rendered, keyword)));
            if (nameless)
            {
                context.Check($"{name} rendered has UD's invisible armbinder keywords: heavy bondage, armbinder, UD invisible, no-hide",
                    new[] { HeavyBondageKeyword, ArmbinderKeyword, UdInvisibleHeavyBondageKeyword, NoHideKeyword }
                        .All(keyword => context.HasKeyword(rendered, keyword)));
            }

            var renderedScript = context.Script(rendered, "GooBelt_BondageRenderScript");
            context.Check($"{name} rendered VMAD script GooBelt_BondageRenderScript", renderedScript is not null);
            if (renderedScript is not null)
            {
                context.Check($"{name} UD_SpecialMenuInteraction is GooBelt_BondageSpecialMsg", context.ObjectProperty(renderedScript, "UD_SpecialMenuInteraction") == RestraintMenuId);
                context.Check($"{name} UD_SpecialMenuInteractionWH is GooBelt_BondageSpecialMsg", context.ObjectProperty(renderedScript, "UD_SpecialMenuInteractionWH") == RestraintMenuId);
                context.Check($"{name} ObeysWardedLockout", context.BoolProperty(renderedScript, "ObeysWardedLockout") == true);
                context.Check($"{name} KeyUnlockable is false", context.BoolProperty(renderedScript, "KeyUnlockable") == false);
                context.Check($"{name} RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == FormIds.RemovalToken);
                context.Check($"{name} UD_DeviceKeyword is the heavy bondage keyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == HeavyBondageKeyword);
                context.Check($"{name} BondageType is {restraint.Type}", context.StringProperty(renderedScript, "BondageType") == restraint.Type);
                context.Check($"{name} DisplayName is set only on the binding",
                    nameless ? context.StringProperty(renderedScript, "DisplayName") == "Soul-Goo Binding" : context.StringProperty(renderedScript, "DisplayName") is null);
            }

            var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
            context.Check($"{name} inventory VMAD script", inventoryScript is not null);
            if (inventoryScript is not null)
            {
                context.Check($"{name} inventory DestroyOnRemove is true", context.BoolProperty(inventoryScript, "DestroyOnRemove") == true);
                context.Check($"{name} inventory RequiresBondageMode is true", context.BoolProperty(inventoryScript, "RequiresBondageMode") == true);
                context.Check($"{name} inventory deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey);
                context.Check($"{name} inventory zad_DeviousDevice is the heavy bondage keyword", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == HeavyBondageKeyword);
            }

            context.Check($"{name} is in no recipe of ours",
                !mod.ConstructibleObjects.Any(recipe => recipe.CreatedObject.FormKeyNullable == inventory.FormKey
                    || recipe.Items?.Any(entry => entry.Item.Item.FormKey == inventory.FormKey) == true));
            context.Check($"{name} is in no leveled list of ours",
                !mod.LeveledItems.Any(list => list.Entries?.Any(entry => entry.Data?.Reference.FormKey == inventory.FormKey || entry.Data?.Reference.FormKey == rendered.FormKey) == true));
        }

        var menu = mod.Messages.SingleOrDefault(message => message.EditorID == "GooBelt_BondageSpecialMsg");
        context.Check("bondage special MESG exists at 0008B6", menu?.FormKey == RestraintMenuId);
        if (menu is not null)
        {
            context.Check("bondage special MESG is a message box with text and two buttons",
                menu.Flags.HasFlag(Message.Flag.MessageBox) && !string.IsNullOrWhiteSpace(menu.Description.String) && menu.MenuButtons.Count == 2);
            var release = menu.MenuButtons.ElementAtOrDefault(0);
            context.Check("bondage special MESG button 0 is the release, conditioned only on UD's switch1",
                release is not null && release.Text.String == "Release your arms for an hour"
                && release.Conditions.Count == 1
                && release.Conditions[0] is ConditionFloat condition
                && condition.CompareOperator == CompareOperator.EqualTo
                && condition.ComparisonValue == 1f
                && condition.Flags == 0
                && condition.Data is GetVMQuestVariableConditionData data
                && data.RunOnType == Condition.RunOnType.Subject
                && data.Quest.Link.FormKey == GameForms.UdCustomDeviceQuest
                && data.VariableName == "::currentDeviceMenu_switch1_var");
            var back = menu.MenuButtons.ElementAtOrDefault(1);
            context.Check("bondage special MESG last button is (Back) with no conditions",
                back is not null && back.Text.String == "(Back)" && back.Conditions.Count == 0);
        }
    }

    private static void VerifyArmors(VerificationContext context, Armor inventory, Armor rendered)
    {
        var sourcePath = Path.GetFullPath(GameForms.DeviousExpansionSource);
        var source = File.Exists(sourcePath)
            ? SkyrimMod.CreateFromBinary(sourcePath, SkyrimRelease.SkyrimSE).Armors.SingleOrDefault(armor => armor.FormKey == GagSource)
            : null;
        context.Check($"DD source gag inventory {GagSource} exists", source is not null);
        if (source is not null)
        {
            foreach (var (label, armor) in new[] { ("inventory", inventory), ("rendered", rendered) })
            {
                context.Check($"gag {label} world model path equals the DD source's",
                    source.WorldModel?.Female?.Model?.File.GivenPath is { Length: > 0 } path
                    && armor.WorldModel?.Female?.Model?.File.GivenPath == path);
            }
        }

        context.Check("gag rendered armature is exactly DD's 0116DE",
            rendered.Armature.Select(link => link.FormKey).SequenceEqual([GagArmature]));
        context.Check("gag rendered enchantment is DD's 00DFD3", rendered.ObjectEffect.FormKeyNullable == GagEnchantment);
        context.Check("gag rendered slot mask is 0x4000 (slot 44)", rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x4000);
        var renderedKeywords = new[]
        {
            GagKeyword, PanelKeyword, LockableKeyword, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice, FormIds.DeviceKeyword,
        };
        context.Check("gag rendered keywords include gag, panel gag, lockable, quest item, UD device and our device keyword",
            renderedKeywords.All(keyword => context.HasKeyword(rendered, keyword)));
        context.Check("gag inventory has our device keyword", context.HasKeyword(inventory, FormIds.DeviceKeyword));

        var renderedScript = context.Script(rendered, "GooBelt_SoulGooGagRenderScript");
        context.Check("gag rendered VMAD script GooBelt_SoulGooGagRenderScript", renderedScript is not null);
        if (renderedScript is not null)
        {
            context.Check("gag UD_SpecialMenuInteraction is UD's panel gag menu",
                context.ObjectProperty(renderedScript, "UD_SpecialMenuInteraction") == PanelGagMenu);
            context.Check("gag UD_SpecialMenuInteractionWH is UD's panel gag menu",
                context.ObjectProperty(renderedScript, "UD_SpecialMenuInteractionWH") == PanelGagMenu);
            context.Check("gag ObeysWardedLockout", context.BoolProperty(renderedScript, "ObeysWardedLockout") == true);
            context.Check("gag KeyUnlockable is false", context.BoolProperty(renderedScript, "KeyUnlockable") == false);
            context.Check("gag RemovalToken", context.ObjectProperty(renderedScript, "RemovalToken") == FormIds.RemovalToken);
            context.Check("gag UD_DeviceKeyword is the gag keyword", context.ObjectProperty(renderedScript, "UD_DeviceKeyword") == GagKeyword);
        }

        var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
        context.Check("gag inventory VMAD script", inventoryScript is not null);
        if (inventoryScript is not null)
        {
            context.Check("gag inventory DestroyOnRemove is true", context.BoolProperty(inventoryScript, "DestroyOnRemove") == true);
            context.Check("gag inventory RequiresBondageMode is true", context.BoolProperty(inventoryScript, "RequiresBondageMode") == true);
            context.Check("gag inventory deviceRendered link", context.ObjectProperty(inventoryScript, "deviceRendered") == GagRenderedId);
            context.Check("gag inventory zad_DeviousDevice is the gag keyword", context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == GagKeyword);
        }
    }

    // The hidden combat ability: a constant self effect whose only condition is IsInCombat == 1 on the subject, with the
    // script that reports combat to the monitor, and in no list, recipe or book.
    private static void VerifyCombatAbility(VerificationContext context)
    {
        var mod = context.Mod;
        var abilityId = FormIds.BondageCombatAbility;
        var effectId = FormIds.BondageCombatEffect;
        var effect = mod.MagicEffects.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_BondageCombatEffect");
        var spell = mod.Spells.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_BondageCombatAbility");
        context.Check("combat ability SPEL at 0008B7 and MGEF at 0008B8", spell?.FormKey == abilityId && effect?.FormKey == effectId);
        context.Check("combat effect is a Script archetype, constant, self, hidden from the UI",
            effect?.Archetype is MagicEffectArchetype { Type: MagicEffectArchetype.TypeEnum.Script }
            && effect.CastType == CastType.ConstantEffect
            && effect.TargetType == TargetType.Self
            && effect.Flags.HasFlag(MagicEffect.Flag.HideInUI));
        context.Check("combat effect has no description, no hit/enchant/casting visuals or shaders and no keywords",
            effect is not null && string.IsNullOrEmpty(effect.Description?.String) && effect.HitShader.IsNull && effect.HitEffectArt.IsNull
            && effect.CastingArt.IsNull && effect.HitVisuals.IsNull && effect.EnchantShader.IsNull && effect.EnchantArt.IsNull
            && effect.EnchantVisuals.IsNull && effect.CastingLight.IsNull && effect.Keywords is null or { Count: 0 });
        var effectScript = effect?.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_BondageCombatEffect");
        context.Check("combat effect has exactly the script GooBelt_BondageCombatEffect with no properties",
            effectScript is not null && effectScript.Properties.Count == 0 && effect?.VirtualMachineAdapter?.Scripts.Count == 1);
        context.Check("combat ability is a constant self Ability",
            spell?.Type == SpellType.Ability && spell.CastType == CastType.ConstantEffect && spell.TargetType == TargetType.Self);
        context.Check("combat ability has one effect, the combat effect, with exactly one condition: IsInCombat == 1 on the subject",
            spell?.Effects.Count == 1
            && spell.Effects[0].BaseEffect.FormKeyNullable == effectId
            && spell.Effects[0].Conditions.Count == 1
            && spell.Effects[0].Conditions[0] is ConditionFloat { CompareOperator: CompareOperator.EqualTo, ComparisonValue: 1f, Flags: 0 } condition
            && condition.Data is IsInCombatConditionData { RunOnType: Condition.RunOnType.Subject });
        context.Check("combat ability is in no leveled list, recipe or book",
            !mod.LeveledItems.Any(list => list.Entries?.Any(entry => entry.Data?.Reference.FormKey == abilityId) == true)
            && !mod.ConstructibleObjects.Any(recipe => recipe.CreatedObject.FormKeyNullable == abilityId)
            && !mod.Books.Any(book => book.Teaches is BookSpell { Spell.FormKey: var taught } && taught == abilityId));
    }

    private static void VerifyMonitor(VerificationContext context)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_BondageMonitor");
        context.Check("bondage monitor quest exists at 0008AD", quest?.FormKey == MonitorId);
        if (quest is null)
        {
            return;
        }

        context.Check("bondage monitor is start-game enabled, run once, hidden, priority 0",
            quest.Flags == (Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce)
            && quest.Type == Quest.TypeEnum.None
            && quest.Priority == 0);
        context.Check("bondage monitor has one Player alias forced to PlayerRef",
            quest.Aliases.Count == 1 && quest.NextAliasID == 1
            && quest.Aliases[0].ID == 0 && quest.Aliases[0].Name == "Player"
            && quest.Aliases[0].ForcedReference.FormKey == GameForms.PlayerRef);

        var script = quest.VirtualMachineAdapter?.Scripts.SingleOrDefault(candidate => candidate.Name == "GooBelt_BondageMonitorScript");
        context.Check("bondage monitor script exists", script is not null);
        if (script is not null)
        {
            context.Check("bondage monitor GagRendered link", context.ObjectProperty(script, "GagRendered") == GagRenderedId);
            context.Check("bondage monitor GagInventory link", context.ObjectProperty(script, "GagInventory") == GagInventoryId);
            context.Check("bondage monitor RedCatsuitList link", context.ObjectProperty(script, "RedCatsuitList") == RedCatsuitsId);
            context.Check("bondage monitor WhiteCatsuitList link", context.ObjectProperty(script, "WhiteCatsuitList") == WhiteCatsuitsId);
            context.Check("bondage monitor RestraintList link", context.ObjectProperty(script, "RestraintList") == RestraintListId);
            context.Check("bondage monitor sets exactly those properties", script.Properties.Count == 5);
        }

        var aliasScript = quest.VirtualMachineAdapter?.Aliases.SingleOrDefault(candidate => candidate.Property.Alias == 0);
        context.Check("bondage monitor Player alias script",
            aliasScript is not null
            && aliasScript.Property.Object.FormKey == quest.FormKey
            && aliasScript.Scripts.Count == 1
            && aliasScript.Scripts[0].Name == "GooBelt_BondagePlayerAlias"
            && quest.VirtualMachineAdapter?.Aliases.Count == 1);
    }
}
