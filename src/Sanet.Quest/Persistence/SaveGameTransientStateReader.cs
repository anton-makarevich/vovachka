using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Reads dialogue and pending-interaction snapshot records into state.</summary>
internal static class SaveGameTransientStateReader
{
    internal static void Copy(SaveGame save, QuestState state)
    {
        state.ActiveDialogue = save.ActiveDialogue is null
            ? null
            : new ActiveDialogueState
            {
                Dialogue = save.ActiveDialogue.Dialogue,
                NodeId = save.ActiveDialogue.NodeId
            };
        state.PendingInteraction = save.PendingInteraction is null
            ? null
            : new PendingInteractionState(
                save.PendingInteraction.RuleId,
                save.PendingInteraction.ConnectionId);
    }
}
