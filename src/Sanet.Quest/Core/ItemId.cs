namespace Sanet.Quest.Core;

/// <summary>Identifies an item definition.</summary>
public readonly record struct ItemId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
