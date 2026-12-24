using Gum.DataTypes;
using Gum.Forms;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;
using Sanet.Vovachka.UI.Tests.Fixtures;

namespace Sanet.Vovachka.UI.Tests;

[Collection(GumUiTestEnvironment.CollectionName)]
public class SideRailEventFeedTests
{
    public SideRailEventFeedTests()
    {
        GumUiTestEnvironment.EnsureInitialized();
    }

    [Fact]
    public void Constructor_CreatesHiddenClippedRootWithRailDimensions()
    {
        var sut = new SideRailEventFeed();

        var root = sut.Root.ShouldBeOfType<Panel>();

        root.IsVisible.ShouldBeFalse();
        root.Width.ShouldBe(UiStyles.SideRailWidth - (UiStyles.SideRailPadding * 2));
        root.Height.ShouldBe(UiStyles.EventFeedHeight);
        root.WidthUnits.ShouldBe(DimensionUnitType.Absolute);
        root.HeightUnits.ShouldBe(DimensionUnitType.Absolute);
        root.Visual.ClipsChildren.ShouldBeTrue();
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
        newestRow.Width.ShouldBe(UiStyles.SideRailWidth - (UiStyles.SideRailPadding * 2));
        newestRow.Height.ShouldBe(UiStyles.EventFeedEntryHeight);
        newestRow.IsNewest.ShouldBeTrue();
        newestRow.Opacity.ShouldBe(0.5f);
        newestRow.Visual.ClipsChildren.ShouldBeTrue();
        var newestLabels = newestRow.Descendants().OfType<Label>().ToList();
        newestLabels.Count.ShouldBe(2);
        newestLabels[0].Text.ShouldBe("Speaker");
        newestLabels[0].IsVisible.ShouldBeTrue();
        newestLabels[0].Y.ShouldBe(UiStyles.EventFeedEntryPadding);
        newestLabels[0].Width.ShouldBe(UiStyles.SideRailWidth - (UiStyles.SideRailPadding * 2) - (UiStyles.EventFeedEntryPadding * 2));
        newestLabels[0].Height.ShouldBe(UiStyles.EventFeedSpeakerHeight);
        newestLabels[1].Text.ShouldBe("newest text");
        newestLabels[1].Y.ShouldBe(UiStyles.EventFeedEntryPadding + UiStyles.EventFeedSpeakerHeight);
        newestLabels[1].Height.ShouldBe(UiStyles.EventFeedTextHeight);
        newestLabels[1].Visual.Wrap.ShouldBeTrue();
        GumUiTestEnvironment.GetAppliedAlpha(newestLabels[0]).ShouldBe(128);
        GumUiTestEnvironment.GetAppliedAlpha(newestLabels[1]).ShouldBe(128);

        var olderRow = rows[1];
        olderRow.Y.ShouldBe(UiStyles.EventFeedEntryHeight + UiStyles.EventFeedEntrySpacing);
        olderRow.IsNewest.ShouldBeFalse();
        olderRow.Opacity.ShouldBe(1f);
        var olderLabels = olderRow.Descendants().OfType<Label>().ToList();
        olderLabels[0].Text.ShouldBe(string.Empty);
        olderLabels[0].IsVisible.ShouldBeFalse();
        olderLabels[1].Text.ShouldBe("older text");
        olderLabels[1].Y.ShouldBe(UiStyles.EventFeedEntryPadding);
        GumUiTestEnvironment.GetAppliedAlpha(olderLabels[0]).ShouldBe(255);
        GumUiTestEnvironment.GetAppliedAlpha(olderLabels[1]).ShouldBe(255);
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
        keptLabels[1].Y.ShouldBe(UiStyles.EventFeedEntryPadding + UiStyles.EventFeedSpeakerHeight);
        rows[1].Y.ShouldBe(UiStyles.EventFeedEntryHeight + UiStyles.EventFeedEntrySpacing);
        rows[1].IsNewest.ShouldBeFalse();
        var addedLabels = rows[1].Descendants().OfType<Label>().ToList();
        addedLabels[0].IsVisible.ShouldBeFalse();
        addedLabels[1].Text.ShouldBe("added text");

        removedRow.IsVisible.ShouldBeFalse();
        var removedLabels = removedRow.Descendants().OfType<Label>().ToList();
        removedLabels.ShouldAllBe(label => label.Text == string.Empty && !label.IsVisible);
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
