using System;
using InventoryTools.Logic.Filters;

namespace InventoryTools.Extensions;

public static class FilterCategoryExtensions
{
    public static string FormattedName(this FilterCategory filterCategory)
    {
        return filterCategory switch
        {
            FilterCategory.SourceCategories => Loc.T("Source (Categories)"),
            FilterCategory.UseCategories => Loc.T("Use (Categories)"),
            _ => filterCategory.ToString().ToSentence()
        };
    }
}