using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Clears a boolean flag.</summary>
public sealed record ClearFlag(FlagId Flag) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Flags.Remove(Flag);
}
