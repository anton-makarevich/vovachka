using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MessageLogBinderTests
{
    [Fact]
    public void Attach_ProjectsHiddenEmptyFeed()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMessageLogVisual>();
        using var sut = new MessageLogBinder(game.MessageLog, visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetEntries(Arg.Is<IReadOnlyList<MessageVisualState>>(entries => entries.Count == 0));
    }

    [Fact]
    public void MessageReceived_ProjectsNewestHighlightedEntry()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IMessageLogVisual>();
        var entries = TrackProjection(visual);
        using var sut = new MessageLogBinder(game.MessageLog, visual);
        sut.Attach();

        game.Scene.ClickHotspot(Hotspots.HallWardrobe);

        visual.Received().SetVisible(true);
        var entry = entries.ShouldHaveSingleItem();
        entry.Text.ShouldBe("loc:hall.wardrobe.look");
        entry.Speaker.ShouldBeNull();
        entry.IsNewest.ShouldBeTrue();
        entry.VerticalOffset.ShouldBe(0f);
        entry.Opacity.ShouldBe(1f);
        entry.AgeSeconds.ShouldBe(0d);
    }

    [Fact]
    public void MultipleMessages_ProjectNewestFirstAndHighlightOnlyNewest()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IMessageLogVisual>();
        var entries = TrackProjection(visual);
        using var sut = new MessageLogBinder(game.MessageLog, visual);
        sut.Attach();
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Scene.ClickHotspot(Hotspots.HallLetter);

        entries.Count.ShouldBe(2);
        entries[0].Text.ShouldBe("loc:hall.letter.look");
        entries[0].IsNewest.ShouldBeTrue();
        entries[1].Text.ShouldBe("loc:hall.wardrobe.look");
        entries[1].IsNewest.ShouldBeFalse();
        entries[0].Id.ShouldNotBe(entries[1].Id);
    }

    [Fact]
    public void AgingAndExpiration_UpdatesProjectionAndRemovesEntryWithoutManualInteraction()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IMessageLogVisual>();
        var entries = TrackProjection(visual);
        using var sut = new MessageLogBinder(game.MessageLog, visual);
        sut.Attach();
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);

        game.Update(TimeSpan.FromSeconds(MessageLogViewModel.FadeDurationSeconds));

        entries[0].AgeSeconds.ShouldBeGreaterThan(0d);
        visual.Received().UpdateEntry(Arg.Is<MessageVisualState>(entry => entry.AgeSeconds > 0d));

        game.Update(TimeSpan.FromSeconds(MessageLogViewModel.EntryLifetimeSeconds));
        visual.Received().SetVisible(false);
        entries.ShouldBeEmpty();
        game.MessageLog.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void Detach_StopsFeedSubscriptions()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IMessageLogVisual>();
        using var sut = new MessageLogBinder(game.MessageLog, visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        game.Scene.ClickHotspot(Hotspots.HallWardrobe);

        visual.DidNotReceive().SetEntries(Arg.Any<IReadOnlyList<MessageVisualState>>());
        visual.DidNotReceive().UpdateEntry(Arg.Any<MessageVisualState>());
        game.MessageLog.HasEntries.ShouldBeTrue();
    }

    private static List<MessageVisualState> TrackProjection(IMessageLogVisual visual)
    {
        var entries = new List<MessageVisualState>();
        visual.When(target => target.SetEntries(Arg.Any<IReadOnlyList<MessageVisualState>>()))
            .Do(call =>
            {
                entries.Clear();
                entries.AddRange(call.Arg<IReadOnlyList<MessageVisualState>>());
            });
        visual.When(target => target.UpdateEntry(Arg.Any<MessageVisualState>()))
            .Do(call =>
            {
                var updated = call.Arg<MessageVisualState>();
                var index = entries.FindIndex(entry => entry.Id == updated.Id);
                if (index >= 0)
                {
                    entries[index] = updated;
                }
            });
        return entries;
    }
}
