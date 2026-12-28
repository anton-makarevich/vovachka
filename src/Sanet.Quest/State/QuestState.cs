using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>All mutable game state; this is the object snapshots serialise.</summary>
public sealed class QuestState
{
    private InventoryState _inventory = new();

    /// <summary>Creates an empty quest state.</summary>
    public QuestState()
    {
        _inventory.ItemRemoved += OnInventoryItemRemoved;
    }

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
    public InventoryState Inventory
    {
        get => _inventory;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            if (ReferenceEquals(_inventory, value))
            {
                return;
            }

            _inventory.ItemRemoved -= OnInventoryItemRemoved;
            _inventory = value;
            _inventory.ItemRemoved += OnInventoryItemRemoved;
            RestoreQuickItem(QuickItemId);
        }
    }

    /// <summary>Last owned inventory item selected as a tool, if any.</summary>
    public ItemId? QuickItemId { get; private set; }

    /// <summary>Reads a story variable or item-scoped variable referenced by <paramref name="reference"/>.</summary>
    public int GetVariable(VariableReference reference) =>
        reference.Item is { } item
            ? Inventory.GetVariable(item, reference.Variable)
            : Variables.GetValueOrDefault(reference.Variable);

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

    /// <summary>Records an owned inventory item as the last item selected as a tool.</summary>
    public bool RecordQuickItem(ItemId itemId)
    {
        if (!Inventory.Contains(itemId))
        {
            return false;
        }

        QuickItemId = itemId;
        return true;
    }

    internal void RestoreQuickItem(ItemId? itemId)
    {
        QuickItemId = itemId is not null && Inventory.Contains(itemId.Value)
            ? itemId
            : null;
    }

    private void OnInventoryItemRemoved(ItemId itemId)
    {
        if (QuickItemId == itemId)
        {
            QuickItemId = null;
        }
    }
}
