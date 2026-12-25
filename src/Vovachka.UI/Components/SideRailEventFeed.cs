using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Inline side-rail event feed that renders transient message entries without scrolling or controls.</summary>
public sealed class SideRailEventFeed : IMessageLogVisual, IDisposable
{
    private readonly Panel _root;
    private readonly Dictionary<long, EntryRow> _rows = [];

    /// <summary>Creates the inline side-rail event feed controls.</summary>
    public SideRailEventFeed()
    {
        _root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.SideRailContentWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.EventFeedHeight,
            IsVisible = false
        };
        _root.Visual.ClipsChildren = true;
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

        for (var index = 0; index < entries.Count; index++)
        {
            var entry = entries[index];
            if (!_rows.TryGetValue(entry.Id, out var row))
            {
                row = new EntryRow();
                _rows.Add(entry.Id, row);
                _root.AddChild(row.Root);
            }

            var baseY = index * (UiStyles.EventFeedEntryHeight + UiStyles.EventFeedEntrySpacing);
            row.Apply(entry, baseY);
        }
    }

    /// <inheritdoc />
    public void UpdateEntry(MessageVisualState entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (_rows.TryGetValue(entry.Id, out var row))
        {
            row.Apply(entry, row.BaseY);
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
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.EventFeedEntryHeight
            };
            _panel.Visual.ClipsChildren = true;
            _speakerLabel = new Label
            {
                X = UiStyles.EventFeedEntryPadding,
                Y = UiStyles.EventFeedEntryPadding,
                WidthUnits = DimensionUnitType.Absolute,
                Width = contentWidth,
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.EventFeedSpeakerHeight,
                IsVisible = false
            };
            _textLabel = new Label
            {
                X = UiStyles.EventFeedEntryPadding,
                Y = UiStyles.EventFeedEntryPadding,
                WidthUnits = DimensionUnitType.Absolute,
                Width = contentWidth,
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.EventFeedTextHeight
            };
            _textLabel.Visual.Wrap = true;
            _panel.AddChild(_speakerLabel);
            _panel.AddChild(_textLabel);
        }

        public FrameworkElement Root => _panel;

        public float BaseY { get; private set; }

        public void Apply(MessageVisualState entry, float baseY)
        {
            BaseY = baseY;
            _panel.Y = baseY + entry.VerticalOffset;
            _panel.IsNewest = entry.IsNewest;
            _panel.Opacity = entry.Opacity;
            var hasSpeaker = !string.IsNullOrEmpty(entry.Speaker);
            _speakerLabel.Text = entry.Speaker ?? string.Empty;
            _speakerLabel.IsVisible = hasSpeaker;
            _textLabel.Y = hasSpeaker
                ? UiStyles.EventFeedEntryPadding + UiStyles.EventFeedSpeakerHeight
                : UiStyles.EventFeedEntryPadding;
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
