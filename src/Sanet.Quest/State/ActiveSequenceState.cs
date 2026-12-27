using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Serialisable progress of one active sequence.</summary>
public sealed class ActiveSequenceState
{
    /// <summary>Sequence definition id.</summary>
    public required SequenceId Id { get; init; }

    /// <summary>Index of the current step.</summary>
    public int StepIndex { get; set; }

    /// <summary>Lifetime scope of the sequence.</summary>
    public required SequenceScope Scope { get; init; }

    /// <summary>Scene that was active when the sequence started.</summary>
    public SceneId? OriginScene { get; init; }

    /// <summary>Time already spent in the current wait step.</summary>
    public TimeSpan StepElapsed { get; set; }

    /// <summary>Deterministic order used to advance multiple sequences.</summary>
    public long StartOrder { get; init; }

    /// <summary>Whether the current step is waiting for a dialogue to finish.</summary>
    public bool WaitingForDialogue { get; set; }
}
