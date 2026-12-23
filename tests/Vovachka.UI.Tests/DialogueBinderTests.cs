using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class DialogueBinderTests
{
    [Fact]
    public void Attach_ProjectsInactiveDialogueState()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IDialogueVisual>();
        using var sut = new DialogueBinder(game.Dialogue, visual);

        sut.Attach();

        visual.Received(1).SetVisible(false);
        visual.Received(1).SetLine(null, null);
        visual.Received(1).SetOptions(Arg.Is<IReadOnlyList<DialogueOptionVisualState>>(options => options.Count == 0));
        visual.Received(1).SetCanContinue(false);
        visual.Received(1).SetContinueLabel("loc:ui.dialogue.continue");
    }

    [Fact]
    public void DialogueFlow_BindsLineOptionsAndCommands()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectVerb(Verbs.Look);
        var visual = Substitute.For<IDialogueVisual>();
        IReadOnlyList<DialogueOptionVisualState>? options = null;
        visual.When(target => target.SetOptions(Arg.Any<IReadOnlyList<DialogueOptionVisualState>>()))
            .Do(call => options = call.Arg<IReadOnlyList<DialogueOptionVisualState>>());
        using var sut = new DialogueBinder(game.Dialogue, visual);
        sut.Attach();

        game.Inventory.InteractWithItem(Items.Letter);

        visual.Received().SetVisible(true);
        visual.Received().SetLine(Arg.Any<string?>(), "loc:document.grandfather-letter");
        visual.Received().SetCanContinue(true);

        visual.ContinueClicked += Raise.Event<Action>();

        options.ShouldNotBeNull();
        options.ShouldContain(option => option.Id == "close");
        visual.ClearReceivedCalls();

        visual.OptionClicked += Raise.Event<Action<string>>("close");

        game.Dialogue.IsActive.ShouldBeFalse();
        visual.Received().SetVisible(false);
    }

    [Fact]
    public void Detach_StopsDialogueSubscriptionsAndVisualInput()
    {
        var game = TestUiFactory.CreateGame();
        TestUiFactory.TakeHallLetterAndCloseWardrobe(game);
        game.Toolbar.SelectVerb(Verbs.Look);
        game.Inventory.InteractWithItem(Items.Letter);
        var visual = Substitute.For<IDialogueVisual>();
        using var sut = new DialogueBinder(game.Dialogue, visual);
        sut.Attach();
        sut.Detach();
        visual.ClearReceivedCalls();

        visual.ContinueClicked += Raise.Event<Action>();

        visual.DidNotReceive().SetVisible(Arg.Any<bool>());
        game.Dialogue.Options.Count.ShouldBe(0);
    }
}
