namespace Sanet.Quest.Validation;

/// <summary>Thrown when a quest definition is invalid and an operation requires a valid world.</summary>
public sealed class QuestValidationException : Exception
{
    /// <summary>Creates an exception carrying the validation errors.</summary>
    public QuestValidationException(IReadOnlyList<QuestValidationError> errors)
        : base($"Quest definition validation failed with {errors.Count} error(s).")
    {
        Errors = errors;
    }

    /// <summary>Validation errors that caused the failure.</summary>
    public IReadOnlyList<QuestValidationError> Errors { get; }
}
