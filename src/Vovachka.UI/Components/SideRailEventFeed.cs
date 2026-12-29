using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Inline side-rail event feed that renders transient message entries without scrolling or controls.</summary>
public sealed class SideRailEventFeed : IMessageLogVisual, IDisposable
{
    private readonly StackPanel _root;
    private readonly Dictionary<long, EntryRow> _rows = [];

    /// <summary>Creates the inline side-rail event feed controls.</summary>
    public SideRailEventFeed()
    {
        _root = new StackPanel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.RelativeToChildren,
            Height = 0,
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.EventFeedEntrySpacing,
            IsVisible = false
        };
    }

    /// <summary>Root Gum element for composition inside the side-rail toolbar.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetEntries(IReadOnlyList<MessageVisualState> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var activeIds = new HashSet<long>();
        foreach (var entry in entries)
        {
            activeIds.Add(entry.Id);
        }

        var removedIds = new List<long>();
        foreach (var id in _rows.Keys)
        {
            if (!activeIds.Contains(id))
            {
                removedIds.Add(id);
            }
        }

        foreach (var id in removedIds)
        {
            var row = _rows[id];
            _root.RemoveChild(row.Root);
            row.Dispose();
            _rows.Remove(id);
        }

        var orderedRows = new List<EntryRow>(entries.Count);
        foreach (var entry in entries)
        {
            if (!_rows.TryGetValue(entry.Id, out var row))
            {
                row = new EntryRow();
                _rows.Add(entry.Id, row);
                _root.AddChild(row.Root);
            }

            orderedRows.Add(row);
            row.Apply(entry);
        }

        for (var index = 0; index < orderedRows.Count; index++)
        {
            var visual = orderedRows[index].Root.Visual;
            var currentIndex = _root.Visual.Children.IndexOf(visual);
            if (currentIndex == index)
            {
                continue;
            }

            _root.Visual.Children.RemoveAt(currentIndex);
            _root.Visual.Children.Insert(index, visual);
        }
    }

    /// <inheritdoc />
    public void UpdateEntry(MessageVisualState entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (_rows.TryGetValue(entry.Id, out var row))
        {
            row.Apply(entry);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        foreach (var row in _rows.Values)
        {
            _root.RemoveChild(row.Root);
            row.Dispose();
        }

        _rows.Clear();
        _root.IsVisible = false;
        GC.SuppressFinalize(this);
    }

    private sealed class EntryRow : IDisposable
    {
        private readonly EventFeedEntryPanel _panel;
        private readonly Label _speakerLabel;
        private readonly Label _textLabel;

        public EntryRow()
        {
            var contentWidth = UiStyles.SideRailContentWidth - (UiStyles.EventFeedEntryPadding * 2);
            _panel = new EventFeedEntryPanel
            {
                X = 0,
                WidthUnits = DimensionUnitType.Absolute,
                Width = UiStyles.SideRailContentWidth,
                HeightUnits = DimensionUnitType.RelativeToChildren,
                Height = UiStyles.EventFeedEntryPadding
            };
            var contentPanel = new StackPanel
            {
                X = UiStyles.EventFeedEntryPadding,
                Y = UiStyles.EventFeedEntryPadding,
                WidthUnits = DimensionUnitType.Absolute,
                Width = contentWidth,
                HeightUnits = DimensionUnitType.RelativeToChildren,
                Height = 0,
                Orientation = Orientation.Vertical,
                Spacing = 0
            };
            _speakerLabel = new Label
            {
                WidthUnits = DimensionUnitType.Absolute,
                Width = contentWidth,
                HeightUnits = DimensionUnitType.RelativeToChildren,
                Height = 0,
                IsVisible = false
            };
            _textLabel = new Label
            {
                WidthUnits = DimensionUnitType.Absolute,
                Width = contentWidth,
                HeightUnits = DimensionUnitType.RelativeToChildren,
                Height = 0
            };
            _textLabel.Visual.Wrap = true;
            contentPanel.AddChild(_speakerLabel);
            contentPanel.AddChild(_textLabel);
            _panel.AddChild(contentPanel);
        }

        public FrameworkElement Root => _panel;

        public void Apply(MessageVisualState entry)
        {
            _panel.Y = entry.VerticalOffset;
            _panel.IsNewest = entry.IsNewest;
            _panel.Opacity = entry.Opacity;
            var hasSpeaker = !string.IsNullOrEmpty(entry.Speaker);
            _speakerLabel.Text = entry.Speaker ?? string.Empty;
            _speakerLabel.IsVisible = hasSpeaker;
            _textLabel.Text = entry.Text;
            var alpha = (int)MathF.Round(Math.Clamp(entry.Opacity, 0f, 1f) * 255f);
            _speakerLabel.TextComponent?.SetProperty("Alpha", alpha);
            _textLabel.TextComponent?.SetProperty("Alpha", alpha);
        }

        public void Dispose()
        {
            _speakerLabel.Text = string.Empty;
            _speakerLabel.IsVisible = false;
            _textLabel.Text = string.Empty;
            _textLabel.IsVisible = false;
            _panel.IsVisible = false;
        }
    }
}
