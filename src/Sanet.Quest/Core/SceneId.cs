namespace Sanet.Quest;

/// <summary>Identifies a scene in a quest world.</summary>
public readonly record struct SceneId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
