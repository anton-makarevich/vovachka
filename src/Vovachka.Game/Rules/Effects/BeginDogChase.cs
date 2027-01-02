using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Starts a new dog chase in the current Act III chase scene.</summary>
internal sealed record BeginDogChase : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var state = context.State;
        if (state.Flags.Contains(Flags.DogDead) || state.Flags.Contains(Flags.DogAsleep))
        {
            return;
        }

        context.Apply(new SetFlag(Flags.DogChasing));

        ChaseScenes.TryStartChaseAtSceneStart(
            context,
            Actors.Dog,
            Sequences.DogPursuit,
            ChaseScenes.DogStarts,
            Facing.Left);
    }
}
