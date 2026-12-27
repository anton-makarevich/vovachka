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
}
