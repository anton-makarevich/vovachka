namespace Sanet.Quest.Core;

/// <summary>Records an actor's cross-scene transition between scenes.</summary>
public readonly record struct SceneTransition(
    SceneId FromScene,
    ScenePoint ExitPoint,
    SceneId ToScene,
    SceneEntry Entry);
