using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Runs dialogue graphs one node at a time.</summary>
public sealed class DialogueRunner
{
    private const int MaxAutomaticNodes = 1000;
    private readonly QuestSession _session;

    internal DialogueRunner(QuestSession session)
    {
        _session = session;
    }

    /// <summary>Continues past a spoken line to the next node.</summary>
    public InteractionOutcome Continue()
    {
        _session.Flow.BeginCommand();
        if (_session.Status == QuestStatus.Ended)
        {
            return _session.CompleteOutcome([], false, "game ended");
        }

        if (_session.State.ActiveDialogue is null)
        {
            return _session.CompleteOutcome([], false, "no active dialogue");
        }

        var events = new List<QuestEvent>();
        if (!ContinueInternal(events))
        {
            return _session.CompleteOutcome([], false, "dialogue is not awaiting continuation");
        }

        return _session.CompleteOutcome(events, true);
    }

    /// <summary>Returns the options currently available in the active choice node.</summary>
    /// <remarks>
    /// Returns an empty list when no dialogue is active or the active node is not a choice node.
    /// </remarks>
    public IReadOnlyList<ChoiceOption> GetAvailableChoices()
    {
        var active = _session.State.ActiveDialogue;
        if (active is null)
        {
            return [];
        }

        var dialogue = _session.Definition.FindDialogue(active.Dialogue);
        var node = dialogue is null ? null : FindNode(dialogue, active.NodeId);
        return node is ChoiceNode choice ? CollectAvailableChoices(choice) : [];
    }

    /// <summary>Selects an available option in the current choice node.</summary>
    public InteractionOutcome Choose(string optionId)
    {
        _session.Flow.BeginCommand();
        if (_session.Status == QuestStatus.Ended)
        {
            return _session.CompleteOutcome([], false, "game ended");
        }

        if (_session.State.ActiveDialogue is null)
        {
            return _session.CompleteOutcome([], false, "no active dialogue");
        }

        var events = new List<QuestEvent>();
        if (!ChooseInternal(optionId, events))
        {
            return _session.CompleteOutcome([], false, "dialogue option is not available");
        }

        return _session.CompleteOutcome(events, true);
    }

    internal void StartInternal(DialogueId dialogueId, List<QuestEvent> events)
    {
        if (_session.State.ActiveDialogue is not null)
        {
            return;
        }

        var dialogue = _session.Definition.FindDialogue(dialogueId);
        if (dialogue is null || FindNode(dialogue, dialogue.EntryNodeId) is null)
        {
            return;
        }

        _session.State.ActiveDialogue = new ActiveDialogueState
        {
            Dialogue = dialogueId,
            NodeId = dialogue.EntryNodeId
        };
        events.Add(new StartDialogueEvent(dialogueId));
        Advance(events);
    }

    internal void EndInternal(List<QuestEvent> events)
    {
        var active = _session.State.ActiveDialogue;
        if (active is null)
        {
            return;
        }

        _session.State.ActiveDialogue = null;
        events.Add(new DialogueEndedEvent(active.Dialogue));
    }

    internal void DiscardUnresolvableRestoredDialogue()
    {
        var active = _session.State.ActiveDialogue;
        if (active is null)
        {
            return;
        }

        var dialogue = _session.Definition.FindDialogue(active.Dialogue);
        var node = dialogue is null ? null : FindNode(dialogue, active.NodeId);
        if (node is SayNode)
        {
            return;
        }

        if (node is ChoiceNode && GetAvailableChoices().Count > 0)
        {
            return;
        }

        _session.State.ActiveDialogue = null;
    }

    private bool ContinueInternal(List<QuestEvent> events)
    {
        var active = _session.State.ActiveDialogue;
        if (active is null)
        {
            return false;
        }

        var dialogue = _session.Definition.FindDialogue(active.Dialogue);
        var node = dialogue is null ? null : FindNode(dialogue, active.NodeId);
        if (dialogue is null || node is not SayNode say)
        {
            return false;
        }

        if (say.Next is null)
        {
            EndInternal(events);
            return true;
        }

        active.NodeId = say.Next;
        Advance(events);
        return true;
    }

    private bool ChooseInternal(string optionId, List<QuestEvent> events)
    {
        var active = _session.State.ActiveDialogue;
        if (active is null)
        {
            return false;
        }

        var dialogue = _session.Definition.FindDialogue(active.Dialogue);
        var node = dialogue is null ? null : FindNode(dialogue, active.NodeId);
        if (dialogue is null || node is not ChoiceNode choice)
        {
            return false;
        }

        var option = FindAvailableOption(choice, optionId);
        if (option is null)
        {
            return false;
        }

        _session.Flow.ApplyEffects(option.Effects, events);
        if (_session.State.ActiveDialogue is null)
        {
            return true;
        }

        if (option.Next is null)
        {
            EndInternal(events);
            return true;
        }

        active.NodeId = option.Next;
        Advance(events);
        return true;
    }

    private DialogueChoice? FindAvailableOption(ChoiceNode choice, string optionId)
    {
        foreach (var option in choice.Options)
        {
            if (option.Id == optionId && _session.Flow.EvaluateConditions(option.Conditions))
            {
                return option;
            }
        }

        return null;
    }

    private void Advance(List<QuestEvent> events)
    {
        var guard = 0;
        while (_session.State.ActiveDialogue is not null && guard++ < MaxAutomaticNodes)
        {
            if (!AdvanceCurrentNode(events))
            {
                return;
            }
        }

        if (_session.State.ActiveDialogue is not null)
        {
            var active = _session.State.ActiveDialogue;
            throw new InvalidOperationException(
                $"Dialogue '{active.Dialogue}' exceeded {MaxAutomaticNodes} automatic node advances.");
        }
    }

    private bool AdvanceCurrentNode(List<QuestEvent> events)
    {
        var active = _session.State.ActiveDialogue;
        if (active is null)
        {
            return false;
        }

        var dialogue = _session.Definition.FindDialogue(active.Dialogue);
        var node = dialogue is null ? null : FindNode(dialogue, active.NodeId);
        if (dialogue is null || node is null)
        {
            EndInternal(events);
            return false;
        }

        if (node is ConditionNode condition)
        {
            active.NodeId = _session.Flow.EvaluateCondition(condition.Condition)
                ? condition.ThenNodeId
                : condition.ElseNodeId;
            return true;
        }

        if (node is EffectsNode effects)
        {
            return AdvanceEffectsNode(active, effects, events);
        }

        if (node is SayNode say)
        {
            events.Add(new ShowMessageEvent(
                say.Text,
                say.Speaker,
                say.ContinueText,
                CloseOnContinue: say.CloseOnContinue));
            return false;
        }

        if (node is ChoiceNode choice)
        {
            PresentChoices(choice, events);
            return false;
        }

        EndInternal(events);
        return false;
    }

    private bool AdvanceEffectsNode(
        ActiveDialogueState active,
        EffectsNode effects,
        List<QuestEvent> events)
    {
        _session.Flow.ApplyEffects(effects.Effects, events);
        if (_session.State.ActiveDialogue is null)
        {
            return false;
        }

        if (effects.Next is null)
        {
            EndInternal(events);
            return false;
        }

        active.NodeId = effects.Next;
        return true;
    }

    private void PresentChoices(ChoiceNode choice, List<QuestEvent> events)
    {
        var options = CollectAvailableChoices(choice);
        if (options.Count == 0)
        {
            EndInternal(events);
            return;
        }

        events.Add(new ShowChoicesEvent(options, choice.Text, choice.Speaker));
    }

    private List<ChoiceOption> CollectAvailableChoices(ChoiceNode choice)
    {
        var options = new List<ChoiceOption>();
        foreach (var option in choice.Options)
        {
            if (_session.Flow.EvaluateConditions(option.Conditions))
            {
                options.Add(new ChoiceOption(option.Id, option.Text));
            }
        }

        return options;
    }

    private static DialogueNode? FindNode(DialogueDefinition dialogue, string nodeId)
    {
        foreach (var node in dialogue.Nodes)
        {
            if (node.Id == nodeId)
            {
                return node;
            }
        }

        return null;
    }
}
