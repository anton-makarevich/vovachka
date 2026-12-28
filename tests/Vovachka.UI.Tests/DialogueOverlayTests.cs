using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class DialogueOverlayTests
{
    private readonly DialogueOverlay _sut = new();

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelRoot()
    {
        _sut.Root.ShouldBeOfType<OverlayPanel>();
        _sut.Root.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetVisible_WithTrue_ShowsRoot()
    {
        _sut.SetVisible(true);

        _sut.Root.IsVisible.ShouldBeTrue();
    }

    [Fact]
    public void SetLine_WithSpeakerAndText_UpdatesLabels()
    {
        _sut.SetLine("Narrator", "The door is open.");

        var labels = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>().ToArray();
        labels[0].Text.ShouldBe("Narrator");
        labels[1].Text.ShouldBe("The door is open.");
    }

    [Fact]
    public void SetOptions_WhenOptionClicked_RaisesOptionClickedWithId()
    {
        string? clickedOptionId = null;
        _sut.OptionClicked += id => clickedOptionId = id;
        _sut.SetOptions([
            new DialogueOptionVisualState("open", "Open door"),
            new DialogueOptionVisualState("leave", "Leave")
        ]);

        HeadlessGumForms.FindButton(_sut.Root, "Leave").PerformClick(null);

        clickedOptionId.ShouldBe("leave");
    }

    [Fact]
    public void SetOptions_WithEmptyList_RemovesPreviousOptionButtons()
    {
        _sut.SetOptions([new DialogueOptionVisualState("close", "Close")]);
        _sut.SetOptions([]);

        HeadlessGumForms.Descendants(_sut.Root).OfType<Button>()
            .ShouldNotContain(button => button.Text == "Close");
    }

    [Fact]
    public void SetHasChoices_WithChoices_HidesContinueButton()
    {
        _sut.SetOptions([new DialogueOptionVisualState("close", "Close")]);
        _sut.SetContinueLabel("Continue");
        _sut.SetHasChoices(true);

        HeadlessGumForms.FindButton(_sut.Root, "Continue").IsVisible.ShouldBeFalse();
        HeadlessGumForms.Descendants(_sut.Root).OfType<StackPanel>()
            .ShouldHaveSingleItem().IsVisible.ShouldBeTrue();
    }

    [Fact]
    public void SetContinueClose_WhenTrue_ShowsCompactCrossAtTopRight()
    {
        _sut.SetContinueLabel("Close");

        _sut.SetContinueClose(true);

        var closeButton = HeadlessGumForms.FindButton(_sut.Root, UiStyles.CloseSymbol);
        closeButton.ToolTip.ShouldBe("Close");
        closeButton.Width.ShouldBe(UiStyles.ControlHeight);
        closeButton.Height.ShouldBe(UiStyles.ControlHeight);
        closeButton.X.ShouldBe(UiStyles.OverlayWidth - UiStyles.OverlayPadding - UiStyles.ControlHeight);
        closeButton.Y.ShouldBe(UiStyles.OverlayPadding);

        _sut.SetContinueClose(false);
        HeadlessGumForms.FindButton(_sut.Root, "Close").ShouldNotBeNull();
    }

    [Fact]
    public void SetCanContinue_WhenDisabled_PreventsContinueClicked()
    {
        var clicks = 0;
        _sut.ContinueClicked += () => clicks++;
        _sut.SetContinueLabel("Continue");
        _sut.SetCanContinue(false);

        HeadlessGumForms.FindButton(_sut.Root, "Continue").PerformClick(null);
        clicks.ShouldBe(0);

        _sut.SetCanContinue(true);
        HeadlessGumForms.FindButton(_sut.Root, "Continue").PerformClick(null);
        clicks.ShouldBe(1);
    }
}
