using Gum.DataTypes;
using Gum.Forms;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumGlobalStateCollection.Name)]
public class SideRailEventFeedTests
{
    [Fact]
    public void Constructor_CreatesHiddenContentSizedStackWithRailWidth()
    {
        var sut = new SideRailEventFeed();

        var root = sut.Root.ShouldBeOfType<StackPanel>();

        root.IsVisible.ShouldBeFalse();
        root.Width.ShouldBe(UiStyles.SideRailContentWidth);
        root.WidthUnits.ShouldBe(DimensionUnitType.Absolute);
        root.HeightUnits.ShouldBe(DimensionUnitType.RelativeToChildren);
        root.Height.ShouldBe(0);
        root.Orientation.ShouldBe(Orientation.Vertical);
        root.Spacing.ShouldBe(UiStyles.EventFeedEntrySpacing);
        root.Visual.ClipsChildren.ShouldBeFalse();
    }

    [Fact]
    public void SetVisible_TogglesRootVisibility()
    {
        var sut = new SideRailEventFeed();

        sut.SetVisible(true);
        sut.Root.IsVisible.ShouldBeTrue();

        sut.SetVisible(false);
        sut.Root.IsVisible.ShouldBeFalse();
    }

    [Fact]
    public void SetEntries_WithNull_ThrowsArgumentNullException()
    {
        var sut = new SideRailEventFeed();

        Should.Throw<ArgumentNullException>(() => sut.SetEntries(null!));
    }

    [Fact]
    public void SetEntries_WithNewEntries_AppliesPositionsStateLabelsAndAlpha()
    {
        var sut = new SideRailEventFeed();
        var entries = new[]
        {
            new MessageVisualState(1, "newest text", "Speaker", true, 12f, 0.5f, 1.2),
            new MessageVisualState(2, "older text", null, false, 0f, 1f, 2.3)
        };

        sut.SetEntries(entries);

        var rows = sut.Root.Descendants().OfType<EventFeedEntryPanel>().ToList();
        rows.Count.ShouldBe(2);

        var newestRow = rows[0];
        newestRow.Y.ShouldBe(12f);
        newestRow.Width.ShouldBe(UiStyles.SideRailContentWidth);
        newestRow.HeightUnits.ShouldBe(DimensionUnitType.RelativeToChildren);
        newestRow.Height.ShouldBe(UiStyles.EventFeedEntryPadding);
        newestRow.IsNewest.ShouldBeTrue();
        newestRow.Opacity.ShouldBe(0.5f);
        newestRow.Visual.ClipsChildren.ShouldBeFalse();
        var newestLabels = newestRow.Descendants().OfType<Label>().ToList();
        newestLabels.Count.ShouldBe(2);
        newestLabels[0].Text.ShouldBe("Speaker");
        newestLabels[0].IsVisible.ShouldBeTrue();
        newestLabels[0].Width.ShouldBe(UiStyles.SideRailContentWidth - (UiStyles.EventFeedEntryPadding * 2));
        newestLabels[0].HeightUnits.ShouldBe(DimensionUnitType.RelativeToChildren);
        newestLabels[1].Text.ShouldBe("newest text");
        newestLabels[1].Width.ShouldBe(UiStyles.SideRailContentWidth - (UiStyles.EventFeedEntryPadding * 2));
        newestLabels[1].HeightUnits.ShouldBe(DimensionUnitType.RelativeToChildren);
        newestLabels[1].Visual.Wrap.ShouldBeTrue();
        HeadlessGumForms.GetAppliedAlpha(newestLabels[0]).ShouldBe(128);
        HeadlessGumForms.GetAppliedAlpha(newestLabels[1]).ShouldBe(128);

        var olderRow = rows[1];
        olderRow.Y.ShouldBe(0f);
        olderRow.IsNewest.ShouldBeFalse();
        olderRow.Opacity.ShouldBe(1f);
        var olderLabels = olderRow.Descendants().OfType<Label>().ToList();
        olderLabels[0].Text.ShouldBe(string.Empty);
        olderLabels[0].IsVisible.ShouldBeFalse();
        olderLabels[1].Text.ShouldBe("older text");
        HeadlessGumForms.GetAppliedAlpha(olderLabels[0]).ShouldBe(255);
        HeadlessGumForms.GetAppliedAlpha(olderLabels[1]).ShouldBe(255);
    }

    [Fact]
    public void SetEntries_WhenEntriesChange_ReusesKeptRowsAndRemovesDisposedRows()
    {
        var sut = new SideRailEventFeed();
        sut.SetEntries([
            new MessageVisualState(1, "removed text", "Speaker", true, 0f, 1f, 0.1),
            new MessageVisualState(2, "kept text", null, false, 0f, 1f, 0.2)
        ]);
        var initialRows = sut.Root.Descendants().OfType<EventFeedEntryPanel>().ToList();
        var removedRow = initialRows[0];
        var keptRow = initialRows[1];

        sut.SetEntries([
            new MessageVisualState(2, "updated text", "New Speaker", true, 4f, 0.75f, 0.3),
            new MessageVisualState(3, "added text", null, false, 0f, 1f, 0.4)
        ]);

        var rows = sut.Root.Descendants().OfType<EventFeedEntryPanel>().ToList();
        rows.Count.ShouldBe(2);
        rows.ShouldNotContain(row => ReferenceEquals(row, removedRow));
        rows[0].ShouldBeSameAs(keptRow);
        rows[0].Y.ShouldBe(4f);
        rows[0].IsNewest.ShouldBeTrue();
        rows[0].Opacity.ShouldBe(0.75f);
        var keptLabels = keptRow.Descendants().OfType<Label>().ToList();
        keptLabels[0].Text.ShouldBe("New Speaker");
        keptLabels[0].IsVisible.ShouldBeTrue();
        keptLabels[1].Text.ShouldBe("updated text");
        keptLabels[1].HeightUnits.ShouldBe(DimensionUnitType.RelativeToChildren);
        rows[1].Y.ShouldBe(0f);
        rows[1].IsNewest.ShouldBeFalse();
        var addedLabels = rows[1].Descendants().OfType<Label>().ToList();
        addedLabels[0].IsVisible.ShouldBeFalse();
        addedLabels[1].Text.ShouldBe("added text");

        removedRow.IsVisible.ShouldBeFalse();
        var removedLabels = removedRow.Descendants().OfType<Label>().ToList();
        removedLabels.ShouldAllBe(label => label.Text == string.Empty && !label.IsVisible);
    }

    [Fact]
    public void SetEntries_WhenNewEntryPrecedesExistingRows_InsertsItsRowAtTheStart()
    {
        var sut = new SideRailEventFeed();
        sut.SetEntries([new MessageVisualState(1, "older text", null, false, 0f, 1f, 0.1)]);
        var olderRow = sut.Root.Descendants().OfType<EventFeedEntryPanel>().Single();

        sut.SetEntries([
            new MessageVisualState(2, "newest text", null, true, 0f, 1f, 0.2),
            new MessageVisualState(1, "older text", null, false, 0f, 1f, 0.1)
        ]);

        var rows = sut.Root.Descendants().OfType<EventFeedEntryPanel>().ToList();
        rows.Count.ShouldBe(2);
        rows[0].ShouldNotBeSameAs(olderRow);
        rows[0].IsNewest.ShouldBeTrue();
        rows[0].Descendants().OfType<Label>().Last().Text.ShouldBe("newest text");
        rows[1].ShouldBeSameAs(olderRow);
        rows[1].IsNewest.ShouldBeFalse();
    }

    [Fact]
    public void UpdateEntry_WithKnownId_UpdatesExistingRowInPlace()
    {
        var sut = new SideRailEventFeed();
        sut.SetEntries([new MessageVisualState(1, "old text", null, true, 0f, 1f, 0.1)]);
        var row = sut.Root.Descendants().OfType<EventFeedEntryPanel>().Single();
        var background = row.Visual.Children[0];

        sut.UpdateEntry(new MessageVisualState(1, "new text", "Speaker", false, 6f, 0.5f, 0.2));

        sut.Root.Descendants().OfType<EventFeedEntryPanel>().ShouldHaveSingleItem().ShouldBeSameAs(row);
        row.Y.ShouldBe(6f);
        row.IsNewest.ShouldBeFalse();
        row.Opacity.ShouldBe(0.5f);
        row.Visual.Children[0].ShouldBeSameAs(background);
        var labels = row.Descendants().OfType<Label>().ToList();
        labels[0].Text.ShouldBe("Speaker");
        labels[0].IsVisible.ShouldBeTrue();
        labels[1].Text.ShouldBe("new text");
    }

    [Fact]
    public void UpdateEntry_WithUnknownId_DoesNotAddOrChangeRows()
    {
        var sut = new SideRailEventFeed();
        sut.SetEntries([new MessageVisualState(1, "text", null, true, 0f, 1f, 0.1)]);

        sut.UpdateEntry(new MessageVisualState(2, "unknown", null, false, 0f, 0f, 0.2));

        var row = sut.Root.Descendants().OfType<EventFeedEntryPanel>().ShouldHaveSingleItem();
        row.IsNewest.ShouldBeTrue();
        row.Descendants().OfType<Label>().Last().Text.ShouldBe("text");
    }

    [Fact]
    public void Dispose_WithRows_ClearsRowsDisposesThemAndHidesRoot()
    {
        var sut = new SideRailEventFeed();
        sut.SetEntries([new MessageVisualState(1, "text", null, true, 0f, 1f, 0.1)]);
        var row = sut.Root.Descendants().OfType<EventFeedEntryPanel>().Single();
        sut.SetVisible(true);

        sut.Dispose();

        sut.Root.IsVisible.ShouldBeFalse();
        sut.Root.Descendants().OfType<EventFeedEntryPanel>().ShouldBeEmpty();
        row.IsVisible.ShouldBeFalse();
    }
}
