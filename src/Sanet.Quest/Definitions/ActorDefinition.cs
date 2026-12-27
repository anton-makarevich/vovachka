using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;

namespace Sanet.Quest.Definitions;

/// <summary>Describes an actor, its scope, placement and interaction metadata.</summary>
public sealed record ActorDefinition(
    ActorId Id,
    TextKey Name,
    ActorScope Scope,
    SceneId? DefaultScene = null,
    SpawnId? DefaultSpawn = null,
    ScenePoint? DefaultPosition = null,
    Facing DefaultFacing = Facing.Down,
    double SpeedUnitsPerSecond = 100,
    ScenePoint? InteractionPoint = null,
    double? InteractionRange = null,
    IReadOnlyList<IQuestCondition>? VisibleWhen = null,
    IReadOnlyList<AnimationCueId>? AnimationCues = null,
    bool IsHero = false);
