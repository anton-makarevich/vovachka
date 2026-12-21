using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds hallway hotspot definitions.</summary>
internal static class HomeHallHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
        SceneGeometry.NewHotspot(Hotspots.HallWardrobe, Scenes.HomeHall, 60, 80, 120, 200, 220, 320),
        SceneGeometry.NewHotspot(Hotspots.HallWardrobeDoor, Scenes.HomeHall, 80, 80, 80, 60, 200, 260),
        new HotspotDefinition(
            Hotspots.HallWardrobeInterior,
            Scenes.HomeHall,
            SceneGeometry.Rect(75, 140, 90, 130),
            new ScenePoint(220, 340),
            20,
            VisibleWhen: [new FlagClear(Flags.BagAcquired)],
            EnabledWhen: [new FlagSet(Flags.HallWardrobeOpen)]),
        SceneGeometry.NewHotspot(Hotspots.HallLetter, Scenes.HomeHall, 520, 100, 60, 40, 540, 200),
        SceneGeometry.NewHotspot(Hotspots.HallExitBedroom, Scenes.HomeHall, 0, 240, 60, 120, 130, 300),
        SceneGeometry.NewHotspot(Hotspots.HallExitLiving, Scenes.HomeHall, 340, 540, 120, 50, 400, 520),
        SceneGeometry.NewHotspot(Hotspots.HallExitCorridor, Scenes.HomeHall, 740, 240, 60, 120, 670, 300),
        SceneGeometry.NewHotspot(Hotspots.HallExitStreet, Scenes.HomeHall, 600, 520, 120, 60, 650, 500)
    ];
}
