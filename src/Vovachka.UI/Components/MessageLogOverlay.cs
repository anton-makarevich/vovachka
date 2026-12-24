using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum message log overlay with current message, history, and advance/skip controls.</summary>
public sealed class MessageLogOverlay : IMessageLogVisual
{
    private readonly Panel _root;
    private readonly Label _speakerLabel;
    private readonly Label _textLabel;
    private readonly ScrollViewer _historyViewport;
    private readonly Button _advanceButton;
    private readonly Button _continueButton;
    private readonly Button _skipButton;
    private readonly List<StackPanel> _historyRows = [];

    /// <summary>Creates the Gum message log overlay controls.</summary>
    public MessageLogOverlay()
    {
        _root = new OverlayPanel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.OverlayHeight,
            IsVisible = false
        };
        _root.Anchor(Anchor.Center);
        _speakerLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight,
            IsVisible = false
        };
        _root.AddChild(_speakerLabel);
        _textLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = 80
        };
        _root.AddChild(_textLabel);
        _historyViewport = new ScrollViewer
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + 88,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.OverlayHeight - 190,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden
        };
        _historyViewport.InnerPanel.StackSpacing = UiStyles.Spacing;
        _root.AddChild(_historyViewport);
        _advanceButton = CreateButton(UiStyles.OverlayPadding);
        _continueButton = CreateButton(UiStyles.OverlayPadding + 120);
        _skipButton = CreateButton(UiStyles.OverlayPadding + 240);
        _advanceButton.Click += (_, _) => AdvanceClicked?.Invoke();
        _continueButton.Click += (_, _) => ContinueClicked?.Invoke();
        _skipButton.Click += (_, _) => SkipClicked?.Invoke();
        _root.AddChild(_advanceButton);
        _root.AddChild(_continueButton);
        _root.AddChild(_skipButton);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action? AdvanceClicked;

    /// <inheritdoc />
    public event Action? ContinueClicked;

    /// <inheritdoc />
    public event Action? SkipClicked;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetCurrent(string? text, string? speaker)
    {
        _textLabel.Text = text ?? string.Empty;
        _speakerLabel.Text = speaker ?? string.Empty;
        _speakerLabel.IsVisible = !string.IsNullOrEmpty(speaker);
    }

    /// <inheritdoc />
    public void SetHistory(IReadOnlyList<MessageVisualState> history)
    {
        foreach (var row in _historyRows)
        {
            _historyViewport.RemoveChild(row);
        }

        _historyRows.Clear();
        foreach (var entry in history)
        {
            var row = BuildHistoryRow(entry);
            _historyRows.Add(row);
            _historyViewport.AddChild(row);
        }
    }

    /// <inheritdoc />
    public void SetCanAdvance(bool canAdvance)
    {
        _advanceButton.IsEnabled = canAdvance;
        _continueButton.IsEnabled = canAdvance;
    }

    /// <inheritdoc />
    public void SetCanSkip(bool canSkip) => _skipButton.IsEnabled = canSkip;

    /// <inheritdoc />
    public void SetLabels(MessageLogLabels labels)
    {
        _advanceButton.Text = labels.Advance;
        _continueButton.Text = labels.Continue;
        _skipButton.Text = labels.Skip;
    }

    private static Button CreateButton(float x) => new()
    {
        X = x,
        Y = UiStyles.OverlayHeight - UiStyles.ControlHeight - UiStyles.OverlayPadding,
        WidthUnits = DimensionUnitType.Absolute,
        Width = 112,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight
    };

    private static StackPanel BuildHistoryRow(MessageVisualState entry)
    {
        var row = new StackPanel
        {
            WidthUnits = DimensionUnitType.RelativeToParent,
            Width = 0,
            Orientation = Orientation.Vertical,
            Spacing = 2
        };
        if (!string.IsNullOrEmpty(entry.Speaker))
        {
            row.AddChild(new Label
            {
                WidthUnits = DimensionUnitType.RelativeToParent,
                Width = 0,
                HeightUnits = DimensionUnitType.Absolute,
                Height = 20,
                Text = entry.Speaker
            });
        }

        row.AddChild(new Label
        {
            WidthUnits = DimensionUnitType.RelativeToParent,
            Width = 0,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight,
            Text = entry.Text
        });
        return row;
    }
}
