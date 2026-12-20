namespace Sanet.Quest;

/// <summary>Describes a named arrival point inside a scene.</summary>
public sealed record SpawnPointDefinition(
    SpawnId Id,
    ScenePoint Position,
    Facing Facing = Facing.Down,
    IReadOnlyList<IQuestCondition>? Conditions = null);
