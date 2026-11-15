using System.Text;
using Mutagen.Bethesda.Plugins;

namespace GooBelt.Records;

/// <summary>
/// The FormIDs Papyrus looks up at runtime, rendered as Scripts/Source/GooBelt_FormIds.psc so the scripts never
/// hard-code a number the generator owns. Regenerate with <c>--write-papyrus-ids</c>; PapyrusFormIdsVerifier fails
/// when the committed file differs from <see cref="Render"/>.
/// </summary>
internal static class PapyrusFormIds
{
    internal const string RelativePath = "Scripts/Source/GooBelt_FormIds.psc";

    internal sealed record Entry(string Name, FormKey Key, string Comment);

    // Papyrus function name per plugin file the entries refer to, in emission order.
    internal static readonly (string Name, ModKey Plugin)[] Plugins =
    [
        ("GooBeltPlugin", GameForms.GooBelt),
        ("DeviousIntegrationPlugin", GameForms.DeviousIntegration),
        ("UnforgivingDevicesPlugin", GameForms.UnforgivingDevices),
        ("SkyrimPlugin", GameForms.Skyrim),
    ];

    // The explicit export list: add an entry here and regenerate to expose another ID to Papyrus.
    internal static readonly Entry[] Entries =
    [
        new("DdLibsId", GameForms.DdLibsQuest, "Devious Devices' zadLibs quest."),
        new("UdMainId", GameForms.UdCustomDeviceQuest, "Unforgiving Devices' UDCustomDeviceMain quest."),
        new("WardedMonitorId", FormIds.WardedMonitor, "The Warded monitor quest."),
        new("BondageMonitorId", FormIds.BondageMonitor, "The bondage monitor quest."),
        new("BondageCombatAbilityId", FormIds.BondageCombatAbility, "The hidden combat ability of the bondage monitor."),
        new("SoulGooMonitorId", FormIds.SoulGooMonitor, "The Soul-Goo monitor quest."),
        new("DeviceKeywordId", FormIds.DeviceKeyword, "On every rendered and inventory record of ours."),
        new("ArmorCuirassId", GameForms.ArmorCuirass, "Skyrim.esm ArmorCuirass keyword."),
        new("WardedArmCuffsRenderedId", FormIds.WardedArmCuffsRendered, "The Warded arm cuffs' rendered record."),
        new("WardedBeltRenderedId", FormIds.WardedBeltRendered, "The Warded belt's rendered record."),
        new("WardedBraRenderedId", FormIds.WardedBraRendered, "The Warded bra's rendered record."),
        new("EvolvingBeltRenderedId", FormIds.EvolvingBeltRendered, "The evolving belt's rendered record."),
        new("GooSteelBeltRenderedId", FormIds.GooResistantRendered, "The Goo-Steel belt's rendered record."),
        new("GooSteelBraRenderedId", FormIds.GooSteelBraRendered, "The Goo-Steel bra's rendered record."),
        new("SoulGooBeltRenderedId", FormIds.SoulGooBeltRendered, "The Soul-Goo belt's rendered record."),
        new("BondageCatsuitRedListId", FormIds.SoulGooRedCatsuitsRenderedList, "The Red Soul-Goo catsuits, rendered."),
        new("BondageCatsuitWhiteListId", FormIds.SoulGooWhiteCatsuitsRenderedList, "The White Soul-Goo catsuits, rendered."),
        new("BondageRestraintListId", FormIds.BondageRestraintsList, "Every arm restraint of every colour, with the binding."),
        new("SoulGooArmouredCatsuitListId", FormIds.SoulGooArmouredCatsuitsList, "The six armoured catsuit inventory records."),
        new("SoulGooCatsuitListId", FormIds.SoulGooCatsuitsRenderedList, "Every rendered Soul-Goo catsuit."),
        new("SoulGooGlovesListId", FormIds.SoulGooGlovesRenderedList, "Every rendered Soul-Goo glove pair."),
        new("SoulGooBootsListId", FormIds.SoulGooBootsRenderedList, "Every rendered Soul-Goo boot pair."),
        new("SoulGooHoodListId", FormIds.SoulGooHoodsRenderedList, "Every rendered Soul-Goo hood."),
    ];

    // Kind order of BondageRestraint's aiKind: the BondageKind values, then the invisible binding.
    private static readonly (string Label, FormKey Inventory, FormKey Rendered)[] BlackRestraints =
    [
        ("armbinder", FormIds.SoulGooArmbinderInventory, FormIds.SoulGooArmbinderRendered),
        ("boxbinder", FormIds.SoulGooBoxbinderInventory, FormIds.SoulGooBoxbinderRendered),
        ("butterfly", FormIds.SoulGooButterflyInventory, FormIds.SoulGooButterflyRendered),
    ];

    /// <summary>Every (kind, colour, rendered) of BondageRestraint with the FormKey the builder creates for it.</summary>
    internal static IEnumerable<(int Kind, int Colour, bool Rendered, FormKey Key)> RestraintTable()
    {
        var kinds = Enum.GetValues<BondageKind>();
        foreach (var rendered in new[] { false, true })
        {
            foreach (var kind in kinds)
            {
                foreach (var colour in Enum.GetValues<ArmourColour>())
                {
                    var key = colour == ArmourColour.Black
                        ? (rendered ? BlackRestraints[(int)kind].Rendered : BlackRestraints[(int)kind].Inventory)
                        : (rendered ? FormIds.BondageColourRendered(colour, kind) : FormIds.BondageColourInventory(colour, kind));
                    yield return ((int)kind, (int)colour, rendered, key);
                }
            }

            // The binding has no colour: the colour argument is ignored.
            yield return (kinds.Length, -1, rendered, rendered ? FormIds.SoulGooBindingRendered : FormIds.SoulGooBindingInventory);
        }
    }

    internal static IEnumerable<FormKey> AllKeys() =>
        Entries.Select(entry => entry.Key).Concat(RestraintTable().Select(row => row.Key));

    private static string Hex(FormKey key) => $"0x{key.ID & 0xFFFFFF:X}";

    internal static string Render()
    {
        var text = new StringBuilder();
        void Line(string line) => text.Append(line).Append('\n');

        Line("; GENERATED by tools/GooBelt.Records (--write-papyrus-ids) from Papyrus/PapyrusFormIds.cs. Do not edit.");
        Line("Scriptname GooBelt_FormIds Hidden");
        Line("");
        foreach (var (name, plugin) in Plugins)
        {
            Line($"String Function {name}() Global");
            Line($"    return \"{plugin.FileName}\"");
            Line("EndFunction");
            Line("");
        }

        foreach (var entry in Entries)
        {
            Line($"; {entry.Comment} [{entry.Key.ModKey.FileName}]");
            Line($"Int Function {entry.Name}() Global");
            Line($"    return {Hex(entry.Key)}");
            Line("EndFunction");
            Line("");
        }

        var kinds = Enum.GetValues<BondageKind>().Length;
        Line("; The arm restraints of bondage mode by kind: 0 armbinder, 1 boxbinder, 2 butterfly, 3 the invisible binding.");
        Line("Int Function BondageRestraintCount() Global");
        Line($"    return {kinds + 1}");
        Line("EndFunction");
        Line("");
        Line("Int Function BondageBindingKind() Global");
        Line($"    return {kinds}");
        Line("EndFunction");
        Line("");
        Line("; The colours of the arm restraints: 0 black (also with no catsuit), 1 red, 2 white. The binding has no colour.");
        Line("Int Function BondageColourCount() Global");
        Line($"    return {Enum.GetValues<ArmourColour>().Length}");
        Line("EndFunction");
        Line("");
        Line("; The restraint's FormID by kind, colour and record (inventory or rendered); 0 when out of range. The binding");
        Line("; ignores the colour.");
        Line("Int Function BondageRestraint(Int aiKind, Int aiColour, Bool abRendered) Global");
        var first = true;
        foreach (var (kind, colour, rendered, key) in RestraintTable())
        {
            var condition = $"aiKind == {kind}"
                + (colour >= 0 ? $" && aiColour == {colour}" : string.Empty)
                + (rendered ? " && abRendered" : " && !abRendered");
            Line($"    {(first ? "if" : "elseif")} {condition}");
            Line($"        return {Hex(key)}");
            first = false;
        }

        Line("    endif");
        Line("    return 0");
        Line("EndFunction");
        return text.ToString();
    }
}
