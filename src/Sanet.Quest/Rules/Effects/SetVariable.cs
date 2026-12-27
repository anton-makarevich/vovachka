using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Sets an integer variable.</summary>
public sealed record SetVariable(VariableId Variable, int Value) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Variables[Variable] = Value;
}
