using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumUiTestEnvironment.CollectionName)]
public class MenuOverlayTests
{
    public MenuOverlayTests()
    {
        GumUiTestEnvironment.EnsureInitialized();
    }

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelWithMenuSize()
    {
        var sut = new MenuOverlay();

        var root = sut.Root.ShouldBeOfType<OverlayPanel>();

        root.IsVisible.ShouldBeFalse();
        root.Width.ShouldBe(320f);
        root.Height.ShouldBe(220f);
    }
}
