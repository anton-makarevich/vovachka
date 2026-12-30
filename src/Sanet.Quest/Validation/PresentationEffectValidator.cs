using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;

namespace Sanet.Quest.Validation;

/// <summary>Validates presentation and control effects.</summary>
internal static class PresentationEffectValidator
{
    internal static bool Validate(
        IQuestEffect effect,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (effect)
        {
            case ShowMessage message:
                ValidateMessage(message, definition, errors, owner);
                return true;
            case PlaySound sound:
                EffectValidationHelpers.RequireIdentifier(sound.Cue.Value, "audio cue", errors, owner);
                return true;
            case PlayMusic music:
                EffectValidationHelpers.RequireIdentifier(music.Cue.Value, "audio cue", errors, owner);
                return true;
            case StopMusic:
                return true;
            case StopSound stopSound:
                if (stopSound.Cue is { } cue)
                {
                    EffectValidationHelpers.RequireIdentifier(cue.Value, "audio cue", errors, owner);
                }

                return true;
            case PlayAnimation animation:
                EffectValidationHelpers.RequireIdentifier(animation.Cue.Value, "animation cue", errors, owner);
                if (animation.Actor is not null)
                {
                    EffectValidationHelpers.RequireActor(animation.Actor.Value, definition, errors, owner);
                }

                return true;
            case ShakeScreen shake:
                if (shake.DurationSeconds < 0)
                {
                    EffectValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: ShakeScreen duration cannot be negative.", owner);
                }

                return true;
            default:
                return false;
        }
    }

    private static void ValidateMessage(
        ShowMessage message,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireText(message.Text, "message text", errors, owner);
        if (message.Speaker is not null)
        {
            EffectValidationHelpers.RequireText(message.Speaker.Value, "speaker text", errors, owner);
        }

        if (message.Arguments is null)
        {
            return;
        }

        foreach (var argument in message.Arguments)
        {
            EffectValidationHelpers.RequireIdentifier(argument.Variable.Value, "message argument variable", errors, owner);
            if (argument.Item is not null)
            {
                EffectValidationHelpers.RequireItem(argument.Item.Value, definition, errors, owner);
            }
        }
    }
}
