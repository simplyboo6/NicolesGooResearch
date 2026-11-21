using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

// Nicole's own devices (docs/spec/quests/the-pure-goo-suit.md "Nicole's worn pieces (0.3.118)"): per outfit piece an inventory and a
// rendered armor that look, block and carry the keywords of the player-facing device, but are never given to the player and
// refuse every removal that is not ours. UD lists every device registered on an actor, so she must not wear the real ones.
internal static class NicoleDevices
{
    internal sealed record Piece(NicolePiece Id, DeviceSpec Source, DeviceKind Kind);

    internal static readonly Piece[] Pieces =
    [
        new(NicolePiece.GooSteelBelt, DeviceCatalog.GooSteelBelt, DeviceCatalog.Belt),
        new(NicolePiece.WardedBelt, DeviceCatalog.WardedBelt, DeviceCatalog.Belt),
        new(NicolePiece.WardedBra, DeviceCatalog.WardedBra, DeviceCatalog.Bra),
        new(NicolePiece.WardedCollar, DeviceCatalog.WardedCollar, DeviceCatalog.Collar),
        new(NicolePiece.WardedArmCuffs, DeviceCatalog.WardedArmCuffs, DeviceCatalog.ArmCuffs),
        new(NicolePiece.WardedLegCuffs, DeviceCatalog.WardedLegCuffs, DeviceCatalog.LegCuffs),
        new(NicolePiece.BlackCatsuit, DeviceCatalog.SoulGooCatsuit, DeviceCatalog.SoulGooCatsuitKind),
        new(NicolePiece.BlackGloves, DeviceCatalog.SoulGooGloves, DeviceCatalog.SoulGooGlovesKind),
        new(NicolePiece.BlackBoots, DeviceCatalog.SoulGooBoots, DeviceCatalog.SoulGooBootsKind),
        new(NicolePiece.BlackHood, DeviceCatalog.SoulGooHood, DeviceCatalog.SoulGooHoodKind),
        new(NicolePiece.RedCatsuit, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Catsuit), DeviceCatalog.SoulGooCatsuitKind),
        new(NicolePiece.RedGloves, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Gloves), DeviceCatalog.SoulGooGlovesKind),
        new(NicolePiece.RedBoots, ArmouredSoulGoo.Spec(ArmourClass.Light, ArmourColour.Red, ArmourPiece.Boots), DeviceCatalog.SoulGooBootsKind),
    ];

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
            TextureSetKey: source.TextureSetKey,
            HasGooProtectionQuest: false,
            IsWarded: false,
            ObeysWardedLockout: false,
            ObeysEvolutionLock: false,
            EvolutionQuest: null,
            ObeysPureGooLock: false,
            PureGooQuest: null,
            ObeysPureGooSuitLock: false,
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
    public static void BuildNicoleDevices(SkyrimMod mod, KeywordSet keywords, Key soulKey)
    {
        foreach (var piece in NicoleDevices.Pieces)
        {
            var spec = NicoleDevices.Spec(piece);
            var sourceInventory = mod.Armors.Single(armor => armor.FormKey == piece.Source.InventoryKey);
            var sourceRendered = mod.Armors.Single(armor => armor.FormKey == piece.Source.RenderedKey);
            var device = BuildDevice(mod, spec, piece.Kind, keywords, soulKey, null);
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
