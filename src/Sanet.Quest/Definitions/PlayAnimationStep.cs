using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Emits an animation cue for an actor.</summary>
public sealed record PlayAnimationStep(ActorId Actor, AnimationCueId Cue) : SequenceStep;
