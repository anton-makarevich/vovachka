using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>All mutable game state; this is the object snapshots serialise.</summary>
public sealed class QuestState
{
    /// <summary>World identifier this state belongs to.</summary>
    public required string WorldId { get; init; }

    /// <summary>World content version this state was created for.</summary>
    public required int WorldVersion { get; init; }

    /// <summary>Current chapter.</summary>
    public ChapterId Chapter { get; set; }

    /// <summary>Current scene.</summary>
    public SceneId CurrentScene { get; set; }

    /// <summary>Current spawn point in <see cref="CurrentScene"/>.</summary>
    public SpawnId CurrentSpawn { get; set; }

    /// <summary>Hero actor id.</summary>
    public ActorId Hero { get; init; }

    /// <summary>Hero actor state.</summary>
    public ActorState HeroState => Actors[Hero];

    /// <summary>Set of story flags.</summary>
    public HashSet<FlagId> Flags { get; init; } = [];

    /// <summary>Integer story variables; missing variables read as zero.</summary>
    public Dictionary<VariableId, int> Variables { get; init; } = [];

    /// <summary>Inventory contents.</summary>
    public InventoryState Inventory { get; init; } = new();

    /// <summary>Actor runtime states.</summary>
    public Dictionary<ActorId, ActorState> Actors { get; init; } = [];

    /// <summary>Per-scene runtime states.</summary>
    public Dictionary<SceneId, SceneRuntimeState> Scenes { get; init; } = [];

    /// <summary>Active deterministic sequences.</summary>
    public Dictionary<SequenceId, ActiveSequenceState> ActiveSequences { get; init; } = [];

    /// <summary>Chapter-start checkpoint restored by chapter restart.</summary>
    public ChapterCheckpoint? ChapterStart { get; set; }

    /// <summary>Visited scenes.</summary>
    public HashSet<SceneId> VisitedScenes { get; init; } = [];

    /// <summary>Visited hotspots.</summary>
    public HashSet<HotspotId> VisitedHotspots { get; init; } = [];

    /// <summary>Current score.</summary>
    public int Score { get; set; }

    /// <summary>Journal entries.</summary>
    public JournalState Journal { get; init; } = new();

    /// <summary>Active dialogue state, if a dialogue is running.</summary>
    public ActiveDialogueState? ActiveDialogue { get; set; }

    /// <summary>Queued walk-then-act interaction waiting for the hero to arrive.</summary>
    public PendingInteractionState? PendingInteraction { get; set; }

    /// <summary>Ending reached by the session, if any.</summary>
    public EndingId? Ending { get; set; }
}
