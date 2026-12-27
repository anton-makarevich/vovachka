using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Validation;

/// <summary>Validates that spawn, placement and movement positions are walkable.</summary>
internal static class WalkabilityValidationHelpers
{
    internal static void RequireWalkable(
        SceneDefinition scene,
        ScenePoint point,
        string description,
        List<QuestValidationError> errors,
        string owner)
    {
        if (!scene.Extent.Contains(point))
        {
            ValidationHelpers.Add(
                errors,
                QuestValidationErrorCode.InvalidDefinition,
                $"{owner}: {description} is outside scene '{scene.Id}' extent.",
                owner);
            return;
        }

        if (!SceneWalkability.IsWalkable(scene, point))
        {
            ValidationHelpers.Add(
                errors,
                QuestValidationErrorCode.InvalidDefinition,
                $"{owner}: {description} is not in a walkable area of scene '{scene.Id}'.",
                owner);
        }
    }

    internal static void RequireActorTargetWalkable(
        QuestDefinition definition,
        ActorDefinition actor,
        ScenePoint target,
        List<QuestValidationError> errors,
        string owner)
    {
        if (actor.DefaultScene is not null)
        {
            var scene = definition.FindScene(actor.DefaultScene.Value);
            if (scene is not null)
            {
                RequireWalkable(scene, target, $"actor '{actor.Id}' target", errors, owner);
                return;
            }
        }

        foreach (var scene in definition.Scenes)
        {
            if (SceneWalkability.IsWalkable(scene, target))
            {
                return;
            }
        }

        ValidationHelpers.Add(
            errors,
            QuestValidationErrorCode.InvalidDefinition,
            $"{owner}: actor '{actor.Id}' target is not in a walkable area of any scene.",
            owner);
    }
}
