using Sanet.Quest.Core;

namespace Sanet.Quest.Persistence;

/// <summary>Snapshot representation of the chapter-start checkpoint.</summary>
public sealed record SaveChapterCheckpoint(
    ChapterId Chapter,
    SceneId Scene,
    SpawnId Spawn,
    ActorId Hero,
    IReadOnlyList<FlagId> Flags,
    IReadOnlyDictionary<VariableId, int> Variables,
    IReadOnlyList<SaveInventoryItem> Inventory,
    IReadOnlyDictionary<ActorId, SaveActor> Actors,
    IReadOnlyDictionary<SceneId, SaveSceneRuntime> SceneRuntime,
    IReadOnlyList<SceneId> VisitedScenes,
    IReadOnlyList<HotspotId> VisitedHotspots,
    int Score,
    IReadOnlyList<TextKey> Journal);
