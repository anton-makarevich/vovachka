namespace Sanet.Quest.Core;

/// <summary>Identifies a verb declared by the game content.</summary>
public readonly record struct VerbId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
