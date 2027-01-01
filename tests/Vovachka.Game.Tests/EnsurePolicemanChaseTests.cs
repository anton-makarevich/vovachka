using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class EnsurePolicemanChaseTests
{
    private static readonly SequenceId ProbeSequence = new("test.ensure-policeman-chase.probe");

    private readonly QuestSession _sut;

    public EnsurePolicemanChaseTests()
    {
        // EnsurePolicemanChase is internal; extract its IQuestEffect from alarm sequence content and run it via a probe sequence.
        var world = VovachkaWorld.Create();
        var alarmDelay = world.FindSequence(Sequences.AlarmDelay)!;
        var effectStep = alarmDelay.Steps.OfType<ApplyEffectsStep>().Last();
        var effect = effectStep.Effects.Last();
        _sut = CreateSessionWithProbeEffect(effect);
    }

    [Fact]
    public void Apply_WithoutAlarmActiveFlag_DoesNotStartPolicemanChase()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Street;
        _sut.State.CurrentSpawn = Spawns.StreetFromHall;
        _sut.State.Flags.Remove(Flags.AlarmActive);

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.PolicemanChase);
    }

    [Fact]
    public void Apply_WithAlarmActiveFlagInSupportedScene_StartsPolicemanChase()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Street;
        _sut.State.CurrentSpawn = Spawns.StreetFromHall;
        _sut.State.Flags.Add(Flags.AlarmActive);

        // Act
        RunProbe();

        // Assert
        _sut.State.ActiveSequences.ShouldContainKey(Sequences.PolicemanChase);
    }

    private static QuestSession CreateSessionWithProbeEffect(IQuestEffect effect)
    {
        var world = VovachkaWorld.Create();
        var definition = world with
        {
            Sequences = world.Sequences
                .Append(new SequenceDefinition(
                    ProbeSequence,
                    SequenceScope.Scene,
                    [new ApplyEffectsStep([effect])],
                    LocksInput: false))
                .ToList()
        };
        var session = new QuestSession(definition, new QuestClock(Act1TestDriver.FixedNow));
        Act1TestDriver.DismissIntro(session);
        return session;
    }

    private List<QuestEvent> RunProbe()
    {
        _sut.State.ActiveSequences.Clear();
        _sut.State.ActiveSequences[ProbeSequence] = new ActiveSequenceState
        {
            Id = ProbeSequence,
            Scope = SequenceScope.Scene
        };
        return _sut.Update(TimeSpan.Zero).ToList();
    }
}
