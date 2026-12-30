using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds PharmacyExterior scene hotspots.</summary>
internal static class PharmacyExteriorHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
            new HotspotDefinition(
                Hotspots.PharmacyExteriorSidewalk,
                Scenes.PharmacyExterior,
                SceneGeometry.Rect(48, 544, 898, 226),
                new ScenePoint(550, 650),
                40,
                Priority: -10),
            SceneGeometry.NewHotspot(Hotspots.PharmacyExteriorExitShop, Scenes.PharmacyExterior, 0, 544, 50, 226, 40, 667),
            SceneGeometry.NewHotspot(Hotspots.PharmacyExteriorEntrance, Scenes.PharmacyExterior, 96, 160, 210, 354, 200, 533),
            new HotspotDefinition(
                Hotspots.PharmacyExteriorWindow,
                Scenes.PharmacyExterior,
                SceneGeometry.Rect(336, 112, 498, 306),
                new ScenePoint(585, 620),
                40,
                VisibleWhen: [new FlagClear(Flags.PharmacyWindowBroken)]),
            new HotspotDefinition(
                Hotspots.PharmacyExteriorWindowBroken,
                Scenes.PharmacyExterior,
                SceneGeometry.Rect(328, 100, 508, 316),
                new ScenePoint(585, 620),
                40,
                VisibleWhen: [new FlagSet(Flags.PharmacyWindowBroken)],
                Priority: 1),
            SceneGeometry.NewHotspot(Hotspots.PharmacyExteriorSign, Scenes.PharmacyExterior, 240, 16, 338, 66, 400, 620),
            SceneGeometry.NewHotspot(Hotspots.PharmacyExteriorNotice, Scenes.PharmacyExterior, 16, 256, 66, 114, 60, 620),
            SceneGeometry.NewHotspot(Hotspots.PharmacyExteriorBuilding, Scenes.PharmacyExterior, 960, 0, 140, 754, 1000, 760),
            SceneGeometry.NewHotspot(Hotspots.PharmacyExteriorBuildingMiddle, Scenes.PharmacyExterior, 896, 0, 66, 546, 920, 620),
            SceneGeometry.NewHotspot(Hotspots.PharmacyExteriorBuildingSide, Scenes.PharmacyExterior, 848, 80, 50, 194, 870, 620)
        ];
}
