using Sanet.MVVM.Core.Models;
using Sanet.MVVM.Core.Services;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Vovachka.Presentation.ViewModels;
using Sanet.Vovachka.UI;

namespace Sanet.Vovachka.Monogame;

internal sealed class GumNavigationService : INavigationService
{
    private readonly IServiceProvider _services;
    private readonly Dictionary<Type, Type> _views = [];
    private readonly List<BaseViewModel> _viewModels = [];
    private UiShell? _shell;

    public GumNavigationService(IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _services = services;
    }

    public void AttachShell(UiShell shell)
    {
        ArgumentNullException.ThrowIfNull(shell);
        _shell = shell;
    }

    public T? GetNewViewModel<T>() where T : BaseViewModel
    {
        var existing = _viewModels.OfType<T>().FirstOrDefault();
        if (existing is not null)
        {
            _viewModels.Remove(existing);
            (existing as IDisposable)?.Dispose();
        }

        return CreateViewModel<T>();
    }

    public async Task<T?> GetNewViewModelAsync<T>() where T : BaseViewModel
    {
        var existing = _viewModels.OfType<T>().FirstOrDefault();
        if (existing is not null)
        {
            _viewModels.Remove(existing);
            await DisposeViewModelAsync(existing).ConfigureAwait(false);
        }

        return CreateViewModel<T>();
    }

    public T? GetViewModel<T>() where T : BaseViewModel
    {
        var existing = _viewModels.OfType<T>().FirstOrDefault();
        return existing ?? CreateViewModel<T>();
    }

    public bool HasViewModel<T>() where T : BaseViewModel => _viewModels.OfType<T>().Any();

    public Task NavigateToViewModelAsync<T>(T viewModel) where T : BaseViewModel
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        viewModel.SetNavigationService(this);
        if (!_viewModels.Contains(viewModel))
        {
            _viewModels.Add(viewModel);
        }

        ShowViewModel(viewModel);
        return Task.CompletedTask;
    }

    public Task NavigateToViewModelAsync<T>() where T : BaseViewModel
    {
        var viewModel = GetViewModel<T>()
            ?? throw new InvalidOperationException($"ViewModel of type {typeof(T)} is not registered");
        return NavigateToViewModelAsync(viewModel);
    }

    public Task ShowViewModelAsync<T>(T viewModel) where T : BaseViewModel =>
        NavigateToViewModelAsync(viewModel);

    public Task ShowViewModelAsync<T>() where T : BaseViewModel => NavigateToViewModelAsync<T>();

    public async Task<TResult> ShowViewModelForResultAsync<T, TResult>(T viewModel)
        where T : BaseViewModel, IResultProvider<TResult>
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        viewModel.SetNavigationService(this);
        return await viewModel.GetResultAsync().ConfigureAwait(false);
    }

    public Task<TResult> ShowViewModelForResultAsync<T, TResult>()
        where T : BaseViewModel, IResultProvider<TResult>
    {
        var viewModel = GetViewModel<T>()
            ?? throw new InvalidOperationException($"ViewModel of type {typeof(T)} is not registered");
        return ShowViewModelForResultAsync<T, TResult>(viewModel);
    }

    public Task NavigateBackAsync() => Task.CompletedTask;

    public Task CloseAsync() => Task.CompletedTask;

    public Task NavigateToRootAsync()
    {
        _shell?.ShowGame();
        return Task.CompletedTask;
    }

    public void RegisterViews(Type view, Type viewModel)
    {
        ArgumentNullException.ThrowIfNull(view);
        ArgumentNullException.ThrowIfNull(viewModel);
        _views.Add(viewModel, view);
    }

    public Task<UiAction?> AskForActionAsync(string title, string description, params UiAction[] actions) =>
        Task.FromResult<UiAction?>(null);

    private T? CreateViewModel<T>() where T : BaseViewModel
    {
        if (_services.GetService(typeof(T)) is not T viewModel)
        {
            return null;
        }

        viewModel.SetNavigationService(this);
        _viewModels.Add(viewModel);
        return viewModel;
    }

    private void ShowViewModel(BaseViewModel viewModel)
    {
        if (_shell is null)
        {
            return;
        }

        if (viewModel is GameViewModel)
        {
            _shell.ShowGame();
        }
    }

    private static async Task DisposeViewModelAsync(BaseViewModel viewModel)
    {
        try
        {
            if (viewModel is IAsyncDisposable asyncDisposable)
            {
                await asyncDisposable.DisposeAsync().ConfigureAwait(false);
            }
            else
            {
                (viewModel as IDisposable)?.Dispose();
            }
        }
        catch (Exception)
        {
            // Teardown failures must not block navigation.
        }
    }
}
