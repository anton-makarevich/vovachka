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
    public void SetLabels_UpdatesTitleResumeAndSaveLoadTexts()
    {
        _sut.SetLabels(new MenuLabels("Paused", "Resume", "Save / Load"));

        HeadlessGumForms.FindLabel(_sut.Root, "Paused").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Resume").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Save / Load").ShouldNotBeNull();
    }

    [Fact]
    public void ResumeAndSaveLoadButtons_WhenClicked_RaiseExpectedEvents()
    {
        var resumeCount = 0;
        var saveLoadCount = 0;
        _sut.ResumeClicked += () => resumeCount++;
        _sut.SaveLoadClicked += () => saveLoadCount++;
        _sut.SetLabels(new MenuLabels("Paused", "Resume", "Save / Load"));

        HeadlessGumForms.FindButton(_sut.Root, "Resume").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Save / Load").PerformClick(null);

        resumeCount.ShouldBe(1);
        saveLoadCount.ShouldBe(1);
    }
}
