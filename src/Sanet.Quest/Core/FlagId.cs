namespace Sanet.Quest;

/// <summary>Identifies a boolean story flag.</summary>
public readonly record struct FlagId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
