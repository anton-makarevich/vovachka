namespace Sanet.Quest;

/// <summary>Identifies a game ending.</summary>
public readonly record struct EndingId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
