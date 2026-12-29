using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MenuOverlayTests
{
    private readonly MenuOverlay _sut = new();

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelRoot()
    {
        _sut.Root.ShouldBeOfType<OverlayPanel>();
        _sut.Root.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetLabels_UpdatesTitleResumeSaveLoadAndSettingsTexts()
    {
        _sut.SetLabels(new MenuLabels("Paused", "Resume", "Save / Load", "Settings"));

        HeadlessGumForms.FindLabel(_sut.Root, "Paused").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Resume").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Save / Load").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Settings").ShouldNotBeNull();
    }

    [Fact]
    public void ResumeSaveLoadAndSettingsButtons_WhenClicked_RaiseExpectedEvents()
    {
        var resumeCount = 0;
        var saveLoadCount = 0;
        var settingsCount = 0;
        _sut.ResumeClicked += () => resumeCount++;
        _sut.SaveLoadClicked += () => saveLoadCount++;
        _sut.SettingsClicked += () => settingsCount++;
        _sut.SetLabels(new MenuLabels("Paused", "Resume", "Save / Load", "Settings"));

        HeadlessGumForms.FindButton(_sut.Root, "Resume").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Save / Load").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Settings").PerformClick(null);

        resumeCount.ShouldBe(1);
        saveLoadCount.ShouldBe(1);
        settingsCount.ShouldBe(1);
    }
}
