namespace Sanet.Quest;

/// <summary>Emits a music cue event.</summary>
public sealed record PlayMusic(AudioCueId Cue) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new PlayMusicEvent(Cue));
}
