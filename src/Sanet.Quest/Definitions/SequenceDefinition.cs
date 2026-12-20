namespace Sanet.Quest;

/// <summary>Describes an ordered deterministic cutscene sequence.</summary>
public sealed record SequenceDefinition(
    SequenceId Id,
    SequenceScope Scope,
    IReadOnlyList<SequenceStep> Steps);
