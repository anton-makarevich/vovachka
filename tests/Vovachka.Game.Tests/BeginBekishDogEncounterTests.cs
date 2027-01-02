using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class BeginBekishDogEncounterTests
{
    private static readonly SequenceId ProbeSequence = new("test.bekish-dog-encounter.probe");

    private readonly QuestSession _sut;

    public BeginBekishDogEncounterTests()
    {
        // BeginBekishDogEncounter is internal; extract its IQuestEffect from world content and run it via a probe sequence.
        var world = VovachkaWorld.Create();
        var encounterEffect = world.FindScene(Scenes.BekishYard)!
            .Events
            .Single(item => item.Id == SceneEvents.BekishYardDogEnter)
            .Effects!
            .Single();
        _sut = CreateSessionWithProbeEffect(encounterEffect);
    }

    [Fact]
    public void Apply_WhenCurrentSceneIsNotBekishYard_DoesNotStartEncounter()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromBekishYard;
        var dog = _sut.State.Actors[Actors.Dog];
        var originalScene = dog.Scene;
        var originalPosition = dog.Position;

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.DogChaseBekishYard);
        dog.Scene.ShouldBe(originalScene);
        dog.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void Apply_WhenDogIsDead_DoesNotStartEncounter()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.BekishYard;
        _sut.State.CurrentSpawn = Spawns.BekishYardFromVillage;
        _sut.State.Flags.Add(Flags.DogDead);
        var dog = _sut.State.Actors[Actors.Dog];
        var originalScene = dog.Scene;
        var originalPosition = dog.Position;

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.DogChaseBekishYard);
        dog.Scene.ShouldBe(originalScene);
        dog.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void Apply_WhenDogIsAsleep_DoesNotStartEncounter()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.BekishYard;
        _sut.State.CurrentSpawn = Spawns.BekishYardFromVillage;
        _sut.State.Flags.Add(Flags.DogAsleep);
        var dog = _sut.State.Actors[Actors.Dog];
        var originalScene = dog.Scene;
        var originalPosition = dog.Position;

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.DogChaseBekishYard);
        dog.Scene.ShouldBe(originalScene);
        dog.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void Apply_WhenDogChasingFlagAlreadySet_DoesNotStartEncounter()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.BekishYard;
        _sut.State.CurrentSpawn = Spawns.BekishYardFromVillage;
        _sut.State.Flags.Add(Flags.DogChasing);
        var dog = _sut.State.Actors[Actors.Dog];
        var originalScene = dog.Scene;
        var originalPosition = dog.Position;

        // Act
        var events = RunProbe();

        // Assert
        events.ShouldBeEmpty();
        _sut.State.ActiveSequences.ShouldNotContainKey(Sequences.DogChaseBekishYard);
        dog.Scene.ShouldBe(originalScene);
        dog.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void Apply_WhenBekishYardEnteredAndDogAvailable_PlacesDogAndStartsDelayedEncounter()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.BekishYard;
        _sut.State.CurrentSpawn = Spawns.BekishYardFromVillage;

        // Act
        var events = RunProbe();

        // Assert
        _sut.State.ActiveSequences.ShouldContainKey(Sequences.DogChaseBekishYard);
        events.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == Actors.Dog &&
            item.Scene == Scenes.BekishYard &&
            item.Point == VovachkaChaseValues.DogBekishStart &&
            item.Facing == Facing.Left);
        var dog = _sut.State.Actors[Actors.Dog];
        dog.Scene.ShouldBe(Scenes.BekishYard);
        dog.Position.ShouldBe(VovachkaChaseValues.DogBekishStart);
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
