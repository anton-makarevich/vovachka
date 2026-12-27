using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates sequence definitions and their step references.</summary>
internal static class SequenceDefinitionValidator
{
    internal static void Validate(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var seen = new HashSet<SequenceId>();
        foreach (var sequence in definition.Sequences)
        {
            var owner = sequence.Id.Value;
            ValidationHelpers.RequireIdentifier(owner, "sequence", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(seen, sequence.Id, "sequence", errors, owner);
            if (!Enum.IsDefined(sequence.Scope))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' has an unknown scope.", owner);
            }

            ValidateSteps(sequence, definition, errors, owner);
        }
    }

    private static void ValidateSteps(
        SequenceDefinition sequence,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (sequence.Steps is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' has no steps.", owner);
            return;
        }

        foreach (var step in sequence.Steps)
        {
            SequenceStepValidator.Validate(step, definition, errors, owner);
        }
    }
}
