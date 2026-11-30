using FFXIVClientStructs.FFXIV.Client.Game;

namespace InventoryTools.Extensions;

public static class ItemFlagsExtensions
{
    public static string FormattedName(this InventoryItem.ItemFlags flags)
    {
        return flags switch
        {
            InventoryItem.ItemFlags.None => Loc.T("Normal Quality"),
            InventoryItem.ItemFlags.HighQuality => Loc.T("High Quality"),
            InventoryItem.ItemFlags.CompanyCrestApplied => Loc.T("Company Crest Applied"),
            InventoryItem.ItemFlags.Relic => Loc.T("Relic"),
            InventoryItem.ItemFlags.Collectable => Loc.T("Collectable"),
            _ => Loc.T("None")
        };
    }
}