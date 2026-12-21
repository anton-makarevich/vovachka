namespace Sanet.Quest;

/// <summary>Requests presentation to play an animation cue.</summary>
public sealed record PlayAnimationEvent(AnimationCueId Cue, ActorId? Actor = null) : QuestEvent;
