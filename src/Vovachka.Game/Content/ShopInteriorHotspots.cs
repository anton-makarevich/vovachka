using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds ShopInterior scene hotspots.</summary>
internal static class ShopInteriorHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
            new HotspotDefinition(
                Hotspots.ShopInteriorBread,
                Scenes.ShopInterior,
                SceneGeometry.Rect(208, 198, 64, 64),
                new ScenePoint(240, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.ShopBreadSold)],
                Priority: 2),
            new HotspotDefinition(
                Hotspots.ShopInteriorBaton,
                Scenes.ShopInterior,
                SceneGeometry.Rect(464, 200, 64, 64),
                new ScenePoint(496, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.ShopBatonSold)],
                Priority: 2),
            new HotspotDefinition(
                Hotspots.ShopInteriorCola,
                Scenes.ShopInterior,
                SceneGeometry.Rect(688, 182, 64, 64),
                new ScenePoint(720, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.ShopColaSold)],
                Priority: 2),
            new HotspotDefinition(
                Hotspots.ShopInteriorMilk,
                Scenes.ShopInterior,
                SceneGeometry.Rect(608, 181, 64, 64),
                new ScenePoint(640, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.ShopMilkSold)],
                Priority: 2),
            new HotspotDefinition(
                Hotspots.ShopInteriorSausage,
                Scenes.ShopInterior,
                SceneGeometry.Rect(864, 468, 64, 64),
                new ScenePoint(896, 640),
                40,
                VisibleWhen: [new FlagClear(Flags.ShopSausageSold)],
                Priority: 2),
            new HotspotDefinition(
                Hotspots.ShopInteriorWindowBroken,
                Scenes.ShopInterior,
                SceneGeometry.Rect(75, 109, 88, 260),
                new ScenePoint(120, 640),
                40,
                VisibleWhen: [new FlagSet(Flags.ShopWindowBroken)],
                Priority: 1),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorSausageCounter, Scenes.ShopInterior, 528, 432, 530, 114, 700, 640),
            SceneGeometry.NewLabelHotspot(Hotspots.ShopInteriorBreadLabel, Scenes.ShopInterior, Act2SceneLabels.ShopBread, 360, 640),
            SceneGeometry.NewLabelHotspot(Hotspots.ShopInteriorDrinksLabel, Scenes.ShopInterior, Act2SceneLabels.ShopDrinks, 720, 640),
            SceneGeometry.NewLabelHotspot(Hotspots.ShopInteriorSausageLabel, Scenes.ShopInterior, Act2SceneLabels.ShopSausage, 720, 640),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorMoonshine, Scenes.ShopInterior, 800, 144, 34, 114, 820, 640),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorBreadSign, Scenes.ShopInterior, 272, 208, 130, 50, 330, 640),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorBatonSign, Scenes.ShopInterior, 400, 208, 66, 50, 430, 640),
            new HotspotDefinition(
                Hotspots.ShopInteriorFloor,
                Scenes.ShopInterior,
                SceneGeometry.Rect(32, 624, 1058, 162),
                new ScenePoint(550, 690),
                40,
                Priority: -10),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorExit, Scenes.ShopInterior, 0, 208, 50, 450, 27, 667),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorWindow, Scenes.ShopInterior, 64, 96, 82, 274, 100, 640),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorRegister, Scenes.ShopInterior, 144, 336, 114, 82, 190, 640),
            SceneGeometry.NewHotspot(Hotspots.ShopInteriorCashier, Scenes.ShopInterior, 256, 272, 66, 98, 267, 607)
        ];
}
