using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates scene sprites and localized scene labels.</summary>
internal static class SceneVisualValidator
{
    internal static void ValidateSprites(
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
                sprite.Width <= 0 || sprite.Height <= 0)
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

    internal static void ValidateLabels(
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

            if (!double.IsFinite(label.Position.X) || !double.IsFinite(label.Position.Y))
            {
                ValidationHelpers.Add(
                    errors,
                    QuestValidationErrorCode.InvalidDefinition,
                    $"Scene '{owner}' label '{label.Text}' must have a finite position.",
                    owner);
            }
        }
    }
}
