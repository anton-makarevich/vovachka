using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds PharmacyInterior scene hotspots.</summary>
internal static class PharmacyInteriorHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
            new HotspotDefinition(
                Hotspots.PharmacyInteriorVitamins,
                Scenes.PharmacyInterior,
                SceneGeometry.Rect(432, 188, 64, 64),
                new ScenePoint(464, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.PharmacyVitaminsSold)],
                Priority: 2),
            new HotspotDefinition(
                Hotspots.PharmacyInteriorAspirin,
                Scenes.PharmacyInterior,
                SceneGeometry.Rect(688, 188, 64, 64),
                new ScenePoint(720, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.PharmacyAspirinSold)],
                Priority: 2),
            new HotspotDefinition(
                Hotspots.PharmacyInteriorPills,
                Scenes.PharmacyInterior,
                SceneGeometry.Rect(544, 352, 64, 64),
                new ScenePoint(600, 607),
                40,
                VisibleWhen: [new FlagSet(Flags.PharmacyGlassBroken), new FlagClear(Flags.PharmacyPillsTaken)],
                Priority: 3),
            new HotspotDefinition(
                Hotspots.PharmacyInteriorCabinet,
                Scenes.PharmacyInterior,
                SceneGeometry.Rect(496, 208, 146, 214),
                new ScenePoint(600, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.PharmacyGlassBroken)],
                Priority: 1),
            new HotspotDefinition(
                Hotspots.PharmacyInteriorFloor,
                Scenes.PharmacyInterior,
                SceneGeometry.Rect(16, 624, 1058, 162),
                new ScenePoint(550, 690),
                40,
                Priority: -10),
            SceneGeometry.NewHotspot(Hotspots.PharmacyInteriorExit, Scenes.PharmacyInterior, 1040, 208, 60, 434, 1067, 667),
            SceneGeometry.NewHotspot(Hotspots.PharmacyInteriorCashier, Scenes.PharmacyInterior, 224, 256, 82, 114, 267, 607),
            SceneGeometry.NewHotspot(Hotspots.PharmacyInteriorCabinetSign, Scenes.PharmacyInterior, 672, 432, 370, 98, 850, 640),
            SceneGeometry.NewHotspot(Hotspots.PharmacyInteriorAspirinSign, Scenes.PharmacyInterior, 768, 192, 98, 66, 800, 640),
            SceneGeometry.NewHotspot(Hotspots.PharmacyInteriorVitaminsSign, Scenes.PharmacyInterior, 208, 192, 210, 66, 300, 640),
            SceneGeometry.NewLabelHotspot(Hotspots.PharmacyInteriorVitaminsLabel, Scenes.PharmacyInterior, Act2SceneLabels.PharmacyVitamins, 360, 640),
            SceneGeometry.NewLabelHotspot(Hotspots.PharmacyInteriorMedicineLabel, Scenes.PharmacyInterior, Act2SceneLabels.PharmacyMedicine, 720, 640),
            SceneGeometry.NewHotspot(Hotspots.PharmacyInteriorRegister, Scenes.PharmacyInterior, 112, 336, 114, 82, 170, 640)
        ];
}
