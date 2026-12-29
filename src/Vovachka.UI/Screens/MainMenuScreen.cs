using Gum.DataTypes;
using Sanet.MVVM.Views.Gum;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Components;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.UI.Screens;

/// <summary>Gum minimal main menu screen with new game and continue actions.</summary>
public sealed class MainMenuScreen : BaseView<MainMenuViewModel>, IGumViewLifecycle, IDisposable
{
    private readonly MainMenuView _view;
    private readonly SettingsOverlay _settings;
    private MainMenuScreenBinding? _binding;
    private MainMenuViewModel? _boundViewModel;
    private bool _isAttached;
    private bool _isDisposed;

    /// <summary>Creates the main menu screen. Construct after the Gum renderer has been initialized.</summary>
    public MainMenuScreen()
    {
        WidthUnits = DimensionUnitType.Absolute;
        Width = UiStyles.DesignWidth;
        HeightUnits = DimensionUnitType.Absolute;
        Height = UiStyles.DesignHeight;
        _view = new MainMenuView();
        _settings = new SettingsOverlay();
        AddChild(_view.Root);
        AddChild(_settings.Root);
    }

    /// <summary>Screen binding and input adapter, or <c>null</c> when no view model is set.</summary>
    public MainMenuScreenBinding? Binding => _binding;

    /// <summary>
    /// Whether the screen is currently attached to its view model and binder. A failed
    /// in-place view-model replacement rolls the screen back to a detached state.
    /// </summary>
    public bool IsAttached => _isAttached;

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
        var binding = new MainMenuScreenBinding(viewModel, _view, _settings);
        _boundViewModel = viewModel;
        _binding = binding;
    }

    void IGumViewLifecycle.Attach() => Attach();

    void IGumViewLifecycle.Detach() => Detach();

    private void DisposeBinding()
    {
        _binding?.Dispose();
        _binding = null;
        _boundViewModel = null;
    }
}
