using Sanet.Quest.Core;

namespace Sanet.Quest.Validation;

/// <summary>Shared helpers for content validators.</summary>
internal static class ValidationHelpers
{
    internal static void Add(
        List<QuestValidationError> errors,
        QuestValidationErrorCode code,
        string message,
        string? owner = null) =>
        errors.Add(new QuestValidationError(code, message, owner));

    internal static void RequireIdentifier(
        string? value,
        string kind,
        List<QuestValidationError> errors,
        string owner)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, $"{owner}: {kind} id is empty.", owner);
        }
    }

    internal static void RequireText(
        TextKey? text,
        string kind,
        List<QuestValidationError> errors,
        string owner)
    {
        if (text is null || string.IsNullOrWhiteSpace(text.Value.Value))
        {
            Add(errors, QuestValidationErrorCode.MissingTextKey, $"{owner}: {kind} key is empty.", owner);
        }
    }

    internal static void RequireDuplicateCheck<TId>(
        ISet<TId> seen,
        TId id,
        string kind,
        List<QuestValidationError> errors,
        string owner)
        where TId : notnull
    {
        if (!seen.Add(id))
        {
            Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, $"{owner}: duplicate {kind} '{id}'.", owner);
        }
    }
}
