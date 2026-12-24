using Gum.Forms;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumUiTestEnvironment.CollectionName)]
public class SaveLoadOverlayTests
{
    public SaveLoadOverlayTests()
    {
        GumUiTestEnvironment.EnsureInitialized();
    }

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelWithDesignSize()
    {
        var sut = new SaveLoadOverlay();

        var root = sut.Root.ShouldBeOfType<OverlayPanel>();

        root.IsVisible.ShouldBeFalse();
        root.Width.ShouldBe(UiStyles.OverlayWidth);
        root.Height.ShouldBe(UiStyles.OverlayHeight);
    }

    [Fact]
    public void SetDeleteConfirmation_TogglesOverlayConfirmationPanel()
    {
        var sut = new SaveLoadOverlay();
        var confirmationPanel = sut.Root.Descendants().OfType<OverlayPanel>().ShouldHaveSingleItem();

        confirmationPanel.IsVisible.ShouldBeFalse();
        sut.SetDeleteConfirmation(true, "Delete slot?");

        confirmationPanel.IsVisible.ShouldBeTrue();
        confirmationPanel.Descendants().OfType<Label>().Single().Text.ShouldBe("Delete slot?");

        sut.SetDeleteConfirmation(false, null);

        confirmationPanel.IsVisible.ShouldBeFalse();
    }
}
