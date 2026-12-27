using Sanet.Quest.Core;

namespace Sanet.Quest.Persistence;

/// <summary>Snapshot representation of an active sequence.</summary>
public sealed record SaveActiveSequence(
    SequenceId Id,
    int StepIndex,
    SequenceScope Scope,
    SceneId? OriginScene = null,
    TimeSpan StepElapsed = default,
    long StartOrder = 0,
    bool WaitingForDialogue = false);
