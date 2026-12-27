using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Context supplied to conditions during evaluation.</summary>
public sealed class QuestConditionContext
{
    /// <summary>Creates a context for the given world and state.</summary>
    public QuestConditionContext(QuestDefinition definition, QuestState state)
    {
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        State = state ?? throw new ArgumentNullException(nameof(state));
    }

    /// <summary>Quest world definition.</summary>
    public QuestDefinition Definition { get; }

    /// <summary>Current mutable quest state.</summary>
    public QuestState State { get; }
}
