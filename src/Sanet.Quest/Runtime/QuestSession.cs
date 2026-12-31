using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Persistence;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Mutable runtime facade for a quest definition.</summary>
/// <remarks>
/// <see cref="QuestSession"/> is the engine's internal composition root: it wires and owns the
/// session-scoped runtime collaborators (movement, navigation, dialogue, sequences, resolver and
/// flow controllers) for one quest world. Callers use the session surface and content extension
/// points (<see cref="IQuestCondition"/> and <see cref="IQuestEffect"/>) rather than substituting
/// those internal collaborators.
/// </remarks>
public sealed class QuestSession
{
    private readonly QuestDefinition _definition;
    private readonly QuestClock _clock;
    private readonly IQuestPresenter? _presenter;
    private readonly List<PauseReason> _pauseReasons = [];
    private QuestState _state;
    private QuestStatus _status = QuestStatus.Running;

    /// <summary>Starts a new session at the first chapter.</summary>
    public QuestSession(QuestDefinition definition)
        : this(definition, new QuestClock(), null)
    {
    }

    /// <summary>Starts a new session with an explicit clock and optional presenter.</summary>
    /// <remarks>Constructs the engine-owned runtime collaborators for the supplied definition.</remarks>
    public QuestSession(QuestDefinition definition, QuestClock clock, IQuestPresenter? presenter = null)
    {
        _definition = definition ?? throw new ArgumentNullException(nameof(definition));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _presenter = presenter;
        _state = SessionBootstrapper.CreateState(definition);
        Movement = new MovementService(definition);
        Navigation = new SceneNavigationService(this);
        Dialogues = new DialogueRunner(this);
        Sequences = new SequenceRunner(this);
        Resolver = new InteractionResolver(this);
        Actors = new QuestActorOperations(this);
        Flow = new QuestFlowController(this);
        Chapters = new QuestChapterController(this);
        StartupEvents = SessionBootstrapper.ApplyStartEffects(this, definition);
        PresentEvents(StartupEvents);
    }

    /// <summary>Quest world definition.</summary>
    public QuestDefinition Definition => _definition;

    /// <summary>Current mutable quest state.</summary>
    public QuestState State => _state;

    /// <summary>Session clock.</summary>
    public QuestClock Clock => _clock;

    /// <summary>Session status.</summary>
    public QuestStatus Status => _status;

    /// <summary>Whether movement or a sequence is currently busy.</summary>
    public bool IsBusy =>
        Actors.HasPendingInteraction ||
        BlockingSequenceEvaluator.HasBlockingSequence(_definition, _state) ||
        _state.ActiveDialogue is not null ||
        Actors.IsHeroMoving();

    /// <summary>Whether new interaction input is locked.</summary>
    public bool InputLocked => IsPaused || IsBusy;

    /// <summary>Whether one or more pause reasons are active.</summary>
    public bool IsPaused => _pauseReasons.Count > 0;

    /// <summary>Events produced by initial chapter start effects when the session was created.</summary>
    public IReadOnlyList<QuestEvent> StartupEvents { get; private set; }

    /// <summary>Movement service.</summary>
    public MovementService Movement { get; }

    /// <summary>Scene navigation service.</summary>
    public SceneNavigationService Navigation { get; }

    /// <summary>Dialogue runner.</summary>
    public DialogueRunner Dialogues { get; }

    /// <summary>Sequence runner.</summary>
    public SequenceRunner Sequences { get; }

    /// <summary>Interaction resolver.</summary>
    public InteractionResolver Resolver { get; }

    internal QuestActorOperations Actors { get; }

    internal QuestFlowController Flow { get; }

    internal QuestChapterController Chapters { get; }

    /// <summary>Resolves an interaction request.</summary>
    public InteractionOutcome Interact(InteractionRequest request) => Resolver.Resolve(request);

    /// <summary>Walks the hero to a scene point.</summary>
    public InteractionOutcome WalkTo(ScenePoint point) => Resolver.WalkTo(point);

    /// <summary>Chooses an option in the active dialogue choice node.</summary>
    public InteractionOutcome ChooseDialogueOption(string optionId) => Dialogues.Choose(optionId);

    /// <summary>Continues past the current dialogue line.</summary>
    public InteractionOutcome ContinueDialogue() => Dialogues.Continue();

    /// <summary>Enters a scene and spawn directly.</summary>
    public InteractionOutcome EnterScene(SceneId scene, SpawnId spawn) =>
        Navigation.EnterScene(scene, spawn, SceneNavigationCause.Scripted);

    /// <summary>Pushes a pause reason.</summary>
    public InteractionOutcome Pause(PauseReason reason)
    {
        Flow.BeginCommand();
        if (_status == QuestStatus.Ended)
        {
            return CompleteOutcome([], false, "game ended");
        }

        if (reason is not (PauseReason.Inventory or PauseReason.Dialogue or PauseReason.Menu or PauseReason.Cutscene))
        {
            return CompleteOutcome([], false, "unknown pause reason");
        }

        _pauseReasons.Add(reason);
        return CompleteOutcome([], true);
    }

    /// <summary>Removes one matching pause reason.</summary>
    public InteractionOutcome Resume(PauseReason reason)
    {
        Flow.BeginCommand();
        for (var index = _pauseReasons.Count - 1; index >= 0; index--)
        {
            if (_pauseReasons[index] == reason)
            {
                _pauseReasons.RemoveAt(index);
                return CompleteOutcome([], true);
            }
        }

        return CompleteOutcome([], false, "pause reason is not active");
    }

    /// <summary>Advances movement and sequences, returning timed events.</summary>
    public IReadOnlyList<QuestEvent> Update(TimeSpan delta)
    {
        if (delta < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(delta), "Delta cannot be negative.");
        }

        var events = new List<QuestEvent>();
        if (IsPaused || _status == QuestStatus.Ended)
        {
            PresentEvents(events);
            return events;
        }

        _clock.Advance(delta);
        events.AddRange(Movement.Update(_state, delta));
        Actors.ApplyPendingArrival(events);
        if (_status != QuestStatus.Ended)
        {
            Sequences.UpdateInternal(delta, events);
        }

        PresentEvents(events);
        return events;
    }

    /// <summary>Creates a serialisable snapshot of current state.</summary>
    public SaveGame CreateSave() => SessionSnapshotService.Create(_state, _clock);

    /// <summary>Restores a snapshot or throws a typed validation exception.</summary>
    public void Restore(SaveGame save)
    {
        if (!TryRestore(save, out var error))
        {
            throw new SaveGameValidationException(error!);
        }
    }

    /// <summary>Validates and restores a snapshot without throwing on validation errors.</summary>
    public bool TryRestore(SaveGame save, out SaveGameValidationError? error)
    {
        if (!SessionSnapshotService.TryRead(_definition, save, out var restoredState, out error))
        {
            return false;
        }

        _state = restoredState!;
        QuestStateInitializer.AddMissingActors(_definition, _state);
        StartupEvents = [];
        _pauseReasons.Clear();
        Flow.ResetAfterRestore(_state);
        Dialogues.DiscardUnresolvableRestoredDialogue();
        _status = _state.Ending is not null ? QuestStatus.Ended : QuestStatus.Running;
        _clock.SetUtcNow(save.SavedAtUtc);
        return true;
    }

    internal void SetStatus(QuestStatus status) => _status = status;

    internal InteractionOutcome CompleteOutcome(
        IReadOnlyList<QuestEvent> events,
        bool accepted,
        string? rejectionReason = null)
    {
        var pendingSequence = Flow.GetPendingSequence(_state);
        var outcome = new InteractionOutcome(events, _status, InputLocked, pendingSequence)
        {
            Accepted = accepted,
            RejectionReason = rejectionReason
        };
        PresentEvents(events);
        _presenter?.Present(outcome);
        return outcome;
    }

    private void PresentEvents(IReadOnlyList<QuestEvent> events)
    {
        if (_presenter is null)
        {
            return;
        }

        foreach (var questEvent in events)
        {
            _presenter.Present(questEvent);
        }
    }
}
