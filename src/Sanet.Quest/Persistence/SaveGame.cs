using Sanet.Quest.Core;

namespace Sanet.Quest.Persistence;

/// <summary>Versioned serialisable snapshot of engine state.</summary>
public sealed record SaveGame
{
    /// <summary>Current snapshot schema format version.</summary>
    public const int CurrentFormatVersion = 1;

    /// <summary>Snapshot schema format version.</summary>
    public int FormatVersion { get; init; } = CurrentFormatVersion;

    /// <summary>World identifier.</summary>
    public string WorldId { get; init; } = string.Empty;

    /// <summary>World content version.</summary>
    public int WorldVersion { get; init; }

    /// <summary>Time the snapshot was created.</summary>
    public DateTimeOffset SavedAtUtc { get; init; }

    /// <summary>Current chapter.</summary>
    public ChapterId Chapter { get; init; }

    /// <summary>Current scene.</summary>
    public SceneId Scene { get; init; }

    /// <summary>Current spawn.</summary>
    public SpawnId Spawn { get; init; }

    /// <summary>Hero actor state.</summary>
    public SaveActor? Hero { get; init; }

    /// <summary>Story flags.</summary>
    public IReadOnlyList<FlagId> Flags { get; init; } = [];

    /// <summary>Story variables.</summary>
    public IReadOnlyDictionary<VariableId, int> Variables { get; init; } = new Dictionary<VariableId, int>();

    /// <summary>Inventory contents.</summary>
    public IReadOnlyList<SaveInventoryItem> Inventory { get; init; } = [];

    /// <summary>Last owned inventory item selected as a tool, if any.</summary>
    public ItemId? QuickItemId { get; init; }

    /// <summary>Non-hero actor states keyed by actor id.</summary>
    public IReadOnlyDictionary<ActorId, SaveActor> Actors { get; init; } = new Dictionary<ActorId, SaveActor>();

    /// <summary>Scene runtime states keyed by scene id.</summary>
    public IReadOnlyDictionary<SceneId, SaveSceneRuntime> SceneRuntime { get; init; } =
        new Dictionary<SceneId, SaveSceneRuntime>();

    /// <summary>Active sequences.</summary>
    public IReadOnlyList<SaveActiveSequence> ActiveSequences { get; init; } = [];

    /// <summary>Queued walk-then-act interaction waiting for the hero to arrive.</summary>
    public SavePendingInteraction? PendingInteraction { get; init; }

    /// <summary>Chapter-start checkpoint, if captured.</summary>
    public SaveChapterCheckpoint? ChapterCheckpoint { get; init; }

    /// <summary>Journal entries.</summary>
    public IReadOnlyList<TextKey> Journal { get; init; } = [];

    /// <summary>Visited scenes.</summary>
    public IReadOnlyList<SceneId> VisitedScenes { get; init; } = [];

    /// <summary>Visited hotspots.</summary>
    public IReadOnlyList<HotspotId> VisitedHotspots { get; init; } = [];

    /// <summary>Current score.</summary>
    public int Score { get; init; }

    /// <summary>Active dialogue state, if any.</summary>
    public SaveActiveDialogue? ActiveDialogue { get; init; }

    /// <summary>Reached ending, if any.</summary>
    public EndingId? Ending { get; init; }
}
