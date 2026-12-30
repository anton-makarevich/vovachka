using Sanet.Quest.Core;

namespace Sanet.Quest.Persistence;

/// <summary>Snapshot representation of one scene's runtime state.</summary>
public sealed record SaveSceneRuntime(
    IReadOnlyDictionary<HotspotId, SaveHotspotRuntime>? Hotspots = null,
    IReadOnlyDictionary<string, string>? Properties = null,
    int VisitCount = 0,
    IReadOnlyDictionary<string, ScenePoint>? SpritePositions = null);
