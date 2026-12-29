using Gum.DataTypes;
using Gum.Forms.Controls;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum minimal main menu view with new game, continue, and status feedback.</summary>
public sealed class MainMenuView : IMainMenuVisual
{
    private readonly Panel _root;
    private readonly Label _titleLabel;
    private readonly Button _newGameButton;
    private readonly Button _continueButton;
    private readonly Button _settingsButton;
    private readonly Label _statusLabel;

    /// <summary>Creates the Gum main menu controls.</summary>
    public MainMenuView()
    {
        _root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.DesignHeight
        };
        _titleLabel = new Label
        {
            X = 0,
            Y = 220,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = 48
        };
        _root.AddChild(_titleLabel);
        _newGameButton = CreateMenuButton(310);
        _newGameButton.Click += (_, _) => NewGameClicked?.Invoke();
        _root.AddChild(_newGameButton);
        _continueButton = CreateMenuButton(372);
        _continueButton.Click += (_, _) => ContinueClicked?.Invoke();
        _root.AddChild(_continueButton);
        _settingsButton = CreateMenuButton(434);
        _settingsButton.Click += (_, _) => SettingsClicked?.Invoke();
        _root.AddChild(_settingsButton);
        _statusLabel = new Label
        {
            X = 0,
            Y = 520,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight,
            IsVisible = false
        };
        _root.AddChild(_statusLabel);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action? NewGameClicked;

    /// <inheritdoc />
    public event Action? ContinueClicked;

    /// <inheritdoc />
    public event Action? SettingsClicked;

    /// <inheritdoc />
    public void SetLabels(MainMenuLabels labels)
    {
        _titleLabel.Text = labels.Title;
        _newGameButton.Text = labels.NewGame;
        _continueButton.Text = labels.Continue;
        _settingsButton.Text = labels.Settings;
    }

    /// <inheritdoc />
    public void SetStatus(string? statusMessage, bool isVisible)
    {
        _statusLabel.Text = statusMessage ?? string.Empty;
        _statusLabel.IsVisible = isVisible;
    }

    private static Button CreateMenuButton(float y) => new()
    {
        X = (UiStyles.DesignWidth - 320) / 2,
        Y = y,
        WidthUnits = DimensionUnitType.Absolute,
        Width = 320,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight + 8
    };
}
