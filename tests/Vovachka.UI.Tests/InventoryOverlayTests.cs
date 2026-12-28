using Gum.Forms.Controls;
using Sanet.Vovachka.Presentation;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class InventoryOverlayTests
{
    private readonly InventoryOverlay _sut = new();

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelRoot()
    {
        _sut.Root.ShouldBeOfType<OverlayPanel>();
        _sut.Root.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetLabels_UpdatesTitleCloseActionAndToolLabels()
    {
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool", "Look"));

        var labels = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>().ToArray();
        labels[0].Text.ShouldBe("Inventory");
        var closeButton = HeadlessGumForms.FindButton(_sut.Root, UiStyles.CloseSymbol);
        closeButton.ToolTip.ShouldBe("Close");
        closeButton.Width.ShouldBe(UiStyles.ControlHeight);
        closeButton.Height.ShouldBe(UiStyles.ControlHeight);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Clear tool").ShouldBeOfType<IconTileButton>();
        HeadlessGumForms.FindToggleButton(_sut.Root, "Select tool").ShouldBeOfType<IconTileButton>();
        HeadlessGumForms.FindToggleButton(_sut.Root, "Look").ShouldBeOfType<IconTileButton>();
    }

    [Fact]
    public void SetModeIcons_ShowsUseAndLookIconsOnActionTiles()
    {
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool", "Look"));

        _sut.SetModeIcons("verb.use.cursor", "verb.look.cursor");

        var selectTile = HeadlessGumForms.FindToggleButton(_sut.Root, "Select tool")
            .ShouldBeOfType<IconTileButton>();
        var lookTile = HeadlessGumForms.FindToggleButton(_sut.Root, "Look")
            .ShouldBeOfType<IconTileButton>();
        selectTile.IconKey.ShouldBe("verb.use.cursor");
        lookTile.IconKey.ShouldBe("verb.look.cursor");
        selectTile.Width.ShouldBe(UiStyles.InventoryTileWidth);
        lookTile.Height.ShouldBe(UiStyles.InventoryActionTileHeight);
    }

    [Fact]
    public void CloseClearAndModeButtons_WhenClicked_RaiseExpectedEvents()
    {
        var closeCount = 0;
        var clearToolCount = 0;
        var selectModeCount = 0;
        var lookModeCount = 0;
        _sut.CloseClicked += () => closeCount++;
        _sut.ClearToolClicked += () => clearToolCount++;
        _sut.SelectModeClicked += () => selectModeCount++;
        _sut.LookModeClicked += () => lookModeCount++;
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool", "Look"));

        HeadlessGumForms.FindButton(_sut.Root, UiStyles.CloseSymbol).PerformClick(null);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Clear tool").PerformClick(null);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Select tool").PerformClick(null);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Look").PerformClick(null);

        closeCount.ShouldBe(1);
        clearToolCount.ShouldBe(1);
        selectModeCount.ShouldBe(1);
        lookModeCount.ShouldBe(1);
    }

    [Fact]
    public void SetMode_UpdatesModeButtonCheckedState()
    {
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool", "Look"));

        _sut.SetMode(InventoryActionMode.Look);

        HeadlessGumForms.FindToggleButton(_sut.Root, "Look").IsChecked.ShouldBe(true);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Select tool").IsChecked.ShouldBe(false);
        _sut.SetMode(InventoryActionMode.Select);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Look").IsChecked.ShouldBe(false);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Select tool").IsChecked.ShouldBe(true);
    }

    [Fact]
    public void SetItems_WhenItemClicked_RaisesEventWithItemIdAndShowsActiveState()
    {
        var clickedId = string.Empty;
        _sut.ItemClicked += id => clickedId = id;
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool", "Look"));
        _sut.SetItems([
            new InventoryItemVisualState("letter", "Letter", "letter-icon", 1, true),
            new InventoryItemVisualState("key", "Key", "key-icon", 2, false)
        ]);

        var letterButton = HeadlessGumForms.FindToggleButton(_sut.Root, "Letter");
        letterButton.ShouldBeOfType<IconTileButton>();
        letterButton.IsChecked.ShouldBe(true);
        HeadlessGumForms.FindToggleButton(_sut.Root, "Key").IsChecked.ShouldBe(false);
        var letterChildren = HeadlessGumForms.Descendants(letterButton);
        var letterIcon = letterChildren.OfType<Image>().ShouldHaveSingleItem();
        var letterLabel = letterChildren.OfType<Label>().ShouldHaveSingleItem();
        letterIcon.Visual.HasEvents.ShouldBeFalse();
        letterLabel.Visual.HasEvents.ShouldBeFalse();
        letterLabel.Text.ShouldBe("Letter");
        letterLabel.Y.ShouldBeGreaterThanOrEqualTo(letterIcon.Y + letterIcon.Height);
        letterButton.PerformClick(null);

        clickedId.ShouldBe("letter");
        HeadlessGumForms.Descendants(HeadlessGumForms.FindToggleButton(_sut.Root, "Key"))
            .OfType<Image>().ShouldHaveSingleItem();
    }

    [Fact]
    public void SetItems_WithEmptyList_RemovesPreviousItemRows()
    {
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool", "Look"));
        _sut.SetItems([
            new InventoryItemVisualState("letter", "Letter", "letter-icon", 1, false)
        ]);
        _sut.SetItems([]);

        HeadlessGumForms.Descendants(_sut.Root).OfType<ToggleButton>()
            .ShouldNotContain(button => button.Text == "Letter");
    }

    [Fact]
    public void SetItems_WithMoreThanThreeRows_UsesScrollableGridAboveInfoArea()
    {
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool", "Look"));
        _sut.SetInfo("First item", "Description");
        var items = Enumerable.Range(0, 22)
            .Select(index => new InventoryItemVisualState(
                $"item{index}",
                $"Item {index}",
                $"icon{index}",
                1,
                false))
            .ToArray();

        _sut.SetItems(items);

        var viewport = HeadlessGumForms.Descendants(_sut.Root).OfType<ScrollViewer>()
            .ShouldHaveSingleItem();
        var infoLabel = HeadlessGumForms.FindLabel(_sut.Root, "First item");
        var descriptionLabel = HeadlessGumForms.FindLabel(_sut.Root, "Description");
        infoLabel.Y.ShouldBeGreaterThanOrEqualTo(viewport.Y + viewport.Height);
        viewport.Height.ShouldBeGreaterThan(descriptionLabel.Height);
        HeadlessGumForms.Descendants(_sut.Root).OfType<ToggleButton>()
            .Count(button => button.Text?.StartsWith("Item ", StringComparison.Ordinal) == true)
            .ShouldBe(22);
    }

    [Fact]
    public void SetInfo_UpdatesDedicatedInfoAreaLabels()
    {
        _sut.SetInfo("Letter", "A sealed letter");

        HeadlessGumForms.FindLabel(_sut.Root, "Letter").IsVisible.ShouldBeTrue();
        HeadlessGumForms.FindLabel(_sut.Root, "A sealed letter").IsVisible.ShouldBeTrue();
    }
}
