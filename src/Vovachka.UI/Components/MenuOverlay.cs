using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum pause menu overlay.</summary>
public sealed class MenuOverlay : IMenuVisual
{
    private readonly Panel _root;
    private readonly Label _titleLabel;
    private readonly Button _resumeButton;
    private readonly Button _saveLoadButton;
    private readonly Button _settingsButton;

    /// <summary>Creates the Gum pause menu controls.</summary>
    public MenuOverlay()
    {
        _root = new OverlayPanel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = 320,
            HeightUnits = DimensionUnitType.Absolute,
            Height = 220,
            IsVisible = false
        };
        _root.Anchor(Anchor.Center);
        _titleLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 288,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_titleLabel);
        _resumeButton = new Button
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 288,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _resumeButton.Click += (_, _) => ResumeClicked?.Invoke();
        _root.AddChild(_resumeButton);
        _saveLoadButton = new Button
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + (UiStyles.LabelHeight * 2) + (UiStyles.Spacing * 3),
            WidthUnits = DimensionUnitType.Absolute,
            Width = 288,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _saveLoadButton.Click += (_, _) => SaveLoadClicked?.Invoke();
        _root.AddChild(_saveLoadButton);
        _settingsButton = new Button
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + (UiStyles.LabelHeight * 3) + (UiStyles.Spacing * 5),
            WidthUnits = DimensionUnitType.Absolute,
            Width = 288,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _settingsButton.Click += (_, _) => SettingsClicked?.Invoke();
        _root.AddChild(_settingsButton);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action? ResumeClicked;

    /// <inheritdoc />
    public event Action? SaveLoadClicked;

    /// <inheritdoc />
    public event Action? SettingsClicked;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetLabels(MenuLabels labels)
    {
        _titleLabel.Text = labels.Title;
        _resumeButton.Text = labels.Resume;
        _saveLoadButton.Text = labels.SaveLoad;
        _settingsButton.Text = labels.Settings;
    }
}
