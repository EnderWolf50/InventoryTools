using InventoryTools.Logic;

namespace InventoryTools.Extensions;

public static class FilterTypeExtensions
{
    public static string FormattedName(this FilterType filterType)
    {
        return filterType switch
        {
            FilterType.None => Loc.T("None"),
            FilterType.SearchFilter => Loc.T("Search List"),
            FilterType.SortingFilter => Loc.T("Sort List"),
            FilterType.GameItemFilter => Loc.T("Game Item List"),
            FilterType.CraftFilter => Loc.T("Craft List"),
            FilterType.HistoryFilter => Loc.T("History List"),
            FilterType.CuratedList => Loc.T("Curated List"),
            _ => Loc.T("Unknown")
        };
    }
}