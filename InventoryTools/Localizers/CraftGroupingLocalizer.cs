using AllaganLib.GameSheets.Sheets;
using CriticalCommonLib.Crafting;
using CriticalCommonLib.Extensions;
using InventoryTools.Extensions;

namespace InventoryTools.Localizers;

public class CraftGroupingLocalizer
{
    private readonly CraftTypeSheet _craftTypeSheet;
    private readonly MapSheet _mapSheet;

    public CraftGroupingLocalizer(CraftTypeSheet craftTypeSheet, MapSheet mapSheet)
    {
        _craftTypeSheet = craftTypeSheet;
        _mapSheet = mapSheet;
    }
    public string FormattedName(CraftGrouping craftGrouping) => FormattedName(craftGrouping, true);

    public string EnglishFormattedName(CraftGrouping craftGrouping) => FormattedName(craftGrouping, false);

    private string FormattedName(CraftGrouping craftGrouping, bool localize)
    {
        var name = localize
            ? InventoryNames.Name(craftGrouping.CraftGroupType)
            : craftGrouping.CraftGroupType.FormattedName();
        if (craftGrouping.Depth != null)
        {
            name = localize && Loc.IsActive
                ? Loc.F("Tier {0} ", craftGrouping.Depth.Value) + name
                : craftGrouping.Depth.Value.ConvertToOrdinal() + " Tier " + name;
        }

        if (craftGrouping.CraftTypeId != null)
        {
            var classJob = _craftTypeSheet.GetRowOrDefault(craftGrouping.CraftTypeId.Value);
            if (classJob != null)
            {
                name = classJob.FormattedName + " - " + name;
            }
        }

        if (craftGrouping.MapId != null)
        {
            var map = _mapSheet.GetRowOrDefault(craftGrouping.MapId.Value);
            if (map != null)
            {
                name = map.FormattedName;
            }
        }

        return name;
    }
}