using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Evaluates content conditions against state.</summary>
public static class QuestConditionEvaluator
{
    /// <summary>Evaluates a single condition, returning false when it is missing.</summary>
    public static bool Evaluate(QuestDefinition definition, QuestState state, IQuestCondition? condition)
    {
        if (condition is null)
        {
            return false;
        }

        return condition.Evaluate(new QuestConditionContext(definition, state));
    }

    /// <summary>Evaluates all conditions, treating a missing list as satisfied.</summary>
    public static bool EvaluateAll(
        QuestDefinition definition,
        QuestState state,
        IReadOnlyList<IQuestCondition>? conditions)
    {
        if (conditions is null)
        {
            return true;
        }

        var context = new QuestConditionContext(definition, state);
        foreach (var condition in conditions)
        {
            if (condition is null || !condition.Evaluate(context))
            {
                return false;
            }
        }

        return true;
    }
}
