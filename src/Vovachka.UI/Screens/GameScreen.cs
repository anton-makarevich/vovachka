using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Wireframe;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Input;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Screens;

/// <summary>Gum game/room screen composing the scene, toolbar, and all overlays.</summary>
public sealed class GameScreen : IDisposable
{
    private readonly Panel _root;
    private readonly SceneView _scene;
    private readonly ToolbarComponent _toolbar;
    private readonly InventoryOverlay _inventory;
    private readonly MessageLogOverlay _messageLog;
    private readonly DialogueOverlay _dialogue;
    private readonly SaveLoadOverlay _saveLoad;
    private readonly MenuOverlay _menu;
    private readonly GameScreenBinding _binding;
    private readonly GameHotkeys _hotkeys;
    private bool _isShown;
    private bool _isDisposed;

    /// <summary>Creates the game screen. Construct after the Gum renderer has been initialized.</summary>
    public GameScreen(GameViewModel viewModel)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _root = new Panel
        {
            WidthUnits = DimensionUnitType.Absolute,
            Width = UiStyles.DesignWidth,
            HeightUnits = DimensionUnitType.Absolute,
            Height = UiStyles.ShellHeight,
            IsVisible = false
        };
        _scene = new SceneView();
        _toolbar = new ToolbarComponent();
        _toolbar.Root.Dock(Dock.Bottom);
        _inventory = new InventoryOverlay();
        _messageLog = new MessageLogOverlay();
        _dialogue = new DialogueOverlay();
        _saveLoad = new SaveLoadOverlay();
        _menu = new MenuOverlay();
        _root.AddChild(_scene.Root);
        _root.AddChild(_toolbar.Root);
        _root.AddChild(_inventory.Root);
        _root.AddChild(_messageLog.Root);
        _root.AddChild(_dialogue.Root);
        _root.AddChild(_saveLoad.Root);
        _root.AddChild(_menu.Root);
        _binding = new GameScreenBinding(
            viewModel,
            _scene,
            _toolbar,
            _inventory,
            _messageLog,
            _dialogue,
            _saveLoad,
            _menu);
        _hotkeys = new GameHotkeys(viewModel);
    }

    /// <summary>Root Gum element for host composition.</summary>
    public FrameworkElement Root => _root;

    /// <summary>Screen binding and input adapters.</summary>
    public GameScreenBinding Binding => _binding;

    /// <summary>Whether the screen is currently shown.</summary>
    public bool IsShown => _isShown;

    /// <summary>Snapshot of active overlays and gameplay input state.</summary>
    public GameOverlayState OverlayState => _binding.OverlayState;

    /// <summary>Whether the game session accepts gameplay input.</summary>
    public bool CanAcceptGameplayInput => _binding.CanAcceptGameplayInput;

    /// <summary>Attaches view-model handlers, input bindings, and makes the screen visible.</summary>
    public void Show()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);
        if (_isShown)
        {
            return;
        }

        _isShown = true;
        _root.IsVisible = true;
        _binding.Attach();
    }

    /// <summary>Detaches view-model handlers, input bindings, and hides the screen.</summary>
    public void Hide()
    {
        if (!_isShown)
        {
            return;
        }

        _isShown = false;
        _binding.Detach();
        _root.IsVisible = false;
    }

    /// <summary>Routes a logical hotkey to the bound view-model command while the screen is shown.</summary>
    public bool HandleHotkey(GameHotkey hotkey) =>
        _isShown && !_isDisposed && _hotkeys.Handle(hotkey);

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        Hide();
        _binding.Dispose();
        _root.Visual.RemoveFromRoot();
        GC.SuppressFinalize(this);
    }
}
