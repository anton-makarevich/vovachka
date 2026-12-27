using Sanet.Quest.Core;

namespace Sanet.Quest.Persistence;

/// <summary>Snapshot representation of an active dialogue.</summary>
public sealed record SaveActiveDialogue(DialogueId Dialogue, string NodeId);
