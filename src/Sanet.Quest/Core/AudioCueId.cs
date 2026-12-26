namespace Sanet.Quest.Core;

/// <summary>Identifies an audio cue played by the host.</summary>
public readonly record struct AudioCueId(string Value)
{
    /// <inheritdoc />
    public override string ToString() => Value;
}
