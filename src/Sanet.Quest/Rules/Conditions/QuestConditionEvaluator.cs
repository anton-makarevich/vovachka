namespace Sanet.Quest;

/// <summary>Evaluates content conditions against state.</summary>
internal static class QuestConditionEvaluator
{
    internal static bool Evaluate(QuestDefinition definition, QuestState state, IQuestCondition? condition)
    {
        if (condition is null)
        {
            return false;
        }

        return condition.Evaluate(new QuestConditionContext(definition, state));
    }

    internal static bool EvaluateAll(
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
