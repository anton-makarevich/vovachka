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
    public void SetQuickItem_WhenAvailable_ShowsIconAboveLabelTooltipAndRaisesClicks()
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
            false,
            "Coin"));
        var button = FindTile(sut, "Coin");
        var icon = HeadlessGumForms.Descendants(button).OfType<Image>().ShouldHaveSingleItem();
        var label = HeadlessGumForms.Descendants(button).OfType<Label>().ShouldHaveSingleItem();

        button.Text.ShouldBe("Coin");
        label.Text.ShouldBe("Coin");
        button.IsEnabled.ShouldBeTrue();
        button.IsChecked.ShouldBe(false);
        button.ToolTip.ShouldBe("Coin");
        button.IconKey.ShouldBe("icon.test.coin");
        icon.Width.ShouldBe(UiStyles.TileIconSize);
        icon.Visual.HasEvents.ShouldBeFalse();
        label.Visual.HasEvents.ShouldBeFalse();
        label.Y.ShouldBeGreaterThanOrEqualTo(icon.Y + icon.Height);

        button.PerformClick(null);

        clickCount.ShouldBe(1);
        button.IsChecked.ShouldBe(false);
    }

    [Fact]
    public void SetQuickItem_WhenSelected_ChecksTile()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        sut.SetQuickItem(new QuickItemVisualState(
            "item.test.coin",
            "Coin",
            "icon.test.coin",
            true,
            true,
            "Coin"));

        FindTile(sut, "Coin").IsChecked.ShouldBe(true);
    }

    [Fact]
    public void SetQuickItem_WhenUnavailable_ShowsEmptyDisabledSlotAndIgnoresClicks()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        var clickCount = 0;
        sut.QuickItemClicked += () => clickCount++;
        sut.SetQuickItem(new QuickItemVisualState(null, string.Empty, null, false, false, string.Empty));
        var button = FindTileByToolTip(sut, "Quick Item");
        var icon = HeadlessGumForms.Descendants(button).OfType<Image>().ShouldHaveSingleItem();
        var label = HeadlessGumForms.Descendants(button).OfType<Label>().ShouldHaveSingleItem();

        button.Text.ShouldBe(string.Empty);
        label.Text.ShouldBe(string.Empty);
        button.IsEnabled.ShouldBeFalse();
        button.ToolTip.ShouldBe("Quick Item");
        button.IconKey.ShouldBeNull();
        label.Y.ShouldBe((UiStyles.SideRailTileHeight - UiStyles.TileLabelHeight) / 2);
        icon.Visual.HasEvents.ShouldBeFalse();

        button.PerformClick(null);

        clickCount.ShouldBe(0);
    }

    [Fact]
    public void SetQuickItem_WhenIconBecomesUnavailable_HidesIconAndKeepsLabel()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        sut.SetQuickItem(new QuickItemVisualState(
            "item.test.coin",
            "Coin",
            "icon.test.coin",
            true,
            false,
            "Coin"));
        FindTile(sut, "Coin").IconKey.ShouldBe("icon.test.coin");

        sut.SetQuickItem(new QuickItemVisualState(
            "item.test.coin",
            "Coin",
            null,
            true,
            false,
            "Coin"));

        var button = FindTile(sut, "Coin");
        FindTileChildren(sut, "Coin", out _, out var label);
        button.IconKey.ShouldBeNull();
        label.Text.ShouldBe("Coin");
        label.Y.ShouldBe((UiStyles.SideRailTileHeight - UiStyles.TileLabelHeight) / 2);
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

        var inventoryButton = FindTile(sut, "Inventory");
        var icon = HeadlessGumForms.Descendants(inventoryButton).OfType<Image>().ShouldHaveSingleItem();
        var label = HeadlessGumForms.Descendants(inventoryButton).OfType<Label>().ShouldHaveSingleItem();
        inventoryButton.Width.ShouldBe(UiStyles.SideRailWideTileWidth);
        inventoryButton.IconKey.ShouldBe("item.bag.icon");
        icon.Visual.HasEvents.ShouldBeFalse();
        label.Text.ShouldBe("Inventory");
        label.Visual.HasEvents.ShouldBeFalse();
        inventoryButton.PerformClick(null);
        clickCount.ShouldBe(1);

        sut.SetInventoryAvailable(false, "item.bag.icon");

        HeadlessGumForms.Descendants(sut.Root).OfType<ToggleButton>()
            .ShouldNotContain(button => button.Text == "Inventory");
    }

    [Fact]
    public void SetVerbs_LaysOutVerbsAndQuickItemInPrimaryTwoColumnGrid()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        sut.SetQuickItem(new QuickItemVisualState(null, string.Empty, null, false, false, string.Empty));
        sut.SetVerbs([
            new VerbVisualState("walk", "Walk", true, "verb.walk.cursor"),
            new VerbVisualState("use", "Use", false, "verb.use.cursor"),
            new VerbVisualState("look", "Look", false, "verb.look.cursor")
        ]);

        var tiles = HeadlessGumForms.Descendants(sut.Root).OfType<IconTileButton>().ToArray();
        var verbs = tiles.Where(tile => tile.Text is "Walk" or "Use" or "Look").ToArray();
        verbs.ShouldBe([
            tiles.Single(tile => tile.Text == "Walk"),
            tiles.Single(tile => tile.Text == "Use"),
            tiles.Single(tile => tile.Text == "Look")
        ]);
        verbs.ShouldAllBe(tile => tile.Width == UiStyles.SideRailTileWidth);
        verbs.ShouldAllBe(tile => tile.Height == UiStyles.SideRailTileHeight);
        var walkTile = tiles.Single(tile => tile.Text == "Walk");
        var useTile = tiles.Single(tile => tile.Text == "Use");
        var lookTile = tiles.Single(tile => tile.Text == "Look");
        var quickItemTile = FindTileByToolTip(sut, "Quick Item");
        walkTile.IsChecked.ShouldBe(true);
        walkTile.ParentFrameworkElement.ShouldBeSameAs(useTile.ParentFrameworkElement);
        lookTile.ParentFrameworkElement.ShouldBeSameAs(quickItemTile.ParentFrameworkElement);
        lookTile.ParentFrameworkElement.ShouldNotBeSameAs(walkTile.ParentFrameworkElement);
        lookTile.ParentFrameworkElement!.Height.ShouldBe(UiStyles.SideRailTileHeight);
    }

    [Fact]
    public void SetActionIcons_ShowsMenuAndSaveIcons()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));

        sut.SetActionIcons("ui.menu.icon", "ui.save.icon");

        FindTile(sut, "Menu").IconKey.ShouldBe("ui.menu.icon");
        FindTile(sut, "Save").IconKey.ShouldBe("ui.save.icon");
    }

    [Fact]
    public void SetScore_DisplaysScoreBetweenInventoryAndActionButtons()
    {
        using var sut = new ToolbarComponent();
        sut.SetLabels(new ToolbarLabels("Inventory", "Menu", "Save", "Quick Item"));
        sut.SetActionIcons("ui.menu.icon", "ui.save.icon");
        sut.SetInventoryAvailable(true, "item.bag.icon");

        sut.SetScore("Score: 7");

        var inventoryButton = FindTile(sut, "Inventory");
        var scoreLabel = HeadlessGumForms.FindLabel(sut.Root, "Score: 7");
        var menuButton = FindTile(sut, "Menu");
        var saveButton = FindTile(sut, "Save");
        var elements = HeadlessGumForms.Descendants(sut.Root).ToList();
        elements.IndexOf(inventoryButton).ShouldBeLessThan(elements.IndexOf(scoreLabel));
        elements.IndexOf(scoreLabel).ShouldBeLessThan(elements.IndexOf(menuButton));
        elements.IndexOf(menuButton).ShouldBeLessThan(elements.IndexOf(saveButton));
        scoreLabel.Width.ShouldBe(UiStyles.SideRailContentWidth);
        scoreLabel.Height.ShouldBe(UiStyles.ScoreHeight);

        sut.SetInventoryAvailable(false, "item.bag.icon");

        elements = HeadlessGumForms.Descendants(sut.Root).ToList();
        elements.ShouldNotContain(inventoryButton);
        elements.ShouldContain(scoreLabel);
        elements.IndexOf(scoreLabel).ShouldBeLessThan(elements.IndexOf(menuButton));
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
        const int verbRows = 2;
        var verbsHeight =
            (verbRows * UiStyles.SideRailTileHeight) +
            ((verbRows - 1) * UiStyles.Spacing);
        var rowsHeight =
            verbsHeight +
            UiStyles.SideRailTileHeight +
            UiStyles.ScoreHeight +
            UiStyles.SideRailTileHeight +
            (4 * UiStyles.SideRailSpacing) +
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

    private static IconTileButton FindTile(ToolbarComponent toolbar, string text) =>
        HeadlessGumForms.Descendants(toolbar.Root).OfType<IconTileButton>()
            .Single(tile => tile.Text == text);

    private static IconTileButton FindTileByToolTip(ToolbarComponent toolbar, string toolTip) =>
        HeadlessGumForms.Descendants(toolbar.Root).OfType<IconTileButton>()
            .Single(tile => Equals(tile.ToolTip, toolTip));

    private static void FindTileChildren(
        ToolbarComponent toolbar,
        string text,
        out Image icon,
        out Label label)
    {
        var tile = FindTile(toolbar, text);
        var children = HeadlessGumForms.Descendants(tile);
        icon = children.OfType<Image>().ShouldHaveSingleItem();
        label = children.OfType<Label>().ShouldHaveSingleItem();
    }
}
