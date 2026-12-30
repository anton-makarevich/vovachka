using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Definitions;

/// <summary>Continuously moves an actor toward another actor until within capture distance.</summary>
/// <remarks>
/// Movement is straight-line and clipped to walkable geometry; the step does not pathfind. It waits
/// while either actor is missing, invisible, in another scene, or cannot make progress toward the
/// target, remaining active until capture, sequence cancellation, or chapter restart.
/// </remarks>
public sealed record PursueActorStep(
    ActorId Actor,
    ActorId Target,
    double CaptureDistance,
    IReadOnlyList<IQuestEffect>? CaptureEffects = null) : SequenceStep;
