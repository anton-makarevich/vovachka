namespace Sanet.Quest;

/// <summary>Navigates directly to a scene and spawn.</summary>
public sealed record ChangeSceneStep(
    SceneId Scene,
    SpawnId Spawn,
    SceneTransitionStyle Style = SceneTransitionStyle.Fade,
    SceneNavigationCause Cause = SceneNavigationCause.Scripted) : SequenceStep;
