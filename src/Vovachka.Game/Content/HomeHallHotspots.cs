using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds hallway hotspot definitions.</summary>
internal static class HomeHallHotspots
{
    internal static IReadOnlyList<HotspotDefinition> Create() =>
    [
        new HotspotDefinition(
            Hotspots.HallWardrobe,
            Scenes.HomeHall,
            SceneGeometry.Rect(512, 208, 306, 306),
            new ScenePoint(600, 512),
            40,
            VisibleWhen: [new FlagClear(Flags.HallWardrobeOpen)]),
        new HotspotDefinition(
            Hotspots.HallWardrobePanel,
            Scenes.HomeHall,
            SceneGeometry.Rect(816, 208, 162, 306),
            new ScenePoint(856, 540),
            40,
            VisibleWhen: [new FlagClear(Flags.HallWardrobeOpen)],
            Priority: 1),
        new HotspotDefinition(
            Hotspots.HallWardrobeDoor,
            Scenes.HomeHall,
            new ScenePolygon(
            [
                new ScenePoint(384, 208),
                new ScenePoint(978, 208),
                new ScenePoint(978, 514),
                new ScenePoint(832, 514),
                new ScenePoint(832, 210),
                new ScenePoint(530, 210),
                new ScenePoint(530, 514),
                new ScenePoint(384, 514)
            ]),
            new ScenePoint(600, 512),
            40,
            VisibleWhen: [new FlagSet(Flags.HallWardrobeOpen)]),
        new HotspotDefinition(
            Hotspots.HallWardrobeInterior,
            Scenes.HomeHall,
            SceneGeometry.Rect(656, 448, 64, 64),
            new ScenePoint(600, 512),
            40,
            VisibleWhen: [new FlagClear(Flags.BagAcquired)],
            EnabledWhen: [new FlagSet(Flags.HallWardrobeOpen)]),
        new HotspotDefinition(
            Hotspots.HallWardrobeHanger,
            Scenes.HomeHall,
            SceneGeometry.Rect(688, 256, 82, 50),
            new ScenePoint(600, 512),
            40,
            VisibleWhen: [new FlagSet(Flags.HallWardrobeOpen)]),
        new HotspotDefinition(
            Hotspots.HallWardrobeMirror,
            Scenes.HomeHall,
            SceneGeometry.Rect(560, 368, 86, 166),
            new ScenePoint(600, 512),
            40,
            VisibleWhen: [new FlagSet(Flags.HallWardrobeOpen)]),
        SceneGeometry.NewHotspot(Hotspots.HallShelf, Scenes.HomeHall, 160, 48, 818, 162, 600, 512, priority: -1),
        SceneGeometry.NewHotspot(Hotspots.HallFloor, Scenes.HomeHall, 128, 512, 866, 258, 588, 646, priority: -10),
        SceneGeometry.NewHotspot(Hotspots.HallLetter, Scenes.HomeHall, 672, 576, 64, 64, 654, 626),
        SceneGeometry.NewHotspot(Hotspots.HallExitBedroom, Scenes.HomeHall, 0, 208, 98, 530, 126, 734),
        SceneGeometry.NewHotspot(Hotspots.HallExitLiving, Scenes.HomeHall, 0, 768, 290, 32, 174, 768),
        SceneGeometry.NewHotspot(Hotspots.HallExitCorridor, Scenes.HomeHall, 176, 208, 338, 306, 334, 512, priority: -2),
        SceneGeometry.NewHotspot(Hotspots.HallExitStreet, Scenes.HomeHall, 992, 160, 98, 386, 978, 666)
    ];
}
