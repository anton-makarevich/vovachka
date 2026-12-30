using System.Collections.ObjectModel;
using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Projects active dialogue lines and choices into bindable UI state.</summary>
public sealed class DialogueViewModel : BaseViewModel
{
    private readonly IGameSessionHost _host;
    private readonly ILocalizationService _localization;
    private readonly RelayCommand _continueCommand;
    private readonly RelayCommand<string> _chooseOptionCommand;
    private bool _isAttached;
    private bool _isActive;
    private bool _isAwaitingContinuation;
    private DialogueId? _dialogueId;
    private string? _text;
    private string? _speaker;
    private string _continueLabel;
    private TextKey? _continueTextKey;
    private bool _isContinueClose;
    private IReadOnlyList<int>? _textArguments;

    /// <summary>Creates a dialogue view model for the supplied host.</summary>
    public DialogueViewModel(IGameSessionHost host, ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(localization);
        _host = host;
        _localization = localization;
        _continueLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.DialogueContinue);
        _continueCommand = new RelayCommand(() => Continue(), () => IsActive && _isAwaitingContinuation && !HasChoices);
        _chooseOptionCommand = new RelayCommand<string>(
            optionId => ChooseOption(optionId),
            _ => IsActive && HasChoices);
        ContinueCommand = _continueCommand;
        ChooseOptionCommand = _chooseOptionCommand;
    }

    /// <summary>Whether a dialogue is currently active.</summary>
    public bool IsActive
    {
        get => _isActive;
        private set
        {
            if (_isActive == value)
            {
                return;
            }

            SetProperty(ref _isActive, value, nameof(IsActive));
            RaiseCommandStates();
            _host.OnOverlayStateChanged();
        }
    }

    /// <summary>Identifier of the active dialogue.</summary>
    public DialogueId? DialogueId
    {
        get => _dialogueId;
        private set
        {
            SetProperty(ref _dialogueId, value);
            NotifyPropertyChanged(nameof(DialogueKey));
        }
    }

    /// <summary>String form of the active dialogue identifier for UI bindings.</summary>
    public string? DialogueKey => _dialogueId?.Value;

    /// <summary>Localization key for the current dialogue line.</summary>
    public TextKey? TextKey { get; private set; }

    /// <summary>Localization key for the current speaker.</summary>
    public TextKey? SpeakerKey { get; private set; }

    /// <summary>Resolved text of the current dialogue line.</summary>
    public string? Text
    {
        get => _text;
        private set
        {
            SetProperty(ref _text, value, nameof(Text));
            NotifyPropertyChanged(nameof(HasText));
        }
    }

    /// <summary>Resolved speaker of the current dialogue line.</summary>
    public string? Speaker
    {
        get => _speaker;
        private set => SetProperty(ref _speaker, value);
    }

    /// <summary>Available choices for the active choice node.</summary>
    public ObservableCollection<DialogueOptionViewModel> Options { get; } = [];

    /// <summary>Whether the active node presents choices.</summary>
    public bool HasChoices => Options.Count > 0;

    /// <summary>Whether a dialogue line is currently displayed.</summary>
    public bool HasText => !string.IsNullOrEmpty(Text);

    /// <summary>Localized continue button label.</summary>
    public string ContinueLabel
    {
        get => _continueLabel;
        private set => SetProperty(ref _continueLabel, value);
    }

    /// <summary>Whether the continue action closes a read-only message rather than advancing a conversation.</summary>
    public bool IsContinueClose => _isContinueClose;

    /// <summary>Continues past the current dialogue line.</summary>
    public ICommand ContinueCommand { get; }

    /// <summary>Chooses a dialogue option by its identifier.</summary>
    public ICommand ChooseOptionCommand { get; }

    /// <inheritdoc />
    public override void AttachHandlers()
    {
        base.AttachHandlers();
        if (_isAttached)
        {
            return;
        }

        _localization.LanguageChanged += OnLanguageChanged;
        _isAttached = true;
        RefreshLocalization();
    }

    /// <inheritdoc />
    public override void DetachHandlers()
    {
        if (_isAttached)
        {
            _localization.LanguageChanged -= OnLanguageChanged;
            _isAttached = false;
        }

        base.DetachHandlers();
    }

    /// <summary>Consumes dialogue-related session events.</summary>
    public void ProcessEvent(QuestEvent questEvent)
    {
        ArgumentNullException.ThrowIfNull(questEvent);
        DialogueEventProjector.Process(this, questEvent);
    }

    /// <summary>Continues past the current dialogue line through the session.</summary>
    public InteractionOutcome Continue()
    {
        var outcome = _host.Execute(session => session.ContinueDialogue());
        ReconcileWithSession();
        return outcome;
    }

    /// <summary>Chooses a dialogue option through the session.</summary>
    public InteractionOutcome ChooseOption(string optionId)
    {
        var outcome = _host.Execute(session => session.ChooseDialogueOption(optionId));
        ReconcileWithSession();
        return outcome;
    }

    /// <summary>Rebuilds dialogue state from the active session, used after load.</summary>
    public void SyncFromSession()
    {
        var session = _host.Quest.Session;
        if (session.State.ActiveDialogue is not { } active)
        {
            ResetState();
            return;
        }

        DialogueId = active.Dialogue;
        IsActive = true;
        TextKey = null;
        SpeakerKey = null;
        Text = null;
        Speaker = null;
        Options.Clear();
        _isAwaitingContinuation = false;
        _isContinueClose = false;
        var dialogue = session.Definition.FindDialogue(active.Dialogue);
        var node = dialogue is null ? null : FindNode(dialogue, active.NodeId);
        var canResolve = false;
        switch (node)
        {
            case SayNode say:
                HandleShowLine(say.Text, say.Speaker, say.ContinueText, closeOnContinue: say.CloseOnContinue);
                canResolve = true;
                break;
            case ChoiceNode choice:
                HandleShowChoices(
                    session.Dialogues.GetAvailableChoices(),
                    choice.Text,
                    choice.Speaker);
                canResolve = HasChoices;
                break;
            default:
                NotifyChoiceState();
                break;
        }

        if (canResolve && session.Status == QuestStatus.Running && !session.IsPaused)
        {
            _host.Execute(current => current.Pause(PauseReason.Dialogue));
        }
    }

    internal void RaiseCommandStates()
    {
        _continueCommand.RaiseCanExecuteChanged();
        _chooseOptionCommand.RaiseCanExecuteChanged();
    }

    internal void HandleStartDialogue(DialogueId dialogueId)
    {
        DialogueId = dialogueId;
        IsActive = true;
        TextKey = null;
        SpeakerKey = null;
        Text = null;
        Speaker = null;
        Options.Clear();
        _isAwaitingContinuation = false;
        _isContinueClose = false;
        SetContinueText(null);
        NotifyChoiceState();
        _host.Execute(session => session.Pause(PauseReason.Dialogue));
    }

    internal void HandleShowLine(
        TextKey textKey,
        TextKey? speakerKey,
        TextKey? continueTextKey = null,
        IReadOnlyList<int>? arguments = null,
        bool closeOnContinue = false)
    {
        TextKey = textKey;
        SpeakerKey = speakerKey;
        _textArguments = arguments;
        Text = LocalizationHelper.Resolve(_localization, textKey, arguments);
        Speaker = LocalizationHelper.ResolveNullable(_localization, speakerKey);
        _isContinueClose = closeOnContinue;
        SetContinueText(continueTextKey);
        _isAwaitingContinuation = true;
        Options.Clear();
        NotifyChoiceState();
    }

    internal void HandleShowChoices(
        IReadOnlyList<ChoiceOption> options,
        TextKey? promptTextKey = null,
        TextKey? promptSpeakerKey = null)
    {
        TextKey = promptTextKey;
        SpeakerKey = promptSpeakerKey;
        _textArguments = null;
        Text = promptTextKey is { } textKey
            ? LocalizationHelper.Resolve(_localization, textKey)
            : null;
        Speaker = LocalizationHelper.ResolveNullable(_localization, promptSpeakerKey);
        Options.Clear();
        foreach (var option in options)
        {
            Options.Add(new DialogueOptionViewModel(option.Id, option.Text, _localization));
        }

        _isAwaitingContinuation = false;
        _isContinueClose = false;
        SetContinueText(null);
        NotifyChoiceState();
    }

    internal void HandleEndDialogue()
    {
        if (!IsActive)
        {
            return;
        }

        _host.Execute(session => session.Resume(PauseReason.Dialogue));
        ResetState();
    }

    internal void ResetForSession() => ResetState();

    private void ResetState()
    {
        _isAwaitingContinuation = false;
        IsActive = false;
        DialogueId = null;
        TextKey = null;
        SpeakerKey = null;
        _textArguments = null;
        Text = null;
        Speaker = null;
        Options.Clear();
        _isContinueClose = false;
        SetContinueText(null);
        NotifyChoiceState();
    }

    private void NotifyChoiceState()
    {
        NotifyPropertyChanged(nameof(HasChoices));
        NotifyPropertyChanged(nameof(HasText));
        RaiseCommandStates();
    }

    private void ReconcileWithSession()
    {
        if (!IsActive || _host.Quest.Session.State.ActiveDialogue is not null)
        {
            return;
        }

        _host.Execute(session => session.Resume(PauseReason.Dialogue));
        ResetState();
    }

    private static DialogueNode? FindNode(DialogueDefinition dialogue, string nodeId)
    {
        foreach (var node in dialogue.Nodes)
        {
            if (node.Id == nodeId)
            {
                return node;
            }
        }

        return null;
    }

    private void RefreshLocalization()
    {
        if (TextKey is not null)
        {
            Text = LocalizationHelper.Resolve(_localization, TextKey.Value, _textArguments);
        }

        if (SpeakerKey is not null)
        {
            Speaker = LocalizationHelper.Resolve(_localization, SpeakerKey.Value);
        }

        foreach (var option in Options)
        {
            option.RefreshLocalization(_localization);
        }

        ContinueLabel = LocalizationHelper.Resolve(
            _localization,
            _continueTextKey ?? PresentationTexts.DialogueContinue);
    }

    private void SetContinueText(TextKey? continueTextKey)
    {
        _continueTextKey = continueTextKey;
        NotifyPropertyChanged(nameof(IsContinueClose));
        ContinueLabel = LocalizationHelper.Resolve(
            _localization,
            _continueTextKey ?? PresentationTexts.DialogueContinue);
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();
}
