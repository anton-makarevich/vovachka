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

    /// <summary>Minimal street scene where Act II begins.</summary>
    public static readonly SceneId Street = new("scene.street");
}
