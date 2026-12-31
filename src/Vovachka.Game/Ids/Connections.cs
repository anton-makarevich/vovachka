using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable canonical scene connection identifiers.</summary>
public static class Connections
{
    /// <summary>Hallway to bedroom.</summary>
    public static readonly SceneConnectionId HallToBedroom = new("connection.hall.bedroom");

    /// <summary>Bedroom to hallway.</summary>
    public static readonly SceneConnectionId BedroomToHall = new("connection.bedroom.hall");

    /// <summary>Hallway to living room.</summary>
    public static readonly SceneConnectionId HallToLiving = new("connection.hall.living");

    /// <summary>Living room to hallway.</summary>
    public static readonly SceneConnectionId LivingToHall = new("connection.living.hall");

    /// <summary>Hallway to corridor.</summary>
    public static readonly SceneConnectionId HallToCorridor = new("connection.hall.corridor");

    /// <summary>Corridor to hallway.</summary>
    public static readonly SceneConnectionId CorridorToHall = new("connection.corridor.hall");

    /// <summary>Hallway to street, gated by the key and wardrobe state.</summary>
    public static readonly SceneConnectionId HallToStreet = new("connection.hall.street");

    /// <summary>Street to shop exterior.</summary>
    public static readonly SceneConnectionId StreetToShopExterior = new("connection.street.shop-exterior");

    /// <summary>Shop exterior to street.</summary>
    public static readonly SceneConnectionId ShopExteriorToStreet = new("connection.shop-exterior.street");

    /// <summary>Shop exterior to pharmacy exterior.</summary>
    public static readonly SceneConnectionId ShopExteriorToPharmacyExterior = new("connection.shop-exterior.pharmacy-exterior");

    /// <summary>Pharmacy exterior to shop exterior.</summary>
    public static readonly SceneConnectionId PharmacyExteriorToShopExterior = new("connection.pharmacy-exterior.shop-exterior");

    /// <summary>Shop exterior to shop interior.</summary>
    public static readonly SceneConnectionId ShopExteriorToShopInterior = new("connection.shop-exterior.shop-interior");

    /// <summary>Shop interior to shop exterior.</summary>
    public static readonly SceneConnectionId ShopInteriorToShopExterior = new("connection.shop-interior.shop-exterior");

    /// <summary>Pharmacy exterior to pharmacy interior.</summary>
    public static readonly SceneConnectionId PharmacyExteriorToPharmacyInterior = new("connection.pharmacy-exterior.pharmacy-interior");

    /// <summary>Pharmacy interior to pharmacy exterior.</summary>
    public static readonly SceneConnectionId PharmacyInteriorToPharmacyExterior = new("connection.pharmacy-interior.pharmacy-exterior");

    /// <summary>Street to bus stop.</summary>
    public static readonly SceneConnectionId StreetToBusStop = new("connection.street.bus-stop");

    /// <summary>Bus stop to street.</summary>
    public static readonly SceneConnectionId BusStopToStreet = new("connection.bus-stop.street");

    /// <summary>Bus stop to village.</summary>
    public static readonly SceneConnectionId BusStopToVillage = new("connection.bus-stop.village");

    /// <summary>Village to Bekish yard.</summary>
    public static readonly SceneConnectionId VillageToBekishYard = new("connection.village.bekish-yard");

    /// <summary>Village to grandfather yard.</summary>
    public static readonly SceneConnectionId VillageToGrandfatherYard = new("connection.village.grandfather-yard");

    /// <summary>Bekish yard to village.</summary>
    public static readonly SceneConnectionId BekishYardToVillage = new("connection.bekish-yard.village");

    /// <summary>Grandfather yard to village.</summary>
    public static readonly SceneConnectionId GrandfatherYardToVillage = new("connection.grandfather-yard.village");
}
