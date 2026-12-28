using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Quest.Validation;

/// <summary>Validates quest world, chapter, item, verb, actor and ending definitions.</summary>
internal static class WorldPartValidator
{
    internal static void Validate(QuestDefinition definition, List<QuestValidationError> errors)
    {
        ValidateWorld(definition, errors);
        ValidateChapters(definition, errors);
        ValidateItems(definition, errors);
        ValidateVerbs(definition, errors);
        ValidateActors(definition, errors);
        ValidateEndings(definition, errors);
    }

    private static void ValidateWorld(QuestDefinition definition, List<QuestValidationError> errors)
    {
        if (string.IsNullOrWhiteSpace(definition.WorldId))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidOrDuplicateId, "World id is empty.", "world");
        }

        if (definition.FormatVersion < 1)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, "World format version must be positive.", "world");
        }
    }

    private static void ValidateChapters(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var seen = new HashSet<ChapterId>();
        foreach (var chapter in definition.Chapters)
        {
            var owner = chapter.Id.Value;
            ValidationHelpers.RequireIdentifier(owner, "chapter", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(seen, chapter.Id, "chapter", errors, owner);
            ValidateChapterReferences(definition, chapter, errors, owner);
            if (chapter.AmbienceCue is not null)
            {
                ValidationHelpers.RequireIdentifier(chapter.AmbienceCue.Value.Value, "audio cue", errors, owner);
            }

            QuestEffectValidator.ValidateList(chapter.StartEffects, definition, errors, owner);
            if (chapter.CompletionCondition is not null)
            {
                QuestConditionValidator.Validate(chapter.CompletionCondition, definition, errors, owner);
            }
        }
    }

    private static void ValidateChapterReferences(
        QuestDefinition definition,
        ChapterDefinition chapter,
        List<QuestValidationError> errors,
        string owner)
    {
        var startScene = definition.FindScene(chapter.StartScene);
        if (startScene is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Chapter '{owner}' references unknown start scene '{chapter.StartScene}'.", owner);
        }
        else if (chapter.StartSpawn is not null)
        {
            if (definition.FindSpawn(chapter.StartScene, chapter.StartSpawn.Value) is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Chapter '{owner}' references unknown start spawn '{chapter.StartSpawn.Value}'.", owner);
            }
        }
        else if (startScene.SpawnPoints is null || startScene.SpawnPoints.Count == 0)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Chapter '{owner}' start scene '{chapter.StartScene}' has no spawn points.", owner);
        }

        if (chapter.NextChapter is not null && definition.FindChapter(chapter.NextChapter.Value) is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Chapter '{owner}' references unknown next chapter '{chapter.NextChapter.Value}'.", owner);
        }
    }

    private static void ValidateItems(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var seen = new HashSet<ItemId>();
        foreach (var item in definition.Items)
        {
            var owner = item.Id.Value;
            ValidationHelpers.RequireIdentifier(owner, "item", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(seen, item.Id, "item", errors, owner);
            ValidationHelpers.RequireText(item.Name, "item name", errors, owner);
            ValidationHelpers.RequireText(item.Description, "item description", errors, owner);
            RequireOptionalText(item.LookText, "item look", errors, owner);
            RequireOptionalText(item.UseText, "item use", errors, owner);
            RequireOptionalString(item.IconKey, "item icon", errors, owner);
            ValidateTags(item.Tags, errors, owner);
            ValidateDescriptionArguments(item.DescriptionArguments, definition, errors, owner);
        }
    }

    private static void ValidateVerbs(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var seen = new HashSet<VerbId>();
        foreach (var verb in definition.Verbs)
        {
            var owner = verb.Id.Value;
            ValidationHelpers.RequireIdentifier(owner, "verb", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(seen, verb.Id, "verb", errors, owner);
            ValidationHelpers.RequireText(verb.Name, "verb name", errors, owner);
            RequireOptionalString(verb.CursorKey, "verb cursor", errors, owner);
            if (!Enum.IsDefined(verb.DefaultApproach))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Verb '{owner}' has an unknown default approach.", owner);
            }
        }
    }

    private static void ValidateActors(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var seen = new HashSet<ActorId>();
        var heroCount = 0;
        foreach (var actor in definition.Actors)
        {
            var owner = actor.Id.Value;
            if (actor.IsHero)
            {
                heroCount++;
            }

            ValidationHelpers.RequireIdentifier(owner, "actor", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(seen, actor.Id, "actor", errors, owner);
            ValidationHelpers.RequireText(actor.Name, "actor name", errors, owner);
            ValidateActor(definition, actor, errors, owner);
        }

        if (heroCount > 1)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, "Multiple actors are marked as hero.", "actors");
        }
    }

    private static void ValidateActor(
        QuestDefinition definition,
        ActorDefinition actor,
        List<QuestValidationError> errors,
        string owner)
    {
        if (!Enum.IsDefined(actor.Scope))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Actor '{owner}' has an unknown scope.", owner);
        }

        if (actor.Scope == ActorScope.Scene && actor.DefaultScene is null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Scene-scoped actor '{owner}' requires a default scene.", owner);
        }

        ValidateActorPlacement(definition, actor, errors, owner);
        if (actor.SpeedUnitsPerSecond <= 0)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Actor '{owner}' speed must be positive.", owner);
        }

        if (actor.InteractionRange is < 0)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Actor '{owner}' interaction range cannot be negative.", owner);
        }

        QuestConditionValidator.ValidateList(actor.VisibleWhen, definition, errors, owner);
        ValidateAnimationCues(actor.AnimationCues, errors, owner);
    }

    private static void ValidateAnimationCues(
        IReadOnlyList<AnimationCueId>? cues,
        List<QuestValidationError> errors,
        string owner)
    {
        if (cues is null)
        {
            return;
        }

        foreach (var cue in cues)
        {
            ValidationHelpers.RequireIdentifier(cue.Value, "animation cue", errors, owner);
        }
    }

    private static void ValidateActorPlacement(
        QuestDefinition definition,
        ActorDefinition actor,
        List<QuestValidationError> errors,
        string owner)
    {
        if (actor.DefaultScene is not null)
        {
            var scene = definition.FindScene(actor.DefaultScene.Value);
            if (scene is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Actor '{owner}' references unknown default scene '{actor.DefaultScene.Value}'.", owner);
                return;
            }

            if (actor.DefaultSpawn is not null && definition.FindSpawn(scene.Id, actor.DefaultSpawn.Value) is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Actor '{owner}' references unknown default spawn '{actor.DefaultSpawn.Value}'.", owner);
            }

            if (actor.DefaultPosition is not null)
            {
                WalkabilityValidationHelpers.RequireWalkable(scene, actor.DefaultPosition.Value, $"actor '{owner}' default position", errors, owner);
            }

            if (actor.InteractionPoint is not null)
            {
                WalkabilityValidationHelpers.RequireWalkable(scene, actor.InteractionPoint.Value, $"actor '{owner}' interaction point", errors, owner);
            }
        }
        else if (actor.DefaultSpawn is not null || actor.DefaultPosition is not null)
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Actor '{owner}' has a default spawn or position without a default scene.", owner);
        }
    }

    private static void ValidateEndings(QuestDefinition definition, List<QuestValidationError> errors)
    {
        var seen = new HashSet<EndingId>();
        foreach (var ending in definition.Endings)
        {
            var owner = ending.Id.Value;
            ValidationHelpers.RequireIdentifier(owner, "ending", errors, owner);
            ValidationHelpers.RequireDuplicateCheck(seen, ending.Id, "ending", errors, owner);
            if (!Enum.IsDefined(ending.Kind))
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Ending '{owner}' has an unknown kind.", owner);
            }

            ValidateEndingText(ending.TextSequence, errors, owner);
            if (ending.SequenceId is not null && definition.FindSequence(ending.SequenceId.Value) is null)
            {
                ValidationHelpers.Add(errors, QuestValidationErrorCode.UnknownReference, $"Ending '{owner}' references unknown sequence '{ending.SequenceId.Value}'.", owner);
            }
        }
    }

    private static void ValidateEndingText(
        IReadOnlyList<TextKey>? textSequence,
        List<QuestValidationError> errors,
        string owner)
    {
        if (textSequence is null)
        {
            return;
        }

        foreach (var text in textSequence)
        {
            ValidationHelpers.RequireText(text, "ending text", errors, owner);
        }
    }

    private static void ValidateDescriptionArguments(
        IReadOnlyList<VariableReference>? arguments,
        QuestDefinition definition,
        List<QuestValidationError> errors,
        string owner)
    {
        if (arguments is null)
        {
            return;
        }

        foreach (var argument in arguments)
        {
            ValidationHelpers.RequireIdentifier(
                argument.Variable.Value,
                "item description argument variable",
                errors,
                owner);
            if (argument.Item is not null && definition.FindItem(argument.Item.Value) is null)
            {
                ValidationHelpers.Add(
                    errors,
                    QuestValidationErrorCode.UnknownReference,
                    $"Item '{owner}' description argument references unknown item '{argument.Item.Value}'.",
                    owner);
            }
        }
    }

    private static void ValidateTags(IReadOnlyList<string>? tags, List<QuestValidationError> errors, string owner)
    {
        if (tags is null)
        {
            return;
        }

        foreach (var tag in tags)
        {
            RequireOptionalString(tag, "item tag", errors, owner);
        }
    }

    private static void RequireOptionalText(TextKey? text, string kind, List<QuestValidationError> errors, string owner)
    {
        if (text is not null)
        {
            ValidationHelpers.RequireText(text, kind, errors, owner);
        }
    }

    private static void RequireOptionalString(string? value, string kind, List<QuestValidationError> errors, string owner)
    {
        if (value is not null && string.IsNullOrWhiteSpace(value))
        {
            ValidationHelpers.Add(errors, QuestValidationErrorCode.InvalidDefinition, $"Actor or item '{owner}' has an empty {kind}.", owner);
        }
    }
}
