using Sanet.Quest.Core;

namespace Sanet.Quest.Definitions;

/// <summary>Waits until an actor, or the hero by default, arrives at its movement target.</summary>
public sealed record WaitUntilArrivedStep(ActorId? Actor = null) : SequenceStep;
