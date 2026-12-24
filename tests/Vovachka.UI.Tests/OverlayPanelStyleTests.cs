using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class OverlayPanelStyleTests
{
    [Fact]
    public void Default_UsesOpaquePanelBackgroundFromPalette()
    {
        var style = OverlayPanelStyle.Default;

        style.Fill.ShouldBe(UiPalette.PanelBackground);
        style.Fill.ShouldBe(new UiColor(30, 26, 22, 255));
    }

    [Fact]
    public void Default_UsesPanelBorderFromPaletteWithVisibleThickness()
    {
        var style = OverlayPanelStyle.Default;

        style.Border.ShouldBe(UiPalette.PanelBorder);
        style.Border.ShouldBe(new UiColor(120, 104, 78, 255));
        style.BorderThickness.ShouldBe(1f);
    }
}
