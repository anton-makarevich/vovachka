using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class MessageLogOverlayTests
{
    private readonly MessageLogOverlay _sut = new();

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelRoot()
    {
        _sut.Root.ShouldBeOfType<OverlayPanel>();
        _sut.Root.IsVisible.ShouldBeFalse();
    }

    [Theory]
    [InlineData("Narrator", true)]
    [InlineData(null, false)]
    [InlineData("", false)]
    public void SetCurrent_WithOrWithoutSpeaker_ControlsSpeakerLabelVisibility(string? speaker, bool expectedVisible)
    {
        _sut.SetCurrent("Something happened", speaker);

        var labels = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>().ToArray();
        labels[0].Text.ShouldBe(speaker ?? string.Empty);
        labels[0].IsVisible.ShouldBe(expectedVisible);
        labels[1].Text.ShouldBe("Something happened");
    }

    [Fact]
    public void AdvanceContinueAndSkipButtons_WhenClicked_RaiseExpectedEvents()
    {
        var advanceCount = 0;
        var continueCount = 0;
        var skipCount = 0;
        _sut.AdvanceClicked += () => advanceCount++;
        _sut.ContinueClicked += () => continueCount++;
        _sut.SkipClicked += () => skipCount++;
        _sut.SetLabels(new MessageLogLabels("Advance", "Continue", "Skip"));
        _sut.SetCanAdvance(true);
        _sut.SetCanSkip(true);

        HeadlessGumForms.FindButton(_sut.Root, "Advance").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Continue").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Skip").PerformClick(null);

        advanceCount.ShouldBe(1);
        continueCount.ShouldBe(1);
        skipCount.ShouldBe(1);
    }

    [Fact]
    public void SetCanAdvanceAndSetCanSkip_WhenDisabled_PreventButtonClicks()
    {
        var advanceCount = 0;
        var continueCount = 0;
        var skipCount = 0;
        _sut.AdvanceClicked += () => advanceCount++;
        _sut.ContinueClicked += () => continueCount++;
        _sut.SkipClicked += () => skipCount++;
        _sut.SetLabels(new MessageLogLabels("Advance", "Continue", "Skip"));
        _sut.SetCanAdvance(false);
        _sut.SetCanSkip(false);

        HeadlessGumForms.FindButton(_sut.Root, "Advance").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Continue").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Skip").PerformClick(null);

        advanceCount.ShouldBe(0);
        continueCount.ShouldBe(0);
        skipCount.ShouldBe(0);
    }

    [Fact]
    public void SetHistory_WithSpeakerAndText_BuildsHistoryRows()
    {
        _sut.SetHistory([
            new MessageVisualState("The door creaks.", "Narrator"),
            new MessageVisualState("A cold draft.", null)
        ]);

        var labels = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>()
            .Where(label => label.Text is "Narrator" or "The door creaks." or "A cold draft.")
            .ToArray();
        labels.ShouldContain(label => label.Text == "Narrator");
        labels.ShouldContain(label => label.Text == "The door creaks.");
        labels.ShouldContain(label => label.Text == "A cold draft.");
    }
}
