using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds village scene events.</summary>
internal static class VillageEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        new SceneEventDefinition(
            SceneEvents.VillageDogChase,
            SceneEventKind.Enter,
            Conditions: [new FlagSet(Flags.DogChasing), new FlagClear(Flags.DogDead)],
            Effects:
            [
                new PlaceActor(Actors.Dog, Scenes.Village, Act3DogChaseSequences.VillageStart, Facing.Left),
                new SetActorVisible(Actors.Dog, true),
                new StartSequence(Sequences.DogPursuit)
            ])
    ];
}
