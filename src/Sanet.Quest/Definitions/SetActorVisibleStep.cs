using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Changes an actor's visibility.</summary>
public sealed record SetActorVisibleStep(ActorId Actor, bool Visible) : SequenceStep;
