using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's own devices (docs/spec/quests/the-pure-goo-suit.md "Nicole's worn pieces"): per outfit piece an inventory and a
// rendered armor that look, block and carry the keywords of the player-facing device, but are never given to the player and
// refuse every removal that is not ours. UD lists every device registered on an actor, so she must not wear the real ones.
internal static class NicoleDevices
{
    internal sealed record Piece(NicolePiece Id, DeviceSpec Source);

    internal static readonly Piece[] Pieces =
    [
        new(NicolePiece.GooSteelBelt, DeviceCatalog.GooSteelBelt),
        new(NicolePiece.WardedBelt, DeviceCatalog.WardedBelt),
        new(NicolePiece.WardedBra, DeviceCatalog.WardedBra),
        new(NicolePiece.WardedCollar, DeviceCatalog.WardedCollar),
        new(NicolePiece.WardedArmCuffs, DeviceCatalog.WardedArmCuffs),
        new(NicolePiece.WardedLegCuffs, DeviceCatalog.WardedLegCuffs),
        new(NicolePiece.BlackCatsuit, DeviceCatalog.SoulGooCatsuit),
        new(NicolePiece.BlackGloves, DeviceCatalog.SoulGooGloves),
        new(NicolePiece.BlackBoots, DeviceCatalog.SoulGooBoots),
        new(NicolePiece.BlackHood, DeviceCatalog.SoulGooHood),
        new(NicolePiece.RedCatsuit, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Catsuit)),
        new(NicolePiece.RedGloves, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Gloves)),
        new(NicolePiece.RedBoots, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Boots)),
        new(NicolePiece.SoulGooBelt, DeviceCatalog.SoulGooBelt),
        new(NicolePiece.GooSteelBra, DeviceCatalog.GooSteelBra),
        // The Light armored Soul-Goo pieces of the chosen set (Red catsuit, gloves and boots are the three above); she wears the color she is set to.
        new(NicolePiece.LightBlackCatsuit, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Black, ArmourPiece.Catsuit)),
        new(NicolePiece.LightBlackGloves, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Black, ArmourPiece.Gloves)),
        new(NicolePiece.LightBlackBoots, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Black, ArmourPiece.Boots)),
        new(NicolePiece.LightBlackHood, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Black, ArmourPiece.Hood)),
        new(NicolePiece.LightWhiteCatsuit, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.White, ArmourPiece.Catsuit)),
        new(NicolePiece.LightWhiteGloves, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.White, ArmourPiece.Gloves)),
        new(NicolePiece.LightWhiteBoots, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.White, ArmourPiece.Boots)),
        new(NicolePiece.LightWhiteHood, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.White, ArmourPiece.Hood)),
        new(NicolePiece.LightRedHood, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Hood)),
        // Her Soul-Goo belt in the Red and White of her Color (SoulGooBelt above is the Black one).
        new(NicolePiece.SoulGooBeltRed, DeviceCatalog.SoulGooBeltRed),
        new(NicolePiece.SoulGooBeltWhite, DeviceCatalog.SoulGooBeltWhite),
    ];

    /// <summary>One of her large ball gags: its piece, color, the DD inventory record the world model is copied from and the ArmorAddons the rendered record links.</summary>
    internal sealed record GagPiece(NicolePiece Id, ArmourColour Colour, FormKey Source, FormKey[] Armatures);

    // Bondage mode (nicoles-ring.md "Bondage"). No player-facing counterpart: they come straight from DD Expansion's large ball gags.
    internal static readonly GagPiece[] GagPieces =
    [
        new(NicolePiece.BlackGag, ArmourColour.Black, GameForms.NicoleGagBlackInventorySource, GameForms.NicoleGagBlackArmatures),
        new(NicolePiece.RedGag, ArmourColour.Red, GameForms.NicoleGagRedInventorySource, [GameForms.NicoleGagRedArmature]),
        new(NicolePiece.WhiteGag, ArmourColour.White, GameForms.NicoleGagWhiteInventorySource, [GameForms.NicoleGagWhiteArmature]),
    ];

    // Her gag in the same Nicole-only mold as Spec: sealed against every actor, no Locks section, no quest, Warded or lockout wiring. The
    // enchantment is DD's zad_enchGag of the source; there is no panel Special menu and no plug.
    internal static DeviceSpec GagSpec(GagPiece piece)
    {
        var colour = piece.Colour.ToString();
        return new DeviceSpec(
            EditorIdPrefix: $"GooBelt_Nicole{piece.Id}",
            Name: $"Nicole's {colour} Large Ball Gag",
            Description: $"A large ball gag on a harness, shaped from soul-charged {colour.ToLowerInvariant()} goo. It is Nicole's own.",
            InventoryKey: FormIds.NicoleInventory(piece.Id),
            RenderedKey: FormIds.NicoleRendered(piece.Id),
            Kind: DeviceCatalog.NicoleGagKind,
            TextureSetKey: null,
            HasGooProtectionQuest: false,
            IsWarded: false,
            ObeysWardedLockout: false,
            QuestSeals: null,
            NoLocks: true,
            NicoleOnly: true,
            DestroyOnRemove: false,
            KeyUnlockable: false,
            SpecialMenu: null,
            Enchantment: GameForms.GagEnchantment,
            EnchantSlotKeyword: null,
            HideOnEquipKeyword: null,
            Armour: null,
            RequiresBondageMode: false,
            BondageType: null,
            Nameless: false,
            TiesArms: false);
    }

    // The device spec of Nicole's copy: the source's look and name with "Nicole's " in front, and none of its quest, Warded or
    // lockout wiring. Armor stats stay (her Red outfit is armored) but the enchanting keywords and the Devious Interests
    // keyword hiding are the player's affair. Built from a whitelist (description, texture set, armor stats) with every other
    // field set explicitly, so a field added to DeviceSpec later takes its default here instead of leaking from the source.
    internal static DeviceSpec Spec(Piece piece)
    {
        var source = piece.Source;
        var suffix = piece.Id.ToString();
        return new DeviceSpec(
            EditorIdPrefix: $"GooBelt_Nicole{suffix}",
            Name: $"Nicole's {source.Name}",
            Description: source.Description,
            InventoryKey: FormIds.NicoleInventory(piece.Id),
            RenderedKey: FormIds.NicoleRendered(piece.Id),
            Kind: source.Kind,
            TextureSetKey: source.TextureSetKey,
            HasGooProtectionQuest: false,
            IsWarded: false,
            ObeysWardedLockout: false,
            QuestSeals: null,
            NoLocks: true,
            NicoleOnly: true,
            DestroyOnRemove: false,
            KeyUnlockable: false,
            SpecialMenu: null,
            Enchantment: null,
            EnchantSlotKeyword: null,
            HideOnEquipKeyword: null,
            Armour: source.Armour,
            RequiresBondageMode: false,
            BondageType: null,
            Nameless: false,
            TiesArms: false);
    }
}

internal static partial class Items
{
    // Must run after every player-facing device is built: each of Nicole's pairs copies the armatures and world models of its
    // source records in the plugin.
    public static void BuildNicoleDevices(SkyrimMod mod)
    {
        foreach (var piece in NicoleDevices.Pieces)
        {
            var spec = NicoleDevices.Spec(piece);
            var sourceInventory = mod.Armors.Single(armor => armor.FormKey == piece.Source.InventoryKey);
            var sourceRendered = mod.Armors.Single(armor => armor.FormKey == piece.Source.RenderedKey);
            var device = BuildDevice(mod, spec, null);
            foreach (var armature in sourceRendered.Armature)
            {
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature.FormKey));
            }

            // Nicole never wears normal armor over her devices except her robes in the Warded stage, and the user accepts them
            // showing there, so none of her renders may be hidden by DD NG's hider. The catsuit kinds already carry NoHide.
            if (device.Rendered.Keywords is { } renderedKeywords && !renderedKeywords.Any(keyword => keyword.FormKey == GameForms.ZadNoHide))
            {
                renderedKeywords.Add(new FormLink<IKeywordGetter>(GameForms.ZadNoHide));
            }

            device.Inventory.WorldModel = CopyWorldModel(sourceInventory);
            device.Rendered.WorldModel = CopyWorldModel(sourceRendered);
        }
    }
}

internal static partial class Items
{
    // Her three large ball gags. Independent of the player-facing devices: the ArmorAddons are DD Expansion's own, linked directly like the
    // panel gag's, and every render carries NoHide like her other pieces.
    public static void BuildNicoleGags(SkyrimMod mod, SourceMods sources)
    {
        foreach (var piece in NicoleDevices.GagPieces)
        {
            var device = BuildDevice(mod, NicoleDevices.GagSpec(piece), sources.ExpansionArmor(piece.Source));
            foreach (var armature in piece.Armatures)
            {
                device.Rendered.Armature.Add(new FormLink<IArmorAddonGetter>(armature));
            }

            device.Rendered.Keywords?.Add(new FormLink<IKeywordGetter>(GameForms.ZadNoHide));
        }
    }
}
