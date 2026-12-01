using AllaganLib.GameSheets.Model;
using CriticalCommonLib.Crafting;
using CriticalCommonLib.Enums;
using CriticalCommonLib.Extensions;
using CriticalCommonLib.Models;

namespace InventoryTools.Extensions;

// CriticalCommonLib's inventory and venture names, given literals here so the catalog can translate them where
// InventoryTools draws them. Each method returns exactly what CriticalCommonLib returns while the language is not tw.
// Sorting, filtering and saved values keep calling CriticalCommonLib directly.
internal static class InventoryNames
{
    public static string Name(InventoryCategory value) => value switch
    {
        InventoryCategory.CharacterBags => Loc.T("Bags"),
        InventoryCategory.CharacterSaddleBags => Loc.T("Saddle Bags"),
        InventoryCategory.CharacterPremiumSaddleBags => Loc.T("Premium Saddle Bags"),
        InventoryCategory.FreeCompanyBags => Loc.T("Free Company Bags"),
        InventoryCategory.CharacterArmoryChest => Loc.T("Armoury Chest"),
        InventoryCategory.GlamourChest => Loc.T("Glamour Chest"),
        InventoryCategory.CharacterEquipped => Loc.T("Equipped"),
        InventoryCategory.Armoire => Loc.T("Armoire"),
        InventoryCategory.RetainerBags => Loc.T("Bags"),
        InventoryCategory.RetainerMarket => Loc.T("Market"),
        InventoryCategory.Currency => Loc.T("Currency"),
        InventoryCategory.Crystals => Loc.T("Crystals"),
        InventoryCategory.HousingExteriorAppearance => Loc.T("Housing Exterior Appearance"),
        InventoryCategory.HousingExteriorItems => Loc.T("Housing Exterior Items"),
        InventoryCategory.HousingExteriorStoreroom => Loc.T("Housing Exterior Storeroom"),
        InventoryCategory.HousingInteriorAppearance => Loc.T("Housing Interior Appearance"),
        InventoryCategory.HousingInteriorItems => Loc.T("Housing Interior Items"),
        InventoryCategory.HousingInteriorStoreroom => Loc.T("Housing Interior Storeroom"),
        InventoryCategory.RetainerEquipped => Loc.T("Equipped"),
        _ => value.FormattedName(),
    };

    public static string Name(InventoryType value) => value switch
    {
        InventoryType.Bag0 => Loc.T("Main Bags - 1"),
        InventoryType.Bag1 => Loc.T("Main Bags - 2"),
        InventoryType.Bag2 => Loc.T("Main Bags - 3"),
        InventoryType.Bag3 => Loc.T("Main Bags - 4"),
        InventoryType.GearSet0 => Loc.T("Gearset - 1"),
        InventoryType.GearSet1 => Loc.T("Gearset - 2"),
        InventoryType.Currency => Loc.T("Currency"),
        InventoryType.Crystal => Loc.T("Crystal"),
        InventoryType.Mail => Loc.T("Mail"),
        InventoryType.KeyItem => Loc.T("Key Item"),
        InventoryType.HandIn => Loc.T("Hand-in"),
        InventoryType.DamagedGear => Loc.T("Damaged Gear"),
        InventoryType.Examine => Loc.T("Examine"),
        InventoryType.Armoire => Loc.T("Armoire"),
        InventoryType.GlamourChest => Loc.T("Glamour Chest"),
        InventoryType.FreeCompanyCurrency => Loc.T("Free Company Currency"),
        InventoryType.ArmoryOff => Loc.T("Armoury - Off Hand"),
        InventoryType.ArmoryHead => Loc.T("Armoury - Head"),
        InventoryType.ArmoryBody => Loc.T("Armoury - Body"),
        InventoryType.ArmoryHand => Loc.T("Armoury - Hand"),
        InventoryType.ArmoryWaist => Loc.T("Armoury - Waist"),
        InventoryType.ArmoryLegs => Loc.T("Armoury - Legs"),
        InventoryType.ArmoryFeet => Loc.T("Armoury - Feet"),
        InventoryType.ArmoryEar => Loc.T("Armoury - Ears"),
        InventoryType.ArmoryNeck => Loc.T("Armoury - Neck"),
        InventoryType.ArmoryWrist => Loc.T("Armoury - Wrist"),
        InventoryType.ArmoryRing => Loc.T("Armoury - Rings"),
        InventoryType.ArmorySoulCrystal => Loc.T("Armoury - Soul Crystals"),
        InventoryType.ArmoryMain => Loc.T("Armoury - Main Hand"),
        InventoryType.SaddleBag0 => Loc.T("Saddlebag - 1"),
        InventoryType.SaddleBag1 => Loc.T("Saddlebag - 2"),
        InventoryType.PremiumSaddleBag0 => Loc.T("Premium Saddlebag - 1"),
        InventoryType.PremiumSaddleBag1 => Loc.T("Premium Saddlebag - 2"),
        InventoryType.RetainerBag0 => Loc.T("Retainer Bag - 1"),
        InventoryType.RetainerBag1 => Loc.T("Retainer Bag - 2"),
        InventoryType.RetainerBag2 => Loc.T("Retainer Bag - 3"),
        InventoryType.RetainerBag3 => Loc.T("Retainer Bag - 4"),
        InventoryType.RetainerBag4 => Loc.T("Retainer Bag - 5"),
        InventoryType.RetainerBag5 => Loc.T("Retainer Bag - 6"),
        InventoryType.RetainerBag6 => Loc.T("Retainer Bag - 7"),
        InventoryType.RetainerEquippedGear => Loc.T("Retainer Equipped Gear"),
        InventoryType.RetainerGil => Loc.T("Retainer Gil"),
        InventoryType.RetainerCrystal => Loc.T("Retainer Crystal"),
        InventoryType.RetainerMarket => Loc.T("Retainer Market"),
        InventoryType.FreeCompanyBag0 => Loc.T("Free Company Bag - 1"),
        InventoryType.FreeCompanyBag1 => Loc.T("Free Company Bag - 2"),
        InventoryType.FreeCompanyBag2 => Loc.T("Free Company Bag - 3"),
        InventoryType.FreeCompanyBag3 => Loc.T("Free Company Bag - 4"),
        InventoryType.FreeCompanyBag4 => Loc.T("Free Company Bag - 5"),
        InventoryType.FreeCompanyBag5 => Loc.T("Free Company Bag - 6"),
        InventoryType.FreeCompanyBag6 => Loc.T("Free Company Bag - 7"),
        InventoryType.FreeCompanyBag7 => Loc.T("Free Company Bag - 8"),
        InventoryType.FreeCompanyBag8 => Loc.T("Free Company Bag - 9"),
        InventoryType.FreeCompanyBag9 => Loc.T("Free Company Bag - 10"),
        InventoryType.FreeCompanyBag10 => Loc.T("Free Company Bag - 11"),
        InventoryType.FreeCompanyGil => Loc.T("Free Company Bag - Gil"),
        InventoryType.FreeCompanyCrystal => Loc.T("Free Company Bag - Crystal"),
        InventoryType.HousingInteriorAppearance => Loc.T("House - Interior Appearance"),
        InventoryType.HousingInteriorPlacedItems1 => Loc.T("House - Interior Placed Items - 1"),
        InventoryType.HousingInteriorPlacedItems2 => Loc.T("House - Interior Placed Items - 2"),
        InventoryType.HousingInteriorPlacedItems3 => Loc.T("House - Interior Placed Items - 3"),
        InventoryType.HousingInteriorPlacedItems4 => Loc.T("House - Interior Placed Items - 4"),
        InventoryType.HousingInteriorPlacedItems5 => Loc.T("House - Interior Placed Items - 5"),
        InventoryType.HousingInteriorPlacedItems6 => Loc.T("House - Interior Placed Items - 6"),
        InventoryType.HousingInteriorPlacedItems7 => Loc.T("House - Interior Placed Items - 7"),
        InventoryType.HousingInteriorPlacedItems8 => Loc.T("House - Interior Placed Items - 8"),
        InventoryType.HousingInteriorStoreroom1 => Loc.T("House - Interior Storeroom - 1"),
        InventoryType.HousingInteriorStoreroom2 => Loc.T("House - Interior Storeroom - 2"),
        InventoryType.HousingInteriorStoreroom3 => Loc.T("House - Interior Storeroom - 3"),
        InventoryType.HousingInteriorStoreroom4 => Loc.T("House - Interior Storeroom - 4"),
        InventoryType.HousingInteriorStoreroom5 => Loc.T("House - Interior Storeroom - 5"),
        InventoryType.HousingInteriorStoreroom6 => Loc.T("House - Interior Storeroom - 6"),
        InventoryType.HousingInteriorStoreroom7 => Loc.T("House - Interior Storeroom - 7"),
        InventoryType.HousingInteriorStoreroom8 => Loc.T("House - Interior Storeroom - 8"),
        InventoryType.HousingExteriorAppearance => Loc.T("House - Exterior Appearance"),
        InventoryType.HousingExteriorPlacedItems => Loc.T("House - Exterior Placed Items"),
        InventoryType.HousingExteriorStoreroom => Loc.T("House - Exterior Storeroom"),
        _ => value.FormattedName(),
    };

    public static string Name(RetainerTaskType value) => value switch
    {
        RetainerTaskType.Botanist => Loc.T("Botany"),
        RetainerTaskType.FieldExploration => Loc.T("Field Exploration"),
        RetainerTaskType.HighlandExploration => Loc.T("Highland Exploration"),
        RetainerTaskType.WatersideExploration => Loc.T("Waterside Exploration"),
        RetainerTaskType.WoodlandExploration => Loc.T("Woodland Exploration"),
        RetainerTaskType.Fishing => Loc.T("Fishing"),
        RetainerTaskType.Hunting => Loc.T("Hunting"),
        RetainerTaskType.Mining => Loc.T("Mining"),
        RetainerTaskType.QuickExploration => Loc.T("Quick Exploration"),
        RetainerTaskType.Unknown => Loc.T("Unknown"),
        _ => value.FormattedName(),
    };

    public static string Name(CharacterRace value) => value switch
    {
        CharacterRace.Hyur => Loc.T("Hyur"),
        CharacterRace.Elezen => Loc.T("Elezen"),
        CharacterRace.Lalafell => Loc.T("Lalafell"),
        CharacterRace.Miqote => Loc.T("Miqote"),
        CharacterRace.Roegadyn => Loc.T("Roegadyn"),
        CharacterRace.AuRa => Loc.T("AuRa"),
        CharacterRace.Hrothgar => Loc.T("Hrothgar"),
        CharacterRace.Viera => Loc.T("Viera"),
        _ => value.ToString(),
    };

    public static string Name(CharacterSex value) => value switch
    {
        CharacterSex.Male => Loc.T("Male"),
        CharacterSex.Female => Loc.T("Female"),
        CharacterSex.Either => Loc.T("Either"),
        CharacterSex.MaleOnly => Loc.T("MaleOnly"),
        CharacterSex.FemaleOnly => Loc.T("FemaleOnly"),
        _ => value.ToString(),
    };

    public static string Name(CraftGroupType value) => value switch
    {
        CraftGroupType.Crystals => Loc.T("Crystals"),
        CraftGroupType.Currency => Loc.T("Currency"),
        CraftGroupType.Output => Loc.T("Output"),
        CraftGroupType.Precraft => Loc.T("Precraft"),
        CraftGroupType.EverythingElse => Loc.T("Gather/Buy"),
        CraftGroupType.Retrieve => Loc.T("Retrieve"),
        CraftGroupType.HouseVendors => Loc.T("House Vendor"),
        _ => value.FormattedName(),
    };

    public static string DetailedName(InventoryCategory value) => value switch
    {
        InventoryCategory.CharacterBags => Loc.T("Character Bags"),
        InventoryCategory.CharacterSaddleBags => Loc.T("Saddle Bags"),
        InventoryCategory.CharacterPremiumSaddleBags => Loc.T("Premium Saddle Bags"),
        InventoryCategory.FreeCompanyBags => Loc.T("Free Company Bags"),
        InventoryCategory.CharacterArmoryChest => Loc.T("Armoury Chest"),
        InventoryCategory.GlamourChest => Loc.T("Glamour Chest"),
        InventoryCategory.CharacterEquipped => Loc.T("Character Equipped"),
        InventoryCategory.Armoire => Loc.T("Armoire"),
        InventoryCategory.RetainerBags => Loc.T("Retainer Bags"),
        InventoryCategory.RetainerMarket => Loc.T("Retainer Market"),
        InventoryCategory.Currency => Loc.T("Currency"),
        InventoryCategory.Crystals => Loc.T("Crystals"),
        InventoryCategory.HousingExteriorAppearance => Loc.T("Housing Exterior Appearance"),
        InventoryCategory.HousingExteriorItems => Loc.T("Housing Exterior Items"),
        InventoryCategory.HousingExteriorStoreroom => Loc.T("Housing Exterior Storeroom"),
        InventoryCategory.HousingInteriorAppearance => Loc.T("Housing Interior Appearance"),
        InventoryCategory.HousingInteriorItems => Loc.T("Housing Interior Items"),
        InventoryCategory.HousingInteriorStoreroom => Loc.T("Housing Interior Storeroom"),
        InventoryCategory.RetainerEquipped => Loc.T("Retainer Equipped"),
        _ => value.FormattedDetailedName(),
    };
}
