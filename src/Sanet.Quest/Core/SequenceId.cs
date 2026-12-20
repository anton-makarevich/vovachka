namespace Sanet.Quest;

/// <summary>Identifies a deterministic sequence definition.</summary>
public readonly record struct SequenceId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
