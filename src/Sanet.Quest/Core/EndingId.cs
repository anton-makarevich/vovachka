namespace Sanet.Quest.Core;

/// <summary>Identifies a game ending.</summary>
public readonly record struct EndingId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
