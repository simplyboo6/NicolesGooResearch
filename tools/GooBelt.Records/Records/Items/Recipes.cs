using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;

namespace GooBelt.Records;

internal static partial class Items
{
    public static void BuildBraRecipe(SkyrimMod mod, Armor createdBra)
    {
        var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(FormIds.BraRecipe);
        recipe.EditorID = "GooBelt_Recipe_Bra";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(createdBra.FormKey);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            BuildHelpers.ContainerEntry(GameForms.SteelBraInventory, 1),
            BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
        };
        AddUnlockCondition(recipe, FormIds.BraRecipeUnlocked);
    }

    public static Book BuildJournal(SkyrimMod mod)
    {
        var book = mod.Books.AddNew().WithFormKey(FormIds.Journal);
        book.EditorID = "GooBelt_Journal";
        book.Name = "Nicole's Journal";
        book.BookText = JournalText;
        book.Type = Book.BookType.BookOrTome;
        book.Model = new Model { File = GameForms.JournalModel };
        book.InventoryArt = new FormLinkNullable<IStaticGetter>(GameForms.JournalInventoryArt);
        book.Value = 5;
        book.Weight = 1f;
        book.ObjectBounds = new ObjectBounds();
        return book;
    }

    public static void BuildBeltRecipe(SkyrimMod mod, Armor createdBelt)
    {
        var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(FormIds.BeltRecipe);
        recipe.EditorID = "GooBelt_Recipe_Belt";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(createdBelt.FormKey);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            BuildHelpers.ContainerEntry(GameForms.SteelBeltInventory, 1),
            BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
        };

        AddUnlockCondition(recipe, FormIds.BeltRecipeUnlocked);
    }

    // Taught by The Pure Goo Belt quest (GooBelt_SoulGooBeltRecipeUnlocked): the Black Soul-Goo belt from a filled Black Soul
    // Gem and Concentrated Black Goo.
    public static void BuildSoulGooBeltRecipe(SkyrimMod mod)
    {
        var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(FormIds.SoulGooBeltRecipe);
        recipe.EditorID = "GooBelt_Recipe_SoulGooBelt";
        recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
        recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(FormIds.SoulGooBeltInventory);
        recipe.CreatedObjectCount = 1;
        recipe.Items = new ExtendedList<ContainerEntry>
        {
            BuildHelpers.ContainerEntry(GameForms.BlackSoulGemFilled, 1),
            BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
        };
        AddUnlockCondition(recipe, FormIds.SoulGooBeltRecipeUnlocked);
    }

    // Taught with the armored recipes by The Pure Goo Suit quest (GooBelt_SoulGooArmorRecipesUnlocked): the Red or White
    // Soul-Goo belt from a filled Black Soul Gem, Concentrated Black Goo and a Red Mountain Flower or Tundra Cotton.
    public static void BuildSoulGooBeltColourRecipes(SkyrimMod mod)
    {
        (FormKey Recipe, string EditorId, FormKey Created, FormKey Extra)[] recipes =
        [
            (FormIds.SoulGooBeltRedRecipe, "GooBelt_Recipe_SoulGooBeltRed", FormIds.SoulGooBeltRedInventory, GameForms.MountainFlower01Red),
            (FormIds.SoulGooBeltWhiteRecipe, "GooBelt_Recipe_SoulGooBeltWhite", FormIds.SoulGooBeltWhiteInventory, GameForms.TundraCotton),
        ];
        foreach (var (key, editorId, created, extra) in recipes)
        {
            var recipe = mod.ConstructibleObjects.AddNew().WithFormKey(key);
            recipe.EditorID = editorId;
            recipe.WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(GameForms.CraftingSmithingForge);
            recipe.CreatedObject = new FormLinkNullable<IConstructibleGetter>(created);
            recipe.CreatedObjectCount = 1;
            recipe.Items = new ExtendedList<ContainerEntry>
            {
                BuildHelpers.ContainerEntry(GameForms.BlackSoulGemFilled, 1),
                BuildHelpers.ContainerEntry(GameForms.ConcentratedGoo, 1),
                BuildHelpers.ContainerEntry(extra, 1),
            };
            AddUnlockCondition(recipe, FormIds.SoulGooArmorRecipesUnlocked);
        }
    }

    private static void AddUnlockCondition(ConstructibleObject recipe, FormKey global)
    {
        var data = new GetGlobalValueConditionData();
        data.Global = new FormLinkOrIndex<IGlobalGetter>(data, global);
        recipe.Conditions.Add(new ConditionFloat
        {
            Data = data,
            CompareOperator = CompareOperator.EqualTo,
            ComparisonValue = 1,
        });
    }

    private const string JournalText =
        "17th of Last Seed, 4E 199\n\n" +
        "Me and Amelia have arrived at the ruins. It's perfect for our research, near Winterhold for " +
        "supplies and next to Yngol Barrow for a reliable source of goo. We'll start delving tomorrow.\n\n" +
        "18th of Last Seed, 4E 199\n\n" +
        "Our first delve went well and we've cleared out the Draugr for now. Those bastards always come " +
        "back. We've located the goo traps and we now need to work on a vessel to safely transport it out " +
        "of the ruins.\n\n" +
        "19th of Last Seed, 4E 199\n\n" +
        "I don't even know what just happened. I've just managed to get out of the arm restraints. My " +
        "body's still wrapped in restraints and I can feel unwelcome intruders inside of me and see dried " +
        "blood on the catsuit locked onto me, Amelia's blood.\n\n" +
        "20th of Last Seed, 4E 199\n\n" +
        "Yesterday is still fresh and raw in my mind. I've been in a daze while escaping the rest of the " +
        "restraints but I'm finally free. They destroy themselves when removed. Good. I never want to see " +
        "them again.\n\n" +
        "27th of Last Seed, 4E 199\n\n" +
        "Today I went back in to fetch Amelia's lifeless body. The beautiful person I once knew is gone " +
        "from my life forever, all because of the goo. The containment vessel broke as it fell from her " +
        "shocked hands, splashing the dark substance all over both of our bodies, leaving us both " +
        "restrained and helpless as the Draugr moved toward us. We'd be too slow to escape with our legs " +
        "bound. Amelia looked at me pleading and gesturing as she could for me to go. She died so that I " +
        "could live.\n\n" +
        "28th of Last Seed, 4E 199\n\n" +
        "I've decided to continue with the research. I want to focus on making sure this doesn't happen to " +
        "anyone again. I feel like the goo is the key. I'm going to work on merging it into metal as a " +
        "first step to see the results. It feels right to try and merge it into a chastity belt first, it " +
        "will offer the most protection against the goo's violation.\n\n" +
        "18th of Hearthfire, 4E 199\n\n" +
        "I've done it! I've figured out how to work the goo into a goo-steel alloy. Heating both together " +
        "and pouring the hot goo onto the hot metal caused the metal to have an almost rubbery texture to " +
        "it while still being as hard as steel. The goo-steel also forms a skin-tight layer that I think " +
        "should block any additional goo from entering.\n\n" +
        "19th of Hearthfire, 4E 199\n\n" +
        "I'm off to gather more resources before I can test further. I should be back in a few days.";
}
