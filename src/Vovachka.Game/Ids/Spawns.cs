using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable spawn-point identifiers.</summary>
public static class Spawns
{
    /// <summary>Act I starting position in the hallway.</summary>
    public static readonly SpawnId HomeHallStart = new("spawn.home.hall.start");

    /// <summary>Hallway arrival from the bedroom.</summary>
    public static readonly SpawnId HomeHallFromBedroom = new("spawn.home.hall.from-bedroom");

    /// <summary>Hallway arrival from the living room.</summary>
    public static readonly SpawnId HomeHallFromLiving = new("spawn.home.hall.from-living");

    /// <summary>Hallway arrival from the corridor.</summary>
    public static readonly SpawnId HomeHallFromCorridor = new("spawn.home.hall.from-corridor");

    /// <summary>Bedroom arrival from the hallway.</summary>
    public static readonly SpawnId HomeBedroomFromHall = new("spawn.home.bedroom.from-hall");

    /// <summary>Living room arrival from the hallway.</summary>
    public static readonly SpawnId HomeLivingFromHall = new("spawn.home.living.from-hall");

    /// <summary>Corridor arrival from the hallway.</summary>
    public static readonly SpawnId HomeCorridorFromHall = new("spawn.home.corridor.from-hall");

    /// <summary>Street arrival from the hallway.</summary>
    public static readonly SpawnId StreetFromHall = new("spawn.street.from-hall");

    /// <summary>Street arrival from the shop exterior.</summary>
    public static readonly SpawnId StreetFromShop = new("spawn.street.from-shop");

    /// <summary>Street arrival from the bus stop.</summary>
    public static readonly SpawnId StreetFromBusStop = new("spawn.street.from-bus-stop");

    /// <summary>Shop exterior arrival from the street.</summary>
    public static readonly SpawnId ShopExteriorFromStreet = new("spawn.shop.exterior.from-street");

    /// <summary>Shop exterior arrival from the pharmacy exterior.</summary>
    public static readonly SpawnId ShopExteriorFromPharmacy = new("spawn.shop.exterior.from-pharmacy");

    /// <summary>Shop exterior arrival from the shop interior.</summary>
    public static readonly SpawnId ShopExteriorFromInterior = new("spawn.shop.exterior.from-interior");

    /// <summary>Pharmacy exterior arrival from the shop exterior.</summary>
    public static readonly SpawnId PharmacyExteriorFromShop = new("spawn.pharmacy.exterior.from-shop");

    /// <summary>Pharmacy exterior arrival from the pharmacy interior.</summary>
    public static readonly SpawnId PharmacyExteriorFromInterior = new("spawn.pharmacy.exterior.from-interior");

    /// <summary>Shop interior arrival from the shop exterior.</summary>
    public static readonly SpawnId ShopInteriorFromStreet = new("spawn.shop.interior.from-street");

    /// <summary>Pharmacy interior arrival from the pharmacy exterior.</summary>
    public static readonly SpawnId PharmacyInteriorFromStreet = new("spawn.pharmacy.interior.from-street");

    /// <summary>Bus stop arrival from the street.</summary>
    public static readonly SpawnId BusStopFromStreet = new("spawn.bus-stop.from-street");

    /// <summary>Village arrival from the bus.</summary>
    public static readonly SpawnId VillageFromBus = new("spawn.village.from-bus");

    /// <summary>Village arrival from Bekish yard.</summary>
    public static readonly SpawnId VillageFromBekishYard = new("spawn.village.from-bekish-yard");

    /// <summary>Village arrival from grandfather yard.</summary>
    public static readonly SpawnId VillageFromGrandfatherYard = new("spawn.village.from-grandfather-yard");

    /// <summary>Bekish yard arrival from the village.</summary>
    public static readonly SpawnId BekishYardFromVillage = new("spawn.bekish.yard.from-village");

    /// <summary>Grandfather yard arrival from the village.</summary>
    public static readonly SpawnId GrandfatherYardFromVillage = new("spawn.grandfather.yard.from-village");
}
