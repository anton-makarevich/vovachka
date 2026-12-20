namespace Sanet.Quest;

/// <summary>Emits an animation cue for an actor.</summary>
public sealed record PlayAnimationStep(ActorId Actor, AnimationCueId Cue) : SequenceStep;
