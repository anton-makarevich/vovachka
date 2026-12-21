namespace Sanet.Quest;

/// <summary>Identifies the rule or connection whose effects are queued for a pending walk-then-act interaction.</summary>
public sealed record PendingInteractionState(
    RuleId? RuleId = null,
    SceneConnectionId? ConnectionId = null);
