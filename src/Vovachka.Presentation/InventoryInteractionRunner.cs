using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using VerbIds = Sanet.Vovachka.Game.Ids.Verbs;

namespace Sanet.Vovachka.Presentation;

/// <summary>Runs inventory pause/resume transitions and item look/combination requests.</summary>
internal sealed class InventoryInteractionRunner
{
    private readonly IGameSessionHost _host;

    internal InventoryInteractionRunner(IGameSessionHost host)
    {
        ArgumentNullException.ThrowIfNull(host);
        _host = host;
    }

    internal InteractionOutcome PauseInventory(bool isOpen)
    {
        var session = _host.Quest.Session;
        if (isOpen)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "inventory is already open");
        }

        if (session.Status != QuestStatus.Running)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "game ended");
        }

        if (!_host.CanOpenInventory)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "input locked");
        }

        return _host.Execute(current => current.Pause(PauseReason.Inventory));
    }

    internal InteractionOutcome ResumeInventory(bool isOpen)
    {
        var session = _host.Quest.Session;
        if (!isOpen)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "inventory is not open");
        }

        return _host.Execute(current => current.Resume(PauseReason.Inventory));
    }

    internal InteractionOutcome ValidateItemActivation(ItemId itemId)
    {
        var session = _host.Quest.Session;
        if (session.Status == QuestStatus.Ended)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "game ended");
        }

        if (!_host.CanInteractWithInventory)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "input locked");
        }

        if (!session.State.Inventory.Contains(itemId))
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "item is not owned");
        }

        return new InteractionOutcome([], session.Status, session.InputLocked, null);
    }

    internal InteractionOutcome ExecuteLook(ItemId itemId, bool isOpen, Action<bool> setOpen) =>
        Execute(VerbIds.Look, null, itemId, isOpen, setOpen);

    internal InteractionOutcome ExecuteCombination(
        ItemId tool,
        ItemId target,
        bool isOpen,
        Action<bool> setOpen) =>
        Execute(null, tool, target, isOpen, setOpen);

    private InteractionOutcome Execute(
        VerbId? verb,
        ItemId? tool,
        ItemId target,
        bool isOpen,
        Action<bool> setOpen)
    {
        var session = _host.Quest.Session;
        if (session.Status == QuestStatus.Ended)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "game ended");
        }

        if (!_host.CanInteractWithInventory)
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "input locked");
        }

        if (!session.State.Inventory.Contains(target))
        {
            return InteractionOutcome.Rejected(session.Status, session.InputLocked, "item is not owned");
        }

        var wasOpen = isOpen;
        if (wasOpen)
        {
            var resume = _host.Execute(current => current.Resume(PauseReason.Inventory));
            if (resume.Accepted)
            {
                setOpen(false);
            }
        }

        try
        {
            var request = new InteractionRequest(
                verb,
                tool,
                new InteractionTarget.InventoryItem(target),
                Approach: InteractionApproach.Auto);
            return _host.Execute(current => current.Interact(request));
        }
        finally
        {
            ReopenAfterInteraction(wasOpen, setOpen);
        }
    }

    private void ReopenAfterInteraction(bool wasOpen, Action<bool> setOpen)
    {
        var session = _host.Quest.Session;
        if (!wasOpen ||
            session.Status != QuestStatus.Running ||
            session.State.ActiveDialogue is not null)
        {
            return;
        }

        var pause = _host.Execute(current => current.Pause(PauseReason.Inventory));
        if (pause.Accepted)
        {
            setOpen(true);
        }
    }
}
