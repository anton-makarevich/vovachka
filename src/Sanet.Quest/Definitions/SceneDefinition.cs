using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a navigable scene.</summary>
public sealed record SceneDefinition(
    SceneId Id,
    TextKey Name,
    SceneExtent Extent,
    IReadOnlyList<SpawnPointDefinition> SpawnPoints,
    IReadOnlyList<HotspotDefinition> Hotspots,
    IReadOnlyList<WalkAreaDefinition> WalkAreas,
    IReadOnlyList<SceneConnectionDefinition> Connections,
    IReadOnlyList<SceneEventDefinition> Events,
    SceneLoadHint LoadHint = SceneLoadHint.WholeScene,
    IReadOnlyList<SceneRegionDefinition>? Regions = null,
    IReadOnlyList<ActorPlacementDefinition>? InitialActors = null,
    string? BackgroundKey = null,
    AudioCueId? AmbienceCue = null,
    string? LightingKey = null,
    bool IsUnused = false,
    IReadOnlyList<SceneSpriteDefinition>? Sprites = null,
    IReadOnlyList<SceneLabelDefinition>? Labels = null);
