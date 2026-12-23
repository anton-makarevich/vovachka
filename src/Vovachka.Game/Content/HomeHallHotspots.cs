using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds hallway hotspot definitions.</summary>
internal static class HomeHallHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
        SceneGeometry.NewHotspot(Hotspots.HallWardrobe, Scenes.HomeHall, 256, 104, 153, 153, 300, 256),
        new HotspotDefinition(
            Hotspots.HallWardrobeInterior,
            Scenes.HomeHall,
            SceneGeometry.Rect(328, 224, 32, 32),
            new ScenePoint(300, 256),
            20,
            VisibleWhen: [new FlagClear(Flags.BagAcquired)],
            EnabledWhen: [new FlagSet(Flags.HallWardrobeOpen)]),
        SceneGeometry.NewHotspot(Hotspots.HallLetter, Scenes.HomeHall, 336, 288, 32, 32, 327, 313),
        SceneGeometry.NewHotspot(Hotspots.HallExitBedroom, Scenes.HomeHall, 0, 104, 49, 265, 63, 367),
        SceneGeometry.NewHotspot(Hotspots.HallExitLiving, Scenes.HomeHall, 0, 384, 145, 16, 87, 384),
        SceneGeometry.NewHotspot(Hotspots.HallExitCorridor, Scenes.HomeHall, 88, 104, 169, 153, 167, 256),
        SceneGeometry.NewHotspot(Hotspots.HallExitStreet, Scenes.HomeHall, 496, 80, 49, 193, 489, 333),
        new HotspotDefinition(
            Hotspots.HallWardrobeDoor,
            Scenes.HomeHall,
            new ScenePolygon(
            [
                new ScenePoint(192, 104),
                new ScenePoint(489, 104),
                new ScenePoint(489, 257),
                new ScenePoint(416, 257),
                new ScenePoint(416, 105),
                new ScenePoint(265, 105),
                new ScenePoint(265, 257),
                new ScenePoint(192, 257)
            ]),
            new ScenePoint(300, 256),
            20)
    ];
}
