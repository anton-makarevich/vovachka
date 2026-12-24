using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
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
    public void SetLabels_UpdatesTitleCloseAndClearToolLabels()
    {
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool"));

        var labels = HeadlessGumForms.Descendants(_sut.Root).OfType<Label>().ToArray();
        labels[0].Text.ShouldBe("Inventory");
        HeadlessGumForms.FindButton(_sut.Root, "Close").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Clear tool").ShouldNotBeNull();
    }

    [Fact]
    public void CloseAndClearToolButtons_WhenClicked_RaiseExpectedEvents()
    {
        var closeCount = 0;
        var clearToolCount = 0;
        _sut.CloseClicked += () => closeCount++;
        _sut.ClearToolClicked += () => clearToolCount++;
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool"));

        HeadlessGumForms.FindButton(_sut.Root, "Close").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Clear tool").PerformClick(null);

        closeCount.ShouldBe(1);
        clearToolCount.ShouldBe(1);
    }

    [Fact]
    public void SetItems_WhenInteractOrSelectClicked_RaisesEventsWithItemId()
    {
        var interactedId = string.Empty;
        var clickedId = string.Empty;
        _sut.ItemInteracted += id => interactedId = id;
        _sut.ItemClicked += id => clickedId = id;
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool"));
        _sut.SetItems([
            new InventoryItemVisualState("letter", "Letter", "A sealed letter", "letter-icon", 1, true, false)
        ]);

        HeadlessGumForms.FindButton(_sut.Root, "Letter").PerformClick(null);
        var selectTool = HeadlessGumForms.FindToggleButton(_sut.Root, "Select tool");
        selectTool.PerformClick(null);

        interactedId.ShouldBe("letter");
        clickedId.ShouldBe("letter");
        selectTool.IsChecked.ShouldBe(true);
    }

    [Fact]
    public void SetItems_WithEmptyList_RemovesPreviousItemRows()
    {
        _sut.SetLabels(new InventoryLabels("Inventory", "Close", "Clear tool", "Select tool"));
        _sut.SetItems([
            new InventoryItemVisualState("letter", "Letter", "A sealed letter", "letter-icon", 1, false, false)
        ]);
        _sut.SetItems([]);

        HeadlessGumForms.Descendants(_sut.Root).OfType<Button>()
            .ShouldNotContain(button => button.Text == "Letter");
    }
}
