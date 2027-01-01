namespace Sanet.Quest.Core;

/// <summary>Describes the edge and point through which an actor entered a scene.</summary>
public readonly record struct SceneEntry(SceneEdge Edge, ScenePoint Point);
