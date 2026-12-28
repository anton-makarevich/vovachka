using Gum.Forms;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class ToolbarComponentTests
{
    [Fact]
    public void Constructor_ExposesEventFeedInsideToolbarRoot()
    {
        var sut = new ToolbarComponent();

        var feed = sut.EventFeed.ShouldBeOfType<SideRailEventFeed>();

        feed.ShouldBeSameAs(sut.EventFeed);
        sut.Root.Descendants().ShouldContain(element => ReferenceEquals(element, feed.Root));
    }

    [Fact]
    public void SetQuickItem_WhenAvailable_ShowsIconNameTooltipAndRaisesClicks()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        var clickCount = 0;
        sut.QuickItemClicked += () => clickCount++;
        sut.SetQuickItem(new QuickItemVisualState(
            "item.test.coin",
            "Coin",
            "icon.test.coin",
            true,
            "Coin"));
        var elements = HeadlessGumForms.Descendants(sut.Root);
        var button = elements.OfType<Button>().ShouldHaveSingleItem();
        var icon = elements.OfType<Image>().ShouldHaveSingleItem();

        button.Text.ShouldBe("Coin");
        button.IsEnabled.ShouldBeTrue();
        button.ToolTip.ShouldBe("Coin");
        icon.Visual.HasEvents.ShouldBeFalse();

        button.PerformClick();

        clickCount.ShouldBe(1);
    }

    [Fact]
    public void SetQuickItem_WhenUnavailable_ShowsEmptyDisabledSlotAndIgnoresClicks()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        var clickCount = 0;
        sut.QuickItemClicked += () => clickCount++;
        sut.SetQuickItem(new QuickItemVisualState(null, string.Empty, null, false, string.Empty));
        var elements = HeadlessGumForms.Descendants(sut.Root);
        var button = elements.OfType<Button>().ShouldHaveSingleItem();

        button.Text.ShouldBe(string.Empty);
        button.IsEnabled.ShouldBeFalse();
        button.ToolTip.ShouldBe("Quick Item");
        elements.OfType<Image>().ShouldBeEmpty();

        button.PerformClick();

        clickCount.ShouldBe(0);
    }

    [Fact]
    public void SetQuickItem_WhenIconBecomesUnavailable_RemovesIconFromQuickItemEntry()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        sut.SetQuickItem(new QuickItemVisualState(
            "item.test.coin",
            "Coin",
            "icon.test.coin",
            true,
            "Coin"));
        HeadlessGumForms.Descendants(sut.Root).OfType<Image>().ShouldHaveSingleItem();

        sut.SetQuickItem(new QuickItemVisualState(
            "item.test.coin",
            "Coin",
            null,
            true,
            "Coin"));

        var elements = HeadlessGumForms.Descendants(sut.Root);
        elements.OfType<Image>().ShouldBeEmpty();
        var button = elements.OfType<Button>().ShouldHaveSingleItem();
        button.Text.ShouldBe("Coin");
        button.IsEnabled.ShouldBeTrue();
    }

    [Fact]
    public void SetInventoryAvailable_TogglesIconTextActionVisibility()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        var clickCount = 0;
        sut.InventoryClicked += () => clickCount++;
        HeadlessGumForms.Descendants(sut.Root).OfType<ToggleButton>()
            .ShouldNotContain(button => button.Text == "Inventory");

        sut.SetInventoryAvailable(true, "item.bag.icon");

        var inventoryButton = HeadlessGumForms.FindToggleButton(sut.Root, "Inventory");
        var icon = HeadlessGumForms.Descendants(sut.Root).OfType<Image>().ShouldHaveSingleItem();
        icon.Visual.HasEvents.ShouldBeFalse();
        inventoryButton.PerformClick(null);
        clickCount.ShouldBe(1);

        sut.SetInventoryAvailable(false, "item.bag.icon");

        HeadlessGumForms.Descendants(sut.Root).OfType<ToggleButton>()
            .ShouldNotContain(button => button.Text == "Inventory");
        HeadlessGumForms.Descendants(sut.Root).OfType<Image>().ShouldBeEmpty();
    }

    [Theory]
    [InlineData(1280, 800)]
    [InlineData(1600, 900)]
    [InlineData(1024, 768)]
    public void Layout_ToolbarRowsFitWithinSideRailPadding(double surfaceWidth, double surfaceHeight)
    {
        using var sut = new ToolbarComponent();
        var layout = ShellLayoutProjection.Calculate(
            surfaceWidth,
            surfaceHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        var rowsHeight =
            (7 * UiStyles.ControlHeight) +
            (4 * UiStyles.Spacing) +
            (3 * UiStyles.SideRailSpacing) +
            UiStyles.EventFeedHeight;
        var availableHeight = UiStyles.DesignHeight - (UiStyles.SideRailPadding * 2);

        sut.Root.Width.ShouldBe(UiStyles.SideRailWidth);
        sut.Root.Height.ShouldBe(UiStyles.DesignHeight);
        rowsHeight.ShouldBeLessThanOrEqualTo(availableHeight);
        var contentTop = layout.SideRail.Y + (UiStyles.SideRailPadding * layout.ShellScale);
        var contentBottom = contentTop + (rowsHeight * layout.ShellScale);
        var paddedBottom = layout.SideRail.Y + layout.SideRail.Height - (UiStyles.SideRailPadding * layout.ShellScale);
        contentBottom.ShouldBeLessThanOrEqualTo(paddedBottom + 0.0001);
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
