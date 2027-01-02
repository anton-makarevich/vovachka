using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules.Effects;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Bekish yard scene events.</summary>
internal static class BekishYardEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        ChaseSceneEvents.DogChaseEnter(Scenes.BekishYard),
        new SceneEventDefinition(
            SceneEvents.BekishYardDogEnter,
            SceneEventKind.Enter,
            Conditions:
            [
                new FlagClear(Flags.DogDead),
                new FlagClear(Flags.DogAsleep),
                new FlagClear(Flags.DogChasing)
            ],
            Effects: [new BeginBekishDogEncounter()])
    ];
}
