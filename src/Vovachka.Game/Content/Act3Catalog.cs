using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Act III items, the dog and the endings.</summary>
internal static class Act3Catalog
{
    internal static IReadOnlyList<ItemDefinition> CreateItems() =>
    [
        new ItemDefinition(
            Items.StickNails,
            Texts.ItemStickNailsName,
            Texts.ItemStickNailsDescription,
            Assets.StickNailsIcon,
            LookText: Texts.ItemStickNailsLook,
            UseText: Texts.ItemUseGeneric)
    ];

    internal static IReadOnlyList<ActorDefinition> CreateActors() =>
    [
        new ActorDefinition(
            Actors.Dog,
            Texts.ActorDogName,
            ActorScope.Chapter,
            DefaultScene: Scenes.BekishYard,
            DefaultPosition: Act3DogChaseSequences.BekishStart,
            DefaultFacing: Facing.Left,
            SpeedUnitsPerSecond: 300,
            InteractionRange: 60,
            VisibleWhen: [new FlagSet(Flags.DogChasing)])
    ];

    internal static IReadOnlyList<EndingDefinition> CreateEndings() =>
    [
        new EndingDefinition(Endings.DogCatch, EndingKind.Failure, [Texts.DogCatch]),
        new EndingDefinition(Endings.Win, EndingKind.Success, [Texts.WinCongratulations])
    ];
}
