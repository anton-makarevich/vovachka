using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Starts a pending dog chase in the current supported scene without restarting an active pursuit.</summary>
internal sealed record EnsureDogChase : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var state = context.State;
        if (!state.Flags.Contains(Flags.DogChasing) ||
            state.Flags.Contains(Flags.DogDead) ||
            state.Flags.Contains(Flags.DogAsleep))
        {
            return;
        }

        ChaseScenes.TryStartChaseAtSceneStart(
            context,
            Actors.Dog,
            Sequences.DogPursuit,
            ChaseScenes.DogStarts,
            Facing.Left);
    }
}
