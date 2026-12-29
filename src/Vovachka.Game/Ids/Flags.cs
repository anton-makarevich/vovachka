using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Stable story flag identifiers.</summary>
public static class Flags
{
    /// <summary>Whether the hallway wardrobe is open.</summary>
    public static readonly FlagId HallWardrobeOpen = new("flag.hall.wardrobe.open");

    /// <summary>Whether the hero has taken the bag.</summary>
    public static readonly FlagId BagAcquired = new("flag.bag.acquired");

    /// <summary>Whether the hero has used the toilet.</summary>
    public static readonly FlagId ToiletDone = new("flag.toilet.done");

    /// <summary>Whether the bedroom lamp is on.</summary>
    public static readonly FlagId BedroomLampOn = new("flag.bedroom.lamp.on");

    /// <summary>Whether the living-room cabinet overlay is open.</summary>
    public static readonly FlagId LivingDoorOpen = new("flag.living.door.already-closed.close");

    /// <summary>Whether the corridor toilet door is open.</summary>
    public static readonly FlagId CorridorToiletOpen = new("flag.corridor.toilet.open");
}
