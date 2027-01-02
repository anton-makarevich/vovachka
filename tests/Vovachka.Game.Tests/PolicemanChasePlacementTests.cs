using Sanet.Quest.Core;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class PolicemanChasePlacementTests
{
    private readonly QuestSession _sut;

    public PolicemanChasePlacementTests()
    {
        // PolicemanChasePlacement is internal; exercise it through QuestSession running Sequences.PolicemanChase.
        _sut = Act1TestDriver.NewSession();
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenHeroActorMissing_DoesNotPlacePoliceman()
    {
        // Arrange
        var policeman = _sut.State.Actors[Actors.Policeman];
        var originalScene = policeman.Scene;
        var originalPosition = policeman.Position;
        _sut.State.Actors.Remove(_sut.State.Hero);

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        events.OfType<PlaceActorEvent>().ShouldNotContain(item => item.Actor == Actors.Policeman);
        policeman.Scene.ShouldBe(originalScene);
        policeman.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenPolicemanActorMissing_DoesNotEmitPlacement()
    {
        // Arrange
        _sut.State.Actors.Remove(Actors.Policeman);

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        events.OfType<PlaceActorEvent>().ShouldNotContain(item => item.Actor == Actors.Policeman);
        _sut.State.Actors.ShouldNotContainKey(Actors.Policeman);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenCurrentSceneNotInDefinition_DoesNotPlacePoliceman()
    {
        // Arrange
        var policeman = _sut.State.Actors[Actors.Policeman];
        var originalScene = policeman.Scene;
        var originalPosition = policeman.Position;
        _sut.State.CurrentScene = new SceneId("scene.nonexistent");

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        events.OfType<PlaceActorEvent>().ShouldNotContain(item => item.Actor == Actors.Policeman);
        policeman.Scene.ShouldBe(originalScene);
        policeman.Position.ShouldBe(originalPosition);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenSpawnUnknownAndHeroEntryRecorded_UsesHeroEntryEdge()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.ShopExterior;
        _sut.State.CurrentSpawn = Spawns.StreetFromHall;
        _sut.State.HeroState.Position = new ScenePoint(5, 600);
        _sut.State.HeroState.Entry = new SceneEntry(SceneEdge.Right, new ScenePoint(1060, 640));

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.ShopExterior);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanRightAnchor);
        placed.Facing.ShouldBe(Facing.Left);
        var policeman = _sut.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanRightAnchor);
        policeman.Facing.ShouldBe(Facing.Left);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenSpawnUnknownAndHeroEntryMissing_ResolvesEdgeFromHeroPosition()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Street;
        _sut.State.CurrentSpawn = Spawns.ShopExteriorFromStreet;
        _sut.State.HeroState.Entry = null;
        _sut.State.HeroState.Position = new ScenePoint(5, 400);

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Street);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        placed.Facing.ShouldBe(Facing.Right);
        var policeman = _sut.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.Street);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenRecordedTransitionMatchesCurrentScene_UsesRecordedEntryOverSpawn()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromBus;
        _sut.State.HeroState.Position = new ScenePoint(900, 600);
        _sut.State.HeroState.RecordSceneTransition(new SceneTransition(
            Scenes.BekishYard,
            new ScenePoint(900, 600),
            Scenes.Village,
            new SceneEntry(SceneEdge.Right, new ScenePoint(1067, 667))));

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Village);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanRightAnchor);
        placed.Facing.ShouldBe(Facing.Left);
        var policeman = _sut.State.Actors[Actors.Policeman];
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanRightAnchor);
        policeman.Facing.ShouldBe(Facing.Left);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenHeroEntryExistsWithoutTransition_UsesHeroEntryOverSpawn()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.ShopExterior;
        _sut.State.CurrentSpawn = Spawns.ShopExteriorFromStreet;
        _sut.State.HeroState.LastSceneTransition = null;
        _sut.State.HeroState.Entry = new SceneEntry(SceneEdge.Right, new ScenePoint(1060, 640));

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.ShopExterior);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanRightAnchor);
        placed.Facing.ShouldBe(Facing.Left);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenRecordedTransitionIsForOtherScene_FallsBackToCurrentSpawnEntry()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromGrandfatherYard;
        _sut.State.HeroState.RecordSceneTransition(new SceneTransition(
            Scenes.Village,
            new ScenePoint(900, 600),
            Scenes.BekishYard,
            new SceneEntry(SceneEdge.Right, new ScenePoint(1067, 667))));

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Village);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        placed.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenHeroEntryMissing_UsesCurrentSpawnEntry()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromGrandfatherYard;
        _sut.State.HeroState.Position = new ScenePoint(900, 600);
        _sut.State.HeroState.Entry = null;
        _sut.State.HeroState.LastSceneTransition = null;
        var expectedPlacementPoint = VovachkaChaseValues.PolicemanLeftAnchor;

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Village);
        placed.Point.ShouldBe(expectedPlacementPoint);
        placed.Facing.ShouldBe(Facing.Right);
        var policeman = _sut.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.Village);
        policeman.Position.ShouldBe(expectedPlacementPoint);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenHeroEntryEdgeIsUndefined_FallsBackToLeftAnchorFacingRight()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.ShopExterior;
        _sut.State.CurrentSpawn = Spawns.ShopExteriorFromStreet;
        _sut.State.HeroState.LastSceneTransition = null;
        _sut.State.HeroState.Entry = new SceneEntry((SceneEdge)99, new ScenePoint(500, 400));

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.ShopExterior);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        placed.Facing.ShouldBe(Facing.Right);
        var policeman = _sut.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenEntryEdgeIsUnrecognized_UsesPolicemanDefaultPositionFacingRight()
    {
        // Arrange
        _sut.State.CurrentScene = Scenes.Village;
        _sut.State.CurrentSpawn = Spawns.VillageFromBus;
        _sut.State.HeroState.LastSceneTransition = null;
        _sut.State.HeroState.Entry = new SceneEntry((SceneEdge)99, new ScenePoint(603, 725));

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Village);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        placed.Facing.ShouldBe(Facing.Right);
        var policeman = _sut.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.Village);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenHeroEntryEdgeIsUnknown_UsesPolicemanDefaultPositionFacingRight()
    {
        // Arrange
        var entryPoint = new ScenePoint(520, 400);
        _sut.State.CurrentScene = Scenes.Street;
        _sut.State.HeroState.LastSceneTransition = null;
        _sut.State.HeroState.Entry = new SceneEntry((SceneEdge)99, entryPoint);

        // Act
        var events = RunPolicemanChasePlacement();

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Street);
        placed.Point.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        placed.Facing.ShouldBe(Facing.Right);
        var policeman = _sut.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.Street);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenHeroEntryEdgeIsUnknown_UsesConfiguredDefaultPosition()
    {
        // Arrange
        var defaultPosition = new ScenePoint(250, 698);
        var definition = VovachkaWorld.Create();
        var session = new QuestSession(
            definition with
            {
                Actors = definition.Actors
                    .Select(actor => actor.Id == Actors.Policeman
                        ? actor with { DefaultPosition = defaultPosition }
                        : actor)
                    .ToArray()
            },
            new QuestClock(Act1TestDriver.FixedNow));
        Act1TestDriver.DismissIntro(session);
        var entryPoint = new ScenePoint(520, 400);
        session.State.CurrentScene = Scenes.Street;
        session.State.HeroState.LastSceneTransition = null;
        session.State.HeroState.Entry = new SceneEntry((SceneEdge)99, entryPoint);

        // Act
        var events = RunPolicemanChasePlacement(session);

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Street);
        placed.Point.ShouldBe(defaultPosition);
        placed.Facing.ShouldBe(Facing.Right);
        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.Street);
        policeman.Position.ShouldBe(defaultPosition);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void PlaceAtHeroEntry_WhenHeroEntryEdgeIsUnknownAndPolicemanHasNoDefaultPosition_UsesEntryPoint()
    {
        // Arrange
        var definition = VovachkaWorld.Create();
        var session = new QuestSession(
            definition with
            {
                Actors = definition.Actors
                    .Select(actor => actor.Id == Actors.Policeman
                        ? actor with { DefaultPosition = null }
                        : actor)
                    .ToArray()
            },
            new QuestClock(Act1TestDriver.FixedNow));
        Act1TestDriver.DismissIntro(session);
        var entryPoint = new ScenePoint(520, 400);
        session.State.CurrentScene = Scenes.Street;
        session.State.HeroState.LastSceneTransition = null;
        session.State.HeroState.Entry = new SceneEntry((SceneEdge)99, entryPoint);

        // Act
        var events = RunPolicemanChasePlacement(session);

        // Assert
        var placed = events.OfType<PlaceActorEvent>().Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.Street);
        placed.Point.ShouldBe(entryPoint);
        placed.Facing.ShouldBe(Facing.Right);
        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.Street);
        policeman.Position.ShouldBe(entryPoint);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    private List<QuestEvent> RunPolicemanChasePlacement() => RunPolicemanChasePlacement(_sut);

    private static List<QuestEvent> RunPolicemanChasePlacement(QuestSession session)
    {
        // Keep the follow-up pursuit step inert so only step 0 placement effects apply.
        if (session.State.Actors.TryGetValue(session.State.Hero, out var hero))
        {
            hero.Visible = false;
        }
        session.State.ActiveSequences.Clear();
        session.State.ActiveSequences[Sequences.PolicemanChase] = new ActiveSequenceState
        {
            Id = Sequences.PolicemanChase,
            Scope = SequenceScope.Chapter
        };
        return session.Update(TimeSpan.Zero).ToList();
    }
}
