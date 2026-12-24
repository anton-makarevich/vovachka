using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Tests;

public class EventFeedEntryStyleTests
{
    [Fact]
    public void For_Newest_UsesAccentHighlightFromPalette()
    {
        var style = EventFeedEntryStyle.For(true);

        style.ShouldBe(EventFeedEntryStyle.Newest);
        style.Fill.ShouldBe(UiPalette.ButtonActive);
        style.Border.ShouldBe(UiPalette.Accent);
        style.BorderThickness.ShouldBeGreaterThan(0f);
    }

    [Fact]
    public void For_OlderEntry_UsesNormalRailBackground()
    {
        var style = EventFeedEntryStyle.For(false);

        style.ShouldBe(EventFeedEntryStyle.Normal);
        style.Fill.ShouldBe(UiPalette.ButtonBackground);
        style.Border.ShouldBe(UiPalette.PanelBorder);
        style.BorderThickness.ShouldBeGreaterThan(0f);
    }
}
