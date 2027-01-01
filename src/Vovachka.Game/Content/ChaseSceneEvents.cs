using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules.Effects;

namespace Sanet.Vovachka.Game.Content;

/// <summary>Builds shared chase entry guards for scene events.</summary>
internal static class ChaseSceneEvents
{
    internal static SceneEventDefinition PolicemanAlarmEnter(SceneId scene) =>
        new(
            new SceneEventId($"event.{scene.Value}.policeman-chase"),
            SceneEventKind.Enter,
            Conditions: [new FlagSet(Flags.AlarmActive)],
            Effects: [new EnsurePolicemanChase()]);

    internal static SceneEventDefinition DogChaseEnter(SceneId scene) =>
        new(
            new SceneEventId($"event.{scene.Value}.dog-chase"),
            SceneEventKind.Enter,
            Conditions:
            [
                new FlagSet(Flags.DogChasing),
                new FlagClear(Flags.DogDead),
                new FlagClear(Flags.DogAsleep)
            ],
            Effects: [new EnsureDogChase()]);
}
