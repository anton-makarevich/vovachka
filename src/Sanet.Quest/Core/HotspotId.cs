namespace Sanet.Quest.Core;

/// <summary>Identifies a hotspot within a scene.</summary>
public readonly record struct HotspotId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
