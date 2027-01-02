using Sanet.Quest.Core;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Coordinates effects, scene events, sequences, rules and navigation passthroughs.</summary>
internal sealed class QuestFlowController
{
    private readonly QuestSession _session;
    private long _sceneChangeEpoch;
    private long _nextSequenceOrder = 1;
    private SequenceId? _lastStartedSequence;

    internal QuestFlowController(QuestSession session)
    {
        _session = session;
    }

    internal long SceneChangeEpoch => _sceneChangeEpoch;

    internal void IncrementSceneChangeEpoch() => _sceneChangeEpoch++;

    internal void BeginCommand() => _lastStartedSequence = null;

    internal SequenceId? GetPendingSequence(QuestState state) =>
        _lastStartedSequence is not null && state.ActiveSequences.ContainsKey(_lastStartedSequence.Value)
            ? _lastStartedSequence
            : null;

    internal void ResetAfterRestore(QuestState state)
    {
        _lastStartedSequence = null;
        _nextSequenceOrder = 1;
        foreach (var sequence in state.ActiveSequences.Values)
        {
            if (sequence.StartOrder >= _nextSequenceOrder)
            {
                _nextSequenceOrder = sequence.StartOrder + 1;
            }
        }
    }

    internal bool EvaluateConditions(IReadOnlyList<IQuestCondition>? conditions) =>
        QuestConditionEvaluator.EvaluateAll(_session.Definition, _session.State, conditions);

    internal bool EvaluateCondition(IQuestCondition? condition) =>
        QuestConditionEvaluator.Evaluate(_session.Definition, _session.State, condition);

    internal void ApplyEffects(IReadOnlyList<IQuestEffect>? effects, List<QuestEvent> events) =>
        QuestEffectRunner.Apply(_session.Definition, _session.State, _session, effects, events);

    internal void NavigateConnection(
        SceneConnectionId connection,
        List<QuestEvent> events,
        SceneNavigationCause cause = SceneNavigationCause.PlayerExit) =>
        _session.Navigation.NavigateInternal(connection, cause, events);

    internal void NavigateTo(
        SceneId scene,
        SpawnId spawn,
        SceneTransitionStyle style,
        SceneNavigationCause cause,
        List<QuestEvent> events) =>
        _session.Navigation.NavigateToInternal(scene, spawn, style, cause, events);

    internal void RunSceneEvents(SceneId sceneId, SceneEventKind kind, List<QuestEvent> events)
    {
        var scene = _session.Definition.FindScene(sceneId);
        if (scene is null)
        {
            return;
        }

        var epoch = _sceneChangeEpoch;
        foreach (var sceneEvent in scene.Events)
        {
            if (sceneEvent.Kind != kind || !EvaluateConditions(sceneEvent.Conditions))
            {
                continue;
            }

            ApplyEffects(sceneEvent.Effects, events);
            if (HasSceneBoundaryChanged(epoch))
            {
                return;
            }

            if (sceneEvent.Sequence is not null)
            {
                StartSequence(sceneEvent.Sequence.Value, events);
            }

            if (HasSceneBoundaryChanged(epoch))
            {
                return;
            }
        }
    }

    internal void StartDialogue(DialogueId dialogue, List<QuestEvent> events) =>
        _session.Dialogues.StartInternal(dialogue, events);

    internal void StartSequence(SequenceId sequenceId, List<QuestEvent> events)
    {
        if (_session.Status == QuestStatus.Ended)
        {
            return;
        }

        var sequence = _session.Definition.FindSequence(sequenceId);
        if (sequence is null)
        {
            return;
        }

        _session.Sequences.ClearPursuitForSequence(sequenceId, clearMovement: true);
        _session.State.ActiveSequences[sequenceId] = new ActiveSequenceState
        {
            Id = sequenceId,
            Scope = sequence.Scope,
            OriginScene = _session.State.CurrentScene,
            StartOrder = _nextSequenceOrder++
        };
        _lastStartedSequence = sequenceId;
    }

    internal void RunRule(RuleId ruleId, QuestEffectContext context)
    {
        var rule = _session.Definition.FindRule(ruleId);
        if (rule?.Effects is null || !EvaluateConditions(rule.Conditions))
        {
            return;
        }

        foreach (var effect in rule.Effects)
        {
            if (effect is not null)
            {
                context.Apply(effect);
            }
        }
    }

    private bool HasSceneBoundaryChanged(long epoch) =>
        _session.Status == QuestStatus.Ended || _sceneChangeEpoch != epoch;
}
