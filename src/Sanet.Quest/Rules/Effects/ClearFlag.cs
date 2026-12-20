namespace Sanet.Quest;

/// <summary>Clears a boolean flag.</summary>
public sealed record ClearFlag(FlagId Flag) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Flags.Remove(Flag);
}
