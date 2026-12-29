using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class SettingsOverlayTests
{
    private readonly SettingsOverlay _sut = new();

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelRoot()
    {
        _sut.Root.ShouldBeOfType<OverlayPanel>();
        _sut.Root.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetLabels_UpdatesTitleLanguageAndCloseTexts()
    {
        _sut.SetLabels(new SettingsLabels("Settings", "Language", "Close"));

        HeadlessGumForms.FindLabel(_sut.Root, "Settings").ShouldNotBeNull();
        HeadlessGumForms.FindLabel(_sut.Root, "Language").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Close").ShouldNotBeNull();
    }

    [Fact]
    public void SetLanguages_CreatesSelectableOptionsAndRaisesLanguageSelected()
    {
        var selected = string.Empty;
        _sut.LanguageSelected += code => selected = code;

        _sut.SetLanguages([
            new SettingsLanguageVisualState("be", "Беларуская", true),
            new SettingsLanguageVisualState("en", "English", false)
        ]);

        var belarusian = HeadlessGumForms.FindToggleButton(_sut.Root, "Беларуская");
        var english = HeadlessGumForms.FindToggleButton(_sut.Root, "English");
        belarusian.IsChecked.ShouldBe(true);
        english.IsChecked.ShouldBe(false);

        english.PerformClick(null);

        selected.ShouldBe("en");
    }

    [Fact]
    public void SetLanguages_WhenCalledAgain_ReplacesExistingOptions()
    {
        _sut.SetLanguages([new SettingsLanguageVisualState("be", "Беларуская", true)]);

        _sut.SetLanguages([new SettingsLanguageVisualState("en", "English", true)]);

        var toggle = HeadlessGumForms.Descendants(_sut.Root).OfType<ToggleButton>().ShouldHaveSingleItem();
        toggle.Text.ShouldBe("English");
        toggle.IsChecked.ShouldBe(true);
    }

    [Fact]
    public void CloseButton_WhenClicked_RaisesCloseClicked()
    {
        var count = 0;
        _sut.CloseClicked += () => count++;
        _sut.SetLabels(new SettingsLabels("Settings", "Language", "Close"));

        HeadlessGumForms.FindButton(_sut.Root, "Close").PerformClick(null);

        count.ShouldBe(1);
    }
}
