using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable scene event identifiers.</summary>
public static class SceneEvents
{
    /// <summary>Runs when the hero enters the street.</summary>
    public static readonly SceneEventId StreetEnter = new("event.street.enter");

    /// <summary>Starts the pursuit when entering the street with an active alarm.</summary>
    public static readonly SceneEventId StreetAlarm = new("event.street.alarm");

    /// <summary>Starts the pursuit when entering the shop exterior with an active alarm.</summary>
    public static readonly SceneEventId ShopExteriorAlarm = new("event.shop-exterior.alarm");

    /// <summary>Starts the pursuit when entering the pharmacy exterior with an active alarm.</summary>
    public static readonly SceneEventId PharmacyExteriorAlarm = new("event.pharmacy-exterior.alarm");

    /// <summary>Starts the pursuit when entering the shop interior with an active alarm.</summary>
    public static readonly SceneEventId ShopInteriorAlarm = new("event.shop-interior.alarm");

    /// <summary>Starts the pursuit when entering the pharmacy interior with an active alarm.</summary>
    public static readonly SceneEventId PharmacyInteriorAlarm = new("event.pharmacy-interior.alarm");

    /// <summary>Starts the pursuit when entering the bus stop with an active alarm.</summary>
    public static readonly SceneEventId BusStopAlarm = new("event.bus-stop.alarm");

    /// <summary>Transfers an active dog chase when entering the village.</summary>
    public static readonly SceneEventId VillageDogChase = new("event.village.dog-chase");

    /// <summary>Starts the dog encounter when entering Bekish yard.</summary>
    public static readonly SceneEventId BekishYardDogEnter = new("event.bekish-yard.dog-enter");

    /// <summary>Transfers an active dog chase when entering Bekish yard.</summary>
    public static readonly SceneEventId BekishYardDogChase = new("event.bekish-yard.dog-chase");

    /// <summary>Starts the win sequence when entering grandfather yard with the dog dead.</summary>
    public static readonly SceneEventId GrandfatherYardEnter = new("event.grandfather-yard.enter");
}
