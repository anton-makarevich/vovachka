using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the living-room scene.</summary>
internal static class HomeLivingScene
{
    internal static SceneDefinition Create() => new(
        Scenes.HomeLiving,
        Texts.SceneHomeLivingName,
        new SceneExtent(550, 400),
        [new SpawnPointDefinition(Spawns.HomeLivingFromHall, new ScenePoint(429, 248), Facing.Down)],
        CreateHotspots(),
        [new WalkAreaDefinition(SceneGeometry.Rect(0, 0, 550, 400))],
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
            SceneGeometry.Rect(480, 24, 49, 225),
            new ScenePoint(428, 249),
            20,
            VisibleWhen: [new FlagClear(Flags.LivingCabinetOpen)]),
        new HotspotDefinition(
            Hotspots.LivingCabinetClose,
            Scenes.HomeLiving,
            SceneGeometry.Rect(373, 38, 113, 193),
            new ScenePoint(428, 249),
            20,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)]),
        new HotspotDefinition(
            Hotspots.LivingKey,
            Scenes.HomeLiving,
            SceneGeometry.Rect(485, 222, 32, 32),
            new ScenePoint(475, 249),
            20,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)]),
        SceneGeometry.NewHotspot(Hotspots.LivingWallet, Scenes.HomeLiving, 200, 296, 32, 32, 228, 300),
        SceneGeometry.NewHotspot(Hotspots.LivingExitHall, Scenes.HomeLiving, 384, 48, 89, 201, 428, 247)
    ];
}
