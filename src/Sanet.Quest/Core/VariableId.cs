namespace Sanet.Quest.Core;

/// <summary>Identifies an integer story variable.</summary>
public readonly record struct VariableId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
