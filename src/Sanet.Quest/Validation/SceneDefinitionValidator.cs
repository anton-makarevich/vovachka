using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates scenes, spawns, hotspots, events and scene-local metadata.</summary>
internal static class SceneDefinitionValidator
{
    internal static void Validate(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var sceneIds = new HashSet<SceneId>();
        var hotspotIds = new HashSet<HotspotId>();
        var eventIds = new HashSet<SceneEventId>();
        foreach (var scene in definition.Scenes)
        {
            var owner = scene.Id.Value;
            ValidationHelpers.RequireIdentifier(owner, "scene", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(sceneIds, scene.Id, "scene", errors, owner);
            ValidateHeader(scene, errors, owner);
            ValidateSpawns(scene, definition, errors, owner);
            ValidateHotspots(scene, definition, errors, hotspotIds, owner);
            ValidateSprites(scene, definition, errors, owner);
            ValidateLabels(scene, errors, owner);
            ValidateEvents(scene, definition, errors, eventIds, owner);
            ValidateRegions(scene, errors, owner);
            ValidateWalkAreas(scene, errors, owner);
            ValidateInitialActors(scene, definition, errors, owner);
        }
    }

    private static void ValidateHeader(
        SceneDefinition scene,
        List<QuestValidationError> errors,
        string owner)
    {
        ValidationHelpers.RequireText(scene.Name, "scene name", errors, owner);
        if (scene.Extent.Width <= 0 || scene.Extent.Height <= 0)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Scene '{owner}' extent must be positive.", owner);
        }

        if (scene.LoadHint is not (SceneLoadHint.WholeScene or SceneLoadHint.StreamRegions or SceneLoadHint.PreloadAdjacent))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Scene '{owner}' has an unknown load hint.", owner);
        }

        RequireOptional(scene.BackgroundKey, "background key", errors, owner);
        RequireOptional(scene.LightingKey, "lighting key", errors, owner);
        if (scene.AmbienceCue is not null)
        {
            ValidationHelpers.RequireIdentifier(scene.AmbienceCue.Value.Value, "audio cue", errors, owner);
        }
    }

    private static void ValidateSpawns(
        SceneDefinition scene,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        var spawnIds = new HashSet<SpawnId>();
        foreach (var spawn in scene.SpawnPoints)
        {
            var spawnOwner = spawn.Id.Value;
            ValidationHelpers.RequireIdentifier(spawnOwner, "spawn", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(spawnIds, spawn.Id, "spawn", errors, owner);
            WalkabilityValidationHelpers.RequireWalkable(scene, spawn.Position, $"spawn '{spawnOwner}'", errors, owner);

            if (!Enum.IsDefined(spawn.Facing))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Spawn '{spawnOwner}' has an unknown facing.", owner);
            }

            QuestConditionValidator.ValidateList(spawn.Conditions, definition, errors, $"{owner}/{spawnOwner}");
        }
    }

    private static void ValidateHotspots(
        SceneDefinition scene,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        HashSet<HotspotId> hotspotIds,
        string owner)
    {
        foreach (var hotspot in scene.Hotspots)
        {
            var hotspotOwner = hotspot.Id.Value;
            ValidationHelpers.RequireIdentifier(hotspotOwner, "hotspot", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(hotspotIds, hotspot.Id, "hotspot", errors, owner);
            ValidateHotspot(scene, hotspot, definition, errors, owner);
        }
    }

    private static void ValidateHotspot(
        SceneDefinition scene,
        HotspotDefinition hotspot,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        var hotspotOwner = hotspot.Id.Value;
        if (hotspot.Scene != scene.Id)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Hotspot '{hotspotOwner}' scene does not match its owning scene.", hotspotOwner);
        }

        ValidatePolygon(hotspot.Shape, "hotspot shape", errors, hotspotOwner);
        if (hotspot.ApproachPoint is not null)
        {
            WalkabilityValidationHelpers.RequireWalkable(scene, hotspot.ApproachPoint.Value, $"hotspot '{hotspotOwner}' approach point", errors, hotspotOwner);
        }

        if (hotspot.InteractionRange is < 0)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Hotspot '{hotspotOwner}' interaction range cannot be negative.", hotspotOwner);
        }

        if (hotspot.Name is not null)
        {
            ValidationHelpers.RequireText(hotspot.Name, "hotspot name", errors, hotspotOwner);
        }

        RequireOptional(hotspot.CursorKey, "hotspot cursor key", errors, hotspotOwner);
        QuestConditionValidator.ValidateList(hotspot.VisibleWhen, definition, errors, hotspotOwner);
        QuestConditionValidator.ValidateList(hotspot.EnabledWhen, definition, errors, hotspotOwner);
    }

    private static void ValidateSprites(
        SceneDefinition scene,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (scene.Sprites is null)
        {
            return;
        }

        foreach (var sprite in scene.Sprites)
        {
            if (string.IsNullOrWhiteSpace(sprite.AssetKey))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Scene '{owner}' has a sprite with an empty asset key.", owner);
            }

            if (!double.IsFinite(sprite.Width) ||
                !double.IsFinite(sprite.Height) ||
                sprite.Width <= 0 ||
                sprite.Height <= 0)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Scene '{owner}' sprite '{sprite.AssetKey}' must have finite positive dimensions.", owner);
            }

            QuestConditionValidator.ValidateList(sprite.VisibleWhen, definition, errors, owner);
            if (sprite.LinkedHotspot is { } hotspotId)
            {
                var hotspot = definition.FindHotspot(hotspotId);
                if (hotspot is null || hotspot.Scene != scene.Id)
                {
                    ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Scene '{owner}' sprite '{sprite.AssetKey}' references unknown hotspot '{hotspotId}'.", owner);
                }
            }
        }
    }

    private static void ValidateLabels(
        SceneDefinition scene,
        List<QuestValidationError> errors,
        string owner)
    {
        if (scene.Labels is null)
        {
            return;
        }

        foreach (var label in scene.Labels)
        {
            if (string.IsNullOrWhiteSpace(label.Text.Value))
            {
                ValidationHelpers.Add(
                    errors,
                    QuestValidationErrorCode.InvalidDefinition,
                    $"Scene '{owner}' has a label with an empty text key.",
                    owner);
            }

            if (!double.IsFinite(label.Width) ||
                !double.IsFinite(label.Height) ||
                label.Width <= 0 ||
                label.Height <= 0)
            {
                ValidationHelpers.Add(
                    errors,
                    QuestValidationErrorCode.InvalidDefinition,
                    $"Scene '{owner}' label '{label.Text}' must have finite positive dimensions.",
                    owner);
            }
        }
    }

    private static void ValidateEvents(
        SceneDefinition scene,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        HashSet<SceneEventId> eventIds,
        string owner)
    {
        foreach (var sceneEvent in scene.Events)
        {
            var eventOwner = sceneEvent.Id.Value;
            ValidationHelpers.RequireIdentifier(eventOwner, "scene event", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(eventIds, sceneEvent.Id, "scene event", errors, owner);
            if (!Enum.IsDefined(sceneEvent.Kind))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Scene event '{eventOwner}' has an unknown kind.", eventOwner);
            }

            QuestConditionValidator.ValidateList(sceneEvent.Conditions, definition, errors, eventOwner);
            QuestEffectValidator.ValidateList(sceneEvent.Effects, definition, errors, eventOwner);
            if (sceneEvent.Sequence is not null && definition.FindSequence(sceneEvent.Sequence.Value) is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Scene event '{eventOwner}' references unknown sequence '{sceneEvent.Sequence.Value}'.", eventOwner);
            }
        }
    }

    private static void ValidateRegions(SceneDefinition scene, List<QuestValidationError> errors, string owner)
    {
        if (scene.Regions is null)
        {
            return;
        }

        var regionIds = new HashSet<SceneRegionId>();
        foreach (var region in scene.Regions)
        {
            ValidationHelpers.RequireIdentifier(region.Id.Value, "scene region", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(regionIds, region.Id, "scene region", errors, owner);
            if (region.Shape is not null)
            {
                ValidatePolygon(region.Shape, "region shape", errors, region.Id.Value);
            }

            if (region.Name is not null)
            {
                ValidationHelpers.RequireText(region.Name, "region name", errors, region.Id.Value);
            }
        }
    }

    private static void ValidateWalkAreas(SceneDefinition scene, List<QuestValidationError> errors, string owner)
    {
        foreach (var walkArea in scene.WalkAreas)
        {
            ValidatePolygon(walkArea.Area, "walk area", errors, owner);
            if (walkArea.BlockedAreas is null)
            {
                continue;
            }

            foreach (var blocked in walkArea.BlockedAreas)
            {
                ValidatePolygon(blocked, "blocked area", errors, owner);
            }
        }
    }

    private static void ValidateInitialActors(
        SceneDefinition scene,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (scene.InitialActors is null)
        {
            return;
        }

        foreach (var placement in scene.InitialActors)
        {
            var placementOwner = placement.Actor.Value;
            if (definition.FindActor(placement.Actor) is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Scene '{owner}' references unknown actor '{placement.Actor}'.", owner);
            }

            if (placement.Spawn is not null && definition.FindSpawn(scene.Id, placement.Spawn.Value) is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Scene '{owner}' placement references unknown spawn '{placement.Spawn.Value}'.", owner);
            }

            if (placement.Position is not null)
            {
                WalkabilityValidationHelpers.RequireWalkable(scene, placement.Position.Value, $"placement for '{placementOwner}'", errors, owner);
            }
        }
    }

    private static void ValidatePolygon(
        ScenePolygon polygon,
        string kind,
        List<QuestValidationError> errors,
        string owner)
    {
        if (polygon.Points.Count < 3)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: {kind} needs at least three points.", owner);
        }
    }

    private static void RequireOptional(string? value, string kind, List<QuestValidationError> errors, string owner)
    {
        if (value is not null && string.IsNullOrWhiteSpace(value))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Scene '{owner}' has an empty {kind}.", owner);
        }
    }
}
