using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Applies effect lists through a shared effect context.</summary>
internal static class QuestEffectRunner
{
    internal static void Apply(
        QuestDefinition definition,
        QuestState state,
        QuestSession session,
        IReadOnlyList<IQuestEffect>? effects,
        List<QuestEvent> events)
    {
        if (effects is null)
        {
            return;
        }

        var context = new QuestEffectContext(session, definition, state, events);
        foreach (var effect in effects)
        {
            effect?.Apply(context);
        }
    }
}
