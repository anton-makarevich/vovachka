namespace Sanet.Quest.Validation;

/// <summary>Result of validating a quest definition.</summary>
public sealed record QuestValidationResult(IReadOnlyList<QuestValidationError> Errors)
{
    /// <summary>Whether validation produced no errors.</summary>
    public bool IsValid => Errors.Count == 0;
}
