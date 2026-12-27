using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Requests presentation to play an animation cue.</summary>
public sealed record PlayAnimationEvent(AnimationCueId Cue, ActorId? Actor = null) : QuestEvent;
