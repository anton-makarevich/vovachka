using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Mutable state captured at chapter start and restored by chapter restart.</summary>
public sealed class ChapterCheckpoint
{
    /// <summary>Chapter the checkpoint belongs to.</summary>
    public required ChapterId Chapter { get; init; }

    /// <summary>Chapter start scene.</summary>
    public required SceneId Scene { get; init; }

    /// <summary>Chapter start spawn.</summary>
    public required SpawnId Spawn { get; init; }

    /// <summary>Hero actor id.</summary>
    public required ActorId Hero { get; init; }

    /// <summary>Flags at chapter start.</summary>
    public HashSet<FlagId> Flags { get; init; } = [];

    /// <summary>Variables at chapter start.</summary>
    public Dictionary<VariableId, int> Variables { get; init; } = [];

    /// <summary>Inventory at chapter start.</summary>
    public Dictionary<ItemId, int> Inventory { get; init; } = [];

    /// <summary>Item-scoped variables at chapter start.</summary>
    public Dictionary<ItemId, Dictionary<VariableId, int>> InventoryVariables { get; init; } = [];

    /// <summary>Actor states at chapter start.</summary>
    public Dictionary<ActorId, ActorState> Actors { get; init; } = [];

    /// <summary>Scene runtime states at chapter start.</summary>
    public Dictionary<SceneId, SceneRuntimeState> Scenes { get; init; } = [];

    /// <summary>Visited scenes at chapter start.</summary>
    public HashSet<SceneId> VisitedScenes { get; init; } = [];

    /// <summary>Visited hotspots at chapter start.</summary>
    public HashSet<HotspotId> VisitedHotspots { get; init; } = [];

    /// <summary>Score at chapter start.</summary>
    public int Score { get; init; }

    /// <summary>Journal at chapter start.</summary>
    public JournalState Journal { get; init; } = new();
}
