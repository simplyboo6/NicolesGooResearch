using System.Text;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace GooBelt.Records;

internal static class NicoleVerifier
{
    // Returns the placed journal and Nicole references, which the Goo Protection quest checks bind its aliases to.
    public static (IPlacedObjectGetter? JournalRef, IPlacedNpcGetter? NicoleRef) Verify(VerificationContext context)
    {
        var mod = context.Mod;
        var nicole = mod.Npcs.SingleOrDefault(npc => npc.EditorID == "GooBelt_Nicole");
        context.Check("Nicole exists", nicole is not null);
        context.Check("Nicole is essential", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.Essential) == true);
        context.Check("Nicole is female", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.Female) == true);
        var nicoleClass = mod.Classes.SingleOrDefault(record => record.EditorID == "GooBelt_NicoleClass");
        context.Check("Nicole class exists", nicoleClass is not null);
        context.Check("Nicole links custom class", nicoleClass is not null && nicole?.Class.FormKey == nicoleClass.FormKey);

        var nicoleCombatStyle = mod.CombatStyles.SingleOrDefault(record => record.EditorID == "GooBelt_NicoleCombatStyle");
        context.Check("Nicole combat style exists", nicoleCombatStyle is not null);
        context.Check("Nicole links custom combat style", nicoleCombatStyle is not null && nicole?.CombatStyle.FormKey == nicoleCombatStyle.FormKey);
        context.Check("Nicole combat style favors magic", nicoleCombatStyle is not null
            && nicoleCombatStyle.EquipmentScoreMultMagic > nicoleCombatStyle.EquipmentScoreMultMelee
            && nicoleCombatStyle.EquipmentScoreMultMagic > nicoleCombatStyle.EquipmentScoreMultRanged);

        context.Check("Nicole auto-calc stats", nicole?.Configuration.Flags.HasFlag(NpcConfiguration.Flag.AutoCalcStats) == true);
        context.Check("Nicole spells match", context.SameFormKeys(nicole?.ActorEffect?.Select(link => link.FormKey) ?? [], Npcs.Spells));
        FormKey[] loc_undeadOnly =
        [
            GameForms.SpellTurnUndead,
            GameForms.SpellTurnGreaterUndead,
            GameForms.SpellRepelUndead,
            GameForms.SpellSunFire,
            GameForms.SpellVampiresBane,
        ];
        context.Check("Nicole has none of the five removed undead-only spells",
            context.SameFormKeys(Npcs.UndeadOnlySpells, loc_undeadOnly)
            && Npcs.Spells.All(spell => !loc_undeadOnly.Contains(spell))
            && nicole?.ActorEffect?.All(link => !loc_undeadOnly.Contains(link.FormKey)) == true);
        context.Check("Nicole has the Dragonborn spells (Poison Rune, Ash Shell, Seeker, Ash Spawn)",
            Npcs.Spells.Count(spell => spell.ModKey == GameForms.Dragonborn) == 4
            && nicole?.ActorEffect?.Count(link => link.FormKey.ModKey == GameForms.Dragonborn) == 4);
        context.Check("Nicole perks match", context.SameFormKeys(nicole?.Perks?.Select(perk => perk.Perk.FormKey) ?? [], Npcs.Perks));

        var houseFaction = mod.Factions.SingleOrDefault(faction => faction.EditorID == Factions.NicoleHouseEditorId);
        context.Check("Nicole's house faction exists", houseFaction is not null);
        context.Check("Nicole's house faction FormID", houseFaction?.FormKey == FormIds.NicoleHouseFaction);
        context.Check("Nicole's house faction has a name", !string.IsNullOrWhiteSpace(houseFaction?.Name?.String));
        context.Check("Nicole's house faction can be an owner",
            houseFaction?.Flags.HasFlag(Factions.NicoleHouseOwnerFlag) == true);
        context.Check("Nicole's house faction has one rank", houseFaction is { Ranks.Count: 1 });
        context.Check("Nicole's house faction rank is zero", houseFaction is { Ranks.Count: 1 } && houseFaction.Ranks[0].Number == 0u);

        context.Check("Nicole belongs to Nicole's house faction",
            nicole is not null
            && nicole.Factions.Count(entry => entry.Faction.FormKey == FormIds.NicoleHouseFaction) == 1
            && nicole.Factions.Single(entry => entry.Faction.FormKey == FormIds.NicoleHouseFaction).Rank == 0);

        // Gag speak: Devious Interests skips members of zadDisableDialogueFaction; she must stay out of the follower faction.
        context.Check("Nicole is in zadDisableDialogueFaction at rank 0 exactly once",
            nicole is not null
            && nicole.Factions.Count(entry => entry.Faction.FormKey == GameForms.ZadDisableDialogueFaction) == 1
            && nicole.Factions.Single(entry => entry.Faction.FormKey == GameForms.ZadDisableDialogueFaction).Rank == 0);
        context.Check("Nicole is not a follower",
            nicole is not null && nicole.Factions.All(entry => entry.Faction.FormKey != GameForms.CurrentFollowerFaction));

        context.Check("Nicole has explicit race", nicole?.Race.FormKey == GameForms.NicoleRace);
        context.Check("Nicole has explicit voice", nicole?.Voice.FormKey == FormIds.NicoleVoiceType);
        // Her face is exported from CK (shipped facegen), so a template would override it.
        context.Check("Nicole has no template", nicole?.Template.FormKeyNullable is null);
        context.Check("Nicole has no template flags", nicole?.Configuration.TemplateFlags == 0);
        context.Check("Nicole has head parts", nicole?.HeadParts.Count > 0);

        context.Check("Nicole has vanilla mage robes", nicole?.DefaultOutfit.FormKey == GameForms.MageRobesOutfit);

        var cells = ManualSource.AllCells(mod);
        var houseCell = cells.SingleOrDefault(cell => cell.FormKey == GameForms.HouseCell);
        context.Check("wilderness house cell override", houseCell is not null);
        context.Check("house cell has landscape", houseCell?.Landscape is not null);
        context.Check("house cell has navmesh", houseCell?.NavigationMeshes.Count > 0);

        var houseLocation = mod.Locations.SingleOrDefault(location => location.EditorID == Locations.NicoleHouseEditorId);
        context.Check("Nicole's house location exists", houseLocation is not null);
        context.Check("Nicole's house location has a name", !string.IsNullOrWhiteSpace(houseLocation?.Name?.String));
        context.Check("Nicole's house location has a fast-travel marker",
            houseLocation?.WorldLocationMarkerRef.FormKeyNullable is not null);
        context.Check("house exterior cell links the house location",
            houseCell?.Location.FormKeyNullable == houseLocation?.FormKey);

        var interiorCell = cells.SingleOrDefault(cell => cell.EditorID == ManualIds.HouseInteriorEditorId);
        context.Check("house interior cell exists", interiorCell is not null);
        context.Check("house interior is owned by Nicole's faction",
            interiorCell?.Owner.FormKeyNullable == FormIds.NicoleHouseFaction);
        context.Check("house interior uses faction rank 0", interiorCell?.FactionRank == 0);
        context.Check("house interior uses the house location",
            interiorCell?.Location.FormKeyNullable == houseLocation?.FormKey);
        context.Check("house interior has navmesh", interiorCell?.NavigationMeshes.Count > 0);

        var placed = cells.SelectMany(cell => cell.Persistent.Concat(cell.Temporary)).ToList();
        var workForge = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleWorkForgePackage);
        var workSmelter = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleWorkSmelterPackage);
        var relax = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleRelaxPackage);
        var sleep = mod.Packages.SingleOrDefault(package => package.FormKey == FormIds.NicoleSleepPackage);
        var forgeRef = placed.SingleOrDefault(reference => reference.EditorID == ManualIds.ForgeRefEditorId);
        var smelterRef = placed.SingleOrDefault(reference => reference.EditorID == ManualIds.SmelterRefEditorId);
        context.Check("Nicole work forge package exists", workForge is not null);
        context.Check("Nicole work smelter package exists", workSmelter is not null);
        context.Check("Nicole relax package exists", relax is not null);
        context.Check("Nicole sleep package exists", sleep is not null);
        context.Check("Nicole work packages use SandboxWorking",
            workForge?.PackageTemplate.FormKeyNullable == GameForms.SandboxWorkingTemplate
            && workSmelter?.PackageTemplate.FormKeyNullable == GameForms.SandboxWorkingTemplate);
        context.Check("Nicole relax package uses the Eat template", relax?.PackageTemplate.FormKeyNullable == GameForms.EatPackageTemplate);
        context.Check("Nicole sleep package uses the Sleep template", sleep?.PackageTemplate.FormKeyNullable == GameForms.SleepPackageTemplate);
        context.Check("Nicole work forge schedule", workForge is not null && (int)workForge.ScheduleHour == 8 && workForge.ScheduleDurationInMinutes == 360);
        context.Check("Nicole work smelter schedule", workSmelter is not null && (int)workSmelter.ScheduleHour == 14 && workSmelter.ScheduleDurationInMinutes == 360);
        context.Check("Nicole relax schedule", relax is not null && (int)relax.ScheduleHour == 20 && relax.ScheduleDurationInMinutes == 240);
        context.Check("Nicole sleep schedule", sleep is not null && (int)sleep.ScheduleHour == 0 && sleep.ScheduleDurationInMinutes == 480);
        context.Check("Nicole work forge package targets the forge", workForge is not null && TargetsReference(workForge, forgeRef?.FormKey));
        context.Check("Nicole work smelter package targets the smelter", workSmelter is not null && TargetsReference(workSmelter, smelterRef?.FormKey));
        context.Check("Nicole relax package targets the house interior", relax is not null && TargetsCell(relax, interiorCell?.FormKey));
        context.Check("Nicole sleep package targets the house interior", sleep is not null && TargetsCell(sleep, interiorCell?.FormKey));
        context.Check("Nicole sleep package does not lock doors",
            sleep is not null && BoolData(sleep, 13) == false && BoolData(sleep, 15) == false);
        context.Check("Nicole packages do not offer services",
            new[] { workForge, workSmelter, relax, sleep }
                .All(package => package is not null && !package.Flags.HasFlag(Package.Flag.OffersServices)));
        context.Check("Nicole package order", nicole is not null && nicole.Packages.Select(link => link.FormKey).SequenceEqual(
            [FormIds.NicoleWorkForgePackage, FormIds.NicoleWorkSmelterPackage, FormIds.NicoleRelaxPackage, FormIds.NicoleSleepPackage]));

        var journalRefs = placed.OfType<IPlacedObjectGetter>()
            .Where(reference => reference.EditorID == ManualIds.JournalRefEditorId)
            .ToList();
        var nicoleRefs = placed.OfType<IPlacedNpcGetter>()
            .Where(reference => reference.EditorID == ManualIds.NicoleRefEditorId)
            .ToList();
        var journalRef = journalRefs.SingleOrDefault();
        var nicoleRef = nicoleRefs.SingleOrDefault();
        context.Check("journal ref appears once", journalRefs.Count == 1);
        context.Check("Nicole ref appears once", nicoleRefs.Count == 1);
        context.Check("journal ref is persistent", journalRef is not null && IsPersistent(cells, journalRef.FormKey));
        context.Check("Nicole ref is persistent", nicoleRef is not null && IsPersistent(cells, nicoleRef.FormKey));
        context.Check("journal ref is inside the house interior",
            interiorCell is not null && journalRef is not null && interiorCell.Persistent.Any(reference => reference.FormKey == journalRef.FormKey));
        context.Check("Nicole ref is inside the house interior",
            interiorCell is not null && nicoleRef is not null && interiorCell.Persistent.Any(reference => reference.FormKey == nicoleRef.FormKey));
        context.Check("Nicole ref is initially disabled", nicoleRef is not null && (nicoleRef.MajorRecordFlagsRaw & 0x800) != 0);

        var interiorDoor = interiorCell?.Persistent
            .OfType<IPlacedObjectGetter>()
            .FirstOrDefault(reference => reference.TeleportDestination?.Door.FormKeyNullable is not null);
        // Exterior persistent refs live in the worldspace persistent cell, not the grid cell.
        var exteriorDoor = cells
            .Where(cell => cell.FormKey != interiorCell?.FormKey)
            .SelectMany(cell => cell.Persistent)
            .OfType<IPlacedObjectGetter>()
            .FirstOrDefault(reference => reference.TeleportDestination?.Door.FormKeyNullable == interiorDoor?.FormKey);
        context.Check("house interior door is persistent", interiorDoor is not null);
        context.Check("house exterior door is persistent", exteriorDoor is not null);
        var mapMarkerRefs = placed.OfType<IPlacedObjectGetter>()
            .Where(reference => reference.EditorID == ManualIds.MapMarkerRefEditorId)
            .ToList();
        var mapMarker = mapMarkerRefs.SingleOrDefault();
        context.Check("house map marker appears once", mapMarkerRefs.Count == 1);
        context.Check("house map marker is persistent", mapMarker is not null && IsPersistent(cells, mapMarker.FormKey));
        context.Check("house map marker uses the vanilla MapMarker base", mapMarker?.Base.FormKey == GameForms.MapMarker);
        context.Check("house map marker starts undiscovered (no Visible or Can Travel To flag)",
            mapMarker?.MapMarker is { } marker && marker.Flags == 0);
        context.Check("house map marker is the location's fast-travel marker",
            mapMarker is not null && houseLocation?.WorldLocationMarkerRef.FormKeyNullable == mapMarker.FormKey);
        context.Check("house doors link to each other",
            exteriorDoor?.TeleportDestination?.Door.FormKeyNullable == interiorDoor?.FormKey
            && interiorDoor?.TeleportDestination?.Door.FormKeyNullable == exteriorDoor?.FormKey);

        return (journalRef, nicoleRef);
    }

    private static bool IsPersistent(IReadOnlyList<ICellGetter> cells, FormKey key) =>
        cells.Any(cell => cell.Persistent.Any(reference => reference.FormKey == key));

    private static bool TargetsReference(Package package, FormKey? reference) =>
        reference is not null
        && package.Data.TryGetValue(0, out var data)
        && data is PackageDataLocation location
        && location.Location.Target is LocationTarget target
        && target.Link.FormKey == reference.Value;

    private static bool TargetsCell(Package package, FormKey? cell) =>
        cell is not null
        && package.Data.TryGetValue(0, out var data)
        && data is PackageDataLocation location
        && location.Location.Target is LocationCell target
        && target.Link.FormKey == cell.Value;

    private static bool? BoolData(Package package, int index) =>
        package.Data.TryGetValue((sbyte)index, out var data) ? (data as PackageDataBool)?.Data : null;
}
