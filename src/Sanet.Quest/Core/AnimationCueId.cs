namespace Sanet.Quest.Core;

/// <summary>Identifies an animation cue emitted to presentation.</summary>
public readonly record struct AnimationCueId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
