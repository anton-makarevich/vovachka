namespace Sanet.Quest;

/// <summary>One content validation error.</summary>
public sealed record QuestValidationError(
    QuestValidationErrorCode Code,
    string Message,
    string? TargetId = null);
