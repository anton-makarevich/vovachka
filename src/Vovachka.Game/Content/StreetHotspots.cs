using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Street scene hotspots.</summary>
internal static class StreetHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
            new HotspotDefinition(
                Hotspots.StreetSidewalk,
                Scenes.Street,
                SceneGeometry.Rect(48, 544, 994, 226),
                new ScenePoint(550, 650),
                40,
                Priority: -10),
            new HotspotDefinition(
                Hotspots.StreetWindowLeft,
                Scenes.Street,
                SceneGeometry.Rect(128, 64, 194, 242),
                new ScenePoint(252, 620),
                40,
                VisibleWhen: [new FlagClear(Flags.StreetWindowLeftBroken)]),
            new HotspotDefinition(
                Hotspots.StreetWindowMiddle,
                Scenes.Street,
                SceneGeometry.Rect(416, 64, 194, 242),
                new ScenePoint(500, 620),
                40,
                VisibleWhen: [new FlagClear(Flags.StreetWindowMiddleBroken)]),
            new HotspotDefinition(
                Hotspots.StreetWindowRight,
                Scenes.Street,
                SceneGeometry.Rect(1024, 64, 76, 242),
                new ScenePoint(1000, 620),
                40,
                VisibleWhen: [new FlagClear(Flags.RightNeighborWindowBroken)]),
            new HotspotDefinition(
                Hotspots.StreetWindowLeftBroken,
                Scenes.Street,
                SceneGeometry.Rect(138, 80, 166, 208),
                new ScenePoint(252, 620),
                40,
                VisibleWhen: [new FlagSet(Flags.StreetWindowLeftBroken)],
                Priority: 1),
            new HotspotDefinition(
                Hotspots.StreetWindowMiddleBroken,
                Scenes.Street,
                SceneGeometry.Rect(424, 80, 166, 208),
                new ScenePoint(500, 620),
                40,
                VisibleWhen: [new FlagSet(Flags.StreetWindowMiddleBroken)],
                Priority: 1),
            new HotspotDefinition(
                Hotspots.StreetWindowRightBroken,
                Scenes.Street,
                SceneGeometry.Rect(1018, 80, 82, 208),
                new ScenePoint(1000, 620),
                40,
                VisibleWhen: [new FlagSet(Flags.RightNeighborWindowBroken)],
                Priority: 1),
            SceneGeometry.NewHotspot(Hotspots.StreetHouse, Scenes.Street, 80, 304, 578, 226, 400, 620),
            SceneGeometry.NewHotspot(Hotspots.StreetHouseWall, Scenes.Street, 80, 0, 1010, 66, 550, 620),
            SceneGeometry.NewHotspot(Hotspots.StreetHouseDetail, Scenes.Street, 320, 64, 82, 242, 360, 620),
            SceneGeometry.NewHotspot(Hotspots.StreetHomeEntrance, Scenes.Street, 704, 224, 162, 306, 785, 620),
            SceneGeometry.NewHotspot(Hotspots.StreetExitShop, Scenes.Street, 1040, 544, 60, 226, 1067, 667),
            SceneGeometry.NewHotspot(Hotspots.StreetExitBusStop, Scenes.Street, 0, 512, 50, 258, 31, 667)
        ];
}
