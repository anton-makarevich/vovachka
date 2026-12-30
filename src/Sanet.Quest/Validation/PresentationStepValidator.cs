using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates sequence presentation steps.</summary>
internal static class PresentationStepValidator
{
    internal static bool Validate(
        SequenceStep step,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (step)
        {
            case ShowMessageStep message:
                ValidateMessage(message, errors, owner);
                return true;
            case PlaySoundStep sound:
                ValidationHelpers.RequireIdentifier(sound.Cue.Value, "audio cue", errors, owner);
                return true;
            case PlayMusicStep music:
                ValidationHelpers.RequireIdentifier(music.Cue.Value, "audio cue", errors, owner);
                return true;
            case MoveSceneSpriteStep moveSprite:
                if (string.IsNullOrWhiteSpace(moveSprite.AssetKey))
                {
                    ValidationHelpers.RequireIdentifier(moveSprite.AssetKey, "scene sprite", errors, owner);
                }
                else if (!HasSceneSprite(definition, moveSprite.AssetKey))
                {
                    ValidationHelpers.Add(
                        errors,
                        QuestValidationErrorCode.UnknownReference,
                        $"Sequence '{owner}' references unknown scene sprite '{moveSprite.AssetKey}'.",
                        owner);
                }

                if (!IsFinite(moveSprite.From) || !IsFinite(moveSprite.To))
                {
                    ValidationHelpers.Add(
                        errors,
                        QuestValidationErrorCode.InvalidDefinition,
                        $"Sequence '{owner}' has a scene sprite movement with non-finite coordinates.",
                        owner);
                }

                if (moveSprite.Duration < TimeSpan.Zero)
                {
                    ValidationHelpers.Add(
                        errors,
                        QuestValidationErrorCode.InvalidDefinition,
                        $"Sequence '{owner}' has a scene sprite movement with negative duration.",
                        owner);
                }

                return true;
            case PlayAnimationStep animation:
                EffectValidationHelpers.RequireActor(animation.Actor, definition, errors, owner);
                ValidationHelpers.RequireIdentifier(animation.Cue.Value, "animation cue", errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static bool HasSceneSprite(QuestDefinition definition, string assetKey) =>
        definition.Scenes.Any(scene =>
            scene.Sprites is not null &&
            scene.Sprites.Any(sprite => sprite.AssetKey == assetKey));

    private static bool IsFinite(ScenePoint point) =>
        double.IsFinite(point.X) && double.IsFinite(point.Y);

    private static void ValidateMessage(
        ShowMessageStep message,
        List<QuestValidationError> errors,
        string owner)
    {
        ValidationHelpers.RequireText(message.Text, "sequence message", errors, owner);
        if (message.Speaker is not null)
        {
            ValidationHelpers.RequireText(message.Speaker, "sequence speaker", errors, owner);
        }
    }
}
