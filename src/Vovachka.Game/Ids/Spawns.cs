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
}
