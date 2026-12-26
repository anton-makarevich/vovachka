using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Initializes session state and applies chapter start effects.</summary>
internal static class SessionBootstrapper
{
    internal static QuestState CreateState(QuestDefinition definition) =>
        QuestStateInitializer.Create(definition);

    internal static IReadOnlyList<QuestEvent> ApplyStartEffects(QuestSession session, QuestDefinition definition)
    {
        var events = new List<QuestEvent>();
        var chapter = definition.FindChapter(session.State.Chapter);
        if (chapter?.StartEffects is not null)
        {
            session.Flow.ApplyEffects(chapter.StartEffects, events);
        }

        session.Chapters.CaptureCheckpoint();
        return events;
    }
}
