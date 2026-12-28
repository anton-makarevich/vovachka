using System.ComponentModel;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Binds dialogue state and actions to an <see cref="IDialogueVisual"/>.</summary>
public sealed class DialogueBinder : IDisposable
{
    private readonly DialogueViewModel _viewModel;
    private readonly IDialogueVisual _visual;
    private readonly BindingScope _scope = new();
    private readonly BindingScope _optionScope = new();
    private bool _isAttached;

    /// <summary>Creates a dialogue binder for the supplied view model and visual target.</summary>
    public DialogueBinder(DialogueViewModel viewModel, IDialogueVisual visual)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(visual);
        _viewModel = viewModel;
        _visual = visual;
    }

    /// <summary>Whether this binder is attached to the view model and visual target.</summary>
    public bool IsAttached => _isAttached;

    /// <summary>Subscribes to view-model and visual input events and applies the current state.</summary>
    public void Attach()
    {
        if (_isAttached)
        {
            return;
        }

        _isAttached = true;
        _scope.AddPropertyChanged(_viewModel, OnPropertyChanged);
        _scope.AddCollectionChanged(_viewModel.Options, OnOptionsChanged);
        _visual.ContinueClicked += Continue;
        _visual.OptionClicked += ChooseOption;
        ApplyAll();
    }

    /// <summary>Unsubscribes all view-model and visual input events.</summary>
    public void Detach()
    {
        if (!_isAttached)
        {
            return;
        }

        _isAttached = false;
        _visual.ContinueClicked -= Continue;
        _visual.OptionClicked -= ChooseOption;
        _scope.Clear();
        _optionScope.Clear();
    }

    /// <summary>Continues past the current dialogue line.</summary>
    public void Continue() => _viewModel.ContinueCommand.Execute(null);

    /// <summary>Chooses a dialogue option by identifier.</summary>
    public void ChooseOption(string optionId) => _viewModel.ChooseOptionCommand.Execute(optionId);

    /// <inheritdoc />
    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    private void ApplyAll()
    {
        _visual.SetVisible(_viewModel.IsActive);
        _visual.SetLine(_viewModel.Speaker, _viewModel.Text);
        _visual.SetHasChoices(_viewModel.HasChoices);
        _visual.SetCanContinue(_viewModel.ContinueCommand.CanExecute(null));
        _visual.SetContinueLabel(_viewModel.ContinueLabel);
        _visual.SetContinueClose(_viewModel.IsContinueClose);
        ApplyOptions();
    }

    private void ApplyOptions()
    {
        _optionScope.Clear();
        var options = new List<DialogueOptionVisualState>(_viewModel.Options.Count);
        foreach (var option in _viewModel.Options)
        {
            _optionScope.AddPropertyChanged(option, OnOptionChanged);
            options.Add(new DialogueOptionVisualState(option.Id, option.Text));
        }

        _visual.SetOptions(options);
        _visual.SetHasChoices(_viewModel.HasChoices);
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => ApplyAll();

    private void OnOptionsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) =>
        ApplyOptions();

    private void OnOptionChanged(object? sender, PropertyChangedEventArgs e) => ApplyOptions();
}
