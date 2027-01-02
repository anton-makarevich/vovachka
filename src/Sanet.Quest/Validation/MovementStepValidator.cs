using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates sequence movement steps.</summary>
internal static class MovementStepValidator
{
    internal static bool Validate(
        SequenceStep step,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (step)
        {
            case MoveActorStep move:
                ValidateMoveActor(move, definition, errors, owner);
                return true;
            case PlaceActorStep place:
                ValidatePlaceActor(place, definition, errors, owner);
                return true;
            case WaitStep wait:
                if (wait.Duration < TimeSpan.Zero)
                {
                    ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' has a negative Wait duration.", owner);
                }

                return true;
            case WaitUntilArrivedStep waitUntil:
                if (waitUntil.Actor is not null)
                {
                    EffectValidationHelpers.RequireActor(waitUntil.Actor.Value, definition, errors, owner);
                }

                return true;
            case PursueActorStep pursue:
                ValidatePursueActor(pursue, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static void ValidateMoveActor(
        MoveActorStep move,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireActor(move.Actor, definition, errors, owner);
        var actorDefinition = definition.FindActor(move.Actor);
        if (actorDefinition is null)
        {
            return;
        }

        WalkabilityValidationHelpers.RequireActorTargetWalkable(
            definition,
            actorDefinition,
            move.Target,
            errors,
            owner);
    }

    private static void ValidatePursueActor(
        PursueActorStep pursue,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireActor(pursue.Actor, definition, errors, owner);
        EffectValidationHelpers.RequireActor(pursue.Target, definition, errors, owner);
        if (pursue.Actor == pursue.Target)
        {
            ValidationHelpers.Add(
                errors,
                QuestValidationErrorCode.InvalidDefinition,
                $"Sequence '{owner}' cannot pursue itself.",
                owner);
        }

        if (!double.IsFinite(pursue.CaptureDistance) || pursue.CaptureDistance < 0)
        {
            ValidationHelpers.Add(
                errors,
                QuestValidationErrorCode.InvalidDefinition,
                $"Sequence '{owner}' has an invalid pursue capture distance.",
                owner);
        }

        QuestEffectValidator.ValidateList(pursue.CaptureEffects, definition, errors, owner);
    }

    private static void ValidatePlaceActor(
        PlaceActorStep place,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireActor(place.Actor, definition, errors, owner);
        if (place.EntryEdge is not null && !Enum.IsDefined(place.EntryEdge.Value))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' has an unknown entry edge.", owner);
        }

        var scene = definition.FindScene(place.Scene);
        if (scene is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Sequence '{owner}' references unknown scene '{place.Scene}'.", owner);
            return;
        }

        WalkabilityValidationHelpers.RequireWalkable(scene, place.Point, "sequence actor placement", errors, owner);

        if (place.Facing is not null && !Enum.IsDefined(place.Facing.Value))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' has an unknown facing.", owner);
        }
    }
}
