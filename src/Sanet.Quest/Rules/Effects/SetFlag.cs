namespace Sanet.Quest;

/// <summary>Sets a boolean flag.</summary>
public sealed record SetFlag(FlagId Flag) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.State.Flags.Add(Flag);
}
