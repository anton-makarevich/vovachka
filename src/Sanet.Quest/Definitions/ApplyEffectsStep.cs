using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Definitions;

/// <summary>Applies a list of effects.</summary>
public sealed record ApplyEffectsStep(IReadOnlyList<IQuestEffect> Effects) : SequenceStep;
