using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that an actor's visibility changed.</summary>
public sealed record SetActorVisibleEvent(ActorId Actor, bool Visible) : QuestEvent;
