using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Starts the shared policeman chase when no pursuit is active in a supported scene.</summary>
internal sealed record EnsurePolicemanChase : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var state = context.State;
        if (!state.Flags.Contains(Flags.AlarmActive))
        {
            return;
        }

        ChaseScenes.TryStartChase(context, Sequences.PolicemanChase, ChaseScenes.PolicemanScenes);
    }
}
