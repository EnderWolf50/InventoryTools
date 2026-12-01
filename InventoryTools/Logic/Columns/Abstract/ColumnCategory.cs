namespace InventoryTools.Logic.Columns.Abstract;

public enum ColumnCategory
{
    Unsorted,
    Basic,
    Stats,
    Inventory,
    Crafting,
    Market,
    Tools,
    Debug,
    History,
    Buttons,
}

internal static class ColumnCategoryExtensions
{
    internal static string FormattedName(this ColumnCategory category) => category switch
    {
        ColumnCategory.Unsorted => Loc.T("Unsorted"),
        ColumnCategory.Basic => Loc.T("Basic"),
        ColumnCategory.Stats => Loc.T("Stats"),
        ColumnCategory.Inventory => Loc.T("Inventory"),
        ColumnCategory.Crafting => Loc.T("Crafting"),
        ColumnCategory.Market => Loc.T("Market"),
        ColumnCategory.Tools => Loc.T("Tools"),
        ColumnCategory.Debug => Loc.T("Debug"),
        ColumnCategory.History => Loc.T("History"),
        ColumnCategory.Buttons => Loc.T("Buttons"),
        _ => category.ToString(),
    };
}