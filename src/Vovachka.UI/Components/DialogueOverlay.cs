using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum dialogue overlay with speaker, text, choices, and continue button.</summary>
public sealed class DialogueOverlay : IDialogueVisual
{
    private const float ContinueButtonWidth = 120;
    private readonly Panel _root;
    private readonly Label _speakerLabel;
    private readonly Label _textLabel;
    private readonly StackPanel _optionsPanel;
    private readonly Button _continueButton;
    private readonly List<Button> _optionButtons = [];
    private string _continueLabel = string.Empty;
    private bool _isContinueClose;

    /// <summary>Creates the Gum dialogue overlay controls.</summary>
    public DialogueOverlay()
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
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_speakerLabel);
        _textLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = 160
        };
        _root.AddChild(_textLabel);
        _optionsPanel = new StackPanel
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + 168,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = 250,
            Orientation = Orientation.Vertical,
            Spacing = UiStyles.Spacing
        };
        _root.AddChild(_optionsPanel);
        _continueButton = new Button
        {
            X = (UiStyles.OverlayWidth - ContinueButtonWidth) / 2,
            Y = UiStyles.OverlayHeight - UiStyles.ControlHeight - UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = ContinueButtonWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        _continueButton.Click += (_, _) => ContinueClicked?.Invoke();
        _root.AddChild(_continueButton);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action? ContinueClicked;

    /// <inheritdoc />
    public event Action<string>? OptionClicked;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetLine(string? speaker, string? text)
    {
        _speakerLabel.Text = speaker ?? string.Empty;
        _textLabel.Text = text ?? string.Empty;
    }

    /// <inheritdoc />
    public void SetOptions(IReadOnlyList<DialogueOptionVisualState> options)
    {
        foreach (var button in _optionButtons)
        {
            _optionsPanel.RemoveChild(button);
        }

        _optionButtons.Clear();
        foreach (var option in options)
        {
            var button = new Button
            {
                WidthUnits = DimensionUnitType.Absolute,
                Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
                HeightUnits = DimensionUnitType.Absolute,
                Height = UiStyles.ControlHeight,
                Text = option.Text
            };
            var optionId = option.Id;
            button.Click += (_, _) => OptionClicked?.Invoke(optionId);
            _optionButtons.Add(button);
            _optionsPanel.AddChild(button);
        }
    }

    /// <inheritdoc />
    public void SetHasChoices(bool hasChoices)
    {
        _optionsPanel.IsVisible = hasChoices;
        _continueButton.IsVisible = !hasChoices;
    }

    /// <inheritdoc />
    public void SetCanContinue(bool canContinue) => _continueButton.IsEnabled = canContinue;

    /// <inheritdoc />
    public void SetContinueLabel(string label)
    {
        _continueLabel = label;
        ApplyContinueButton();
    }

    /// <inheritdoc />
    public void SetContinueClose(bool isClose)
    {
        _isContinueClose = isClose;
        ApplyContinueButton();
    }

    private void ApplyContinueButton()
    {
        _continueButton.Text = _isContinueClose ? UiStyles.CloseSymbol : _continueLabel;
        _continueButton.ToolTip = _continueLabel;
        if (_isContinueClose)
        {
            _continueButton.X = UiStyles.OverlayWidth - UiStyles.OverlayPadding - UiStyles.ControlHeight;
            _continueButton.Y = UiStyles.OverlayPadding;
            _continueButton.Width = UiStyles.ControlHeight;
            _continueButton.Height = UiStyles.ControlHeight;
            return;
        }

        _continueButton.X = (UiStyles.OverlayWidth - ContinueButtonWidth) / 2;
        _continueButton.Y = UiStyles.OverlayHeight - UiStyles.ControlHeight - UiStyles.OverlayPadding;
        _continueButton.Width = ContinueButtonWidth;
        _continueButton.Height = UiStyles.ControlHeight;
    }
}
