using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Applies one of two effect lists based on a condition.</summary>
public sealed record Conditional(
    IQuestCondition Condition,
    IReadOnlyList<IQuestEffect> ThenEffects,
    IReadOnlyList<IQuestEffect>? ElseEffects = null) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var effects = context.Evaluate(Condition) ? ThenEffects : ElseEffects;
        if (effects is null)
        {
            return;
        }

        foreach (var effect in effects)
        {
            effect.Apply(context);
        }
    }
}
