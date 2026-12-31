using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds recovered Act III overlay, pickup, bus and ending sprites.</summary>
internal static class Act3SceneSprites
{
    internal const double StickWidth = 194;
    internal const double StickHeight = 22;
    internal static readonly ScenePoint StickPosition = new(208, 528);
    internal static readonly ScenePoint SmokePosition = new(525, 23);
    internal const double SmokeWidth = 88;
    internal const double SmokeHeight = 76;

    internal static IReadOnlyList<SceneSpriteDefinition> CreateVillage() =>
    [
        new(
            Assets.VillageStick,
            StickPosition,
            StickWidth,
            StickHeight,
            LinkedHotspot: Hotspots.VillageStick),
        new(
            Assets.BusStopBus,
            Act2SceneSprites.BusStopPosition,
            Act2SceneSprites.BusWidth,
            Act2SceneSprites.BusHeight,
            VisibleWhen: [new FlagSet(Flags.BusVisible)],
            AboveActors: true)
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateBekishYard() =>
    [
        new(
            Assets.BekishYardSmoke1,
            SmokePosition,
            SmokeWidth,
            SmokeHeight,
            FrameKeys:
            [
                null,
                Assets.BekishYardSmoke1,
                Assets.BekishYardSmoke2,
                Assets.BekishYardSmoke3
            ],
            FrameDuration: TimeSpan.FromMilliseconds(250))
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateGrandfatherYard() =>
    [
        new(
            Assets.GrandfatherYardGrandfather,
            new ScenePoint(16, 432),
            300,
            300,
            VisibleWhen: [new FlagSet(Flags.EndingWin)]),
        new(
            Assets.GrandfatherYardGrandmother,
            new ScenePoint(256, 512),
            220,
            220,
            VisibleWhen: [new FlagSet(Flags.EndingWin)])
    ];
}
