using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates sequence step references and structure.</summary>
internal static class SequenceStepValidator
{
    internal static void Validate(
        SequenceStep? step,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (step is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' contains a null step.", owner);
            return;
        }

        if (MovementStepValidator.Validate(step, definition, errors, owner) ||
            PresentationStepValidator.Validate(step, definition, errors, owner) ||
            ActionStepValidator.Validate(step, definition, errors, owner))
        {
            return;
        }

        ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' contains an unknown step type.", owner);
    }
}
