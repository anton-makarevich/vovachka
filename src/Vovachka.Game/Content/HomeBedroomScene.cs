using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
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
            SceneGeometry.NewHotspot(Hotspots.BedroomPencil, Scenes.HomeBedroom, 96, 496, 64, 64, 160, 576, priority: 1),
            SceneGeometry.NewHotspot(Hotspots.BedroomHammer, Scenes.HomeBedroom, 320, 496, 64, 64, 386, 576, priority: 1),
            new HotspotDefinition(
                Hotspots.BedroomLamp,
                Scenes.HomeBedroom,
                SceneGeometry.Rect(64, 192, 66, 98),
                new ScenePoint(146, 576),
                40),
            new HotspotDefinition(
                Hotspots.BedroomLampSwitch,
                Scenes.HomeBedroom,
                SceneGeometry.Rect(128, 288, 34, 34),
                new ScenePoint(146, 576),
                40,
                Priority: 1),
            SceneGeometry.NewHotspot(Hotspots.BedroomWardrobe, Scenes.HomeBedroom, 496, 96, 466, 482, 600, 590),
            SceneGeometry.NewHotspot(Hotspots.BedroomTable, Scenes.HomeBedroom, 160, 336, 290, 178, 386, 576),
            SceneGeometry.NewHotspot(Hotspots.BedroomBook, Scenes.HomeBedroom, 288, 336, 98, 50, 430, 590, priority: 1),
            SceneGeometry.NewHotspot(Hotspots.BedroomFloor, Scenes.HomeBedroom, 32, 576, 978, 224, 550, 650, priority: -10),
            SceneGeometry.NewHotspot(Hotspots.BedroomExitHall, Scenes.HomeBedroom, 1008, 208, 92, 434, 1004, 734)
        ],
        [
            SceneGeometry.WalkArea(
                (70, 576),
                (968, 576),
                (1100, 800),
                (0, 800),
                (0, 692))
        ],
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
