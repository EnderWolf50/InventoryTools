using InventoryTools.Logic.Filters;

namespace InventoryTools.Extensions;

public static class FilterCategoryExtensions
{
    public static string FormattedName(this FilterCategory filterCategory)
    {
        return filterCategory switch
        {
            FilterCategory.Basic => Loc.T("Basic"),
            FilterCategory.Acquisition => Loc.T("Acquisition"),
            FilterCategory.Crafting => Loc.T("Crafting"),
            FilterCategory.Gathering => Loc.T("Gathering"),
            FilterCategory.Searching => Loc.T("Searching"),
            FilterCategory.Market => Loc.T("Market"),
            FilterCategory.Display => Loc.T("Display"),
            FilterCategory.Inventories => Loc.T("Inventories"),
            FilterCategory.Columns => Loc.T("Columns"),
            FilterCategory.Advanced => Loc.T("Advanced"),
            FilterCategory.CraftColumns => Loc.T("Craft Columns"),
            FilterCategory.IngredientSourcing => Loc.T("Ingredient Sourcing"),
            FilterCategory.ZonePreference => Loc.T("Zone Preference"),
            FilterCategory.WorldPricePreference => Loc.T("World Price Preference"),
            FilterCategory.Sources => Loc.T("Sources"),
            FilterCategory.Uses => Loc.T("Uses"),
            FilterCategory.SourceCategories => Loc.T("Source (Categories)"),
            FilterCategory.UseCategories => Loc.T("Use (Categories)"),
            FilterCategory.Settings => Loc.T("Settings"),
            FilterCategory.Stats => Loc.T("Stats"),
            FilterCategory.CompletionTracking => Loc.T("Completion Tracking"),
            _ => filterCategory.ToString().ToSentence()
        };
    }
}