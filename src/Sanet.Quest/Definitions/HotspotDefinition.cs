using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Definitions;

/// <summary>Describes a clickable hotspot and its visibility and interaction hints.</summary>
public sealed record HotspotDefinition(
    HotspotId Id,
    SceneId Scene,
    ScenePolygon Shape,
    ScenePoint? ApproachPoint = null,
    double? InteractionRange = null,
    IReadOnlyList<IQuestCondition>? VisibleWhen = null,
    IReadOnlyList<IQuestCondition>? EnabledWhen = null,
    int Priority = 0,
    IReadOnlyList<QuestRule>? DefaultRules = null,
    TextKey? Name = null,
    string? CursorKey = null);
