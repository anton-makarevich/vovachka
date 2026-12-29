using Gum.DataTypes;
using Sanet.MVVM.Views.Gum;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Input;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Screens;

/// <summary>Gum game/room screen composing the scene, toolbar, and all overlays.</summary>
public sealed class GameScreen : BaseView<GameViewModel>, IGumViewLifecycle, IDisposable
{
    private readonly SceneView _scene;
    private readonly ToolbarComponent _toolbar;
    private readonly InventoryOverlay _inventory;
    private readonly DialogueOverlay _dialogue;
    private readonly GameOverOverlay _gameOver;
    private readonly SaveLoadOverlay _saveLoad;
    private readonly MenuOverlay _menu;
    private readonly SettingsOverlay _settings;
    private GameScreenBinding? _binding;
    private GameHotkeys? _hotkeys;
    private GameViewModel? _boundViewModel;
    private bool _isAttached;
    private bool _isDisposed;

    /// <summary>Creates the game screen. Construct after the Gum renderer has been initialized.</summary>
    public GameScreen()
    {
        WidthUnits = DimensionUnitType.Absolute;
        Width = UiStyles.DesignWidth;
        HeightUnits = DimensionUnitType.Absolute;
        Height = UiStyles.DesignHeight;

        _scene = new SceneView();
        _toolbar = new ToolbarComponent();
        _toolbar.Root.X = UiStyles.SceneViewportWidth;
        _toolbar.Root.Y = 0;
        _inventory = new InventoryOverlay();
        _dialogue = new DialogueOverlay();
        _gameOver = new GameOverOverlay();
        _saveLoad = new SaveLoadOverlay();
        _menu = new MenuOverlay();
        _settings = new SettingsOverlay();
        AddChild(_scene.Root);
        AddChild(_toolbar.Root);
        AddChild(_inventory.Root);
        AddChild(_dialogue.Root);
        AddChild(_gameOver.Root);
        AddChild(_saveLoad.Root);
        AddChild(_menu.Root);
        AddChild(_settings.Root);
    }

    /// <summary>Screen binding and input adapters, or <c>null</c> when no view model is set.</summary>
    public GameScreenBinding? Binding => _binding;

    /// <summary>Hotkey router for the bound view model, or <c>null</c> when no view model is set.</summary>
    public GameHotkeys? Hotkeys => _hotkeys;

    /// <summary>
    /// Whether the screen is currently attached to its view model and binders. A failed
    /// in-place view-model replacement rolls the screen back to a detached state.
    /// </summary>
    public bool IsAttached => _isAttached;

    /// <summary>Snapshot of active overlays and gameplay input state.</summary>
    public GameOverlayState OverlayState =>
        _binding?.OverlayState ?? new GameOverlayState(false, false, false, false, false, false);

    /// <summary>Whether the game session currently accepts gameplay input.</summary>
    public bool CanAcceptGameplayInput => _binding?.CanAcceptGameplayInput ?? false;

    /// <summary>
    /// Attaches the bound view model's handlers and binder subscriptions. Repeated calls are
    /// ignored while the screen is already attached.
    /// </summary>
    public new void Attach()
    {
        if (_isDisposed || _isAttached)
        {
            return;
        }

        EnsureBinding();
        _isAttached = true;
        try
        {
            base.Attach();
            _binding?.Attach();
        }
        catch
        {
            try
            {
                _binding?.Detach();
            }
            finally
            {
                _isAttached = false;
                ViewModel?.DetachHandlers();
                base.Detach();
            }

            throw;
        }
    }

    /// <summary>
    /// Detaches binder subscriptions and the bound view model's handlers. Repeated calls are
    /// ignored while the screen is already detached.
    /// </summary>
    public new void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        try
        {
            _binding?.Detach();
        }
        finally
        {
            base.Detach();
        }
    }

    /// <summary>Routes a logical hotkey to the bound view-model command while the screen is attached.</summary>
    public bool HandleHotkey(GameHotkey hotkey) =>
        _isAttached && _hotkeys?.Handle(hotkey) == true;

    /// <summary>Advances the bound game view model, its session clock, and scene frame playback.</summary>
    public void Update(TimeSpan delta)
    {
        _scene.UpdatePointerHover();
        if (ViewModel?.IsPaused != true)
        {
            _scene.Advance(delta);
        }

        ViewModel?.Update(delta);
    }

    /// <summary>Current cursor asset key for host-side cursor rendering.</summary>
    public string? CursorKey => _scene.CursorKey;

    /// <summary>Scale from scene-space content units to UI design units.</summary>
    public double SceneScale => _scene.SceneScale;

    /// <inheritdoc />
    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        Detach();
        DisposeBinding();
        _toolbar.Dispose();
        ViewModel = null;
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc />
    protected override void OnViewModelSet()
    {
        var viewModel = ViewModel;
        if (ReferenceEquals(_boundViewModel, viewModel))
        {
            return;
        }

        if (viewModel is null)
        {
            DisposeBinding();
            return;
        }

        try
        {
            EnsureBinding();
            if (_isAttached)
            {
                _binding?.Attach();
            }
        }
        catch
        {
            DisposeBinding();
            if (_isAttached)
            {
                _isAttached = false;
                base.Detach();
            }

            throw;
        }
    }

    private void EnsureBinding()
    {
        var viewModel = ViewModel;
        if (viewModel is null || ReferenceEquals(_boundViewModel, viewModel))
        {
            return;
        }

        DisposeBinding();
        var hotkeys = new GameHotkeys(viewModel);
        var binding = new GameScreenBinding(
            viewModel,
            _scene,
            _toolbar,
            _inventory,
            _toolbar.EventFeed,
            _dialogue,
            _gameOver,
            _saveLoad,
            _menu,
            _settings);
        _boundViewModel = viewModel;
        _binding = binding;
        _hotkeys = hotkeys;
    }

    void IGumViewLifecycle.Attach() => Attach();

    void IGumViewLifecycle.Detach() => Detach();

    private void DisposeBinding()
    {
        _binding?.Dispose();
        _binding = null;
        _hotkeys = null;
        _boundViewModel = null;
    }
}
