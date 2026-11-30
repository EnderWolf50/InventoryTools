using System;
using System.Globalization;
using System.Linq;
using AllaganLib.GameSheets.Caches;
using AllaganLib.GameSheets.ItemSources;
using AllaganLib.GameSheets.Sheets;
using CriticalCommonLib.Models;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using Dalamud.Bindings.ImGui;

namespace InventoryTools.Logic.ItemRenderers;

public class ItemCashShopSourceRenderer : ItemInfoRenderer<ItemCashShopSource>
{
    public ItemCashShopSourceRenderer(ItemSheet itemSheet, MapSheet mapSheet, ITextureProvider textureProvider,
        IDalamudPluginInterface dalamudPluginInterface) : base(textureProvider, dalamudPluginInterface, itemSheet, mapSheet)
    {
    }

    public override RendererType RendererType => RendererType.Source;
    public override ItemInfoType Type => ItemInfoType.CashShop;
    public override string SingularName => Loc.T("Bought on SQ Store(real money)");
    public override bool ShouldGroup => true;
    public override string HelpText => Loc.T("Can the item be purchased through the mogstation?");

    public override Action<ItemSource> DrawTooltip => source =>
    {
        var asSource = AsSource(source);
        var priceUsd = asSource.PriceUsd.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        ImGui.TextUnformatted(Loc.F("Price(USD): {0}", priceUsd));
        if (asSource.FittingShopItemSetRow?.Items.Count > 1)
        {
            ImGui.TextUnformatted(Loc.F("Set: {0}", asSource.FittingShopItemSetRow.Base.Unknown6.ExtractText()));
            ImGui.TextUnformatted(Loc.T($"Contains:"));
            using (ImRaii.PushIndent())
            {
                foreach (var item in asSource.FittingShopItemSetRow.Items)
                {
                    ImGui.TextUnformatted(item.NameString);
                }
            }
        }
    };

    public override Func<ItemSource, string> GetName => source =>
    {
        var asSource = AsSource(source);
        return (asSource.FittingShopItemSetRow?.Base.Unknown6.ExtractText() ?? Loc.T("Not in a set"));
    };

    public override Func<ItemSource, int> GetIcon => source => Icons.BagStar;

    public override Func<ItemSource, string> GetDescription => source =>
    {
        var asSource = AsSource(source);
        var priceUsd = asSource.PriceUsd.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
        var description = Loc.F("Price(USD): {0}", priceUsd);
        if (asSource.FittingShopItemSetRow != null)
        {
            description += Loc.F(" (Part of {0} set)", asSource.FittingShopItemSetRow.Base.Unknown6.ExtractText());
            description += Loc.F(" (Contains {0}", String.Join(", ", asSource.FittingShopItemSetRow.Items.Select(c => c.NameString)));
        }
        return description;
    };
}