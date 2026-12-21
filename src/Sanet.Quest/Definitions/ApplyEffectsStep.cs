namespace Sanet.Quest;

/// <summary>Applies a list of effects.</summary>
public sealed record ApplyEffectsStep(IReadOnlyList<IQuestEffect> Effects) : SequenceStep;
