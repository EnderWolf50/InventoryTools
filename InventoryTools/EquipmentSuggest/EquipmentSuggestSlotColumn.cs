using AllaganLib.GameSheets.Model;
using AllaganLib.Interface.Grid.ColumnFilters;
using AllaganLib.Shared.Extensions;
using CriticalCommonLib.Services.Mediator;
using DalaMock.Host.Mediator;
using Humanizer;
using Dalamud.Bindings.ImGui;
using InventoryTools.Services;

namespace InventoryTools.EquipmentSuggest;

public class EquipmentSuggestSlotColumn : AllaganLib.Interface.Grid.StringColumn<EquipmentSuggestConfig,
    EquipmentSuggestItem, MessageBase>
{
    private readonly EquipmentSuggestModeSetting _modeSetting;
    private readonly InventoryToolsConfiguration _configuration;

    public EquipmentSuggestSlotColumn(ImGuiService imGuiService, StringColumnFilter stringColumnFilter, EquipmentSuggestModeSetting modeSetting, InventoryToolsConfiguration configuration) : base(imGuiService, stringColumnFilter)
    {
        _modeSetting = modeSetting;
        _configuration = configuration;
    }

    public override string DefaultValue { get; set; } = string.Empty;
    public override string Key { get; set; } = "Slot";

    public override string Name
    {
        get { return _modeSetting.CurrentValue(_configuration) == EquipmentSuggestMode.Class ? Loc.T("Slot") : Loc.T("Class/Job"); }
        set { }
    }

    public override string HelpText { get; set; } = Loc.T("The slot to fill");
    public override string Version { get; } = "1.12.0.10";
    public override string? CurrentValue(EquipmentSuggestItem item)
    {
        if (item.EquipmentSlot != null)
        {
            switch (item.EquipmentSlot)
            {
                case EquipSlot.MainHand:
                    return Loc.T("Main Hand");
                case EquipSlot.OffHand:
                    return Loc.T("Off Hand");
                case EquipSlot.Head:
                    return Loc.T("Head");
                case EquipSlot.Body:
                    return Loc.T("Body");
                case EquipSlot.Gloves:
                    return Loc.T("Gloves");
                case EquipSlot.Legs:
                    return Loc.T("Legs");
                case EquipSlot.Feet:
                    return Loc.T("Feet");
                case EquipSlot.Ears:
                    return Loc.T("Ears");
                case EquipSlot.Neck:
                    return Loc.T("Neck");
                case EquipSlot.Wrists:
                    return Loc.T("Wrists");
                case EquipSlot.FingerR:
                    return Loc.T("Right Finger");
                case EquipSlot.FingerL:
                    return Loc.T("Left Finger");
                case EquipSlot.SoulCrystal:
                    return Loc.T("Soul Crystal");
            }

            return item.EquipmentSlot?.Humanize();
        }

        if (item.ClassJobRow != null)
        {
            return item.ClassJobRow.Base.Name.ToImGuiString().Humanize();
        }

        return Loc.T("Unknown");
    }

    public override string? RenderName { get; set; } = null;
    public override int Width { get; set; } = 100;
    public override bool HideFilter { get; set; } = true;
    public override ImGuiTableColumnFlags ColumnFlags { get; set; } = ImGuiTableColumnFlags.WidthFixed;
    public override string EmptyText { get; set; } = "";
}