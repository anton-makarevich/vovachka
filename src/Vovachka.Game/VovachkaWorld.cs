using Sanet.Quest.Definitions;
using Sanet.Quest.Validation;

namespace Sanet.Vovachka.Game;

/// <summary>Builds the Vovachka quest world definition and validates its content.</summary>
public static class VovachkaWorld
{
    /// <summary>Stable world identifier.</summary>
    public const string WorldId = "vovachka";

    /// <summary>Current world content version. Pre-release content has no save compatibility commitment yet.</summary>
    public const int WorldVersion = 1;

    /// <summary>Builds the code-authored Vovachka world definition.</summary>
    public static QuestDefinition Create() => VovachkaWorldContent.Create().Definition;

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
        ChapterAssetIndexBuilder.Build(VovachkaWorldContent.Create());
}
