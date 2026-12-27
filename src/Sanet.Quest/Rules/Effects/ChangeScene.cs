using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Navigates directly to a scene and spawn without a connection.</summary>
public sealed record ChangeScene(
    SceneId Scene,
    SpawnId Spawn,
    SceneTransitionStyle Style = SceneTransitionStyle.Fade,
    SceneNavigationCause Cause = SceneNavigationCause.Scripted) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context) =>
        context.Session.Flow.NavigateTo(Scene, Spawn, Style, Cause, context.EventBuffer);
}
