using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the bedroom scene.</summary>
internal static class HomeBedroomScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeBedroom,
        Texts.SceneHomeBedroomName,
        new SceneExtent(550, 400),
        [new SpawnPointDefinition(Spawns.HomeBedroomFromHall, new ScenePoint(502, 363), Facing.Down)],
        [
            SceneGeometry.NewHotspot(Hotspots.BedroomHammer, Scenes.HomeBedroom, 160, 248, 32, 32, 193, 288),
            SceneGeometry.NewHotspot(Hotspots.BedroomLamp, Scenes.HomeBedroom, 32, 96, 49, 65, 73, 288),
            SceneGeometry.NewHotspot(Hotspots.BedroomExitHall, Scenes.HomeBedroom, 504, 104, 46, 217, 502, 367)
        ],
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 550, 400))],
        [
            new SceneConnectionDefinition(
                Connections.BedroomToHall,
                Scenes.HomeBedroom,
                Scenes.HomeHall,
                Spawns.HomeHallFromBedroom,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.BedroomExitHall)
        ],
        [],
        BackgroundKey: Assets.BedroomBackground);
}
