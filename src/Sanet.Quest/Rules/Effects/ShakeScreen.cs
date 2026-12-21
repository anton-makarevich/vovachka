namespace Sanet.Quest;

/// <summary>Emits a screen-shake event.</summary>
public sealed record ShakeScreen(double DurationSeconds = 0.5) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new ShakeScreenEvent(DurationSeconds));
}
