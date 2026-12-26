using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Persistence;

/// <summary>Presentation-neutral save-slot info with localization keys derived from content.</summary>
public sealed record SaveSlotInfo(
    string SlotId,
    TextKey TitleKey,
    TextKey ChapterNameKey,
    TextKey SceneNameKey,
    DateTimeOffset SavedAtUtc,
    ChapterId Chapter,
    SceneId Scene,
    EndingId? Ending = null,
    DateTimeOffset WrittenAtUtc = default,
    string SaveId = "",
    bool IsCompatible = true)
{
    /// <summary>Alias for the title localization key.</summary>
    public TextKey DisplayTitleKey => TitleKey;

    /// <summary>Creates slot info from metadata, a quest definition and localization keys.</summary>
    public static SaveSlotInfo FromMetadata(SaveSlotMetadata metadata, QuestDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(definition);

        var chapterNameKey = ChapterCatalog.TryGetNameKey(metadata.Chapter, out var registeredChapterKey)
            ? registeredChapterKey
            : Texts.SaveSlotUnknown;
        var scene = definition.FindScene(metadata.Scene);
        var sceneNameKey = scene?.Name ?? Texts.SaveSlotUnknown;
        var isCompatible =
            string.Equals(metadata.WorldId, definition.WorldId, StringComparison.Ordinal) &&
            metadata.WorldVersion == definition.FormatVersion &&
            scene is not null &&
            ChapterCatalog.TryGetNameKey(metadata.Chapter, out _);
        return new SaveSlotInfo(
            metadata.SlotId,
            sceneNameKey,
            chapterNameKey,
            sceneNameKey,
            metadata.SavedAtUtc,
            metadata.Chapter,
            metadata.Scene,
            metadata.Ending,
            metadata.WrittenAtUtc,
            metadata.SaveId,
            isCompatible);
    }

    /// <summary>Creates slot info directly from an engine snapshot and its write-side stamp.</summary>
    public static SaveSlotInfo FromSaveGame(
        string slotId,
        SaveGame save,
        QuestDefinition definition,
        DateTimeOffset writtenAtUtc,
        string saveId)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return FromMetadata(
            SaveSlotMetadata.FromSaveGame(slotId, save, writtenAtUtc, saveId),
            definition);
    }
}
