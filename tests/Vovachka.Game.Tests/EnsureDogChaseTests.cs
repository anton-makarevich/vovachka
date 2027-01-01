using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class EnsureDogChaseTests
{
    private static readonly SequenceId ProbeSequence = new("test.ensure-dog-chase.probe");

    private readonly QuestSession _sut;

    public EnsureDogChaseTests()
    {
        // EnsureDogChase is internal; extract its IQuestEffect from scene content and run it via a probe sequence.
        var world = VovachkaWorld.Create();
        var dogChaseEventId = new SceneEventId($"event.{Scenes.Village.Value}.dog-chase");
        var effect = world.FindScene(Scenes.Village)!
            .Events
            .Single(item => item.Id == dogChaseEventId)
            .Effects!
            .Single();
        _sut = CreateSessionWithProbeEffect(effect);
    }

    [Fact]
    public void Apply_WithoutDogChasingFlag_DoesNotStartPursuit()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromBus;
        _sut.State.Flags.Remove(Flags.DogChasing);
        var dog = _sut.State.Actors[Actors.Dog];
        var originalPosition = dog.Position;

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        dog.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void Apply_WhenDogChasingButDogDead_DoesNotStartPursuit()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromBus;
        _sut.State.Flags.Add(Flags.DogChasing);
        _sut.State.Flags.Add(Flags.DogDead);
        var dog = _sut.State.Actors[Actors.Dog];
        var originalPosition = dog.Position;

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        dog.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void Apply_WhenDogChasingButDogAsleep_DoesNotStartPursuit()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromBus;
        _sut.State.Flags.Add(Flags.DogChasing);
        _sut.State.Flags.Add(Flags.DogAsleep);
        var dog = _sut.State.Actors[Actors.Dog];
        var originalPosition = dog.Position;

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        dog.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void Apply_WhenDogChasingAndAliveAndAwake_PlacesDogAtStartAndStartsPursuit()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromBus;
        _sut.State.Flags.Add(Flags.DogChasing);

        // Act
        var events = RunProbe();

        // Assert
        _sut.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
        events.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == Actors.Dog &&
            item.Scene == Scenes.Village &&
            item.Point == VovachkaChaseValues.DogVillageStart &&
            item.Facing == Facing.Left);
        var dog = _sut.State.Actors[Actors.Dog];
        dog.Scene.ShouldBe(Scenes.Village);
        dog.Position.ShouldBe(VovachkaChaseValues.DogVillageStart);
        dog.Facing.ShouldBe(Facing.Left);
        dog.Visible.ShouldBeTrue();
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
