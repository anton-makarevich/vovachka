using System.Windows.Input;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Owns pause/menu overlay state and its commands.</summary>
public sealed class MenuViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly Action _onStateChanged;
    private readonly RelayCommand _openCommand;
    private readonly RelayCommand _closeCommand;
    private readonly RelayCommand _toggleCommand;
    private bool _isOpen;

    /// <summary>Creates the menu view model for the supplied host.</summary>
    public MenuViewModel(IGameSessionHost host, Action onStateChanged)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(onStateChanged);
        _host = host;
        _onStateChanged = onStateChanged;
        _openCommand = new RelayCommand(() => Open(), () => !IsOpen && _host.CanOpenMenu);
        _closeCommand = new RelayCommand(() => Close(), () => IsOpen);
        _toggleCommand = new RelayCommand(() => Toggle(), () => IsOpen || _host.CanOpenMenu);
        OpenMenuCommand = _openCommand;
        CloseMenuCommand = _closeCommand;
        ToggleMenuCommand = _toggleCommand;
        PauseCommand = _openCommand;
        ResumeCommand = _closeCommand;
    }

    /// <summary>Whether the pause/menu overlay is open.</summary>
    public bool IsOpen
    {
        get => _isOpen;
        private set
        {
            if (_isOpen == value)
            {
                return;
            }

            SetProperty(ref _isOpen, value, nameof(IsOpen));
            RaiseCommandStates();
            _onStateChanged();
        }
    }

    /// <summary>Opens the menu overlay and pauses with <see cref="PauseReason.Menu"/>.</summary>
    public ICommand OpenMenuCommand { get; }

    /// <summary>Closes the menu overlay and resumes the menu pause reason.</summary>
    public ICommand CloseMenuCommand { get; }

    /// <summary>Toggles the menu overlay.</summary>
    public ICommand ToggleMenuCommand { get; }

    /// <summary>Alias for <see cref="OpenMenuCommand"/>.</summary>
    public ICommand PauseCommand { get; }

    /// <summary>Alias for <see cref="CloseMenuCommand"/>.</summary>
    public ICommand ResumeCommand { get; }

    /// <summary>Opens the menu overlay and pauses the session.</summary>
    public InteractionOutcome Open()
    {
        if (IsOpen)
        {
            return Reject("menu is already open");
        }

        if (!_host.CanOpenMenu)
        {
            return Reject("input locked");
        }

        var outcome = _host.Execute(session => session.Pause(PauseReason.Menu));
        if (outcome.Accepted)
        {
            IsOpen = true;
        }

        return outcome;
    }

    /// <summary>Closes the menu overlay and resumes the session.</summary>
    public InteractionOutcome Close()
    {
        if (!IsOpen)
        {
            return Reject("menu is not open");
        }

        var outcome = _host.Execute(session => session.Resume(PauseReason.Menu));
        if (outcome.Accepted)
        {
            IsOpen = false;
        }

        return outcome;
    }

    /// <summary>Toggles the menu overlay.</summary>
    public InteractionOutcome Toggle() => IsOpen ? Close() : Open();

    internal void Reset()
    {
        if (IsOpen)
        {
            IsOpen = false;
        }
    }

    private InteractionOutcome Reject(string reason)
    {
        var session = _host.Quest.Session;
        return InteractionOutcome.Rejected(session.Status, session.InputLocked, reason);
    }

    internal void RaiseCommandStates()
    {
        _openCommand.RaiseCanExecuteChanged();
        _closeCommand.RaiseCanExecuteChanged();
        _toggleCommand.RaiseCanExecuteChanged();
    }
}
