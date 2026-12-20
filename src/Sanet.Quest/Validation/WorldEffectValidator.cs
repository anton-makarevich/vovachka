namespace Sanet.Quest;

/// <summary>Validates world and actor effects.</summary>
internal static class WorldEffectValidator
{
    internal static bool Validate(
        IQuestEffect effect,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        switch (effect)
        {
            case ShowHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case HideHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case EnableHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case DisableHotspot hotspot:
                EffectValidationHelpers.RequireHotspot(hotspot.Hotspot, definition, errors, owner);
                return true;
            case SetActorVisible actor:
                EffectValidationHelpers.RequireActor(actor.Actor, definition, errors, owner);
                return true;
            case MoveActor actor:
                EffectValidationHelpers.RequireActor(actor.Actor, definition, errors, owner);
                return true;
            case PlaceActor place:
                ValidatePlaceActor(place, definition, errors, owner);
                return true;
            default:
                return false;
        }
    }

    private static void ValidatePlaceActor(
        PlaceActor place,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        EffectValidationHelpers.RequireActor(place.Actor, definition, errors, owner);
        var scene = definition.FindScene(place.Scene);
        if (scene is null)
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"{owner}: unknown scene '{place.Scene}'.", owner);
            return;
        }

        if (!scene.Extent.Contains(place.Point))
        {
            EffectValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"{owner}: PlaceActor point is outside scene extent.", owner);
        }
    }
}
