using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Owns the main-menu binder and its visual-target subscriptions.</summary>
public sealed class MainMenuScreenBinding : IDisposable
{
    private readonly MainMenuBinder _binder;
    private bool _isAttached;

    /// <summary>Creates the main menu binding for the supplied view model.</summary>
    public MainMenuScreenBinding(
        MainMenuViewModel viewModel,
        IMainMenuVisual visual,
        ISettingsVisual? settingsVisual = null)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        _binder = new MainMenuBinder(viewModel, visual);
        Settings = new SettingsBinder(viewModel.Settings, settingsVisual ?? new NullSettingsVisual());
    }

    /// <summary>Settings overlay binder.</summary>
    public SettingsBinder Settings { get; }

    /// <summary>Whether the screen binding is attached.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Whether a continue operation is currently pending.</summary>
    public bool IsContinuing => _binder.IsContinuing;

    /// <summary>Attaches the main menu binder subscriptions.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _binder.Attach();
        Settings.Attach();
    }

    /// <summary>Detaches the main menu binder subscriptions.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _binder.Detach();
        Settings.Detach();
    }

    /// <summary>Invokes the new game action.</summary>
    public void NewGame() => _binder.NewGame();

    /// <summary>Starts a new game through the view model.</summary>
    public Task<bool> NewGameAsync(CancellationToken cancellationToken = default) =>
        _binder.NewGameAsync(cancellationToken);

    /// <summary>Invokes the continue action.</summary>
    public void Continue() => _binder.Continue();

    /// <summary>Continues the latest save through the view model.</summary>
    public Task<bool> ContinueAsync(CancellationToken cancellationToken = default) =>
        _binder.ContinueAsync(cancellationToken);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        _binder.Dispose();
        Settings.Dispose();
        GC.SuppressFinalize(this);
    }
}
