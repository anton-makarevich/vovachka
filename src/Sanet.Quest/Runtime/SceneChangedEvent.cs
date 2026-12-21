namespace Sanet.Quest;

/// <summary>Reports that the active scene changed.</summary>
public sealed record SceneChangedEvent(
    SceneId From,
    SceneId To,
    SpawnId Spawn,
    SceneTransitionStyle Style,
    SceneNavigationCause Cause) : QuestEvent;
