using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a named arrival point inside a scene.</summary>
public sealed record SpawnPointDefinition(
    SpawnId Id,
    ScenePoint Position,
    Facing Facing = Facing.Down,
    IReadOnlyList<IQuestCondition>? Conditions = null,
    SceneEdge? EntryEdge = null);
