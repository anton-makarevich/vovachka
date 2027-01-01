using Sanet.Quest.Definitions;
using Sanet.Quest.Validation;
using Sanet.Vovachka.Game.Content;
using Sanet.Vovachka.Game.Rules;

namespace Sanet.Vovachka.Game;

/// <summary>Builds the Vovachka quest world definition and validates its content.</summary>
public static class VovachkaWorld
{
    /// <summary>Stable world identifier.</summary>
    public const string WorldId = "vovachka";

    /// <summary>Current world content version. Pre-release content has no save compatibility commitment yet.</summary>
    public const int WorldVersion = 1;

    /// <summary>Builds the code-authored Vovachka world definition.</summary>
    public static QuestDefinition Create() => new()
    {
        WorldId = WorldId,
        FormatVersion = WorldVersion,
        Chapters = Act1Chapters.Create(),
        Scenes = [.. Act1Scenes.Create(), .. Act2Scenes.Create(), .. Act3Scenes.Create()],
        Verbs = Act1Catalog.CreateVerbs(),
        Items = [.. Act1Catalog.CreateItems(), .. Act2Catalog.CreateItems(), .. Act3Catalog.CreateItems()],
        Actors = [.. Act1Catalog.CreateActors(), .. Act2Catalog.CreateActors(), .. Act3Catalog.CreateActors()],
        Rules = Act1Rules.Create(),
        Dialogues = [.. Act1Dialogues.Create(), .. Act2Dialogues.Create()],
        Sequences = [.. Act1Sequences.Create(), .. Act2Sequences.Create(), .. Act3Sequences.Create()],
        Endings = [.. Act1Catalog.CreateEndings(), .. Act2Catalog.CreateEndings(), .. Act3Catalog.CreateEndings()]
    };

    /// <summary>Builds and validates the world, throwing when content is invalid.</summary>
    public static QuestDefinition CreateValidated()
    {
        var definition = Create();
        var result = definition.Validate();
        if (!result.IsValid)
        {
            throw new QuestValidationException(result.Errors);
        }

        return definition;
    }

    /// <summary>Builds the chapter-scoped asset index for the Vovachka world.</summary>
    public static ChapterAssetIndex CreateAssetIndex() =>
        ChapterAssetIndexBuilder.Build(Create());
}
