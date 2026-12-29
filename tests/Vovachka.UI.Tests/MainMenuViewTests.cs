using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class MainMenuViewTests
{
    [Fact]
    public void SetLabels_UpdatesTitleAndMenuButtonTexts()
    {
        var sut = new MainMenuView();

        sut.SetLabels(new MainMenuLabels("Title", "New", "Continue", "Settings"));

        HeadlessGumForms.FindLabel(sut.Root, "Title").ShouldNotBeNull();
        HeadlessGumForms.FindButton(sut.Root, "New").ShouldNotBeNull();
        HeadlessGumForms.FindButton(sut.Root, "Continue").ShouldNotBeNull();
        HeadlessGumForms.FindButton(sut.Root, "Settings").ShouldNotBeNull();
    }

    [Fact]
    public void MenuButtons_WhenClicked_RaiseCorrespondingEvents()
    {
        var sut = new MainMenuView();
        sut.SetLabels(new MainMenuLabels("Title", "New", "Continue", "Settings"));
        var newGameClicks = 0;
        var continueClicks = 0;
        var settingsClicks = 0;
        sut.NewGameClicked += () => newGameClicks++;
        sut.ContinueClicked += () => continueClicks++;
        sut.SettingsClicked += () => settingsClicks++;

        HeadlessGumForms.FindButton(sut.Root, "New").PerformClick(null);
        newGameClicks.ShouldBe(1);
        continueClicks.ShouldBe(0);
        settingsClicks.ShouldBe(0);

        HeadlessGumForms.FindButton(sut.Root, "Continue").PerformClick(null);
        newGameClicks.ShouldBe(1);
        continueClicks.ShouldBe(1);
        settingsClicks.ShouldBe(0);

        HeadlessGumForms.FindButton(sut.Root, "Settings").PerformClick(null);
        newGameClicks.ShouldBe(1);
        continueClicks.ShouldBe(1);
        settingsClicks.ShouldBe(1);
    }

    [Fact]
    public void SetStatus_UpdatesStatusLabelTextVisibilityAndPosition()
    {
        var sut = new MainMenuView();

        sut.SetStatus("Saved", true);
        var status = HeadlessGumForms.FindLabel(sut.Root, "Saved");

        status.Y.ShouldBe(520f);
        status.IsVisible.ShouldBeTrue();

        sut.SetStatus(null, false);

        status.Text.ShouldBe(string.Empty);
        status.IsVisible.ShouldBeFalse();
    }
}
