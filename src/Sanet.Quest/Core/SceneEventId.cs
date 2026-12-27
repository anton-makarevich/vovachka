namespace Sanet.Quest.Core;

/// <summary>Identifies a scene enter or exit event.</summary>
public readonly record struct SceneEventId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
