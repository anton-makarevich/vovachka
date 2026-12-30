using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds ShopExterior scene hotspots.</summary>
internal static class ShopExteriorHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
            new HotspotDefinition(
                Hotspots.ShopExteriorSidewalk,
                Scenes.ShopExterior,
                SceneGeometry.Rect(48, 544, 994, 226),
                new ScenePoint(550, 650),
                40,
                Priority: -10),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorExitStreet, Scenes.ShopExterior, 0, 544, 50, 226, 40, 667),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorExitPharmacy, Scenes.ShopExterior, 1040, 544, 60, 226, 1067, 667),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorEntrance, Scenes.ShopExterior, 800, 144, 210, 370, 933, 533),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorNotice, Scenes.ShopExterior, 1008, 208, 82, 130, 1030, 620),
            new HotspotDefinition(
                Hotspots.ShopExteriorWindow,
                Scenes.ShopExterior,
                SceneGeometry.Rect(0, 80, 130, 210),
                new ScenePoint(150, 620),
                40,
                VisibleWhen: [new FlagClear(Flags.RightNeighborWindowBroken)]),
            new HotspotDefinition(
                Hotspots.ShopExteriorWindowBroken,
                Scenes.ShopExterior,
                SceneGeometry.Rect(0, 80, 140, 208),
                new ScenePoint(150, 620),
                40,
                VisibleWhen: [new FlagSet(Flags.RightNeighborWindowBroken)],
                Priority: 1),
            new HotspotDefinition(
                Hotspots.ShopExteriorShopWindow,
                Scenes.ShopExterior,
                SceneGeometry.Rect(272, 112, 498, 306),
                new ScenePoint(520, 620),
                40,
                VisibleWhen: [new FlagClear(Flags.ShopWindowBroken)]),
            new HotspotDefinition(
                Hotspots.ShopExteriorShopWindowBroken,
                Scenes.ShopExterior,
                SceneGeometry.Rect(267, 100, 508, 314),
                new ScenePoint(520, 620),
                40,
                VisibleWhen: [new FlagSet(Flags.ShopWindowBroken)],
                Priority: 1),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorHouse, Scenes.ShopExterior, 0, 304, 210, 226, 100, 620),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorSide, Scenes.ShopExterior, 160, 80, 82, 194, 200, 620),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorWall, Scenes.ShopExterior, 0, 0, 210, 66, 100, 620),
            SceneGeometry.NewHotspot(Hotspots.ShopExteriorGoods, Scenes.ShopExterior, 448, 16, 498, 66, 700, 620)
        ];
}
