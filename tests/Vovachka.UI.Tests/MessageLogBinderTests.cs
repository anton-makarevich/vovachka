using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MessageLogBinderTests
{
    [Fact]
    public void Attach_ProjectsHiddenEmptyMessageState()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMessageLogVisual>();
        using var sut = new MessageLogBinder(game.MessageLog, visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetCurrent(null, null);
        visual.Received(1).SetHistory(Arg.Is<IReadOnlyList<MessageVisualState>>(history => history.Count == 0));
        visual.Received(1).SetCanAdvance(false);
        visual.Received(1).SetCanSkip(false);
        visual.Received(1).SetLabels(new MessageLogLabels(
            "loc:ui.message.advance",
            "loc:ui.message.continue",
            "loc:ui.message.skip"));
    }

    [Fact]
    public void MessageReceived_ProjectsCurrentSpeakerHistoryAndCommands()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IMessageLogVisual>();
        IReadOnlyList<MessageVisualState>? history = null;
        visual.When(target => target.SetHistory(Arg.Any<IReadOnlyList<MessageVisualState>>()))
            .Do(call => history = call.Arg<IReadOnlyList<MessageVisualState>>());
        using var sut = new MessageLogBinder(game.MessageLog, visual);
        sut.Attach();

        game.Scene.ClickHotspot(Hotspots.HallWardrobe);

        visual.Received().SetVisible(true);
        visual.Received().SetCurrent("loc:hall.wardrobe.look", null);
        history.ShouldNotBeNull();
        history.ShouldHaveSingleItem().Text.ShouldBe("loc:hall.wardrobe.look");
        visual.Received().SetCanAdvance(true);
        visual.Received().SetCanSkip(true);
    }

    [Fact]
    public void QueuedMessages_AdvanceAndSkipThroughVisualEvents()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IMessageLogVisual>();
        using var sut = new MessageLogBinder(game.MessageLog, visual);
        sut.Attach();
        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        game.Update(TimeSpan.FromSeconds(1));
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Scene.ClickHotspot(Hotspots.HallLetter);
        game.MessageLog.History.Count.ShouldBe(2);

        visual.AdvanceClicked += Raise.Event<Action>();

        game.MessageLog.CurrentText.ShouldBe("loc:hall.letter.look");
        visual.ClearReceivedCalls();

        visual.SkipClicked += Raise.Event<Action>();

        game.MessageLog.HasMessage.ShouldBeFalse();
        visual.Received().SetVisible(false);
    }

    [Fact]
    public void Detach_StopsMessageSubscriptionsAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IMessageLogVisual>();
        using var sut = new MessageLogBinder(game.MessageLog, visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        game.Scene.ClickHotspot(Hotspots.HallWardrobe);
        visual.AdvanceClicked += Raise.Event<Action>();

        visual.DidNotReceive().SetCurrent(Arg.Any<string?>(), Arg.Any<string?>());
        game.MessageLog.HasMessage.ShouldBeTrue();
    }
}
