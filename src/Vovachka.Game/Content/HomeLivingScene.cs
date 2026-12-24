using Sanet.Quest;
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
        [new WalkAreaDefinition(SceneGeometry.FullBounds)],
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
        SceneGeometry.NewHotspot(Hotspots.LivingExitHall, Scenes.HomeLiving, 768, 96, 178, 402, 856, 494),
        new HotspotDefinition(
            Hotspots.LivingCabinetClose,
            Scenes.HomeLiving,
            SceneGeometry.Rect(746, 76, 226, 386),
            new ScenePoint(856, 498),
            40,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)]),
        new HotspotDefinition(
            Hotspots.LivingKey,
            Scenes.HomeLiving,
            SceneGeometry.Rect(970, 444, 64, 64),
            new ScenePoint(950, 498),
            40,
            VisibleWhen: [new FlagSet(Flags.LivingCabinetOpen)]),
        SceneGeometry.NewHotspot(Hotspots.LivingWallet, Scenes.HomeLiving, 400, 592, 64, 64, 456, 600)
    ];
}
