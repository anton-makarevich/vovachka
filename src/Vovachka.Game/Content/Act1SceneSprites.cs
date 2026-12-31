using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds recovered Act I overlay and in-room pickup sprite definitions.</summary>
internal static class Act1SceneSprites
{
    internal static IReadOnlyList<SceneSpriteDefinition> CreateHallway() =>
    [
        new SceneSpriteDefinition(
            Assets.HallWardrobeOpenOverlay,
            new ScenePoint(384, 208),
            594,
            306,
            VisibleWhen: [new FlagSet(Flags.HallWardrobeOpen)]),
        new SceneSpriteDefinition(
            Assets.BagIcon,
            new ScenePoint(656, 448),
            64,
            64,
            VisibleWhen: [new FlagSet(Flags.HallWardrobeOpen), new FlagClear(Flags.BagAcquired)]),
        new SceneSpriteDefinition(
            Assets.LetterIcon,
            new ScenePoint(672, 576),
            64,
            64,
            LinkedHotspot: Hotspots.HallLetter)
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateBedroom() =>
    [
        new SceneSpriteDefinition(
            Assets.BedroomLampOverlay,
            new ScenePoint(62, 188),
            84,
            98,
            VisibleWhen: [new FlagSet(Flags.BedroomLampOn)]),
        new SceneSpriteDefinition(
            Assets.PencilIcon,
            new ScenePoint(96, 496),
            64,
            64,
            LinkedHotspot: Hotspots.BedroomPencil),
        new SceneSpriteDefinition(
            Assets.HammerIcon,
            new ScenePoint(320, 496),
            64,
            64,
            LinkedHotspot: Hotspots.BedroomHammer)
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateCorridor() =>
    [
        new SceneSpriteDefinition(
            Assets.CorridorToiletOpenOverlay,
            new ScenePoint(115, 141),
            254,
            468,
            VisibleWhen: [new FlagSet(Flags.CorridorToiletOpen)])
    ];

    internal static IReadOnlyList<SceneSpriteDefinition> CreateLiving() =>
    [
        new SceneSpriteDefinition(
            Assets.LivingDoorOverlay,
            new ScenePoint(746, 44),
            316,
            464,
            VisibleWhen: [new FlagSet(Flags.LivingDoorOpen)]),
        new SceneSpriteDefinition(
            Assets.WalletIcon,
            new ScenePoint(400, 592),
            64,
            64,
            LinkedHotspot: Hotspots.LivingWallet),
        new SceneSpriteDefinition(
            Assets.KeyIcon,
            new ScenePoint(970, 444),
            64,
            64,
            LinkedHotspot: Hotspots.LivingKey)
    ];
}
