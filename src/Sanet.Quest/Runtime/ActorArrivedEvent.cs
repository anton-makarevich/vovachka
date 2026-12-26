using Sanet.Quest.Core;

namespace Sanet.Quest.Runtime;

/// <summary>Reports that an actor arrived at a movement target.</summary>
public sealed record ActorArrivedEvent(ActorId Actor, ScenePoint Point) : QuestEvent;
