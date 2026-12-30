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
}
