using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MainMenuScreenBindingTests
{
    [Fact]
    public void AttachAndDetach_ManageViewModelSubscriptions()
    {
        var translations = new Dictionary<string, string>
        {
            ["ui.mainmenu.new-game"] = "New-1"
        };
        var localization = TestUiFactory.CreateLocalization(translations);
        var game = TestUiFactory.CreateGame(localization);
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuScreenBinding(game, visual);

        sut.Attach();
        translations["ui.mainmenu.new-game"] = "New-2";
        TestUiFactory.RaiseLanguageChanged(localization);
        visual.Received().SetLabels(new MainMenuLabels(
            "ui.mainmenu.title",
            "New-2",
            "ui.mainmenu.continue"));

        sut.Detach();
        visual.ClearReceivedCalls();
        translations["ui.mainmenu.new-game"] = "New-3";
        TestUiFactory.RaiseLanguageChanged(localization);

        sut.IsAttached.ShouldBeFalse();
        visual.DidNotReceive().SetLabels(Arg.Any<MainMenuLabels>());
    }

    [Fact]
    public void NewGameAndContinue_RaiseGameStartedEvent()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMainMenuVisual>();
        using var sut = new MainMenuScreenBinding(game, visual);
        var started = 0;
        sut.GameStarted += (_, _) => started++;
        sut.Attach();

        visual.NewGameClicked += Raise.Event<Action>();
        visual.ContinueClicked += Raise.Event<Action>();

        started.ShouldBe(2);
    }

    [Fact]
    public void Dispose_DetachesSubscriptions()
    {
        var game = TestUiFactory.CreateGame();
        var visual = Substitute.For<IMainMenuVisual>();
        var sut = new MainMenuScreenBinding(game, visual);
        sut.Attach();

        sut.Dispose();

        sut.IsAttached.ShouldBeFalse();
    }
}
