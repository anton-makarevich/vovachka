namespace Sanet.Quest.Core;

/// <summary>Identifies a region within a scene.</summary>
public readonly record struct SceneRegionId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
