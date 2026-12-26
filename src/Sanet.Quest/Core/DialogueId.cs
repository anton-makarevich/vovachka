namespace Sanet.Quest.Core;

/// <summary>Identifies a dialogue graph definition.</summary>
public readonly record struct DialogueId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
