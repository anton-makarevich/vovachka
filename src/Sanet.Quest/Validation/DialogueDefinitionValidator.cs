using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates dialogue graphs and their node references.</summary>
internal static class DialogueDefinitionValidator
{
    internal static void Validate(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var seenDialogueIds = new HashSet<DialogueId>();
        foreach (var dialogue in definition.Dialogues)
        {
            var owner = dialogue.Id.Value;
            ValidationHelpers.RequireIdentifier(owner, "dialogue", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(seenDialogueIds, dialogue.Id, "dialogue", errors, owner);
            ValidateDialogue(dialogue, definition, errors, owner);
        }
    }

    private static void ValidateDialogue(
        DialogueDefinition dialogue,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (string.IsNullOrWhiteSpace(dialogue.EntryNodeId))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, $"Dialogue '{owner}' has an empty entry node id.", owner);
        }

        var nodeIds = CollectNodeIds(dialogue.Nodes, errors, owner);
        if (!string.IsNullOrWhiteSpace(dialogue.EntryNodeId) && !nodeIds.Contains(dialogue.EntryNodeId))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Dialogue '{owner}' entry node '{dialogue.EntryNodeId}' does not exist.", owner);
        }

        foreach (var node in dialogue.Nodes)
        {
            if (node is not null)
            {
                ValidateNode(node, nodeIds, definition, errors, owner);
            }
        }

        if (dialogue.Nodes is not null && HasAutomaticFlowCycle(dialogue.Nodes))
        {
            ValidationHelpers.Add(
                errors,
                QuestValidationErrorCode.InvalidDefinition,
                $"Dialogue '{owner}' contains a cycle of auto-advancing nodes.",
                owner);
        }
    }

    private static HashSet<string> CollectNodeIds(
        IReadOnlyList<DialogueNode>? nodes,
        List<QuestValidationError> errors,
        string owner)
    {
        var nodeIds = new HashSet<string>(StringComparer.Ordinal);
        if (nodes is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Dialogue '{owner}' has no nodes.", owner);
            return nodeIds;
        }

        foreach (var node in nodes)
        {
            if (node is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Dialogue '{owner}' contains a null node.", owner);
                continue;
            }

            ValidationHelpers.RequireIdentifier(node.Id, "dialogue node", errors, owner);
            if (!string.IsNullOrWhiteSpace(node.Id))
            {
                ValidationHelpers.RequireDuplicateCheck(nodeIds, node.Id, "dialogue node", errors, owner);
            }
        }

        return nodeIds;
    }

    private static void ValidateNode(
        DialogueNode node,
        HashSet<string> nodeIds,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (!ValidateTextNode(node, nodeIds, definition, errors, owner) &&
            !ValidateGraphNode(node, nodeIds, definition, errors, owner) &&
            node is not EndNode)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Dialogue '{owner}' node '{node.Id}' has an unknown node type.", owner);
        }
    }

    private static bool ValidateTextNode(
        DialogueNode node,
        HashSet<string> nodeIds,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (node)
        {
            case SayNode say:
                ValidateSay(say, nodeIds, errors, owner);
                return true;
            case ChoiceNode choice:
                ValidateChoice(choice, nodeIds, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static bool ValidateGraphNode(
        DialogueNode node,
        HashSet<string> nodeIds,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (node)
        {
            case ConditionNode condition:
                ValidateConditionNode(condition, nodeIds, definition, errors, owner);
                return true;
            case EffectsNode effects:
                ValidateEffectsNode(effects, nodeIds, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static void ValidateSay(
        SayNode say,
        HashSet<string> nodeIds,
        List<QuestValidationError> errors,
        string owner)
    {
        ValidationHelpers.RequireText(say.Text, "dialogue line", errors, owner);
        if (say.Speaker is not null)
        {
            ValidationHelpers.RequireText(say.Speaker, "dialogue speaker", errors, owner);
        }

        if (say.ContinueText is not null)
        {
            ValidationHelpers.RequireText(say.ContinueText, "dialogue continue label", errors, owner);
        }

        RequireNextNode(say.Next, nodeIds, errors, owner, say.Id);
    }

    private static void ValidateChoice(
        ChoiceNode choice,
        HashSet<string> nodeIds,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (choice.Text is not null)
        {
            ValidationHelpers.RequireText(choice.Text, "dialogue choice question", errors, owner);
        }

        if (choice.Speaker is not null)
        {
            ValidationHelpers.RequireText(choice.Speaker, "dialogue choice speaker", errors, owner);
        }

        if (choice.Options is null || choice.Options.Count == 0)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Dialogue '{owner}' choice node '{choice.Id}' has no options.", owner);
            return;
        }

        var optionIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var option in choice.Options)
        {
            ValidateChoiceOption(option, optionIds, nodeIds, definition, errors, owner);
        }
    }

    private static void ValidateChoiceOption(
        DialogueChoice option,
        HashSet<string> optionIds,
        HashSet<string> nodeIds,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        ValidationHelpers.RequireIdentifier(option.Id, "dialogue option", errors, owner);
        if (!string.IsNullOrWhiteSpace(option.Id))
        {
            ValidationHelpers.RequireDuplicateCheck(optionIds, option.Id, "dialogue option", errors, owner);
        }

        ValidationHelpers.RequireText(option.Text, "dialogue option", errors, owner);
        QuestConditionValidator.ValidateList(option.Conditions, definition, errors, owner);
        QuestEffectValidator.ValidateList(option.Effects, definition, errors, owner);
        RequireNextNode(option.Next, nodeIds, errors, owner, option.Id);
    }

    private static void ValidateConditionNode(
        ConditionNode node,
        HashSet<string> nodeIds,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        QuestConditionValidator.Validate(node.Condition, definition, errors, owner);
        RequireNodeReference(node.ThenNodeId, nodeIds, errors, owner, node.Id);
        RequireNodeReference(node.ElseNodeId, nodeIds, errors, owner, node.Id);
    }

    private static void ValidateEffectsNode(
        EffectsNode node,
        HashSet<string> nodeIds,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (node.Effects is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Dialogue '{owner}' effects node '{node.Id}' has no effects.", owner);
        }
        else
        {
            QuestEffectValidator.ValidateList(node.Effects, definition, errors, owner);
        }

        RequireNextNode(node.Next, nodeIds, errors, owner, node.Id);
    }

    private static bool HasAutomaticFlowCycle(IReadOnlyList<DialogueNode> nodes)
    {
        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        foreach (var node in nodes)
        {
            if (node is not (ConditionNode or EffectsNode))
            {
                continue;
            }

            if (!visited.Contains(node.Id) && HasAutomaticFlowCycle(node, nodes, visiting, visited))
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasAutomaticFlowCycle(
        DialogueNode node,
        IReadOnlyList<DialogueNode> nodes,
        HashSet<string> visiting,
        HashSet<string> visited)
    {
        if (visiting.Contains(node.Id))
        {
            return true;
        }

        if (visited.Contains(node.Id))
        {
            return false;
        }

        visiting.Add(node.Id);
        var hasCycle = node switch
        {
            ConditionNode condition => VisitAutomaticLink(condition.ThenNodeId, nodes, visiting, visited) ||
                                       VisitAutomaticLink(condition.ElseNodeId, nodes, visiting, visited),
            EffectsNode effects => effects.Next is not null &&
                                   VisitAutomaticLink(effects.Next, nodes, visiting, visited),
            _ => false
        };
        visiting.Remove(node.Id);
        visited.Add(node.Id);
        return hasCycle;
    }

    private static bool VisitAutomaticLink(
        string? nodeId,
        IReadOnlyList<DialogueNode> nodes,
        HashSet<string> visiting,
        HashSet<string> visited)
    {
        if (string.IsNullOrWhiteSpace(nodeId))
        {
            return false;
        }

        foreach (var node in nodes)
        {
            if (node is null || node.Id != nodeId)
            {
                continue;
            }

            if (node is not (ConditionNode or EffectsNode))
            {
                return false;
            }

            return HasAutomaticFlowCycle(node, nodes, visiting, visited);
        }

        return false;
    }

    private static void RequireNextNode(
        string? next,
        HashSet<string> nodeIds,
        List<QuestValidationError> errors,
        string owner,
        string source)
    {
        if (next is not null)
        {
            RequireNodeReference(next, nodeIds, errors, owner, source);
        }
    }

    private static void RequireNodeReference(
        string? nodeId,
        HashSet<string> nodeIds,
        List<QuestValidationError> errors,
        string owner,
        string source)
    {
        if (string.IsNullOrWhiteSpace(nodeId) || !nodeIds.Contains(nodeId))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Dialogue '{owner}' node '{source}' references missing node '{nodeId}'.", owner);
        }
    }
}
