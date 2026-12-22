using System.Windows.Input;

namespace Sanet.Vovachka.Presentation;

/// <summary>Synchronous parameterized <see cref="ICommand"/> backed by delegates.</summary>
/// <typeparam name="T">Parameter type supplied to the command.</typeparam>
public sealed class RelayCommand<T> : ICommand
{
    private readonly Action<T> _execute;
    private readonly Func<T, bool>? _canExecute;

    /// <summary>Creates a command from execute and optional can-execute delegates.</summary>
    public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
    {
        ArgumentNullException.ThrowIfNull(execute);
        _execute = execute;
        _canExecute = canExecute;
    }

    /// <inheritdoc />
    public event EventHandler? CanExecuteChanged;

    /// <summary>Returns whether the command can execute for <paramref name="parameter"/>.</summary>
    public bool CanExecute(T parameter) => _canExecute?.Invoke(parameter) ?? true;

    /// <summary>Executes the command for <paramref name="parameter"/>.</summary>
    public void Execute(T parameter)
    {
        if (CanExecute(parameter))
        {
            _execute(parameter);
        }
    }

    /// <inheritdoc />
    public bool CanExecute(object? parameter) => parameter is T value && CanExecute(value);

    /// <inheritdoc />
    public void Execute(object? parameter)
    {
        if (parameter is T value)
        {
            Execute(value);
        }
    }

    /// <summary>Raises <see cref="CanExecuteChanged"/>.</summary>
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
