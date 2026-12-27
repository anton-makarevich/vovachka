using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Sets a boolean flag.</summary>
public sealed record SetFlag(FlagId Flag) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Flags.Add(Flag);
}
