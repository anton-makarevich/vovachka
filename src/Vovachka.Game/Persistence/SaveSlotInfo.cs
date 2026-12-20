using Sanet.Quest;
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
    EndingId? Ending = null)
{
    /// <summary>Alias for the title localization key.</summary>
    public TextKey DisplayTitleKey => TitleKey;

    /// <summary>Creates slot info from metadata, a quest definition and localization keys.</summary>
    public static SaveSlotInfo FromMetadata(SaveSlotMetadata metadata, QuestDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(definition);

        var chapterNameKey = ResolveChapterNameKey(metadata.Chapter);
        var scene = definition.FindScene(metadata.Scene);
        var sceneNameKey = scene?.Name ?? Texts.SaveSlotUnknown;
        return new SaveSlotInfo(
            metadata.SlotId,
            sceneNameKey,
            chapterNameKey,
            sceneNameKey,
            metadata.SavedAtUtc,
            metadata.Chapter,
            metadata.Scene,
            metadata.Ending);
    }

    /// <summary>Creates slot info directly from an engine snapshot.</summary>
    public static SaveSlotInfo FromSaveGame(string slotId, SaveGame save, QuestDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        return FromMetadata(SaveSlotMetadata.FromSaveGame(slotId, save), definition);
    }

    private static TextKey ResolveChapterNameKey(ChapterId chapter)
    {
        if (chapter == Chapters.Act1)
        {
            return Texts.ChapterAct1Name;
        }

        if (chapter == Chapters.Act2)
        {
            return Texts.ChapterAct2Name;
        }

        return Texts.SaveSlotUnknown;
    }
}
