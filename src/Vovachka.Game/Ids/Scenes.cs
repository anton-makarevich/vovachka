using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable scene identifiers for the Vovachka world.</summary>
public static class Scenes
{
    /// <summary>Hallway in the hero's home.</summary>
    public static readonly SceneId HomeHall = new("scene.home.hall");

    /// <summary>Hero's bedroom.</summary>
    public static readonly SceneId HomeBedroom = new("scene.home.bedroom");

    /// <summary>Living room.</summary>
    public static readonly SceneId HomeLiving = new("scene.home.living");

    /// <summary>Corridor with bath, toilet and kitchen.</summary>
    public static readonly SceneId HomeCorridor = new("scene.home.corridor");

    /// <summary>Street in Act II.</summary>
    public static readonly SceneId Street = new("scene.street");

    /// <summary>Food shop exterior.</summary>
    public static readonly SceneId ShopExterior = new("scene.shop.exterior");

    /// <summary>Pharmacy exterior.</summary>
    public static readonly SceneId PharmacyExterior = new("scene.pharmacy.exterior");

    /// <summary>Food shop interior.</summary>
    public static readonly SceneId ShopInterior = new("scene.shop.interior");

    /// <summary>Pharmacy interior.</summary>
    public static readonly SceneId PharmacyInterior = new("scene.pharmacy.interior");

    /// <summary>Bus stop.</summary>
    public static readonly SceneId BusStop = new("scene.bus-stop");

    /// <summary>Village arrival scene for Act III.</summary>
    public static readonly SceneId Village = new("scene.village");
}
