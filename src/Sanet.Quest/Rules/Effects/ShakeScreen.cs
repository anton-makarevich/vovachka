using Sanet.Quest.Runtime;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Emits a screen-shake event.</summary>
public sealed record ShakeScreen(double DurationSeconds = 0.5) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) => context.Emit(new ShakeScreenEvent(DurationSeconds));
}
