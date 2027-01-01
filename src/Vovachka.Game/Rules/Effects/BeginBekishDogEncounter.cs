using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Places the dog and starts the delayed Bekish yard encounter when it is not already running.</summary>
internal sealed record BeginBekishDogEncounter : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var state = context.State;
        if (state.CurrentScene != Scenes.BekishYard ||
            state.Flags.Contains(Flags.DogDead) ||
            state.Flags.Contains(Flags.DogAsleep) ||
            state.Flags.Contains(Flags.DogChasing))
        {
            return;
        }

        ChaseScenes.TryStartChaseAtSceneStart(
            context,
            Actors.Dog,
            Sequences.DogChaseBekishYard,
            ChaseScenes.DogStarts,
            Facing.Left);
    }
}
