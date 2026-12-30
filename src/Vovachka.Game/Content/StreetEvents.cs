using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds Street scene events.</summary>
internal static class StreetEvents
{
    internal static IReadOnlyList<SceneEventDefinition> Create() =>
    [
            new SceneEventDefinition(
                SceneEvents.StreetEnter,
                SceneEventKind.Enter,
                Conditions: [new FlagClear(Flags.StreetEntered)],
                Effects: [new StartSequence(Sequences.StreetTransition)]),
            new SceneEventDefinition(
                SceneEvents.StreetAlarm,
                SceneEventKind.Enter,
                Conditions: [new FlagSet(Flags.AlarmActive)],
                Effects: [new StartSequence(Sequences.PolicemanChaseStreet)])
        ];
}
