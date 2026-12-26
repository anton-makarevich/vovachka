using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class StartupEventsTests
{
    [Fact]
    public void QuestSession_StartupEffects_ExposeEventsAndStartSequences()
    {
        var world = CreateWorldWithStartupEffects();
        var session = new QuestSession(world, new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        session.StartupEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextStartup);
        session.StartupEvents.OfType<PlaySoundEvent>().Select(item => item.Cue).ShouldContain(ToyWorld.SoundChime);
        session.State.Flags.ShouldContain(ToyWorld.ChapterOneStarted);
        session.State.ActiveSequences.ShouldContainKey(ToyWorld.IntroSequence);

        var updateEvents = session.Update(TimeSpan.Zero);

        updateEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextSeqHello);
    }

    [Fact]
    public void QuestSession_StartupEffects_PresentsEventsToPresenter()
    {
        var presenter = Substitute.For<IQuestPresenter>();
        var world = CreateWorldWithStartupEffects();

        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)),
            presenter);

        session.StartupEvents.ShouldNotBeEmpty();
        presenter.Received(1).Present(new ShowMessageEvent(ToyWorld.TextStartup, ToyWorld.TextSpeakerShop));
        presenter.Received(1).Present(new PlaySoundEvent(ToyWorld.SoundChime));
    }

    [Fact]
    public void QuestSession_Restore_ClearsStartupEventsSoLoadedSessionsDoNotReplayThem()
    {
        var world = CreateWorldWithStartupEffects();
        var source = new QuestSession(world, new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        source.StartupEvents.ShouldNotBeEmpty();
        var save = source.CreateSave();
        var restored = new QuestSession(world, new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        restored.StartupEvents.ShouldNotBeEmpty();

        restored.Restore(save);

        restored.StartupEvents.ShouldBeEmpty();
    }

    private static QuestDefinition CreateWorldWithStartupEffects()
    {
        var world = ToyWorld.Create();
        var chapters = world.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterOne
                ? chapter with
                {
                    StartEffects =
                    [
                        new SetFlag(ToyWorld.ChapterOneStarted),
                        new ShowMessage(ToyWorld.TextStartup, ToyWorld.TextSpeakerShop),
                        new PlaySound(ToyWorld.SoundChime),
                        new StartSequence(ToyWorld.IntroSequence)
                    ]
                }
                : chapter)
            .ToList();
        return world with { Chapters = chapters };
    }
}
