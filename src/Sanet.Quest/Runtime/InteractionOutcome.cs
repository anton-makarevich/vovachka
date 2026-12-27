using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Result of a session command.</summary>
public sealed record InteractionOutcome(
    IReadOnlyList<QuestEvent> Events,
    QuestStatus Status,
    bool InputLocked,
    SequenceId? PendingSequence)
{
    /// <summary>Whether the command was accepted.</summary>
    public bool Accepted { get; init; } = true;

    /// <summary>Machine-readable rejection reason when <see cref="Accepted"/> is false.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Creates a rejected outcome with no events.</summary>
    public static InteractionOutcome Rejected(QuestStatus status, bool inputLocked, string reason) =>
        new([], status, inputLocked, null)
        {
            Accepted = false,
            RejectionReason = reason
        };
}
