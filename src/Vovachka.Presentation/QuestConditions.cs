using Sanet.Quest;

namespace Sanet.Vovachka.Presentation;

internal static class QuestConditions
{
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
