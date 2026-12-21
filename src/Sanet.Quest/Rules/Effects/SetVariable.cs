namespace Sanet.Quest;

/// <summary>Sets an integer variable.</summary>
public sealed record SetVariable(VariableId Variable, int Value) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Variables[Variable] = Value;
}
