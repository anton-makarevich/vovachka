namespace Sanet.Quest;

/// <summary>Identifies a spawn point within a scene.</summary>
public readonly record struct SpawnId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
