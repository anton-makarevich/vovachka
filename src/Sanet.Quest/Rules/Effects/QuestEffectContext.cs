using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Context supplied to effects during application.</summary>
public sealed class QuestEffectContext
{
    private readonly List<QuestEvent> _events;

    internal QuestEffectContext(
        QuestSession session,
        QuestDefinition definition,
        QuestState state,
        List<QuestEvent> events)
    {
        Session = session;
        Definition = definition;
        State = state;
        _events = events;
    }

    /// <summary>Quest world definition.</summary>
    public QuestDefinition Definition { get; }

    /// <summary>Current mutable quest state.</summary>
    public QuestState State { get; }

    /// <summary>Events emitted so far during this effect application.</summary>
    public IReadOnlyList<QuestEvent> Events => _events;

    internal QuestSession Session { get; }

    internal List<QuestEvent> EventBuffer => _events;

    /// <summary>Emits a semantic event.</summary>
    public void Emit(QuestEvent questEvent)
    {
        ArgumentNullException.ThrowIfNull(questEvent);
        _events.Add(questEvent);
    }

    /// <summary>Evaluates a condition against the current state.</summary>
    public bool Evaluate(IQuestCondition condition)
    {
        ArgumentNullException.ThrowIfNull(condition);
        return condition.Evaluate(new QuestConditionContext(Definition, State));
    }

    /// <summary>Applies another effect within this context.</summary>
    public void Apply(IQuestEffect effect)
    {
        ArgumentNullException.ThrowIfNull(effect);
        effect.Apply(this);
    }
}
