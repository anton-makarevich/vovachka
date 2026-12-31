using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Bekish yard scene events.</summary>
internal static class BekishYardEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        new SceneEventDefinition(
            SceneEvents.BekishYardDogChase,
            SceneEventKind.Enter,
            Conditions: [new FlagSet(Flags.DogChasing), new FlagClear(Flags.DogDead)],
            Effects:
            [
                new PlaceActor(Actors.Dog, Scenes.BekishYard, Act3DogChaseSequences.BekishStart, Facing.Left),
                new SetActorVisible(Actors.Dog, true),
                new StartSequence(Sequences.DogPursuit)
            ]),
        new SceneEventDefinition(
            SceneEvents.BekishYardDogEnter,
            SceneEventKind.Enter,
            Conditions:
            [
                new FlagClear(Flags.DogDead),
                new FlagClear(Flags.DogAsleep),
                new FlagClear(Flags.DogChasing)
            ],
            Effects:
            [
                new PlaceActor(Actors.Dog, Scenes.BekishYard, Act3DogChaseSequences.BekishStart, Facing.Left),
                new SetActorVisible(Actors.Dog, true),
                new StartSequence(Sequences.DogChaseBekishYard)
            ])
    ];
}
