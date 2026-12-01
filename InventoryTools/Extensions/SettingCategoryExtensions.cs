using InventoryTools.Logic.Settings.Abstract;

namespace InventoryTools.Extensions
{
    public static class SettingCategoryExtensions
    {
        public static string FormattedName(this SettingCategory settingCategory)
        {
            switch (settingCategory)
            {
                case SettingCategory.General:
                    return Loc.T("General");
                case SettingCategory.Visuals:
                    return Loc.T("Visuals");
                case SettingCategory.MarketBoard:
                    return Loc.T("Marketboard");
                case SettingCategory.CraftOverlay:
                    return Loc.T("Craft Overlay");
                case SettingCategory.CraftTracker:
                    return Loc.T("Craft Tracker (Legacy)");
                case SettingCategory.ToolTips:
                    return Loc.T("Tooltips");
                case SettingCategory.Hotkeys:
                    return Loc.T("Hotkeys");
                case SettingCategory.History:
                    return Loc.T("History");
                case SettingCategory.Windows:
                    return Loc.T("Windows");
                case SettingCategory.Lists:
                    return Loc.T("Lists");
                case SettingCategory.ContextMenu:
                    return Loc.T("Context Menu");
                case SettingCategory.MobSpawnTracker:
                    return Loc.T("Mob Spawn Tracker");
                case SettingCategory.TitleMenuButtons:
                    return Loc.T("Title Menu Button");
                case SettingCategory.AutoSave:
                    return Loc.T("Auto Save");
                case SettingCategory.Items:
                    return Loc.T("Items");
                case SettingCategory.Highlighting:
                    return Loc.T("Highlighting");
                case SettingCategory.None:
                    return Loc.T("None");
                case SettingCategory.Misc:
                    return Loc.T("Misc");
                case SettingCategory.Troubleshooting:
                    return Loc.T("Troubleshooting");
                case SettingCategory.EquipmentRecommendation:
                    return Loc.T("Equipment Recommendations");
            }
            return settingCategory.ToString();
        }
    }
}