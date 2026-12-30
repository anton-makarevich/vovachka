using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Definitions;

/// <summary>Continuously moves an actor toward another actor until within capture distance.</summary>
public sealed record PursueActorStep(
    ActorId Actor,
    ActorId Target,
    double CaptureDistance,
    IReadOnlyList<IQuestEffect>? CaptureEffects = null) : SequenceStep;
