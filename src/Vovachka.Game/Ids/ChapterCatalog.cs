using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Central game-level registry of localized display-name keys for chapters.</summary>
public static class ChapterCatalog
{
    private static readonly Dictionary<ChapterId, TextKey> ChapterNameKeys = new()
    {
        [Chapters.Act1] = Texts.ChapterAct1Name,
        [Chapters.Act2] = Texts.ChapterAct2Name,
        [Chapters.Act3] = Texts.ChapterAct3Name
    };

    /// <summary>Returns the display-name key registered for a chapter, when known.</summary>
    public static bool TryGetNameKey(ChapterId chapter, out TextKey nameKey) =>
        ChapterNameKeys.TryGetValue(chapter, out nameKey);
}
