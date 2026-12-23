using System.Collections.ObjectModel;
using System.Windows.Input;
using Sanet.Localization;
using Sanet.MVVM.Core.ViewModels;
using Sanet.Quest;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Non-blocking message queue and history for session messages.</summary>
public sealed class MessageLogViewModel : BaseViewModel
{
    private readonly ILocalizationService _localization;
    private readonly Queue<MessageLogEntry> _pending = new();
    private readonly RelayCommand _advanceCommand;
    private readonly RelayCommand _continueCommand;
    private readonly RelayCommand _skipCommand;
    private bool _isAttached;
    private MessageLogEntry? _currentMessage;
    private string _advanceLabel;
    private string _continueLabel;
    private string _skipLabel;

    /// <summary>Creates a message log using the supplied localization service.</summary>
    public MessageLogViewModel(ILocalizationService localization)
    {
        ArgumentNullException.ThrowIfNull(localization);
        _localization = localization;
        _advanceLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MessageAdvance);
        _continueLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MessageContinue);
        _skipLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MessageSkip);
        _advanceCommand = new RelayCommand(Advance, () => HasMessage);
        _continueCommand = new RelayCommand(Advance, () => HasMessage);
        _skipCommand = new RelayCommand(Skip, () => HasMessage);
        AdvanceCommand = _advanceCommand;
        ContinueCommand = _continueCommand;
        SkipCommand = _skipCommand;
    }

    /// <summary>All messages received in arrival order.</summary>
    public ObservableCollection<MessageLogEntry> History { get; } = [];

    /// <summary>Message currently shown to the player, if any.</summary>
    public MessageLogEntry? CurrentMessage
    {
        get => _currentMessage;
        private set
        {
            SetProperty(ref _currentMessage, value, nameof(CurrentMessage));
            NotifyPropertyChanged(nameof(CurrentText));
            NotifyPropertyChanged(nameof(CurrentSpeaker));
            NotifyPropertyChanged(nameof(HasMessage));
            RaiseCommandStates();
        }
    }

    /// <summary>Resolved text of the current message.</summary>
    public string? CurrentText => CurrentMessage?.Text;

    /// <summary>Resolved speaker of the current message, when present.</summary>
    public string? CurrentSpeaker => CurrentMessage?.Speaker;

    /// <summary>Whether a message is currently displayed.</summary>
    public bool HasMessage => CurrentMessage is not null;

    /// <summary>Localized advance button label.</summary>
    public string AdvanceLabel
    {
        get => _advanceLabel;
        private set => SetProperty(ref _advanceLabel, value);
    }

    /// <summary>Localized continue button label.</summary>
    public string ContinueLabel
    {
        get => _continueLabel;
        private set => SetProperty(ref _continueLabel, value);
    }

    /// <summary>Localized skip button label.</summary>
    public string SkipLabel
    {
        get => _skipLabel;
        private set => SetProperty(ref _skipLabel, value);
    }

    /// <summary>Advances to the next queued message or clears the current message.</summary>
    public ICommand AdvanceCommand { get; }

    /// <summary>Continues past the current message (alias of <see cref="AdvanceCommand"/>).</summary>
    public ICommand ContinueCommand { get; }

    /// <summary>Skips the current message and all queued messages.</summary>
    public ICommand SkipCommand { get; }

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

    /// <summary>Consumes a session event, enqueueing message events.</summary>
    public void ProcessEvent(QuestEvent questEvent)
    {
        ArgumentNullException.ThrowIfNull(questEvent);
        if (questEvent is ShowMessageEvent message)
        {
            AddMessage(message.Text, message.Speaker);
        }
    }

    /// <summary>Advances to the next queued message or clears the current message.</summary>
    public void Advance()
    {
        if (CurrentMessage is null)
        {
            return;
        }

        CurrentMessage = _pending.Count > 0 ? _pending.Dequeue() : null;
    }

    /// <summary>Clears the current message and discards all queued messages.</summary>
    public void Skip()
    {
        _pending.Clear();
        CurrentMessage = null;
    }

    /// <summary>Clears the message history, queue, and current message.</summary>
    public void Clear()
    {
        _pending.Clear();
        History.Clear();
        CurrentMessage = null;
    }

    private void AddMessage(TextKey textKey, TextKey? speakerKey)
    {
        var entry = new MessageLogEntry(textKey, speakerKey, _localization);
        History.Add(entry);
        _pending.Enqueue(entry);
        if (CurrentMessage is null)
        {
            CurrentMessage = _pending.Dequeue();
        }
    }

    private void RaiseCommandStates()
    {
        _advanceCommand.RaiseCanExecuteChanged();
        _continueCommand.RaiseCanExecuteChanged();
        _skipCommand.RaiseCanExecuteChanged();
    }

    private void RefreshLocalization()
    {
        foreach (var entry in History)
        {
            entry.RefreshLocalization(_localization);
        }

        AdvanceLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MessageAdvance);
        ContinueLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MessageContinue);
        SkipLabel = LocalizationHelper.Resolve(_localization, PresentationTexts.MessageSkip);
        NotifyPropertyChanged(nameof(CurrentText));
        NotifyPropertyChanged(nameof(CurrentSpeaker));
    }

    private void OnLanguageChanged(object? sender, EventArgs e) => RefreshLocalization();
}
