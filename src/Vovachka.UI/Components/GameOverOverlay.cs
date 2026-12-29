using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum Game Over overlay with ending reason and load, main menu, and exit actions.</summary>
public sealed class GameOverOverlay : IGameOverVisual
{
    private const float PanelWidth = 480;
    private const float PanelHeight = 280;
    private const float ButtonWidth = 140;

    private readonly OverlayPanel _root;
    private readonly Label _titleLabel;
    private readonly Label _reasonLabel;
    private readonly Button _loadButton;
    private readonly Button _mainMenuButton;
    private readonly Button _exitButton;

    /// <summary>Creates the Gum Game Over controls.</summary>
    public GameOverOverlay()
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
            Width = PanelWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_titleLabel);
        _reasonLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = PanelWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = 120
        };
        _reasonLabel.Visual.Wrap = true;
        _root.AddChild(_reasonLabel);
        var buttonStartX = (PanelWidth - ((ButtonWidth * 3) + (UiStyles.Spacing * 2))) / 2;
        var buttonY = PanelHeight - UiStyles.ControlHeight - UiStyles.OverlayPadding;
        _loadButton = CreateButton(buttonStartX, buttonY);
        _loadButton.Click += (_, _) => LoadClicked?.Invoke();
        _root.AddChild(_loadButton);
        _mainMenuButton = CreateButton(buttonStartX + ButtonWidth + UiStyles.Spacing, buttonY);
        _mainMenuButton.Click += (_, _) => MainMenuClicked?.Invoke();
        _root.AddChild(_mainMenuButton);
        _exitButton = CreateButton(buttonStartX + ((ButtonWidth + UiStyles.Spacing) * 2), buttonY);
        _exitButton.Click += (_, _) => ExitClicked?.Invoke();
        _root.AddChild(_exitButton);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action? LoadClicked;

    /// <inheritdoc />
    public event Action? MainMenuClicked;

    /// <inheritdoc />
    public event Action? ExitClicked;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetLabels(GameOverLabels labels)
    {
        _titleLabel.Text = labels.Title;
        _reasonLabel.Text = labels.Reason;
        _loadButton.Text = labels.Load;
        _mainMenuButton.Text = labels.MainMenu;
        _exitButton.Text = labels.Exit;
    }

    private static Button CreateButton(float x, float y) => new()
    {
        X = x,
        Y = y,
        WidthUnits = DimensionUnitType.Absolute,
        Width = ButtonWidth,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight
    };
}
