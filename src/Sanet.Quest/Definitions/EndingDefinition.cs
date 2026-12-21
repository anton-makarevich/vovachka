namespace Sanet.Quest;

/// <summary>Describes a game ending.</summary>
public sealed record EndingDefinition(
    EndingId Id,
    EndingKind Kind = EndingKind.Success,
    IReadOnlyList<TextKey>? TextSequence = null,
    SequenceId? SequenceId = null);
