using Gum.Forms;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Screens;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class MainMenuScreenTests
{
    [Fact]
    public void Constructor_CreatesMenuAndHiddenSettingsOverlay()
    {
        using var sut = new MainMenuScreen();

        sut.Binding.ShouldBeNull();
        sut.IsAttached.ShouldBeFalse();
        var settingsOverlay = sut.Descendants().OfType<OverlayPanel>().ShouldHaveSingleItem();
        settingsOverlay.IsVisible.ShouldBeFalse();
        sut.Descendants().OfType<Label>().Count().ShouldBeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public void ViewModelSet_AndAttach_CreatesBindingAndProjectsMenuAndSettingsState()
    {
        var menu = TestUiFactory.CreateMainMenu();
        using var sut = new MainMenuScreen();

        sut.ViewModel = menu;
        sut.Attach();

        sut.Binding.ShouldNotBeNull();
        sut.IsAttached.ShouldBeTrue();
        HeadlessGumForms.FindButton(sut, "loc:ui.mainmenu.new-game").ShouldNotBeNull();
        HeadlessGumForms.FindButton(sut, "loc:ui.mainmenu.continue").ShouldNotBeNull();
        HeadlessGumForms.FindButton(sut, "loc:ui.mainmenu.settings").ShouldNotBeNull();

        menu.Settings.Open();

        sut.Descendants().OfType<OverlayPanel>().ShouldHaveSingleItem().IsVisible.ShouldBeTrue();
    }
}
