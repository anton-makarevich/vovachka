using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class GameOverOverlayTests
{
    private readonly GameOverOverlay _sut = new();

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelRoot()
    {
        _sut.Root.ShouldBeOfType<OverlayPanel>();
        _sut.Root.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetLabels_UpdatesTitleReasonAndActionTexts()
    {
        _sut.SetLabels(new GameOverLabels("Game Over", "Vovachka committed suicide.", "Load", "Main Menu", "Exit"));

        HeadlessGumForms.FindLabel(_sut.Root, "Game Over").ShouldNotBeNull();
        var reasonLabel = HeadlessGumForms.FindLabel(_sut.Root, "Vovachka committed suicide.");
        reasonLabel.ShouldNotBeNull();
        reasonLabel.Visual.Wrap.ShouldBeTrue();
        HeadlessGumForms.FindButton(_sut.Root, "Load").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Main Menu").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Exit").ShouldNotBeNull();
    }

    [Fact]
    public void ActionButtons_WhenClicked_RaiseExpectedEvents()
    {
        var loadCount = 0;
        var mainMenuCount = 0;
        var exitCount = 0;
        _sut.LoadClicked += () => loadCount++;
        _sut.MainMenuClicked += () => mainMenuCount++;
        _sut.ExitClicked += () => exitCount++;
        _sut.SetLabels(new GameOverLabels("Game Over", "Reason", "Load", "Main Menu", "Exit"));

        HeadlessGumForms.FindButton(_sut.Root, "Load").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Main Menu").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Exit").PerformClick(null);

        loadCount.ShouldBe(1);
        mainMenuCount.ShouldBe(1);
        exitCount.ShouldBe(1);
    }
}
