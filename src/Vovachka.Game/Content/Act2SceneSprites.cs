using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds recovered Act II overlay, product and bus sprites.</summary>
internal static class Act2SceneSprites
{
    internal const double BusWidth = 990;
    internal const double BusHeight = 462;
    internal const double FenceDrawingWidth = 140;
    internal const double FenceDrawingHeight = 214;
    internal static readonly ScenePoint BusStopPosition = new(66, 352);
    internal static readonly ScenePoint FenceDrawingLeftPosition = new(123, 278);
    internal static readonly ScenePoint FenceDrawingRightPosition = new(811, 278);

    internal static IReadOnlyList<SceneSpriteDefinition> CreateStreet() =>
    [
        new(
            Assets.StreetWindowLeftBrokenOverlay,
            new ScenePoint(138, 80),
            166,
            208,
            VisibleWhen: [new FlagSet(Flags.StreetWindowLeftBroken)]),
        new(
            Assets.StreetWindowMiddleBrokenOverlay,
            new ScenePoint(424, 80),
            166,
            208,
            VisibleWhen: [new FlagSet(Flags.StreetWindowMiddleBroken)]),
        new(
            Assets.StreetWindowRightBrokenOverlay,
            new ScenePoint(1018, 80),
            82,
            208,
            VisibleWhen: [new FlagSet(Flags.RightNeighborWindowBroken)])
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateShopExterior() =>
    [
        new(
            Assets.ShopExteriorWindowBrokenOverlay,
            new ScenePoint(0, 80),
            140,
            208,
            VisibleWhen: [new FlagSet(Flags.RightNeighborWindowBroken)]),
        new(
            Assets.ShopExteriorShopWindowBrokenOverlay,
            new ScenePoint(267, 100),
            508,
            314,
            VisibleWhen: [new FlagSet(Flags.ShopWindowBroken)])
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreatePharmacyExterior() =>
    [
        new(
            Assets.PharmacyExteriorWindowBrokenOverlay,
            new ScenePoint(328, 100),
            508,
            316,
            VisibleWhen: [new FlagSet(Flags.PharmacyWindowBroken)])
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateShopInterior() =>
    [
        new(Assets.BreadIcon, new ScenePoint(208, 198), 64, 64, LinkedHotspot: Hotspots.ShopInteriorBread),
        new(Assets.BatonIcon, new ScenePoint(464, 200), 64, 64, LinkedHotspot: Hotspots.ShopInteriorBaton),
        new(Assets.ColaIcon, new ScenePoint(688, 182), 64, 64, LinkedHotspot: Hotspots.ShopInteriorCola),
        new(Assets.MilkIcon, new ScenePoint(608, 181), 64, 64, LinkedHotspot: Hotspots.ShopInteriorMilk),
        new(Assets.SausageIcon, new ScenePoint(864, 468), 64, 64, LinkedHotspot: Hotspots.ShopInteriorSausage),
        new(
            Assets.ShopInteriorWindowBrokenOverlay,
            new ScenePoint(75, 109),
            88,
            260,
            VisibleWhen: [new FlagSet(Flags.ShopWindowBroken)])
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreatePharmacyInterior() =>
    [
        new(Assets.VitaminsIcon, new ScenePoint(432, 188), 64, 64, LinkedHotspot: Hotspots.PharmacyInteriorVitamins),
        new(Assets.AspirinIcon, new ScenePoint(688, 188), 64, 64, LinkedHotspot: Hotspots.PharmacyInteriorAspirin),
        new(
            Assets.PharmacyInteriorCabinetBrokenOverlay,
            new ScenePoint(496, 208),
            146,
            214,
            VisibleWhen: [new FlagSet(Flags.PharmacyGlassBroken)]),
        new(Assets.SleepingPillsIcon, new ScenePoint(544, 352), 64, 64, LinkedHotspot: Hotspots.PharmacyInteriorPills),
        new(
            Assets.PharmacyInteriorWindowBrokenOverlay,
            new ScenePoint(931, 108),
            88,
            260,
            VisibleWhen: [new FlagSet(Flags.PharmacyWindowBroken)])
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateBusStop() =>
    [
        new(
            Assets.BusStopFenceDrawingOverlay,
            FenceDrawingLeftPosition,
            FenceDrawingWidth,
            FenceDrawingHeight,
            VisibleWhen: [new FlagSet(Flags.BusStopFenceLeftDrawn)]),
        new(
            Assets.BusStopFenceDrawingOverlay,
            FenceDrawingRightPosition,
            FenceDrawingWidth,
            FenceDrawingHeight,
            VisibleWhen: [new FlagSet(Flags.BusStopFenceRightDrawn)]),
        new(
            Assets.BusStopBus,
            BusStopPosition,
            BusWidth,
            BusHeight,
            VisibleWhen: [new FlagSet(Flags.BusVisible)],
            AboveActors: true)
    ];
}
