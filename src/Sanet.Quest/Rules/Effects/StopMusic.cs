namespace Sanet.Quest;

/// <summary>Emits a stop-music event.</summary>
public sealed record StopMusic : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new StopMusicEvent());
}
