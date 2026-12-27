using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds the corridor scene.</summary>
internal static class HomeCorridorScene
{
    internal static readonly ScenePoint ToiletSeatStandPoint = new(267, 507);
    internal static readonly ScenePoint ToiletExitStandPoint = new(267, 627);

    internal static SceneDefinition Create() => new(
        Scenes.HomeCorridor,
        Texts.SceneHomeCorridorName,
        SceneGeometry.DefaultExtent,
        [new SpawnPointDefinition(Spawns.HomeCorridorFromHall, new ScenePoint(876, 758), Facing.Down)],
        [
            new HotspotDefinition(
                Hotspots.CorridorToilet,
                Scenes.HomeCorridor,
                SceneGeometry.Rect(160, 160, 210, 402),
                new ScenePoint(352, 576),
                40,
                VisibleWhen: [new FlagClear(Flags.CorridorToiletOpen)]),
            new HotspotDefinition(
                Hotspots.CorridorToiletDoor,
                Scenes.HomeCorridor,
                SceneGeometry.Rect(112, 144, 66, 466),
                new ScenePoint(352, 576),
                40,
                VisibleWhen: [new FlagSet(Flags.CorridorToiletOpen)],
                Priority: 1),
            new HotspotDefinition(
                Hotspots.CorridorToiletSeat,
                Scenes.HomeCorridor,
                SceneGeometry.Rect(240, 400, 82, 34),
                ToiletSeatStandPoint,
                40,
                VisibleWhen: [new FlagSet(Flags.CorridorToiletOpen)],
                Priority: 2,
                CursorKey: Assets.PipeCursor),
            SceneGeometry.NewHotspot(Hotspots.CorridorBath, Scenes.HomeCorridor, 576, 160, 210, 402, 680, 600),
            SceneGeometry.NewHotspot(Hotspots.CorridorKitchen, Scenes.HomeCorridor, 0, 144, 114, 450, 110, 600),
            SceneGeometry.NewHotspot(Hotspots.CorridorExitHall, Scenes.HomeCorridor, 704, 768, 370, 32, 894, 766),
            SceneGeometry.NewHotspot(Hotspots.CorridorLightSwitch, Scenes.HomeCorridor, 448, 256, 50, 82, 473, 600),
            SceneGeometry.NewHotspot(Hotspots.CorridorFloor, Scenes.HomeCorridor, 64, 576, 930, 194, 500, 650, priority: -10)
        ],
        [
            SceneGeometry.WalkArea(
                (122, 576),
                (934, 576),
                (952, 600),
                (1066, 770),
                (4, 770),
                (96, 600)),
            SceneGeometry.WalkArea(
                (210, 460),
                (320, 460),
                (360, 520),
                (360, 620),
                (200, 620),
                (200, 520))
        ],
        [
            new SceneConnectionDefinition(
                Connections.CorridorToHall,
                Scenes.HomeCorridor,
                Scenes.HomeHall,
                Spawns.HomeHallFromCorridor,
                SceneConnectionTrigger.Hotspot,
                SceneTransitionStyle.WalkThrough,
                TriggerHotspot: Hotspots.CorridorExitHall)
        ],
        [],
        BackgroundKey: Assets.CorridorBackground,
        Sprites: Act1SceneSprites.CreateCorridor());
}
