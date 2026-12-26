namespace Sanet.Quest.Core;

/// <summary>Identifies an actor definition.</summary>
public readonly record struct ActorId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
