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
            case PlayAnimationStep animation:
                EffectValidationHelpers.RequireActor(animation.Actor, definition, errors, owner);
                ValidationHelpers.RequireIdentifier(animation.Cue.Value, "animation cue", errors, owner);
                return true;
            default:
                return false;
        }
    }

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
