namespace Sanet.Quest.Rules.Effects;

/// <summary>Adds to the score.</summary>
public sealed record AddScore(int Amount) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Score += Amount;
}
