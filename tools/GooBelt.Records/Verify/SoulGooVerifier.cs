using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Black Soul-Goo set records (docs/SPEC.md 5.3). Slots, keywords, names and FormIDs are written out here
// independently of the builder; the world model and ARMA paths are read from the DD source the builder
// copies from, because the set deliberately ships no art of its own.
internal static class SoulGooVerifier
{
    private const int SoulLock = 0x7FE400;

    private static readonly FormKey[] BaseRenderedKeywords =
    [
        GameForms.ArmorClothingKeyword,
        GameForms.VendorItemArmorKeyword,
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
        (FormKey Id, string EditorId, FormKey Source)[] Armatures,
        FormKey DeviousKeyword,
        BipedObjectFlag RenderedSlot,
        string RenderScript,
        FormKey[] RenderedKeywords);

    private static readonly Expectation[] Expectations =
    [
        new(
            "soul-goo belt", "GooBelt_SoulGooBelt", FormIds.SoulGooBeltInventory, FormIds.SoulGooBeltRendered,
            "Black Soul-Goo Chastity Belt",
            "Black goo charged with soul energy sets into a seamless belt, stopping any goo from entering under it and blocking plugs and piercings.",
            GameForms.SoulGooBeltInventorySource,
            [(FormIds.SoulGooBeltArmature, "GooBelt_SoulGooBeltAA", GameForms.SoulGooBeltArmatureSource)],
            GameForms.ZadDeviousBelt, (BipedObjectFlag)0x80000, "GooBelt_BeltRenderScript",
            [
                GameForms.ZadDeviousBelt, GameForms.ZadLockable, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice,
                GameForms.ZadPlugAnal, GameForms.ZadPlugVaginal, GameForms.ZadPiercingsVaginal,
            ]),
        new(
            "soul-goo catsuit", "GooBelt_SoulGooCatsuit", FormIds.SoulGooCatsuitInventory, FormIds.SoulGooCatsuitRendered,
            "Black Soul-Goo Catsuit",
            "A skin of soul-charged black goo that seals the wearer like a chastity belt and bra and keeps other restraints from closing on the body and arms.",
            GameForms.SoulGooCatsuitInventorySource,
            [(FormIds.SoulGooCatsuitArmature, "GooBelt_SoulGooCatsuitAA", GameForms.SoulGooCatsuitArmatureSource)],
            GameForms.ZadDeviousSuit, (BipedObjectFlag)0x114, "GooBelt_SoulGooRenderScript",
            [
                GameForms.ZadDeviousSuit, GameForms.ZadDeviousBelt, GameForms.ZadDeviousBra, GameForms.ZadPlugAnal,
                GameForms.ZadPlugVaginal, GameForms.ZadPiercingsVaginal, GameForms.ZadPiercingsNipple,
                GameForms.ZadDeviousCollar, GameForms.ZadDeviousArmCuffs, GameForms.ZadLockable, GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice,
            ]),
        new(
            "soul-goo gloves", "GooBelt_SoulGooGloves", FormIds.SoulGooGlovesInventory, FormIds.SoulGooGlovesRendered,
            "Black Soul-Goo Gloves",
            "Soul-charged black goo gloves that keep other gloves and mittens off the wearer's hands.",
            GameForms.SoulGooGlovesInventorySource,
            [(FormIds.SoulGooGlovesArmature, "GooBelt_SoulGooGlovesAA", GameForms.SoulGooGlovesArmatureSource)],
            GameForms.ZadDeviousGloves, (BipedObjectFlag)0x8, "GooBelt_SoulGooRenderScript",
            [GameForms.ZadDeviousGloves, GameForms.ZadLockable, GameForms.ZadQuestItem, GameForms.UdUnforgivingDevice]),
        new(
            "soul-goo boots", "GooBelt_SoulGooBoots", FormIds.SoulGooBootsInventory, FormIds.SoulGooBootsRendered,
            "Black Soul-Goo Ballet Boots",
            "Soul-charged black goo ballet boots that keep other boots, cuffs, hobbles and shackles off the wearer's legs.",
            GameForms.SoulGooBootsInventorySource,
            [(FormIds.SoulGooBootsArmature, "GooBelt_SoulGooBootsAA", GameForms.SoulGooBootsArmatureSource)],
            GameForms.ZadDeviousBoots, (BipedObjectFlag)0x80, "GooBelt_SoulGooRenderScript",
            [
                GameForms.ZadDeviousBoots, GameForms.ZadDeviousLegCuffs, GameForms.ZadLockable, GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice,
            ]),
        new(
            "soul-goo hood", "GooBelt_SoulGooHood", FormIds.SoulGooHoodInventory, FormIds.SoulGooHoodRendered,
            "Black Soul-Goo Hood",
            "A soul-charged black goo mask, open at the eyes and mouth, that keeps hoods, gags and blindfolds off.",
            GameForms.SoulGooHoodInventorySource,
            [
                (FormIds.SoulGooHoodArmature, "GooBelt_SoulGooHoodAA", GameForms.SoulGooHoodArmatureSource),
                (FormIds.SoulGooHoodArgonianArmature, "GooBelt_SoulGooHoodArgonianAA", GameForms.SoulGooHoodArgonianArmatureSource),
                (FormIds.SoulGooHoodKhajiitArmature, "GooBelt_SoulGooHoodKhajiitAA", GameForms.SoulGooHoodKhajiitArmatureSource),
                (FormIds.SoulGooHoodOrcArmature, "GooBelt_SoulGooHoodOrcAA", GameForms.SoulGooHoodOrcArmatureSource),
            ],
            GameForms.ZadDeviousHood, (BipedObjectFlag)0x1002, "GooBelt_SoulGooRenderScript",
            [
                GameForms.ZadDeviousHood, GameForms.ZadPermitOral, GameForms.ZadLockable, GameForms.ZadQuestItem,
                GameForms.UdUnforgivingDevice,
            ]),
    ];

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
                inventory.Name?.String == expected.Name && inventory.Description?.String == expected.Description);
            context.Check($"{label} rendered has no name or description", rendered.Name is null && rendered.Description is null);
            context.Check($"{label} inventory value and weight", inventory.Value == 250 && inventory.Weight == 1.5f);
            context.Check($"{label} rendered value and weight", rendered.Value == 275 && rendered.Weight == 5f);
            context.Check($"{label} inventory body slot", inventory.BodyTemplate?.FirstPersonFlags == (BipedObjectFlag)0);
            context.Check($"{label} rendered body slot", rendered.BodyTemplate?.FirstPersonFlags == expected.RenderedSlot);

            VerifyKeywords(context, label, inventory, rendered, expected, removalToken, deviceKeyword);
            if (expected.Label == "soul-goo catsuit")
            {
                context.Check($"{label} rendered lacks harness and corset keywords",
                    rendered.Keywords?.All(keyword => keyword.FormKey != GameForms.ZadDeviousHarness && keyword.FormKey != GameForms.ZadDeviousCorset) == true);
            }

            VerifyWorldModel(context, $"{label} inventory", inventory, sourceInventory);
            VerifyWorldModel(context, $"{label} rendered", rendered, sourceInventory);
            VerifyScripts(context, label, inventory, rendered, expected, removalToken);
            VerifyArmatures(context, label, rendered, expected, source);
        }

        VerifyMonitor(context);
        context.Check("no Soul-Goo recipes", !mod.ConstructibleObjects.Any(recipe => recipe.EditorID?.Contains("SoulGoo", StringComparison.Ordinal) == true));
    }

    private static void VerifyMonitor(VerificationContext context)
    {
        var quest = context.Mod.Quests.SingleOrDefault(candidate => candidate.EditorID == "GooBelt_SoulGooMonitor");
        context.Check("Soul-Goo monitor quest exists at 0008A8", quest?.FormKey == new FormKey(GameForms.GooBelt, 0x0008A8));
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
                ("GooBeltDeviceKeyword", new FormKey(GameForms.GooBelt, 0x000801)),
                ("WardedBeltRendered", new FormKey(GameForms.GooBelt, 0x000806)),
                ("WardedBraRendered", new FormKey(GameForms.GooBelt, 0x000808)),
                ("EvolvingBeltRendered", new FormKey(GameForms.GooBelt, 0x00087D)),
                ("SoulGooCatsuitRendered", new FormKey(GameForms.GooBelt, 0x0008A1)),
                ("SoulGooGlovesRendered", new FormKey(GameForms.GooBelt, 0x0008A3)),
                ("SoulGooBootsRendered", new FormKey(GameForms.GooBelt, 0x0008A5)),
                ("SoulGooHoodRendered", new FormKey(GameForms.GooBelt, 0x0008A7)),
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
        var inventoryKeywords = ContentVerifier.InventoryKeywords(removalToken, deviceKeyword);
        context.Check($"{label} inventory keyword set",
            inventory.Keywords is not null
            && inventory.Keywords.Count == inventoryKeywords.Length
            && inventory.Keywords.Select(keyword => keyword.FormKey).ToHashSet().SetEquals(inventoryKeywords));
        var renderedKeywords = BaseRenderedKeywords.Concat(expected.RenderedKeywords).Append(deviceKeyword).ToArray();
        context.Check($"{label} rendered keyword set",
            rendered.Keywords is not null
            && rendered.Keywords.Count == renderedKeywords.Length
            && rendered.Keywords.Select(keyword => keyword.FormKey).ToHashSet().SetEquals(renderedKeywords));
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

    private static void VerifyArmatures(VerificationContext context, string label, Armor rendered, Expectation expected, SkyrimMod source)
    {
        var mod = context.Mod;
        context.Check($"{label} rendered armature links (count and order)",
            rendered.Armature.Select(link => link.FormKey).SequenceEqual(expected.Armatures.Select(armature => armature.Id)));
        foreach (var (id, editorId, sourceId) in expected.Armatures)
        {
            var armature = mod.ArmorAddons.SingleOrDefault(addon => addon.EditorID == editorId);
            var sourceArmature = source.ArmorAddons.SingleOrDefault(addon => addon.FormKey == sourceId);
            context.Check($"{label} armature {editorId} exists at {id.ID:X6}", armature?.FormKey == id);
            context.Check($"{label} DD source armature {sourceId} exists", sourceArmature is not null);
            if (armature is null || sourceArmature is null)
            {
                continue;
            }

            var sourceFemale = sourceArmature.WorldModel?.Female;
            context.Check($"{label} {editorId} female model path equals the DD source's",
                sourceFemale?.File.GivenPath is { Length: > 0 } && armature.WorldModel?.Female?.File.GivenPath == sourceFemale.File.GivenPath);
            context.Check($"{label} {editorId} female alternate textures equal the DD source's (name, index, texture set)",
                AlternateTextures(armature.WorldModel?.Female?.AlternateTextures).SequenceEqual(AlternateTextures(sourceFemale?.AlternateTextures)));
            context.Check($"{label} {editorId} footstep sound equals the DD source's",
                armature.FootstepSound.FormKey == sourceArmature.FootstepSound.FormKey);
            if (editorId == "GooBelt_SoulGooBootsAA")
            {
                context.Check($"{label} {editorId} footstep sound is DD's zadx_HeelFootstepSet 013222",
                    armature.FootstepSound.FormKey == new FormKey(GameForms.DeviousExpansion, 0x013222));
            }

            context.Check($"{label} {editorId} has no male world or first-person model",
                armature.WorldModel?.Male is null && armature.FirstPersonModel?.Male is null);
            context.Check($"{label} {editorId} races equal the DD source's",
                armature.Race.FormKey == sourceArmature.Race.FormKey
                && armature.AdditionalRaces.Select(race => race.FormKey).SequenceEqual(sourceArmature.AdditionalRaces.Select(race => race.FormKey)));
            context.Check($"{label} {editorId} slots equal the DD source's",
                armature.BodyTemplate?.FirstPersonFlags == sourceArmature.BodyTemplate?.FirstPersonFlags);
        }
    }
}
