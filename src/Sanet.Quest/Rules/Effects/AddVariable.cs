using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Adds a delta to an integer variable.</summary>
public sealed record AddVariable(VariableId Variable, int Delta) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.State.Variables[Variable] = context.State.Variables.GetValueOrDefault(Variable) + Delta;
}
