using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a directed link from one scene to another.</summary>
public sealed record SceneConnectionDefinition(
    SceneConnectionId Id,
    SceneId From,
    SceneId To,
    SpawnId TargetSpawn,
    SceneConnectionTrigger Trigger,
    SceneTransitionStyle Style = SceneTransitionStyle.WalkThrough,
    IReadOnlyList<IQuestCondition>? Conditions = null,
    IReadOnlyList<IQuestEffect>? Effects = null,
    bool IsBidirectional = false,
    SceneConnectionId? Reverse = null,
    HotspotId? TriggerHotspot = null,
    ScenePoint? TriggerPoint = null,
    ScenePolygon? TriggerArea = null);
