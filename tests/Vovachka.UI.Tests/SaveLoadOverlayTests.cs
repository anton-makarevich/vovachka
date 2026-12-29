using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

public class SaveLoadOverlayTests
{
    private readonly SaveLoadOverlay _sut = new();

    [Fact]
    public void Constructor_CreatesHiddenOverlayPanelRootWithConfirmationPanel()
    {
        _sut.Root.ShouldBeOfType<OverlayPanel>();
        _sut.Root.IsVisible.ShouldBeFalse();
        var confirmationPanels = HeadlessGumForms.Descendants(_sut.Root).OfType<OverlayPanel>().ToArray();
        confirmationPanels.ShouldHaveSingleItem().IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetLabels_UpdatesTitleRefreshCloseNewSlotAndConfirmationTexts()
    {
        _sut.SetLabels(new SaveLoadLabels(
            "Save / Load", "Save", "Load", "Delete", "Refresh", "Confirm", "Cancel", "Close"));

        HeadlessGumForms.FindLabel(_sut.Root, "Save / Load").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Refresh").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "+ Save").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Confirm").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Cancel").ShouldNotBeNull();
        HeadlessGumForms.FindButton(_sut.Root, "Close").ShouldNotBeNull();
    }

    [Fact]
    public void SetDeleteConfirmation_WhenOpen_ShowsMessageAndRaisesConfirmationEvents()
    {
        var confirmCount = 0;
        var cancelCount = 0;
        _sut.ConfirmDeleteClicked += () => confirmCount++;
        _sut.CancelDeleteClicked += () => cancelCount++;
        _sut.SetLabels(new SaveLoadLabels(
            "Save / Load", "Save", "Load", "Delete", "Refresh", "Confirm", "Cancel", "Close"));
        _sut.SetDeleteConfirmation(true, "Delete this slot?");

        var panel = HeadlessGumForms.Descendants(_sut.Root).OfType<OverlayPanel>().ShouldHaveSingleItem();
        panel.IsVisible.ShouldBeTrue();
        HeadlessGumForms.FindLabel(panel, "Delete this slot?").ShouldNotBeNull();

        HeadlessGumForms.FindButton(panel, "Confirm").PerformClick(null);
        HeadlessGumForms.FindButton(panel, "Cancel").PerformClick(null);

        confirmCount.ShouldBe(1);
        cancelCount.ShouldBe(1);
    }

    [Fact]
    public void SetSlots_WhenSlotActionsClicked_RaisesEventsWithSlotId()
    {
        var savedId = string.Empty;
        var loadedId = string.Empty;
        var deletedId = string.Empty;
        _sut.SaveClicked += id => savedId = id;
        _sut.LoadClicked += id => loadedId = id;
        _sut.DeleteClicked += id => deletedId = id;
        _sut.SetLabels(new SaveLoadLabels(
            "Save / Load", "Save", "Load", "Delete", "Refresh", "Confirm", "Cancel", "Close"));
        _sut.SetSlots([
            new SaveSlotVisualState("slot-1", "Hall", "Act 1", "Home Hall", "2026-02-03 04:05")
        ]);

        HeadlessGumForms.FindButton(_sut.Root, "Save").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Load").PerformClick(null);
        HeadlessGumForms.FindButton(_sut.Root, "Delete").PerformClick(null);

        savedId.ShouldBe("slot-1");
        loadedId.ShouldBe("slot-1");
        deletedId.ShouldBe("slot-1");
    }

    [Fact]
    public void SetLoadOnly_WhenTrue_HidesSaveActionsAndKeepsLoadAndDelete()
    {
        _sut.SetLabels(new SaveLoadLabels(
            "Save / Load", "Save", "Load", "Delete", "Refresh", "Confirm", "Cancel", "Close"));
        _sut.SetSlots([
            new SaveSlotVisualState("slot-1", "Hall", "Act 1", "Home Hall", "2026-02-03 04:05")
        ]);

        _sut.SetLoadOnly(true);

        HeadlessGumForms.FindButton(_sut.Root, "+ Save").IsVisible.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "Save").IsVisible.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "Load").IsVisible.ShouldBeTrue();
        HeadlessGumForms.FindButton(_sut.Root, "Delete").IsVisible.ShouldBeTrue();
    }

    [Fact]
    public void SetBusy_WhenTrue_DisablesTopLevelAndSlotActionButtons()
    {
        _sut.SetLabels(new SaveLoadLabels(
            "Save / Load", "Save", "Load", "Delete", "Refresh", "Confirm", "Cancel", "Close"));
        _sut.SetSlots([
            new SaveSlotVisualState("slot-1", "Hall", "Act 1", "Home Hall", "2026-02-03 04:05")
        ]);

        _sut.SetBusy(true);

        HeadlessGumForms.FindButton(_sut.Root, "Refresh").IsEnabled.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "+ Save").IsEnabled.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "Save").IsEnabled.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "Load").IsEnabled.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "Delete").IsEnabled.ShouldBeFalse();
    }

    [Fact]
    public void SetSlots_WhileBusy_DisablesNewSlotActionButtons()
    {
        _sut.SetBusy(true);
        _sut.SetLabels(new SaveLoadLabels(
            "Save / Load", "Save", "Load", "Delete", "Refresh", "Confirm", "Cancel", "Close"));
        _sut.SetSlots([
            new SaveSlotVisualState("slot-1", "Hall", "Act 1", "Home Hall", "2026-02-03 04:05")
        ]);

        HeadlessGumForms.FindButton(_sut.Root, "Save").IsEnabled.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "Load").IsEnabled.ShouldBeFalse();
        HeadlessGumForms.FindButton(_sut.Root, "Delete").IsEnabled.ShouldBeFalse();
    }

    [Fact]
    public void SetEmptyStateStatusAndError_UpdatesVisibilityAndTexts()
    {
        _sut.SetEmptyState(true, "No saves yet");
        _sut.SetStatus("Saved");
        _sut.SetError("Disk full");
        var errorLabel = HeadlessGumForms.FindLabel(_sut.Root, "Disk full");

        HeadlessGumForms.FindLabel(_sut.Root, "No saves yet").IsVisible.ShouldBeTrue();
        HeadlessGumForms.FindLabel(_sut.Root, "Saved").IsVisible.ShouldBeTrue();
        errorLabel.IsVisible.ShouldBeTrue();

        _sut.SetError(null);

        errorLabel.Text.ShouldBe(string.Empty);
        errorLabel.IsVisible.ShouldBeFalse();
    }
}
