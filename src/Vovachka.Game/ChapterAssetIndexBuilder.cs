namespace Sanet.Vovachka.Game;

internal static class ChapterAssetIndexBuilder
{
    internal static ChapterAssetIndex Build(VovachkaWorldContent content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var collector = new ChapterAssetIndexCollector(content.Definition);
        var walker = new QuestAssetReferenceWalker(content.Definition, collector);
        walker.VisitGlobal(content.GlobalRules);
        foreach (var chapter in content.ChapterContents)
        {
            walker.VisitChapter(
                chapter.Chapter,
                chapter.Scenes,
                chapter.Rules,
                chapter.Sequences,
                chapter.Dialogues,
                chapter.Actors,
                chapter.Endings);
        }

        return collector.Build();
    }
}
