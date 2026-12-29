using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Components;

/// <summary>Gum save/load overlay with slot rows, actions, confirmation, and status feedback.</summary>
public sealed class SaveLoadOverlay : ISaveLoadVisual
{
    private readonly Panel _root;
    private readonly Label _titleLabel;
    private readonly Button _refreshButton;
    private readonly Button _closeButton;
    private readonly Button _newSlotButton;
    private readonly Label _emptyLabel;
    private readonly Label _statusLabel;
    private readonly Label _errorLabel;
    private readonly ScrollViewer _slotsViewport;
    private readonly OverlayPanel _confirmationPanel;
    private readonly Label _confirmationLabel;
    private readonly Button _confirmButton;
    private readonly Button _cancelButton;
    private readonly List<FrameworkElement> _slotRows = [];
    private readonly List<Button> _slotActionButtons = [];
    private readonly List<Button> _slotSaveButtons = [];
    private SaveLoadLabels _labels = new(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
    private bool _isBusy;
    private bool _isLoadOnly;

    /// <summary>Creates the Gum save/load overlay controls.</summary>
    public SaveLoadOverlay()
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
        _titleLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = 260,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        _root.AddChild(_titleLabel);
        _refreshButton = CreateButton(
            UiStyles.OverlayWidth - UiStyles.OverlayPadding - 120 - UiStyles.Spacing - 120,
            UiStyles.OverlayPadding,
            120);
        _refreshButton.Click += (_, _) => RefreshClicked?.Invoke();
        _root.AddChild(_refreshButton);
        _closeButton = CreateButton(
            UiStyles.OverlayWidth - UiStyles.OverlayPadding - 120,
            UiStyles.OverlayPadding,
            120);
        _closeButton.Click += (_, _) => CloseClicked?.Invoke();
        _root.AddChild(_closeButton);
        _newSlotButton = CreateButton(
            UiStyles.OverlayPadding,
            UiStyles.OverlayPadding + UiStyles.LabelHeight + UiStyles.Spacing,
            120);
        _newSlotButton.Click += (_, _) => NewSlotClicked?.Invoke();
        _root.AddChild(_newSlotButton);
        _emptyLabel = new Label
        {
            X = UiStyles.OverlayPadding + 136,
            Y = UiStyles.OverlayPadding + UiStyles.LabelHeight + UiStyles.Spacing,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - 168,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight,
            IsVisible = false
        };
        _root.AddChild(_emptyLabel);
        _statusLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayHeight - 72,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight,
            IsVisible = false
        };
        _root.AddChild(_statusLabel);
        _errorLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayHeight - 44,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight,
            IsVisible = false
        };
        _root.AddChild(_errorLabel);
        _slotsViewport = new ScrollViewer
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding + UiStyles.ControlHeight + (UiStyles.LabelHeight * 2),
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.OverlayHeight - 182,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden
        };
        _slotsViewport.InnerPanel.StackSpacing = UiStyles.Spacing;
        _root.AddChild(_slotsViewport);
        _confirmationPanel = BuildConfirmationPanel(out _confirmationLabel, out _confirmButton, out _cancelButton);
        _root.AddChild(_confirmationPanel);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <inheritdoc />
    public event Action<string>? SaveClicked;

    /// <inheritdoc />
    public event Action<string>? LoadClicked;

    /// <inheritdoc />
    public event Action<string>? DeleteClicked;

    /// <inheritdoc />
    public event Action? RefreshClicked;

    /// <inheritdoc />
    public event Action? ConfirmDeleteClicked;

    /// <inheritdoc />
    public event Action? CancelDeleteClicked;

    /// <inheritdoc />
    public event Action? NewSlotClicked;

    /// <inheritdoc />
    public event Action? CloseClicked;

    /// <inheritdoc />
    public void SetVisible(bool visible) => _root.IsVisible = visible;

    /// <inheritdoc />
    public void SetSlots(IReadOnlyList<SaveSlotVisualState> slots)
    {
        foreach (var row in _slotRows)
        {
            _slotsViewport.RemoveChild(row);
        }

        _slotRows.Clear();
        _slotActionButtons.Clear();
        _slotSaveButtons.Clear();
        foreach (var slot in slots)
        {
            var row = BuildSlotRow(slot);
            _slotRows.Add(row);
            _slotsViewport.AddChild(row);
        }
    }

    /// <inheritdoc />
    public void SetEmptyState(bool isEmpty, string emptyMessage)
    {
        _emptyLabel.IsVisible = isEmpty;
        _emptyLabel.Text = emptyMessage;
    }

    /// <inheritdoc />
    public void SetStatus(string? statusMessage)
    {
        _statusLabel.Text = statusMessage ?? string.Empty;
        _statusLabel.IsVisible = !string.IsNullOrEmpty(statusMessage);
    }

    /// <inheritdoc />
    public void SetError(string? errorMessage)
    {
        _errorLabel.Text = errorMessage ?? string.Empty;
        _errorLabel.IsVisible = !string.IsNullOrEmpty(errorMessage);
    }

    /// <inheritdoc />
    public void SetDeleteConfirmation(bool isOpen, string? message)
    {
        _confirmationPanel.IsVisible = isOpen;
        _confirmationLabel.Text = message ?? string.Empty;
    }

    /// <inheritdoc />
    public void SetLoadOnly(bool isLoadOnly)
    {
        _isLoadOnly = isLoadOnly;
        _newSlotButton.IsVisible = !isLoadOnly;
        foreach (var button in _slotSaveButtons)
        {
            button.IsVisible = !isLoadOnly;
        }
    }

    /// <inheritdoc />
    public void SetBusy(bool isBusy)
    {
        _isBusy = isBusy;
        _refreshButton.IsEnabled = !isBusy;
        _newSlotButton.IsEnabled = !isBusy;
        foreach (var button in _slotActionButtons)
        {
            button.IsEnabled = !isBusy;
        }
    }

    /// <inheritdoc />
    public void SetLabels(SaveLoadLabels labels)
    {
        _labels = labels;
        RefreshLabels();
    }

    private static Button CreateButton(float x, float y, float width) => new()
    {
        X = x,
        Y = y,
        WidthUnits = DimensionUnitType.Absolute,
        Width = width,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight
    };

    private OverlayPanel BuildConfirmationPanel(
        out Label confirmationLabel,
        out Button confirmButton,
        out Button cancelButton)
    {
        var panel = new OverlayPanel
        {
            X = UiStyles.OverlayPadding,
            Y = (UiStyles.OverlayHeight - 160) / 2,
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.OverlayWidth - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = 140,
            IsVisible = false
        };
        confirmationLabel = new Label
        {
            X = UiStyles.OverlayPadding,
            Y = UiStyles.OverlayPadding,
            WidthUnits = DimensionUnitType.Absolute,
            Width = panel.Width - (UiStyles.OverlayPadding * 2),
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.LabelHeight
        };
        confirmButton = CreateButton(UiStyles.OverlayPadding, 96, 120);
        confirmButton.Click += (_, _) => ConfirmDeleteClicked?.Invoke();
        cancelButton = CreateButton(UiStyles.OverlayPadding + 136, 96, 120);
        cancelButton.Click += (_, _) => CancelDeleteClicked?.Invoke();
        panel.AddChild(confirmationLabel);
        panel.AddChild(confirmButton);
        panel.AddChild(cancelButton);
        return panel;
    }

    private StackPanel BuildSlotRow(SaveSlotVisualState slot)
    {
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = UiStyles.Spacing,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight
        };
        row.AddChild(CreateSlotLabel(slot.Title, 110));
        row.AddChild(CreateSlotLabel(slot.ChapterName, 90));
        row.AddChild(CreateSlotLabel(slot.SceneName, 80));
        row.AddChild(CreateSlotLabel(slot.SavedAtDisplay, 100));
        var saveButton = AddSlotButton(row, _labels.Save, slot.SlotId, () => SaveClicked);
        var loadButton = AddSlotButton(row, _labels.Load, slot.SlotId, () => LoadClicked);
        var deleteButton = AddSlotButton(row, _labels.Delete, slot.SlotId, () => DeleteClicked);
        saveButton.IsEnabled = !_isBusy;
        saveButton.IsVisible = !_isLoadOnly;
        loadButton.IsEnabled = !_isBusy;
        deleteButton.IsEnabled = !_isBusy;
        _slotActionButtons.Add(saveButton);
        _slotActionButtons.Add(loadButton);
        _slotActionButtons.Add(deleteButton);
        _slotSaveButtons.Add(saveButton);
        return row;
    }

    private static Label CreateSlotLabel(string text, float width) => new()
    {
        WidthUnits = DimensionUnitType.Absolute,
        Width = width,
        HeightUnits = DimensionUnitType.Absolute,
        Height = UiStyles.ControlHeight,
        Text = text
    };

    private static Button AddSlotButton(
        StackPanel row,
        string text,
        string slotId,
        Func<Action<string>?> eventAccessor)
    {
        var button = new Button
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = 48,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ControlHeight,
            Text = text
        };
        button.Click += (_, _) => eventAccessor()?.Invoke(slotId);
        row.AddChild(button);
        return button;
    }

    private void RefreshLabels()
    {
        _titleLabel.Text = _labels.Title;
        _refreshButton.Text = _labels.Refresh;
        _closeButton.Text = _labels.Close;
        _newSlotButton.Text = "+ " + _labels.Save;
        _confirmButton.Text = _labels.ConfirmDelete;
        _cancelButton.Text = _labels.CancelDelete;
    }
}
