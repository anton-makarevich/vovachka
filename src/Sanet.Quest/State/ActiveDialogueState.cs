using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Serialisable state of an active dialogue.</summary>
public sealed class ActiveDialogueState
{
    /// <summary>Active dialogue id.</summary>
    public required DialogueId Dialogue { get; init; }

    /// <summary>Current dialogue node id.</summary>
    public required string NodeId { get; set; }
}
