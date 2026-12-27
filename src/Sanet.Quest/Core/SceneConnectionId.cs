namespace Sanet.Quest.Core;

/// <summary>Identifies a directed scene connection.</summary>
public readonly record struct SceneConnectionId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
