namespace Sanet.Quest.Core;

/// <summary>Identifies a chapter in the quest story.</summary>
public readonly record struct ChapterId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
