namespace Sanet.Quest.Rules.Effects;

/// <summary>Stops every active sequence.</summary>
public sealed record StopAllSequences : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.ActiveSequences.Clear();
}
