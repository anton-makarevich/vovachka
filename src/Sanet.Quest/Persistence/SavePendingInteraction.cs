namespace Sanet.Quest;

/// <summary>Snapshot representation of a queued walk-then-act interaction.</summary>
public sealed record SavePendingInteraction(
    RuleId? RuleId = null,
    SceneConnectionId? ConnectionId = null);
