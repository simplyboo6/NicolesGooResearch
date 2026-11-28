using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Bondage mode: the large ball gags shared by the player and Nicole, the legacy Soul-Goo panel gag (kept only so worn copies in old saves
// can be removed), the monitor, and the arm restraints, the invisible binding and the shared gag-and-restraints menu. Slots, keywords and FormIDs are written out here independently of the builder; the world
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
        // twenty-nine devices (twenty-six pieces and three gags), and nowhere else.
        context.Check("KeyUnlockable is set (false) only on the legacy panel gag, the nine colored restraints, the binding, the spare suit, the three large ball gags and Nicole's pieces (rendered records)",
            mod.Armors.Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => context.BoolProperty(script, "KeyUnlockable") == false) == true)
                .Select(armor => armor.EditorID ?? "")
                .Order()
                .SequenceEqual(new[] { "GooBelt_SoulGooGag_Rendered" }.Concat(RestraintPrefixes.Select(prefix => $"{prefix}_Rendered"))
                    .Concat(SuitDevicesVerifier.SpareRenderedEditorIds).Concat(SuitDevicesVerifier.NicoleRenderedEditorIds).Append("GooBelt_NicoleRing_Rendered").Order()));
        context.Check("KeyUnlockable is declared on exactly those 45 records",
            mod.Armors.Count(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => script.Properties.Any(property => property.Name == "KeyUnlockable")) == true) == 45);
        context.Check("gag is in no recipe of ours",
            !mod.ConstructibleObjects.Any(recipe => recipe.CreatedObject.FormKeyNullable == GagInventoryId
                || recipe.Items?.Any(entry => entry.Item.Item.FormKey == GagInventoryId) == true));
        context.Check("gag is in no leveled list of ours",
            !mod.LeveledItems.Any(list => list.Entries?.Any(entry => entry.Data?.Reference.FormKey == GagInventoryId || entry.Data?.Reference.FormKey == GagRenderedId) == true));

        VerifyBondageGags(context);
        VerifyMonitor(context);
        VerifyCombatAbility(context);
        VerifyRestraints(context);
        VerifyColourLists(context);
        VerifyBondageFlags(context);
    }

    // The bondage-only equip flag is set on the legacy panel gag, the three large ball gags and the ten restraints' inventories and nowhere else; TiesArms on the Warded
    // arm cuffs alone.
    private static void VerifyBondageFlags(VerificationContext context)
    {
        var mod = context.Mod;
        string[] expected = ["GooBelt_SoulGooGag_Inventory", .. GagPrefixes.Select(prefix => $"{prefix}_Inventory"), .. RestraintPrefixes.Select(prefix => $"{prefix}_Inventory")];
        var flagged = mod.Armors
            .Where(armor => armor.VirtualMachineAdapter?.Scripts.Any(script => script.Properties.Any(property => property.Name == "RequiresBondageMode")) == true)
            .ToList();
        context.Check("RequiresBondageMode is set only on the legacy panel gag, the three large ball gags, the nine colored restraints and the binding inventories, all true",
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
        context.Check("the panel gag has no Red or White version (DD has no armature for them): the only Soul-Goo gag records are its pair and the six large ball gag records",
            mod.Armors.Where(armor => armor.EditorID?.Contains("SoulGoo", StringComparison.Ordinal) == true && armor.EditorID.Contains("Gag", StringComparison.Ordinal))
                .Select(armor => armor.EditorID ?? "").Order()
                .SequenceEqual(new[] { "GooBelt_SoulGooGag_Inventory", "GooBelt_SoulGooGag_Rendered" }
                    .Concat(GagPrefixes.SelectMany(prefix => new[] { $"{prefix}_Inventory", $"{prefix}_Rendered" })).Order()));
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
            context.Check("bondage special MESG is a message box with text and three buttons",
                menu.Flags.HasFlag(Message.Flag.MessageBox) && !string.IsNullOrWhiteSpace(menu.Description.String) && menu.MenuButtons.Count == 3);
            // Button order is the scripts' MenuBondageGag and MenuBondageArms constants (GooBelt_DeviceRenderScript); each shown by its own UD switch.
            (string Text, int Switch)[] buttons = [("Remove gag for an hour", 2), ("Release arm bindings for an hour", 1)];
            for (var index = 0; index < buttons.Length; index++)
            {
                var button = menu.MenuButtons.ElementAtOrDefault(index);
                var (text, switchNumber) = buttons[index];
                context.Check($"bondage special MESG button {index} is \"{text}\", conditioned only on UD's switch{switchNumber}",
                    button is not null && button.Text.String == text
                    && button.Conditions.Count == 1
                    && button.Conditions[0] is ConditionFloat condition
                    && condition.CompareOperator == CompareOperator.EqualTo
                    && condition.ComparisonValue == 1f
                    && condition.Flags == 0
                    && condition.Data is GetVMQuestVariableConditionData data
                    && data.RunOnType == Condition.RunOnType.Subject
                    && data.Quest.Link.FormKey == GameForms.UdCustomDeviceQuest
                    && data.VariableName == $"::currentDeviceMenu_switch{switchNumber}_var");
            }

            var back = menu.MenuButtons.ElementAtOrDefault(2);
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

    // The editor ID prefixes of the three large ball gags (Black, Red, White).
    private static readonly string[] GagPrefixes = [.. BondageGags.All.Select(gag => $"GooBelt_SoulGoo{gag.Colour}Gag")];

    internal static IEnumerable<string> GagRenderedEditorIds => GagPrefixes.Select(prefix => $"{prefix}_Rendered");

    private static readonly FormKey Lockable = new(GameForms.DeviousAssets, 0x003894);
    private static readonly FormKey DeviousGag = new(GameForms.DeviousAssets, 0x007EB8);
    private static readonly FormKey DialGagHard = new(GameForms.DeviousIntegration, 0x07C51F);
    private static readonly FormKey DeviousGagLarge = new(GameForms.DeviousIntegration, 0x0840F7);
    private static readonly FormKey LargeGagEnchantment = new(GameForms.DeviousIntegration, 0x02B078);

    // Color, inventory FormID (the rendered one is one above), DD's source inventory record and the ArmorAddons the rendered record links (the
    // Black gag also has the race variants). Literal, independent of the builder (probed in DD NG on 2026-11-25).
    private static readonly (string Colour, uint Id, uint Source, uint[] Armatures)[] Gags =
    [
        ("Black", 0xAD6, 0x047C07, [0x047C02, 0x200007, 0x20002F, 0x20010A, 0x2000D0]),
        ("Red", 0xAD8, 0x001D9A, [0x001D97]),
        ("White", 0xADA, 0x001DAC, [0x001D9E]),
    ];

    // Properties that belong to other devices' wiring: quests, Warded and evolution locks, the Warded menu, hides, ties and the Nicole-only seal.
    private static readonly string[] ForbiddenOnGag =
    [
        "GooProtectionQuest", "WardedMonitor", "WardedLockoutKeywords", "ObeysEvolutionLock", "EvolutionQuest", "ObeysPureGooLock",
        "PureGooQuest", "ObeysPureGooSuitLock", "HasWardedMenu", "WardedLockoutMsg", "TiesArms", "HideOnEquipKeyword", "BondageType", "NicoleOnly",
    ];

    // The three large ball gags the player's bondage mode and Nicole's share (docs/spec/devices/bondage-mode.md): the records, their keywords, scripts and
    // menu, the list, the legacy panel gag's isolation and the quest controller's links.
    private static void VerifyBondageGags(VerificationContext context)
    {
        var mod = context.Mod;
        var controller = mod.Quests.SingleOrDefault(quest => quest.EditorID == "GooProtection")
            ?.VirtualMachineAdapter?.Scripts.SingleOrDefault(script => script.Name == "GooBelt_QuestController");
        var sourcePath = Path.GetFullPath(GameForms.DeviousExpansionSource);
        var expansion = File.Exists(sourcePath) ? SkyrimMod.CreateFromBinary(sourcePath, SkyrimRelease.SkyrimSE) : null;
        var listMembers = new List<FormKey>();
        foreach (var (colour, id, sourceId, armatures) in Gags)
        {
            var prefix = $"GooBelt_SoulGoo{colour}Gag";
            var label = $"{colour} large ball gag";
            var inventory = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{prefix}_Inventory");
            var rendered = mod.Armors.SingleOrDefault(armor => armor.EditorID == $"{prefix}_Rendered");
            context.Check($"{label} records exist at {id:X6} and {id + 1:X6}",
                inventory?.FormKey == new FormKey(GameForms.GooBelt, id) && rendered?.FormKey == new FormKey(GameForms.GooBelt, id + 1));
            context.Check($"the quest controller links the {label} (Nicole{colour}Gag properties, {id:X6} and {id + 1:X6})",
                controller is not null
                && context.ObjectProperty(controller, $"Nicole{colour}GagInventory") == new FormKey(GameForms.GooBelt, id)
                && context.ObjectProperty(controller, $"Nicole{colour}GagRendered") == new FormKey(GameForms.GooBelt, id + 1));
            listMembers.Add(new FormKey(GameForms.GooBelt, id));
            listMembers.Add(new FormKey(GameForms.GooBelt, id + 1));
            if (inventory is null || rendered is null)
            {
                continue;
            }

            context.Check($"{label} inventory is named \"{colour} Soul-Goo Large Ball Gag\" and the rendered record is nameless",
                inventory.Name?.String == $"{colour} Soul-Goo Large Ball Gag" && string.IsNullOrEmpty(rendered.Name?.String));
            context.Check($"{label} inventory description names the {colour.ToLowerInvariant()} goo, the combat release and the hour",
                inventory.Description?.String == $"A large ball gag on a harness, shaped from soul-charged {colour.ToLowerInvariant()} goo. The goo draws it out when a fight breaks out and seals it back once the danger has passed, or an hour after the wearer asks it to let go.");
            context.Check($"{label} rendered keywords are the DD gag's (gag, dial-lock gag, large gag, lockable) plus quest item, UD and ours, and no panel, plug or other device keyword",
                (rendered.Keywords ?? []).Select(keyword => keyword.FormKey).ToHashSet().SetEquals(
                [
                    DeviousGag, DialGagHard, DeviousGagLarge, Lockable, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice,
                    GameForms.MagicDisallowEnchanting, GameForms.VendorNoSale, GameForms.SexLabNoStrip, FormIds.DeviceKeyword,
                ]));
            context.Check($"{label} inventory has the quest-item and inventory-device keywords and no worn-device keyword",
                context.HasKeyword(inventory, GameForms.ZadQuestItem) && context.HasKeyword(inventory, InventoryDeviceKeyword)
                && !context.HasKeyword(inventory, DeviousGag));
            context.Check($"{label} wears slot 44 (0x4000) on the rendered record only",
                rendered.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0x4000 && inventory.BodyTemplate?.FirstPersonFlags == 0);
            context.Check($"{label} rendered carries zad_enchGag (Integration 02B078)", rendered.ObjectEffect.FormKey == LargeGagEnchantment);
            context.Check($"{label} rendered links exactly DD's own ArmorAddons {string.Join(", ", armatures.Select(armature => armature.ToString("X6")))}",
                rendered.Armature.Select(link => link.FormKey).SequenceEqual(armatures.Select(armature => new FormKey(GameForms.DeviousExpansion, armature))));
            var source = expansion?.Armors.SingleOrDefault(armor => armor.FormKey == new FormKey(GameForms.DeviousExpansion, sourceId));
            context.Check($"DD source {label} inventory {sourceId:X6} exists", source is not null);
            foreach (var (part, armor) in new[] { ("inventory", inventory), ("rendered", rendered) })
            {
                context.Check($"{label} {part} world model path equals the DD source's and is DD's ball gag model",
                    source?.WorldModel?.Female?.Model?.File.GivenPath is { Length: > 0 } path
                    && armor.WorldModel?.Female?.Model?.File.GivenPath == path
                    && path == @"Devious\Expansion\GagEboniteHarnessBall_go.nif");
            }

            var script = context.Script(rendered, "GooBelt_BondageGagRenderScript");
            context.Check($"{label} rendered uses GooBelt_BondageGagRenderScript alone", script is not null && rendered.VirtualMachineAdapter?.Scripts.Count == 1);
            if (script is not null)
            {
                context.Check($"{label} UD_SpecialMenuInteraction and WH are GooBelt_BondageSpecialMsg",
                    context.ObjectProperty(script, "UD_SpecialMenuInteraction") == RestraintMenuId && context.ObjectProperty(script, "UD_SpecialMenuInteractionWH") == RestraintMenuId);
                context.Check($"{label} ObeysWardedLockout, KeyUnlockable false, the removal token and the gag keyword as UD_DeviceKeyword",
                    context.BoolProperty(script, "ObeysWardedLockout") == true && context.BoolProperty(script, "KeyUnlockable") == false
                    && context.ObjectProperty(script, "RemovalToken") == FormIds.RemovalToken
                    && context.ObjectProperty(script, "UD_DeviceKeyword") == DeviousGag);
                context.Check($"{label} is not Nicole-only and has a Locks section and no quest, Warded-menu, tie or bondage-type wiring",
                    script.Properties.All(property => !ForbiddenOnGag.Contains(property.Name))
                    && script.Properties.Any(property => property.Name == "UD_LockList"));
            }

            var inventoryScript = context.Script(inventory, "GooBelt_EquipScript");
            context.Check($"{label} inventory has the equip script: DestroyOnRemove and RequiresBondageMode true, linked to its rendered record and the gag keyword",
                inventoryScript is not null
                && context.BoolProperty(inventoryScript, "DestroyOnRemove") == true
                && context.BoolProperty(inventoryScript, "RequiresBondageMode") == true
                && context.ObjectProperty(inventoryScript, "deviceRendered") == rendered.FormKey
                && context.ObjectProperty(inventoryScript, "zad_DeviousDevice") == DeviousGag
                && inventoryScript.Properties.All(property => property.Name is not ("GooProtectionQuest" or "WardedMonitor" or "WardedLockoutKeywords" or "HideOnEquipKeyword")));
            context.Check($"{label} is in no recipe and no leveled list of ours",
                !mod.ConstructibleObjects.Any(recipe => recipe.CreatedObject.FormKeyNullable == inventory.FormKey
                    || recipe.Items?.Any(entry => entry.Item.Item.FormKey == inventory.FormKey) == true)
                && !mod.LeveledItems.Any(list => list.Entries?.Any(entry => entry.Data?.Reference.FormKey == inventory.FormKey || entry.Data?.Reference.FormKey == rendered.FormKey) == true));
        }

        var gagScriptPath = Path.Combine(VerifyPaths.RepoRoot(), "Scripts", "Source", "GooBelt_BondageGagRenderScript.psc");
        var gagScript = File.Exists(gagScriptPath) ? File.ReadAllText(gagScriptPath).Replace("\r\n", "\n") : string.Empty;
        context.Check("GooBelt_BondageGagRenderScript extends GooBelt_DeviceRenderScript, wakes the monitor, sets a non-player wearer's gag expression when it locks and on every UD update, and uses the shared bondage menu",
            gagScript.Contains("Scriptname GooBelt_BondageGagRenderScript extends GooBelt_DeviceRenderScript", StringComparison.Ordinal)
            && gagScript.Contains("Function InitPostPost()\n    parent.InitPostPost()\n    WakeMonitor()\n    ApplyGagExpression()", StringComparison.Ordinal)
            && gagScript.Contains("Function OnUpdatePost(Float timePassed)\n    parent.OnUpdatePost(timePassed)\n    ApplyGagExpression()", StringComparison.Ordinal)
            && gagScript.Contains("if UD_DeviceType == \"Gag\" && loc_wearer && loc_wearer != Game.GetPlayer()\n        libs.ApplyGagEffect(loc_wearer)", StringComparison.Ordinal)
            && gagScript.Contains("Bool Function OnUpdateHourPost()", StringComparison.Ordinal)
            && gagScript.Contains("SetBondageMenuSwitches()", StringComparison.Ordinal)
            && gagScript.Contains("HandleBondageMenuChoice(msgChoice)", StringComparison.Ordinal));

        var gagList = mod.FormLists.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_BondageGags");
        context.Check("GooBelt_BondageGags exists at 000AF0 and holds the six gag records (inventory then rendered; Black, Red, White)",
            gagList?.FormKey == FormIds.BondageGagsList && gagList.Items?.Select(item => item.FormKey).SequenceEqual(listMembers) == true);
        context.Check("the Soul-Goo panel gag keyword is only on the legacy panel gag (no large ball gag has a plug)",
            mod.Armors.Where(armor => context.HasKeyword(armor, PanelKeyword)).Select(armor => armor.EditorID ?? "")
                .SequenceEqual(["GooBelt_SoulGooGag_Rendered"]));

        // The legacy panel gag stays built only so the monitor can remove a worn copy from an old save.
        var legacy = new[] { GagInventoryId, GagRenderedId };
        context.Check("no form list names the legacy panel gag", mod.FormLists.All(list => list.Items?.All(item => !legacy.Contains(item.FormKey)) != false));
        context.Check("only the bondage monitor's GagRendered and GagInventory properties name the legacy panel gag among the quests",
            mod.Quests.SelectMany(quest => quest.VirtualMachineAdapter?.Scripts.Select(script => (quest.EditorID, script)) ?? [])
                .SelectMany(entry => entry.script.Properties
                    .OfType<ScriptObjectProperty>()
                    .Where(property => legacy.Contains(property.Object.FormKey))
                    .Select(property => $"{entry.EditorID}.{property.Name}"))
                .Order()
                .SequenceEqual(["GooBelt_BondageMonitor.GagInventory", "GooBelt_BondageMonitor.GagRendered"]));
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
            // The legacy panel gag, named only so the monitor can remove a worn copy from an old save.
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
