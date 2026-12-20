using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the bedroom scene.</summary>
internal static class HomeBedroomScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeBedroom,
        Texts.SceneHomeBedroomName,
        new SceneExtent(800, 600),
        [new SpawnPointDefinition(Spawns.HomeBedroomFromHall, new ScenePoint(400, 300), Facing.Down)],
        [
            SceneGeometry.NewHotspot(Hotspots.BedroomHammer, Scenes.HomeBedroom, 500, 120, 80, 80, 540, 280),
            SceneGeometry.NewHotspot(Hotspots.BedroomLamp, Scenes.HomeBedroom, 120, 120, 80, 100, 200, 280),
            SceneGeometry.NewHotspot(Hotspots.BedroomExitHall, Scenes.HomeBedroom, 340, 560, 120, 40, 400, 500)
        ],
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 800, 600))],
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
