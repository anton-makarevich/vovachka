using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates sequence action and flow steps.</summary>
internal static class ActionStepValidator
{
    internal static bool Validate(
        SequenceStep step,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (step)
        {
            case ApplyEffectsStep apply:
                QuestEffectValidator.ValidateList(apply.Effects, definition, errors, owner);
                return true;
            case RunDialogueStep dialogue:
                EffectValidationHelpers.RequireDialogue(dialogue.Dialogue, definition, errors, owner);
                return true;
            case NavigateSceneStep navigate:
                EffectValidationHelpers.RequireConnection(navigate.Connection, definition, errors, owner);
                return true;
            case ChangeSceneStep change:
                ValidateChangeScene(change, definition, errors, owner);
                return true;
            case StartChapterStep chapter:
                EffectValidationHelpers.RequireChapter(chapter.Chapter, definition, errors, owner);
                return true;
            case EndGameStep endGame:
                EffectValidationHelpers.RequireEnding(endGame.Ending, definition, errors, owner);
                return true;
            case EndChapterStep:
            case RestartChapterStep:
                return true;
            case SetActorVisibleStep visible:
                EffectValidationHelpers.RequireActor(visible.Actor, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static void ValidateChangeScene(
        ChangeSceneStep change,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireSceneAndSpawn(change.Scene, change.Spawn, definition, errors, owner);
        if (!Enum.IsDefined(change.Style) || !Enum.IsDefined(change.Cause))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' has an unknown transition style or cause.", owner);
        }
    }
}
