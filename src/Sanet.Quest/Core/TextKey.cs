namespace Sanet.Quest.Core;

/// <summary>Identifies localized text owned by an outer layer.</summary>
public readonly record struct TextKey(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
