using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the bedroom scene.</summary>
internal static class HomeBedroomScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeBedroom,
        Texts.SceneHomeBedroomName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.HomeBedroomFromHall, new ScenePoint(1004, 726), Facing.Down)],
        [
            SceneGeometry.NewHotspot(Hotspots.BedroomHammer, Scenes.HomeBedroom, 320, 496, 64, 64, 386, 576),
            SceneGeometry.NewHotspot(Hotspots.BedroomLamp, Scenes.HomeBedroom, 64, 192, 98, 130, 146, 576),
            SceneGeometry.NewHotspot(Hotspots.BedroomExitHall, Scenes.HomeBedroom, 1008, 208, 92, 434, 1004, 734)
        ],
        [new WalkAreaDefinition(SceneGeometry.FullBounds)],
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
        BackgroundKey: Assets.BedroomBackground,
        Sprites: Act1SceneSprites.CreateBedroom());
}
