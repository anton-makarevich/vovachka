using Sanet.Quest;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable hotspot identifiers for the Act I rooms.</summary>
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

    /// <summary>Bedroom lamp switch.</summary>
    public static readonly HotspotId BedroomLamp = new("hotspot.bedroom.lamp");

    /// <summary>Bedroom exit to the hallway.</summary>
    public static readonly HotspotId BedroomExitHall = new("hotspot.bedroom.exit.hall");

    /// <summary>Closed living-room cabinet.</summary>
    public static readonly HotspotId LivingCabinet = new("hotspot.living.cabinet");

    /// <summary>Open living-room cabinet overlay.</summary>
    public static readonly HotspotId LivingCabinetClose = new("hotspot.living.cabinet.close");

    /// <summary>Key inside the living-room cabinet.</summary>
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
}
