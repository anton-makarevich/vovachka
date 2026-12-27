using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Writes the pending walk-then-act interaction into a snapshot.</summary>
internal static class SavePendingInteractionWriter
{
    internal static SaveGame Apply(SaveGame save, QuestState state) => save with
    {
        PendingInteraction = state.PendingInteraction is null
            ? null
            : new SavePendingInteraction(
                state.PendingInteraction.RuleId,
                state.PendingInteraction.ConnectionId)
    };
}
