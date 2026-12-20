using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the living-room scene.</summary>
internal static class HomeLivingScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeLiving,
        Texts.SceneHomeLivingName,
        new SceneExtent(800, 600),
        [new SpawnPointDefinition(Spawns.HomeLivingFromHall, new ScenePoint(400, 300), Facing.Down)],
        CreateHotspots(),
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 800, 600))],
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
        BackgroundKey: Assets.LivingBackground);

    private static IReadOnlyList<HotspotDefinition> CreateHotspots() =>
    [
        new HotspotDefinition(
            Hotspots.LivingCabinet,
            Scenes.HomeLiving,
            SceneGeometry.Rect(560, 80, 140, 220),
            new ScenePoint(520, 360),
            20,
            VisibleWhen: [new FlagClear(Flags.LivingCabinetOpen)]),
        new HotspotDefinition(
            Hotspots.LivingCabinetClose,
            Scenes.HomeLiving,
            SceneGeometry.Rect(580, 100, 100, 160),
            new ScenePoint(520, 360),
            20,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)]),
        new HotspotDefinition(
            Hotspots.LivingKey,
            Scenes.HomeLiving,
            SceneGeometry.Rect(600, 140, 40, 40),
            new ScenePoint(520, 360),
            20,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)]),
        SceneGeometry.NewHotspot(Hotspots.LivingWallet, Scenes.HomeLiving, 200, 120, 60, 60, 260, 260),
        SceneGeometry.NewHotspot(Hotspots.LivingExitHall, Scenes.HomeLiving, 340, 560, 120, 40, 400, 500)
    ];
}
