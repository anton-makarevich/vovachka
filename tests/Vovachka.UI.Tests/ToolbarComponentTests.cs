using Gum.Forms;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumUiTestEnvironment.CollectionName)]
public class ToolbarComponentTests
{
    public ToolbarComponentTests()
    {
        GumUiTestEnvironment.EnsureInitialized();
    }

    [Fact]
    public void Constructor_ExposesEventFeedInsideToolbarRoot()
    {
        var sut = new ToolbarComponent();

        var feed = sut.EventFeed.ShouldBeOfType<SideRailEventFeed>();

        feed.ShouldBeSameAs(sut.EventFeed);
        sut.Root.Descendants().ShouldContain(element => ReferenceEquals(element, feed.Root));
    }

    [Fact]
    public void Dispose_DisposesEventFeedRows()
    {
        var sut = new ToolbarComponent();
        var feed = sut.EventFeed.ShouldBeOfType<SideRailEventFeed>();
        feed.SetEntries([new MessageVisualState(1, "text", null, true, 0f, 1f, 0.1)]);
        feed.SetVisible(true);

        sut.Dispose();

        feed.Root.IsVisible.ShouldBeFalse();
        feed.Root.Descendants().OfType<EventFeedEntryPanel>().ShouldBeEmpty();
    }
}
