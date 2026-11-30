using System.Collections.Generic;
using CriticalCommonLib.Enums;
using CriticalCommonLib.Models;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace InventoryTools.Localizers;

public class ItemLocalizer
{
    private readonly ExcelSheet<Addon> _addonSheet;
    private Dictionary<uint, string> _cabinetNames;

    public ItemLocalizer(ExcelSheet<Addon> addonSheet)
    {
        _addonSheet = addonSheet;
        _cabinetNames = new();
    }

    public string CabinetName(InventoryItem inventoryItem)
    {
        if (inventoryItem.SortedContainer != InventoryType.Armoire)
        {
            return "";
        }

        var cabinetCategory = inventoryItem.Item.CabinetCategory;
        if (cabinetCategory == null)
        {
            return Loc.T("Unknown Cabinet");
        }

        if (_cabinetNames.TryGetValue(cabinetCategory.Base.Category.RowId, out string? cabinetName))
        {
            return cabinetName;
        }

        cabinetName = _addonSheet.GetRowOrDefault(cabinetCategory.Base.Category.RowId)?.Text.ExtractText() ??
                      Loc.T("Addon Text Not Found");

        _cabinetNames[cabinetCategory.Base.Category.RowId] = cabinetName;

        return cabinetName;
    }

    public string ItemDescription(InventoryItem inventoryItem)
    {
        if (inventoryItem.IsEmpty)
        {
            return Loc.T("Empty");
        }

        var _item = inventoryItem.Item.NameString.ToString();
        if (inventoryItem.IsHQ)
        {
            _item += Loc.T(" (HQ)");
        }
        else if (inventoryItem.IsCollectible)
        {
            _item += Loc.T(" (Collectible)");
        }
        else
        {
            _item += Loc.T(" (NQ)");
        }

        if (inventoryItem.SortedCategory == InventoryCategory.Currency)
        {
            _item += " - " + SortedContainerName(inventoryItem);
        }
        else
        {
            _item += " - " + SortedContainerName(inventoryItem) + " - " + (inventoryItem.SortedSlotIndex + 1);
        }


        return _item;
    }

    public string FormattedBagLocation(InventoryItem inventoryItem)
    {
        if (inventoryItem.SortedContainer is InventoryType.GlamourChest or InventoryType.Currency or InventoryType.RetainerGil or InventoryType.FreeCompanyGil or InventoryType.Crystal or InventoryType.RetainerCrystal)
        {
            return SortedContainerName(inventoryItem);
        }
        return SortedContainerName(inventoryItem) + " - " + (inventoryItem.SortedSlotIndex + 1);
    }

    public string SortedContainerName(InventoryItem inventoryItem)
    {
        if(inventoryItem.SortedContainer is InventoryType.Bag0 or InventoryType.RetainerBag0)
        {
            return Loc.T("Bag 1");
        }
        if(inventoryItem.SortedContainer is InventoryType.Bag1 or InventoryType.RetainerBag1)
        {
            return Loc.T("Bag 2");
        }
        if(inventoryItem.SortedContainer is InventoryType.Bag2 or InventoryType.RetainerBag2)
        {
            return Loc.T("Bag 3");
        }
        if(inventoryItem.SortedContainer is InventoryType.Bag3 or InventoryType.RetainerBag3)
        {
            return Loc.T("Bag 4");
        }
        if(inventoryItem.SortedContainer is InventoryType.RetainerBag4)
        {
            return Loc.T("Bag 5");
        }
        if(inventoryItem.SortedContainer is InventoryType.SaddleBag0)
        {
            return Loc.T("Saddlebag Left");
        }
        if(inventoryItem.SortedContainer is InventoryType.SaddleBag1)
        {
            return Loc.T("Saddlebag Right");
        }
        if(inventoryItem.SortedContainer is InventoryType.PremiumSaddleBag0)
        {
            return Loc.T("Premium Saddlebag Left");
        }
        if(inventoryItem.SortedContainer is InventoryType.PremiumSaddleBag1)
        {
            return Loc.T("Premium Saddlebag Right");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryBody)
        {
            return Loc.T("Armory - Body");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryEar)
        {
            return Loc.T("Armory - Ear");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryFeet)
        {
            return Loc.T("Armory - Feet");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryHand)
        {
            return Loc.T("Armory - Hand");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryHead)
        {
            return Loc.T("Armory - Head");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryLegs)
        {
            return Loc.T("Armory - Legs");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryMain)
        {
            return Loc.T("Armory - Main");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryNeck)
        {
            return Loc.T("Armory - Neck");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryOff)
        {
            return Loc.T("Armory - Offhand");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryRing)
        {
            return Loc.T("Armory - Ring");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryWaist)
        {
            return Loc.T("Armory - Waist");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmoryWrist)
        {
            return Loc.T("Armory - Wrist");
        }
        if(inventoryItem.SortedContainer is InventoryType.ArmorySoulCrystal)
        {
            return Loc.T("Armory - Soul Crystal");
        }
        if(inventoryItem.SortedContainer is InventoryType.GearSet0)
        {
            return Loc.T("Equipped Gear");
        }
        if(inventoryItem.SortedContainer is InventoryType.RetainerEquippedGear)
        {
            return Loc.T("Equipped Gear");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag0)
        {
            return Loc.T("Free Company Chest - 1");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag1)
        {
            return Loc.T("Free Company Chest - 2");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag2)
        {
            return Loc.T("Free Company Chest - 3");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag3)
        {
            return Loc.T("Free Company Chest - 4");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag4)
        {
            return Loc.T("Free Company Chest - 5");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag5)
        {
            return Loc.T("Free Company Chest - 6");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag6)
        {
            return Loc.T("Free Company Chest - 7");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag7)
        {
            return Loc.T("Free Company Chest - 8");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag8)
        {
            return Loc.T("Free Company Chest - 9");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag9)
        {
            return Loc.T("Free Company Chest - 10");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyBag10)
        {
            return Loc.T("Free Company Chest - 11");
        }
        if(inventoryItem.SortedContainer is InventoryType.RetainerMarket)
        {
            return Loc.T("Market");
        }
        if(inventoryItem.SortedContainer is InventoryType.GlamourChest)
        {
            return Loc.T("Glamour Chest");
        }
        if(inventoryItem.SortedContainer is InventoryType.Armoire)
        {
            return Loc.T("Armoire - ") + CabinetName(inventoryItem);
        }
        if(inventoryItem.SortedContainer is InventoryType.Currency)
        {
            return Loc.T("Currency");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyGil)
        {
            return Loc.T("Free Company - Gil");
        }
        if(inventoryItem.SortedContainer is InventoryType.RetainerGil)
        {
            return Loc.T("Currency");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyCrystal)
        {
            return Loc.T("Free Company - Crystals");
        }
        if(inventoryItem.SortedContainer is InventoryType.FreeCompanyCurrency)
        {
            return Loc.T("Free Company - Currency");
        }
        if(inventoryItem.SortedContainer is InventoryType.Crystal or InventoryType.RetainerCrystal)
        {
            return Loc.T("Crystals");
        }
        if(inventoryItem.SortedContainer is InventoryType.HousingExteriorAppearance)
        {
            return Loc.T("Housing Exterior Appearance");
        }
        if(inventoryItem.SortedContainer is InventoryType.HousingInteriorAppearance)
        {
            return Loc.T("Housing Interior Appearance");
        }
        if(inventoryItem.SortedContainer is InventoryType.HousingExteriorStoreroom)
        {
            return Loc.T("Housing Exterior Storeroom");
        }
        if(inventoryItem.SortedContainer is InventoryType.HousingInteriorStoreroom1 or InventoryType.HousingInteriorStoreroom2 or InventoryType.HousingInteriorStoreroom2 or InventoryType.HousingInteriorStoreroom3 or InventoryType.HousingInteriorStoreroom4 or InventoryType.HousingInteriorStoreroom5 or InventoryType.HousingInteriorStoreroom6 or InventoryType.HousingInteriorStoreroom7 or InventoryType.HousingInteriorStoreroom8)
        {
            return Loc.T("Housing Interior Storeroom");
        }
        if(inventoryItem.SortedContainer is InventoryType.HousingInteriorPlacedItems1 or InventoryType.HousingInteriorPlacedItems2 or InventoryType.HousingInteriorPlacedItems2 or InventoryType.HousingInteriorPlacedItems3 or InventoryType.HousingInteriorPlacedItems4 or InventoryType.HousingInteriorPlacedItems5 or InventoryType.HousingInteriorPlacedItems6 or InventoryType.HousingInteriorPlacedItems7 or InventoryType.HousingInteriorPlacedItems8)
        {
            return Loc.T("Housing Interior Placed Items");
        }
        if(inventoryItem.SortedContainer is InventoryType.HousingExteriorPlacedItems)
        {
            return Loc.T("Housing Exterior Placed Items");
        }

        return inventoryItem.SortedContainer.ToString();
    }
}