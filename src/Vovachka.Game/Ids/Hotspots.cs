using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable hotspot identifiers for Vovachka scenes.</summary>
public static class Hotspots
{
    /// <summary>Hallway wardrobe front.</summary>
    public static readonly HotspotId HallWardrobe = new("hotspot.hall.wardrobe");

    /// <summary>Open hallway wardrobe doors.</summary>
    public static readonly HotspotId HallWardrobeDoor = new("hotspot.hall.wardrobe.door");

    /// <summary>Hallway wardrobe interior containing the bag.</summary>
    public static readonly HotspotId HallWardrobeInterior = new("hotspot.hall.wardrobe.interior");

    /// <summary>Letter in the hallway.</summary>
    public static readonly HotspotId HallLetter = new("hotspot.hall.letter");

    /// <summary>Hallway exit to the bedroom.</summary>
    public static readonly HotspotId HallExitBedroom = new("hotspot.hall.exit.bedroom");

    /// <summary>Hallway exit to the living room.</summary>
    public static readonly HotspotId HallExitLiving = new("hotspot.hall.exit.living");

    /// <summary>Hallway exit to the corridor.</summary>
    public static readonly HotspotId HallExitCorridor = new("hotspot.hall.exit.corridor");

    /// <summary>Hallway exit to the street.</summary>
    public static readonly HotspotId HallExitStreet = new("hotspot.hall.exit.street");

    /// <summary>Hammer in the bedroom.</summary>
    public static readonly HotspotId BedroomHammer = new("hotspot.bedroom.hammer");

    /// <summary>Pencil that fell behind the bedroom table.</summary>
    public static readonly HotspotId BedroomPencil = new("hotspot.bedroom.pencil");

    /// <summary>Bedroom lamp switch.</summary>
    public static readonly HotspotId BedroomLamp = new("hotspot.bedroom.lamp");

    /// <summary>Bedroom exit to the hallway.</summary>
    public static readonly HotspotId BedroomExitHall = new("hotspot.bedroom.exit.hall");

    /// <summary>Closed living-room door.</summary>
    public static readonly HotspotId LivingDoor = new("hotspot.living.door");

    /// <summary>Open living-room door overlay.</summary>
    public static readonly HotspotId LivingDoorClose = new("hotspot.living.door.close");

    /// <summary>Key revealed by the open living-room door.</summary>
    public static readonly HotspotId LivingKey = new("hotspot.living.key");

    /// <summary>Wallet in the living room.</summary>
    public static readonly HotspotId LivingWallet = new("hotspot.living.wallet");

    /// <summary>Living-room exit to the hallway.</summary>
    public static readonly HotspotId LivingExitHall = new("hotspot.living.exit.hall");

    /// <summary>Corridor toilet.</summary>
    public static readonly HotspotId CorridorToilet = new("hotspot.corridor.toilet");

    /// <summary>Corridor bath.</summary>
    public static readonly HotspotId CorridorBath = new("hotspot.corridor.bath");

    /// <summary>Corridor kitchen.</summary>
    public static readonly HotspotId CorridorKitchen = new("hotspot.corridor.kitchen");

    /// <summary>Corridor exit to the hallway.</summary>
    public static readonly HotspotId CorridorExitHall = new("hotspot.corridor.exit.hall");

    /// <summary>Closed hallway wardrobe right panel.</summary>
    public static readonly HotspotId HallWardrobePanel = new("hotspot.hall.wardrobe.panel");

    /// <summary>Hallway shelf and boxes above the wardrobe.</summary>
    public static readonly HotspotId HallShelf = new("hotspot.hall.shelf");

    /// <summary>Hallway floor.</summary>
    public static readonly HotspotId HallFloor = new("hotspot.hall.floor");

    /// <summary>Hanger inside the open hallway wardrobe.</summary>
    public static readonly HotspotId HallWardrobeHanger = new("hotspot.hall.wardrobe.hanger");

    /// <summary>Mirror inside the open hallway wardrobe.</summary>
    public static readonly HotspotId HallWardrobeMirror = new("hotspot.hall.wardrobe.mirror");

    /// <summary>Bedroom wardrobe with clothes.</summary>
    public static readonly HotspotId BedroomWardrobe = new("hotspot.bedroom.wardrobe");

    /// <summary>Bedroom table.</summary>
    public static readonly HotspotId BedroomTable = new("hotspot.bedroom.table");

    /// <summary>Bedroom lamp switch.</summary>
    public static readonly HotspotId BedroomLampSwitch = new("hotspot.bedroom.lamp.switch");

    /// <summary>Book on the bedroom table.</summary>
    public static readonly HotspotId BedroomBook = new("hotspot.bedroom.book");

    /// <summary>Bedroom floor.</summary>
    public static readonly HotspotId BedroomFloor = new("hotspot.bedroom.floor");

    /// <summary>Father's portrait on the living-room wall.</summary>
    public static readonly HotspotId LivingPortrait = new("hotspot.living.portrait");

    /// <summary>Living-room clock.</summary>
    public static readonly HotspotId LivingClock = new("hotspot.living.clock");

    /// <summary>Living-room TV.</summary>
    public static readonly HotspotId LivingTv = new("hotspot.living.tv");

    /// <summary>Living-room foreground table.</summary>
    public static readonly HotspotId LivingTable = new("hotspot.living.table");

    /// <summary>Living-room table-book.</summary>
    public static readonly HotspotId LivingTableBook = new("hotspot.living.table-book");

    /// <summary>Living-room floor.</summary>
    public static readonly HotspotId LivingFloor = new("hotspot.living.floor");

    /// <summary>Living-room foreground floor on the left.</summary>
    public static readonly HotspotId LivingForegroundLeft = new("hotspot.living.foreground.left");

    /// <summary>Living-room foreground floor on the right.</summary>
    public static readonly HotspotId LivingForegroundRight = new("hotspot.living.foreground.right");

    /// <summary>Hero reflection in the open living-room door.</summary>
    public static readonly HotspotId LivingDoorMirror = new("hotspot.living.door.mirror");

    /// <summary>Open corridor toilet door.</summary>
    public static readonly HotspotId CorridorToiletDoor = new("hotspot.corridor.toilet.door");

    /// <summary>Corridor toilet seat inside the open toilet.</summary>
    public static readonly HotspotId CorridorToiletSeat = new("hotspot.corridor.toilet.seat");

    /// <summary>Corridor light switch.</summary>
    public static readonly HotspotId CorridorLightSwitch = new("hotspot.corridor.light-switch");

    /// <summary>Corridor floor.</summary>
    public static readonly HotspotId CorridorFloor = new("hotspot.corridor.floor");

    /// <summary>Street sidewalk.</summary>
    public static readonly HotspotId StreetSidewalk = new("hotspot.street.sidewalk");

    /// <summary>Street left neighbor window.</summary>
    public static readonly HotspotId StreetWindowLeft = new("hotspot.street.window.left");

    /// <summary>Street middle neighbor window.</summary>
    public static readonly HotspotId StreetWindowMiddle = new("hotspot.street.window.middle");

    /// <summary>Street right neighbor window.</summary>
    public static readonly HotspotId StreetWindowRight = new("hotspot.street.window.right");

    /// <summary>Broken street left window overlay.</summary>
    public static readonly HotspotId StreetWindowLeftBroken = new("hotspot.street.window.left.broken");

    /// <summary>Broken street middle window overlay.</summary>
    public static readonly HotspotId StreetWindowMiddleBroken = new("hotspot.street.window.middle.broken");

    /// <summary>Broken street right window overlay.</summary>
    public static readonly HotspotId StreetWindowRightBroken = new("hotspot.street.window.right.broken");

    /// <summary>Hero's apartment entrance.</summary>
    public static readonly HotspotId StreetHomeEntrance = new("hotspot.street.home-entrance");

    /// <summary>Street house wall.</summary>
    public static readonly HotspotId StreetHouse = new("hotspot.street.house");

    /// <summary>Street upper wall and roofline.</summary>
    public static readonly HotspotId StreetHouseWall = new("hotspot.street.house-wall");

    /// <summary>Street roof or wall detail.</summary>
    public static readonly HotspotId StreetHouseDetail = new("hotspot.street.house-detail");

    /// <summary>Street right sidewalk exit to the shop.</summary>
    public static readonly HotspotId StreetExitShop = new("hotspot.street.exit.shop");

    /// <summary>Street left sidewalk exit to the bus stop.</summary>
    public static readonly HotspotId StreetExitBusStop = new("hotspot.street.exit.bus-stop");

    /// <summary>Shop exterior sidewalk.</summary>
    public static readonly HotspotId ShopExteriorSidewalk = new("hotspot.shop-exterior.sidewalk");

    /// <summary>Shop exterior left exit to the street.</summary>
    public static readonly HotspotId ShopExteriorExitStreet = new("hotspot.shop-exterior.exit.street");

    /// <summary>Shop exterior right exit to the pharmacy.</summary>
    public static readonly HotspotId ShopExteriorExitPharmacy = new("hotspot.shop-exterior.exit.pharmacy");

    /// <summary>Shop entrance door.</summary>
    public static readonly HotspotId ShopExteriorEntrance = new("hotspot.shop-exterior.entrance");

    /// <summary>Shop opening hours notice.</summary>
    public static readonly HotspotId ShopExteriorNotice = new("hotspot.shop-exterior.notice");

    /// <summary>Shop exterior right neighbor window.</summary>
    public static readonly HotspotId ShopExteriorWindow = new("hotspot.shop-exterior.window");

    /// <summary>Shop exterior broken neighbor window overlay.</summary>
    public static readonly HotspotId ShopExteriorWindowBroken = new("hotspot.shop-exterior.window.broken");

    /// <summary>Shop facade window.</summary>
    public static readonly HotspotId ShopExteriorShopWindow = new("hotspot.shop-exterior.shop-window");

    /// <summary>Shop exterior broken facade window overlay.</summary>
    public static readonly HotspotId ShopExteriorShopWindowBroken = new("hotspot.shop-exterior.shop-window.broken");

    /// <summary>Shop exterior house wall.</summary>
    public static readonly HotspotId ShopExteriorHouse = new("hotspot.shop-exterior.house");

    /// <summary>Shop exterior upper wall.</summary>
    public static readonly HotspotId ShopExteriorWall = new("hotspot.shop-exterior.wall");

    /// <summary>Shop exterior left building face.</summary>
    public static readonly HotspotId ShopExteriorSide = new("hotspot.shop-exterior.side");

    /// <summary>Shop exterior goods sign.</summary>
    public static readonly HotspotId ShopExteriorGoods = new("hotspot.shop-exterior.goods");

    /// <summary>Pharmacy exterior sidewalk.</summary>
    public static readonly HotspotId PharmacyExteriorSidewalk = new("hotspot.pharmacy-exterior.sidewalk");

    /// <summary>Pharmacy exterior left exit to the shop.</summary>
    public static readonly HotspotId PharmacyExteriorExitShop = new("hotspot.pharmacy-exterior.exit.shop");

    /// <summary>Pharmacy entrance door.</summary>
    public static readonly HotspotId PharmacyExteriorEntrance = new("hotspot.pharmacy-exterior.entrance");

    /// <summary>Pharmacy facade window.</summary>
    public static readonly HotspotId PharmacyExteriorWindow = new("hotspot.pharmacy-exterior.window");

    /// <summary>Pharmacy exterior broken window overlay.</summary>
    public static readonly HotspotId PharmacyExteriorWindowBroken = new("hotspot.pharmacy-exterior.window.broken");

    /// <summary>Pharmacy sign.</summary>
    public static readonly HotspotId PharmacyExteriorSign = new("hotspot.pharmacy-exterior.sign");

    /// <summary>Pharmacy opening hours notice.</summary>
    public static readonly HotspotId PharmacyExteriorNotice = new("hotspot.pharmacy-exterior.notice");

    /// <summary>Pharmacy exterior large building face.</summary>
    public static readonly HotspotId PharmacyExteriorBuilding = new("hotspot.pharmacy-exterior.building");

    /// <summary>Pharmacy exterior middle building face.</summary>
    public static readonly HotspotId PharmacyExteriorBuildingMiddle = new("hotspot.pharmacy-exterior.building-middle");

    /// <summary>Pharmacy exterior narrow building face.</summary>
    public static readonly HotspotId PharmacyExteriorBuildingSide = new("hotspot.pharmacy-exterior.building-side");

    /// <summary>Shop interior bread pickup.</summary>
    public static readonly HotspotId ShopInteriorBread = new("hotspot.shop-interior.bread");

    /// <summary>Shop interior baton pickup.</summary>
    public static readonly HotspotId ShopInteriorBaton = new("hotspot.shop-interior.baton");

    /// <summary>Shop interior cola pickup.</summary>
    public static readonly HotspotId ShopInteriorCola = new("hotspot.shop-interior.cola");

    /// <summary>Shop interior milk pickup.</summary>
    public static readonly HotspotId ShopInteriorMilk = new("hotspot.shop-interior.milk");

    /// <summary>Shop interior sausage pickup.</summary>
    public static readonly HotspotId ShopInteriorSausage = new("hotspot.shop-interior.sausage");

    /// <summary>Shop interior broken window overlay.</summary>
    public static readonly HotspotId ShopInteriorWindowBroken = new("hotspot.shop-interior.window.broken");

    /// <summary>Shop interior sausage counter.</summary>
    public static readonly HotspotId ShopInteriorSausageCounter = new("hotspot.shop-interior.sausage-counter");

    /// <summary>Shop interior bread label.</summary>
    public static readonly HotspotId ShopInteriorBreadLabel = new("hotspot.shop-interior.bread-label");

    /// <summary>Shop interior drinks label.</summary>
    public static readonly HotspotId ShopInteriorDrinksLabel = new("hotspot.shop-interior.drinks-label");

    /// <summary>Shop interior sausage label.</summary>
    public static readonly HotspotId ShopInteriorSausageLabel = new("hotspot.shop-interior.sausage-label");

    /// <summary>Shop interior moonshine shelf.</summary>
    public static readonly HotspotId ShopInteriorMoonshine = new("hotspot.shop-interior.moonshine");

    /// <summary>Shop interior bread sign.</summary>
    public static readonly HotspotId ShopInteriorBreadSign = new("hotspot.shop-interior.bread-sign");

    /// <summary>Shop interior baton sign.</summary>
    public static readonly HotspotId ShopInteriorBatonSign = new("hotspot.shop-interior.baton-sign");

    /// <summary>Shop interior floor.</summary>
    public static readonly HotspotId ShopInteriorFloor = new("hotspot.shop-interior.floor");

    /// <summary>Shop interior exit to the street.</summary>
    public static readonly HotspotId ShopInteriorExit = new("hotspot.shop-interior.exit");

    /// <summary>Shop interior street window.</summary>
    public static readonly HotspotId ShopInteriorWindow = new("hotspot.shop-interior.window");

    /// <summary>Shop interior cash register.</summary>
    public static readonly HotspotId ShopInteriorRegister = new("hotspot.shop-interior.register");

    /// <summary>Shop keeper counter.</summary>
    public static readonly HotspotId ShopInteriorCashier = new("hotspot.shop-interior.cashier");

    /// <summary>Pharmacy interior vitamins pickup.</summary>
    public static readonly HotspotId PharmacyInteriorVitamins = new("hotspot.pharmacy-interior.vitamins");

    /// <summary>Pharmacy interior aspirin pickup.</summary>
    public static readonly HotspotId PharmacyInteriorAspirin = new("hotspot.pharmacy-interior.aspirin");

    /// <summary>Pharmacy interior sleeping pills pickup.</summary>
    public static readonly HotspotId PharmacyInteriorPills = new("hotspot.pharmacy.pills");

    /// <summary>Pharmacy interior broken glass cabinet overlay.</summary>
    public static readonly HotspotId PharmacyInteriorCabinetBroken = new("hotspot.pharmacy-interior.cabinet.broken");

    /// <summary>Pharmacy interior glass cabinet.</summary>
    public static readonly HotspotId PharmacyInteriorCabinet = new("hotspot.pharmacy.glass");


    /// <summary>Pharmacy interior exit to the street.</summary>
    public static readonly HotspotId PharmacyInteriorExit = new("hotspot.pharmacy-interior.exit");

    /// <summary>Pharmacy interior floor.</summary>
    public static readonly HotspotId PharmacyInteriorFloor = new("hotspot.pharmacy-interior.floor");

    /// <summary>Pharmacy interior cashier counter.</summary>
    public static readonly HotspotId PharmacyInteriorCashier = new("hotspot.pharmacy-interior.cashier");

    /// <summary>Pharmacy interior cabinet warning sign.</summary>
    public static readonly HotspotId PharmacyInteriorCabinetSign = new("hotspot.pharmacy-interior.cabinet-sign");

    /// <summary>Pharmacy interior aspirin sign.</summary>
    public static readonly HotspotId PharmacyInteriorAspirinSign = new("hotspot.pharmacy-interior.aspirin-sign");

    /// <summary>Pharmacy interior vitamins sign.</summary>
    public static readonly HotspotId PharmacyInteriorVitaminsSign = new("hotspot.pharmacy-interior.vitamins-sign");

    /// <summary>Pharmacy interior vitamins label.</summary>
    public static readonly HotspotId PharmacyInteriorVitaminsLabel = new("hotspot.pharmacy-interior.vitamins-label");

    /// <summary>Pharmacy interior medicine label.</summary>
    public static readonly HotspotId PharmacyInteriorMedicineLabel = new("hotspot.pharmacy-interior.medicine-label");

    /// <summary>Pharmacy interior cash register.</summary>
    public static readonly HotspotId PharmacyInteriorRegister = new("hotspot.pharmacy-interior.register");

    /// <summary>Bus stop sidewalk.</summary>
    public static readonly HotspotId BusStopSidewalk = new("hotspot.bus-stop.sidewalk");

    /// <summary>Bus stop exit to the street.</summary>
    public static readonly HotspotId BusStopExitStreet = new("hotspot.bus-stop.exit.street");

    /// <summary>Bus ticket window.</summary>
    public static readonly HotspotId BusStopTicketWindow = new("hotspot.bus-stop.ticket-window");

    /// <summary>Bus stop sign.</summary>
    public static readonly HotspotId BusStopSign = new("hotspot.bus-stop.sign");

    /// <summary>Bus stop schedule.</summary>
    public static readonly HotspotId BusStopSchedule = new("hotspot.bus-stop.schedule");

    /// <summary>Bus stop information board.</summary>
    public static readonly HotspotId BusStopInformation = new("hotspot.bus-stop.information");

    /// <summary>Bus stop suburban sign.</summary>
    public static readonly HotspotId BusStopSuburbanLabel = new("hotspot.bus-stop.suburban-label");

    /// <summary>Bus stop ticket booth label.</summary>
    public static readonly HotspotId BusStopTicketLabel = new("hotspot.bus-stop.ticket-label");

    /// <summary>Bus stop right fence inscription.</summary>
    public static readonly HotspotId BusStopFenceInscription = new("hotspot.bus-stop.fence-inscription");

    /// <summary>Bus stop left wooden fence.</summary>
    public static readonly HotspotId BusStopFenceLeft = new("hotspot.bus-stop.fence-left");

    /// <summary>Bus stop wooden fence panel.</summary>
    public static readonly HotspotId BusStopFencePanel = new("hotspot.bus-stop.fence-panel");

    /// <summary>Bus stop wooden fence section.</summary>
    public static readonly HotspotId BusStopFenceSection = new("hotspot.bus-stop.fence-section");

    /// <summary>Stick with nails pickup in the village.</summary>
    public static readonly HotspotId VillageStick = new("hotspot.village.stick");

    /// <summary>Village road and floor.</summary>
    public static readonly HotspotId VillageRoad = new("hotspot.village.road");

    /// <summary>Village exit to Bekish yard.</summary>
    public static readonly HotspotId VillageExitBekish = new("hotspot.village.exit.bekish");

    /// <summary>Village exit to grandfather yard.</summary>
    public static readonly HotspotId VillageExitGrandfather = new("hotspot.village.exit.grandfather");

    /// <summary>Village fence.</summary>
    public static readonly HotspotId VillageFence = new("hotspot.village.fence");

    /// <summary>Village field strip.</summary>
    public static readonly HotspotId VillageField = new("hotspot.village.field");

    /// <summary>Village field left edge.</summary>
    public static readonly HotspotId VillageFieldEdge = new("hotspot.village.field-edge");

    /// <summary>Village bushes.</summary>
    public static readonly HotspotId VillageBushes = new("hotspot.village.bushes");

    /// <summary>Black tower in the village.</summary>
    public static readonly HotspotId VillageTower = new("hotspot.village.tower");

    /// <summary>Village forest edge.</summary>
    public static readonly HotspotId VillageForest = new("hotspot.village.forest");

    /// <summary>Bekish's pear tree in the village.</summary>
    public static readonly HotspotId VillagePear = new("hotspot.village.pear");

    /// <summary>Village power pole.</summary>
    public static readonly HotspotId VillagePole = new("hotspot.village.pole");

    /// <summary>Varoni sign in the village.</summary>
    public static readonly HotspotId VillageSignVaroni = new("hotspot.village.sign.varoni");

    /// <summary>Bekish sign in the village.</summary>
    public static readonly HotspotId VillageSignBekish = new("hotspot.village.sign.bekish");

    /// <summary>Grandfather sign in the village.</summary>
    public static readonly HotspotId VillageSignGrandfather = new("hotspot.village.sign.grandfather");

    /// <summary>Bekish yard floor.</summary>
    public static readonly HotspotId BekishYardFloor = new("hotspot.bekish-yard.floor");

    /// <summary>Bekish yard exit to village.</summary>
    public static readonly HotspotId BekishYardExitVillage = new("hotspot.bekish-yard.exit.village");

    /// <summary>Bekish yard gate.</summary>
    public static readonly HotspotId BekishGate = new("hotspot.bekish-yard.gate");

    /// <summary>Bekish cellar.</summary>
    public static readonly HotspotId BekishCellar = new("hotspot.bekish-yard.cellar");

    /// <summary>Bekish yard fence.</summary>
    public static readonly HotspotId BekishFence = new("hotspot.bekish-yard.fence");

    /// <summary>Bekish pear tree.</summary>
    public static readonly HotspotId BekishPear = new("hotspot.bekish-yard.pear");

    /// <summary>Yas house.</summary>
    public static readonly HotspotId BekishYasHouse = new("hotspot.bekish-yard.yas-house");

    /// <summary>Bekish house.</summary>
    public static readonly HotspotId BekishHouse = new("hotspot.bekish-yard.house");

    /// <summary>Bekish house door.</summary>
    public static readonly HotspotId BekishHouseDoor = new("hotspot.bekish-yard.house-door");

    /// <summary>Grandfather yard path.</summary>
    public static readonly HotspotId GrandfatherYardPath = new("hotspot.grandfather-yard.path");

    /// <summary>Grandfather yard exit to village.</summary>
    public static readonly HotspotId GrandfatherYardExitVillage = new("hotspot.grandfather-yard.exit.village");

    /// <summary>Grandfather house entrance.</summary>
    public static readonly HotspotId GrandfatherHouseEntrance = new("hotspot.grandfather-yard.house-entrance");

    /// <summary>Grandfather house front.</summary>
    public static readonly HotspotId GrandfatherHouse = new("hotspot.grandfather-yard.house");

    /// <summary>Grandfather house right side.</summary>
    public static readonly HotspotId GrandfatherHouseRight = new("hotspot.grandfather-yard.house-right");

    /// <summary>Grandfather house roof.</summary>
    public static readonly HotspotId GrandfatherHouseRoof = new("hotspot.grandfather-yard.house-roof");

    /// <summary>Grandfather house antenna.</summary>
    public static readonly HotspotId GrandfatherAntenna = new("hotspot.grandfather-yard.antenna");

    /// <summary>Grandfather yard bushes.</summary>
    public static readonly HotspotId GrandfatherBushes = new("hotspot.grandfather-yard.bushes");

    /// <summary>Grandfather yard field.</summary>
    public static readonly HotspotId GrandfatherField = new("hotspot.grandfather-yard.field");

    /// <summary>Grandfather yard tower.</summary>
    public static readonly HotspotId GrandfatherTower = new("hotspot.grandfather-yard.tower");

    /// <summary>Grandfather yard fence.</summary>
    public static readonly HotspotId GrandfatherFence = new("hotspot.grandfather-yard.fence");

    /// <summary>Grandfather yard left area.</summary>
    public static readonly HotspotId GrandfatherYardLeft = new("hotspot.grandfather-yard.yard-left");

    /// <summary>Grandfather yard middle area.</summary>
    public static readonly HotspotId GrandfatherYardMiddle = new("hotspot.grandfather-yard.yard-middle");

    /// <summary>Grandfather yard middle road.</summary>
    public static readonly HotspotId GrandfatherRoadMiddle = new("hotspot.grandfather-yard.road-middle");

    /// <summary>Grandfather yard road connector.</summary>
    public static readonly HotspotId GrandfatherRoadConnector = new("hotspot.grandfather-yard.road-connector");

    /// <summary>Grandfather yard flowers.</summary>
    public static readonly HotspotId GrandfatherFlowers = new("hotspot.grandfather-yard.flowers");
}
