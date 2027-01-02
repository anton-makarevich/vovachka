using Sanet.Quest.Core;

namespace Sanet.Quest.State;

/// <summary>Persistent cross-scene handoff state for an actor pursuing a target.</summary>
public sealed class PursuitState
{
    /// <summary>Sequence that owns the pursuit step.</summary>
    public required SequenceId OwnerSequence { get; init; }

    /// <summary>Step index of the owning pursuit step.</summary>
    public int OwnerStepIndex { get; init; }

    /// <summary>Actor being pursued.</summary>
    public required ActorId Target { get; init; }

    /// <summary>Scene the target entered when the handoff started.</summary>
    public required SceneId TargetScene { get; init; }

    /// <summary>Entry the target used in <see cref="TargetScene"/>.</summary>
    public SceneEntry TargetEntry { get; init; }

    /// <summary>Scene the pursuer is leaving.</summary>
    public required SceneId FromScene { get; init; }

    /// <summary>Reachable exit point on the pursuer's current scene.</summary>
    public ScenePoint ExitPoint { get; init; }

    /// <summary>Remaining distance to <see cref="ExitPoint"/> before the pursuer enters <see cref="TargetScene"/>.</summary>
    public double RemainingDistance { get; set; }

    /// <summary>Creates an independent copy of this pursuit state.</summary>
    public PursuitState Clone() => new()
    {
        OwnerSequence = OwnerSequence,
        OwnerStepIndex = OwnerStepIndex,
        Target = Target,
        TargetScene = TargetScene,
        TargetEntry = TargetEntry,
        FromScene = FromScene,
        ExitPoint = ExitPoint,
        RemainingDistance = RemainingDistance
    };
}
