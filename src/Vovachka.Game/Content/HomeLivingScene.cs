using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the living-room scene.</summary>
internal static class HomeLivingScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeLiving,
        Texts.SceneHomeLivingName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.HomeLivingFromHall, new ScenePoint(858, 496), Facing.Down)],
        CreateHotspots(),
        [
            SceneGeometry.WalkArea(
                (148, 490),
                (358, 490),
                (358, 510),
                (626, 510),
                (626, 490),
                (1022, 490),
                (1098, 520),
                (1100, 610),
                (0, 610),
                (0, 540),
                (64, 520))
        ],
        [
            new SceneConnectionDefinition(
                Connections.LivingToHall,
                Scenes.HomeLiving,
                Scenes.HomeHall,
                Spawns.HomeHallFromLiving,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.LivingExitHall)
        ],
        [],
        BackgroundKey: Assets.LivingBackground,
        Sprites: Act1SceneSprites.CreateLiving());

    private static IReadOnlyList<HotspotDefinition> CreateHotspots() =>
    [
        new HotspotDefinition(
            Hotspots.LivingCabinet,
            Scenes.HomeLiving,
            SceneGeometry.Rect(960, 48, 98, 450),
            new ScenePoint(856, 498),
            40,
            VisibleWhen: [new FlagClear(Flags.LivingCabinetOpen)]),
        new HotspotDefinition(
            Hotspots.LivingCabinetClose,
            Scenes.HomeLiving,
            SceneGeometry.Rect(746, 76, 226, 386),
            new ScenePoint(856, 498),
            40,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)],
            Priority: 1),
        new HotspotDefinition(
            Hotspots.LivingCabinetMirror,
            Scenes.HomeLiving,
            SceneGeometry.Rect(815, 348, 86, 166),
            new ScenePoint(856, 498),
            40,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)],
            Priority: 2),
        new HotspotDefinition(
            Hotspots.LivingKey,
            Scenes.HomeLiving,
            SceneGeometry.Rect(970, 444, 64, 64),
            new ScenePoint(950, 498),
            40,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)],
            Priority: 2),
        SceneGeometry.NewHotspot(Hotspots.LivingWallet, Scenes.HomeLiving, 400, 592, 64, 64, 456, 600, priority: 2),
        SceneGeometry.NewHotspot(Hotspots.LivingExitHall, Scenes.HomeLiving, 768, 96, 178, 402, 856, 494),
        SceneGeometry.NewHotspot(Hotspots.LivingPortrait, Scenes.HomeLiving, 608, 144, 98, 130, 656, 500),
        SceneGeometry.NewHotspot(Hotspots.LivingClock, Scenes.HomeLiving, 320, 64, 98, 98, 368, 520),
        SceneGeometry.NewHotspot(Hotspots.LivingTv, Scenes.HomeLiving, 0, 240, 130, 130, 80, 540),
        SceneGeometry.NewHotspot(Hotspots.LivingTable, Scenes.HomeLiving, 384, 624, 226, 98, 500, 600),
        SceneGeometry.NewHotspot(Hotspots.LivingTableBook, Scenes.HomeLiving, 368, 304, 258, 178, 500, 520),
        SceneGeometry.NewHotspot(Hotspots.LivingFloor, Scenes.HomeLiving, 16, 496, 1074, 114, 550, 560, priority: -10),
        SceneGeometry.NewHotspot(Hotspots.LivingForegroundLeft, Scenes.HomeLiving, 0, 608, 178, 192, 80, 600, priority: 1),
        SceneGeometry.NewHotspot(Hotspots.LivingForegroundRight, Scenes.HomeLiving, 816, 608, 242, 192, 900, 600, priority: 1)
    ];
}
