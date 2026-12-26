using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when the flag is set.</summary>
public sealed record FlagSet(FlagId Flag) : IQuestCondition
{
    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context) => context.State.Flags.Contains(Flag);
}
