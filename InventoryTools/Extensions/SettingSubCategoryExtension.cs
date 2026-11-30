using System;
using InventoryTools.Logic.Settings.Abstract;

namespace InventoryTools.Extensions
{
    public static class SettingSubCategoryExtensions
    {
        public static string FormattedName(this SettingSubCategory settingSubCategory)
        {
            switch (settingSubCategory)
            {
                case SettingSubCategory.Experimental:
                    return Loc.T("Experimental");
                case SettingSubCategory.Fun:
                    return Loc.T("Fun");
                case SettingSubCategory.Highlighting:
                    return Loc.T("Highlighting");
                case SettingSubCategory.DestinationHighlighting:
                    return Loc.T("Destination Highlighting");
                case SettingSubCategory.RetainerHighlighting:
                    return Loc.T("Retainer Highlighting");
                case SettingSubCategory.Market:
                    return Loc.T("Market");
                case SettingSubCategory.General:
                    return Loc.T("General");
                case SettingSubCategory.Subsetting:
                    return Loc.T("Settings");
                case SettingSubCategory.Visuals:
                    return Loc.T("Visuals");
                case SettingSubCategory.WindowLayout:
                    return Loc.T("Window Layout");
                case SettingSubCategory.AutoSave:
                    return Loc.T("Auto Save");
                case SettingSubCategory.FilterSettings:
                    return Loc.T("List Settings");
                case SettingSubCategory.ActiveLists:
                    return Loc.T("Active Lists");
                case SettingSubCategory.ContextMenus:
                    return Loc.T("Context/Right Click Menu");
                case SettingSubCategory.Hotkeys:
                    return Loc.T("Hotkeys");
                case SettingSubCategory.IgnoreEscape:
                    return Loc.T("Ignore Escape Key");
                case SettingSubCategory.SourceGrouping:
                    return Loc.T("Source Grouping");
                case SettingSubCategory.UseGrouping:
                    return Loc.T("Use Grouping");
                case SettingSubCategory.Colours:
                    return Loc.T("Colours");
                case SettingSubCategory.AddItemLocations:
                    return Loc.T("Add Item Locations");
                case SettingSubCategory.MarketPricing:
                    return Loc.T("Market Pricing");
                case SettingSubCategory.AmountToRetrieve:
                    return Loc.T("Amount To Retrieve");
                case SettingSubCategory.ItemUnlockStatus:
                    return Loc.T("Item Unlock Status");
                case SettingSubCategory.SourceInformation:
                    return Loc.T("Source Information");
                case SettingSubCategory.UseInformation:
                    return Loc.T("Use Information");
                case SettingSubCategory.AcquisitionTracker:
                    return Loc.T("Acquisition Tracker");
                case SettingSubCategory.IngredientPatch:
                    return Loc.T("Ingredient Patch");
            }
            return settingSubCategory.ToString();
        }
    }
}