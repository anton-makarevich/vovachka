namespace Sanet.Quest;

/// <summary>Changes an actor's visibility.</summary>
public sealed record SetActorVisibleStep(ActorId Actor, bool Visible) : SequenceStep;
