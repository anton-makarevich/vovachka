using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that the active scene changed.</summary>
public sealed record SceneChangedEvent(
    SceneId From,
    SceneId To,
    SpawnId Spawn,
    SceneTransitionStyle Style,
    SceneNavigationCause Cause,
    SceneEntry Entry) : QuestEvent
{
    /// <summary>Edge through which the actor entered the destination scene.</summary>
    public SceneEdge EntryEdge => Entry.Edge;
}
