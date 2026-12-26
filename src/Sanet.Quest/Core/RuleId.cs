namespace Sanet.Quest.Core;

/// <summary>Identifies an interaction rule.</summary>
public readonly record struct RuleId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
