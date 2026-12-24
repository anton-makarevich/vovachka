using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumUiTestEnvironment.CollectionName)]
public class DialogueOverlayTests
{
    public DialogueOverlayTests()
    {
        GumUiTestEnvironment.EnsureInitialized();
    }

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelWithDesignSize()
    {
        var sut = new DialogueOverlay();

        var root = sut.Root.ShouldBeOfType<OverlayPanel>();

        root.IsVisible.ShouldBeFalse();
        root.Width.ShouldBe(UiStyles.OverlayWidth);
        root.Height.ShouldBe(UiStyles.OverlayHeight);
    }
}
