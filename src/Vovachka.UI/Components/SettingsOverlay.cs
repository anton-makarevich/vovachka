using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum settings overlay with a language selector and close action.</summary>
public sealed class SettingsOverlay : ISettingsVisual
{
    private const float PanelWidth = 420;
    private const float PanelHeight = 220;
    private const float CloseButtonWidth = 100;
    private readonly Panel _root;
    private readonly Label _titleLabel;
    private readonly Button _closeButton;
    private readonly Label _languageLabel;
    private readonly StackPanel _languagesPanel;
    private readonly List<ToggleButton> _languageButtons = [];

    /// <summary>Creates the Gum settings controls.</summary>
    public SettingsOverlay()
    {
        _root = new OverlayPanel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = PanelWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = PanelHeight,
            IsVisible = false
        };
        _root.Anchor(Anchor.Center);
        _titleLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = PanelWidth - (UiStyles.OverlayPadding * 2) - CloseButtonWidth - UiStyles.Spacing,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_titleLabel);
        _closeButton = new Button
        {
            X = PanelWidth - UiStyles.OverlayPadding - CloseButtonWidth,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = CloseButtonWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _closeButton.Click += (_, _) => CloseClicked?.Invoke();
        _root.AddChild(_closeButton);
        _languageLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = PanelWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_languageLabel);
        _languagesPanel = new StackPanel
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + (UiStyles.LabelHeight * 2) + (UiStyles.Spacing * 2),
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = PanelWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _root.AddChild(_languagesPanel);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action? CloseClicked;

    /// <inheritdoc />
    public event Action<string>? LanguageSelected;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetLanguages(IReadOnlyList<SettingsLanguageVisualState> languages)
    {
        ArgumentNullException.ThrowIfNull(languages);
        foreach (var button in _languageButtons)
        {
            _languagesPanel.RemoveChild(button);
        }

        _languageButtons.Clear();
        var buttonWidth = (PanelWidth - (UiStyles.OverlayPadding * 2) -
                           (UiStyles.Spacing * Math.Max(0, languages.Count - 1))) /
                          Math.Max(1, languages.Count);
        foreach (var language in languages)
        {
            var code = language.Code;
            var wasSelected = language.IsSelected;
            var button = new ToggleButton
            {
                WidthUnits = DimensionUnitType.Absolute,
                Width = buttonWidth,
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.ControlHeight,
                Text = language.DisplayName,
                IsChecked = language.IsSelected
            };
            button.Click += (_, _) =>
            {
                button.IsChecked = wasSelected;
                LanguageSelected?.Invoke(code);
            };
            _languageButtons.Add(button);
            _languagesPanel.AddChild(button);
        }
    }

    /// <inheritdoc />
    public void SetLabels(SettingsLabels labels)
    {
        ArgumentNullException.ThrowIfNull(labels);
        _titleLabel.Text = labels.Title;
        _languageLabel.Text = labels.Language;
        _closeButton.Text = labels.Close;
    }
}
