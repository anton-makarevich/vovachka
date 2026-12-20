namespace Sanet.Quest;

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
                EffectValidationHelpers.RequireActor(move.Actor, definition, errors, owner);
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
            default:
                return false;
        }
    }

    private static void ValidatePlaceActor(
        PlaceActorStep place,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireActor(place.Actor, definition, errors, owner);
        var scene = definition.FindScene(place.Scene);
        if (scene is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Sequence '{owner}' references unknown scene '{place.Scene}'.", owner);
            return;
        }

        if (!scene.Extent.Contains(place.Point))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' places actor outside scene extent.", owner);
        }

        if (place.Facing is not null && !Enum.IsDefined(place.Facing.Value))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Sequence '{owner}' has an unknown facing.", owner);
        }
    }
}
