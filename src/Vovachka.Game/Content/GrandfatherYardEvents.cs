using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds grandfather yard scene events.</summary>
internal static class GrandfatherYardEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
        new SceneEventDefinition(
            SceneEvents.GrandfatherYardEnter,
            SceneEventKind.Enter,
            Conditions: [new FlagSet(Flags.DogDead)],
            Effects: [new StartSequence(Sequences.GrandfatherEnding)])
    ];
}
