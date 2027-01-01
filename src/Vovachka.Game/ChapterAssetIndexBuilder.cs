using Sanet.Quest.Definitions;
using Sanet.Vovachka.Game.Content;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Rules;

namespace Sanet.Vovachka.Game;

internal static class ChapterAssetIndexBuilder
{
    internal static ChapterAssetIndex Build(QuestDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var collector = new ChapterAssetIndexCollector(definition);
        var walker = new QuestAssetReferenceWalker(definition, collector);
        walker.VisitGlobal(Act1Rules.CreateGlobal());
        walker.VisitGlobal(Act2Rules.CreateGlobal());
        walker.VisitGlobal(Act3Rules.CreateGlobal());
        walker.VisitChapter(
            Chapters.Act1,
            Act1Scenes.Create(),
            Act1Rules.CreateAct1(),
            Act1Sequences.Create(),
            Act1Dialogues.Create(),
            Act1Catalog.CreateActors(),
            Act1Catalog.CreateEndings());
        walker.VisitChapter(
            Chapters.Act2,
            Act2Scenes.Create(),
            Act2Rules.CreateAct2(),
            Act2Sequences.Create(),
            Act2Dialogues.Create(),
            Act2Catalog.CreateActors(),
            Act2Catalog.CreateEndings());
        walker.VisitChapter(
            Chapters.Act3,
            Act3Scenes.Create(),
            Act3Rules.CreateAct3(),
            Act3Sequences.Create(),
            [],
            Act3Catalog.CreateActors(),
            Act3Catalog.CreateEndings());
        return collector.Build();
    }
}
