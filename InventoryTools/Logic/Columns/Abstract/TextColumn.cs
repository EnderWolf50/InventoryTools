using System;
using System.Collections.Generic;
using System.Linq;
using AllaganLib.Shared.Extensions;
using CriticalCommonLib.Services.Mediator;
using DalaMock.Host.Mediator;
using Dalamud.Bindings.ImGui;
using InventoryTools.Extensions;
using InventoryTools.Services;
using InventoryTools.Ui.Widgets;
using Microsoft.Extensions.Logging;
using NaturalSort.Extension;

namespace InventoryTools.Logic.Columns.Abstract
{
    public abstract class TextColumn : Column<string?>
    {
        public TextColumn(ILogger logger, ImGuiService imGuiService) : base(logger, imGuiService)
        {
        }
        public override string CsvExport(ColumnConfiguration columnConfiguration, SearchResult searchResult)
        {
            return CurrentValue(columnConfiguration, searchResult) ?? "";
        }

        public virtual string EmptyText
        {
            get
            {
                return Loc.T("N/A");
            }
        }
        public virtual string? DisplayValue(ColumnConfiguration columnConfiguration, SearchResult searchResult)
        {
            return CurrentValue(columnConfiguration, searchResult);
        }

        public override List<MessageBase>? Draw(FilterConfiguration configuration,
            ColumnConfiguration columnConfiguration,
            SearchResult searchResult, int rowIndex, int columnIndex)
        {
            return DoDraw(searchResult, DisplayValue(columnConfiguration, searchResult), rowIndex, configuration, columnConfiguration);
        }

        public override IEnumerable<SearchResult> Filter(ColumnConfiguration columnConfiguration, IEnumerable<SearchResult> searchResults)
        {
            return columnConfiguration.FilterText == "" ? searchResults : searchResults.Where(c =>
            {
                var currentValue = CurrentValue(columnConfiguration, c);
                if (currentValue == null)
                {
                    return false;
                }

                if (FilterType == ColumnFilterType.Choice)
                {
                    if (currentValue == columnConfiguration.FilterText)
                    {
                        return true;
                    }

                    return Loc.IsActive && DisplayValue(columnConfiguration, c) == columnConfiguration.FilterText;
                }

                var filterLower = columnConfiguration.FilterText.ToLower();
                if (!Loc.IsActive)
                {
                    return currentValue.ToLower().PassesFilter(filterLower);
                }

                var displayValue = DisplayValue(columnConfiguration, c);
                if (displayValue == null || displayValue == currentValue)
                {
                    return currentValue.ToLower().PassesFilter(filterLower);
                }

                return MatchesTextFilter(currentValue.ToLower(), displayValue.ToLower(), filterLower);
            });
        }

        private static bool MatchesTextFilter(string currentLower, string displayLower, string filterLower)
        {
            var trimmed = filterLower.Trim();
            if (trimmed.Contains("||", StringComparison.Ordinal))
            {
                return trimmed.Split("||").Any(part => MatchesTextFilter(currentLower, displayLower, part));
            }

            if (trimmed.Contains("&&", StringComparison.Ordinal))
            {
                return trimmed.Split("&&").All(part => MatchesTextFilter(currentLower, displayLower, part));
            }

            if (trimmed.StartsWith("!", StringComparison.Ordinal) && trimmed.Length >= 2)
            {
                return currentLower.PassesFilter(filterLower) && displayLower.PassesFilter(filterLower);
            }

            return currentLower.PassesFilter(filterLower) || displayLower.PassesFilter(filterLower);
        }

        public override IEnumerable<SearchResult> Sort(ColumnConfiguration columnConfiguration,
            ImGuiSortDirection direction, IEnumerable<SearchResult> searchResults)
        {
            return direction == ImGuiSortDirection.Ascending ? searchResults.OrderBy(item => CurrentValue(columnConfiguration, item), StringComparison.OrdinalIgnoreCase.WithNaturalSort()) : searchResults.OrderByDescending(item => CurrentValue(columnConfiguration, item), StringComparison.OrdinalIgnoreCase.WithNaturalSort());
        }

        public override List<MessageBase>? DoDraw(SearchResult searchResult, string? currentValue, int rowIndex,
            FilterConfiguration filterConfiguration, ColumnConfiguration columnConfiguration)
        {
            ImGui.TableNextColumn();
            if (ImGui.TableGetColumnFlags().HasFlag(ImGuiTableColumnFlags.IsEnabled))
            {
                if (currentValue != null)
                {
                    ImGuiUtil.VerticalAlignText(currentValue, filterConfiguration.TableHeight, filterConfiguration.FilterType == Logic.FilterType.CraftFilter);
                }
                else
                {
                    ImGuiUtil.VerticalAlignText(EmptyText, filterConfiguration.TableHeight, filterConfiguration.FilterType == Logic.FilterType.CraftFilter);
                }
            }

            return null;
        }


    }
}