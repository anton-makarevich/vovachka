namespace Sanet.Quest;

/// <summary>Succeeds when the flag is clear.</summary>
public sealed record FlagClear(FlagId Flag) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) => !context.State.Flags.Contains(Flag);
}
