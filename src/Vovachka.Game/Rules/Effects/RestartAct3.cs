using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Restarts Act III from its chapter checkpoint and replays the village bus arrival.</summary>
internal sealed record RestartAct3 : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        context.Apply(new RestartChapter());
        context.Apply(new SetActorVisible(Actors.Hero, false));
        context.Apply(new StartSequence(Sequences.Act3Arrival));
    }
}
