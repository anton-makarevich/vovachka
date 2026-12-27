namespace Sanet.Quest.Rules.Conditions;

/// <summary>Extension point for content-defined interaction conditions.</summary>
public interface IQuestCondition
{
    /// <summary>Evaluates the condition against the current quest state.</summary>
    bool Evaluate(QuestConditionContext context);
}
