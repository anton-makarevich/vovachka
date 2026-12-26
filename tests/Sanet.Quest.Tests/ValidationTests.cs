using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Tests.Fixtures;
using Sanet.Quest.Validation;

namespace Sanet.Quest.Tests;

public class ValidationTests
{
    [Fact]
    public void Validate_ToyWorld_HasNoErrors()
    {
        var world = ToyWorld.Create();

        var result = world.Validate();

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_ToyWorld_AllEndingsAreReferencedByEffects()
    {
        var world = ToyWorld.Create();
        var referenced = world.Rules
            .SelectMany(rule => rule.Effects ?? [])
            .OfType<EndGame>()
            .Select(effect => effect.Ending)
            .ToList();

        world.Endings.Select(ending => ending.Id).ShouldBe(referenced, ignoreOrder: true);
    }

    [Fact]
    public void Validate_ToyWorld_AllScenesAreReachableAndAllReferencesResolve()
    {
        var world = ToyWorld.Create();

        var result = world.Validate();
        var reachable = world.SceneGraph.ReachableFrom(ToyWorld.Hall);

        result.IsValid.ShouldBeTrue();
        reachable.ShouldBe(world.Scenes.Select(scene => scene.Id), ignoreOrder: true);
        result.Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.UnknownReference);
    }

    [Fact]
    public void SceneGraph_Neighbours_ReturnsDirectTargetScenesInDeclarationOrder()
    {
        var world = ToyWorld.Create();
        var graph = world.SceneGraph;

        graph.Neighbours(ToyWorld.Hall).ShouldBe([ToyWorld.Yard, ToyWorld.Cellar]);
        graph.Neighbours(ToyWorld.Cellar).ShouldBe([ToyWorld.Hall]);
    }

    [Fact]
    public void SceneGraph_ReachableFrom_AppliesConnectionConditionsWhenStateSupplied()
    {
        var session = ToyWorld.CreateSession();
        var graph = session.Definition.SceneGraph;

        var lockedReach = graph.ReachableFrom(ToyWorld.Hall, session.State);
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        var unlockedReach = graph.ReachableFrom(ToyWorld.Hall, session.State);

        lockedReach.ShouldNotContain(ToyWorld.Cellar);
        unlockedReach.ShouldContain(ToyWorld.Cellar);
        graph.ReachableFrom(ToyWorld.Hall).ShouldContain(ToyWorld.Cellar);
    }

    [Fact]
    public void SceneGraph_FindRoute_RespectsConnectionConditions()
    {
        var session = ToyWorld.CreateSession();
        var graph = session.Definition.SceneGraph;

        var lockedRoute = graph.FindRoute(ToyWorld.Hall, ToyWorld.Cellar, session.State);
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        var unlockedRoute = graph.FindRoute(ToyWorld.Hall, ToyWorld.Cellar, session.State);

        lockedRoute.ShouldBeNull();
        unlockedRoute.ShouldBe([ToyWorld.HallToCellar]);
        graph.FindRoute(ToyWorld.Hall, ToyWorld.Hall, session.State).ShouldBeEmpty();
    }

    [Fact]
    public void Validate_MissingTargetScene_ReturnsUnknownReference()
    {
        var world = ToyWorld.Create();
        var connection = world.FindConnection(ToyWorld.HallToCellar)!;
        var invalid = ToyWorld.ReplaceConnection(
            world,
            ToyWorld.Hall,
            ToyWorld.HallToCellar,
            connection with { To = new SceneId("scene.toy.missing") });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference);
    }

    [Fact]
    public void Validate_MissingTargetSpawn_ReturnsUnknownReference()
    {
        var world = ToyWorld.Create();
        var connection = world.FindConnection(ToyWorld.HallToCellar)!;
        var invalid = ToyWorld.ReplaceConnection(
            world,
            ToyWorld.Hall,
            ToyWorld.HallToCellar,
            connection with { TargetSpawn = new SpawnId("spawn.toy.missing") });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference);
    }

    [Fact]
    public void Validate_DuplicateConnectionId_ReturnsInvalidOrDuplicateId()
    {
        var world = ToyWorld.Create();
        var duplicate = world.FindConnection(ToyWorld.HallToCellar)!;
        var hall = world.FindScene(ToyWorld.Hall)!;
        var invalidHall = hall with { Connections = [.. hall.Connections, duplicate] };
        var invalid = ToyWorld.ReplaceScene(world, invalidHall);

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId);
    }

    [Fact]
    public void Validate_InconsistentReverseLink_ReturnsInconsistentReverseLink()
    {
        var world = ToyWorld.Create();
        var connection = world.FindConnection(ToyWorld.HallToYard)!;
        var invalid = ToyWorld.ReplaceConnection(
            world,
            ToyWorld.Hall,
            ToyWorld.HallToYard,
            connection with { IsBidirectional = true });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InconsistentReverseLink);
    }

    [Fact]
    public void Validate_UnreachableScene_ReturnsUnreachableScene()
    {
        var world = ToyWorld.Create();
        var unused = new SceneDefinition(
            new SceneId("scene.toy.orphan"),
            new TextKey("text.toy.scene.orphan"),
            new SceneExtent(100, 100),
            [new SpawnPointDefinition(new SpawnId("spawn.toy.orphan"), new ScenePoint(50, 50))],
            [],
            [],
            [],
            []);
        var invalid = world with { Scenes = [.. world.Scenes, unused] };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnreachableScene);
    }

    [Fact]
    public void Validate_ChapterStartNotReachableFromPreviousChapter_ReturnsUnreachableChapterStart()
    {
        var world = ToyWorld.Create();
        var chapterStartScene = new SceneDefinition(
            new SceneId("scene.toy.chapter2"),
            new TextKey("text.toy.scene.chapter2"),
            new SceneExtent(100, 100),
            [new SpawnPointDefinition(new SpawnId("spawn.toy.chapter2"), new ScenePoint(50, 50))],
            [],
            [],
            [],
            []);
        var chapters = world.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterTwo
                ? chapter with { StartScene = chapterStartScene.Id, StartSpawn = new SpawnId("spawn.toy.chapter2") }
                : chapter)
            .ToList();
        var invalid = world with
        {
            Scenes = [.. world.Scenes, chapterStartScene],
            Chapters = chapters
        };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnreachableChapterStart);
    }

    [Fact]
    public void Validate_PermanentConditionDeadlock_ReturnsConditionDeadlock()
    {
        var world = ToyWorld.Create();
        var connection = world.FindConnection(ToyWorld.HallToCellar)!;
        var contradictory = new AllOf([new FlagSet(ToyWorld.CellarUnlocked), new FlagClear(ToyWorld.CellarUnlocked)]);
        var invalid = ToyWorld.ReplaceConnection(
            world,
            ToyWorld.Hall,
            ToyWorld.HallToCellar,
            connection with { Conditions = [contradictory] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
    }

    [Fact]
    public void Validate_DuplicateSceneId_ReturnsInvalidOrDuplicateId()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var invalid = world with { Scenes = [.. world.Scenes, hall] };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId);
    }

    [Fact]
    public void Validate_RuleWithUnknownTarget_ReturnsUnknownReference()
    {
        var world = ToyWorld.Create();
        var rule = world.Rules.First(candidate => candidate.Id == ToyWorld.RuleChestLook);
        var invalid = ToyWorld.ReplaceRule(
            world,
            ToyWorld.RuleChestLook,
            rule with { Match = RuleMatch.ForHotspot(new HotspotId("hotspot.toy.missing"), verb: ToyWorld.Look) });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference);
    }

    [Fact]
    public void Validate_MissingFallbackRule_ReturnsMissingFallbackRule()
    {
        var world = ToyWorld.Create();
        var rules = world.Rules
            .Where(rule => rule.Id != ToyWorld.RuleWorldDefault && rule.Id != ToyWorld.RuleChestDefault)
            .ToList();
        var invalid = world with { Rules = rules };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.MissingFallbackRule);
    }

    [Fact]
    public void Validate_MissingTextKey_ReturnsMissingTextKey()
    {
        var world = ToyWorld.Create();
        var items = world.Items
            .Select(item => item.Id == ToyWorld.Key ? item with { Name = new TextKey("") } : item)
            .ToList();
        var invalid = world with { Items = items };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.MissingTextKey);
    }

    [Fact]
    public void SceneGraph_WhenAccessedRepeatedly_ReturnsCachedInstance()
    {
        var world = ToyWorld.Create();

        var first = world.SceneGraph;
        var second = world.SceneGraph;

        first.ShouldBeSameAs(second);
    }

    [Fact]
    public void SceneGraph_AfterWithCopy_RebuildsForModifiedDefinition()
    {
        var world = ToyWorld.Create();
        var originalGraph = world.SceneGraph;
        var hall = world.FindScene(ToyWorld.Hall)!;
        var modifiedHall = hall with
        {
            Connections = hall.Connections.Where(connection => connection.Id == ToyWorld.HallToCellar).ToList()
        };
        var modified = ToyWorld.ReplaceScene(world, modifiedHall);

        var modifiedGraph = modified.SceneGraph;

        modifiedGraph.ShouldNotBeSameAs(originalGraph);
        modified.SceneGraph.ShouldBeSameAs(modifiedGraph);
        modifiedGraph.Neighbours(ToyWorld.Hall).ShouldBe([ToyWorld.Cellar]);
    }

    [Fact]
    public void Validate_SpawnInBlockedArea_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var spawns = hall.SpawnPoints
            .Select(spawn => spawn.Id == ToyWorld.HallStart
                ? spawn with { Position = BlockedPoint }
                : spawn)
            .ToList();
        var invalid = ToyWorld.ReplaceScene(world, hall with { SpawnPoints = spawns });

        AssertInvalidWalkability(invalid);
    }

    [Fact]
    public void Validate_ActorPlacementInBlockedArea_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var placements = hall.InitialActors!
            .Select(placement => placement.Actor == ToyWorld.Cat
                ? placement with { Position = BlockedPoint }
                : placement)
            .ToList();
        var invalid = ToyWorld.ReplaceScene(world, hall with { InitialActors = placements });

        AssertInvalidWalkability(invalid);
    }

    [Fact]
    public void Validate_HotspotApproachPointInBlockedArea_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var hotspots = hall.Hotspots
            .Select(hotspot => hotspot.Id == ToyWorld.Chest
                ? hotspot with { ApproachPoint = BlockedPoint }
                : hotspot)
            .ToList();
        var invalid = ToyWorld.ReplaceScene(world, hall with { Hotspots = hotspots });

        AssertInvalidWalkability(invalid);
    }

    [Fact]
    public void Validate_PlaceActorEffectInBlockedArea_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var rule = world.FindRule(ToyWorld.RuleChestDefault)!;
        var effects = (rule.Effects ?? [])
            .Concat([new PlaceActor(ToyWorld.Cat, ToyWorld.Hall, BlockedPoint)])
            .ToList();
        var invalid = ToyWorld.ReplaceRule(world, ToyWorld.RuleChestDefault, rule with { Effects = effects });

        AssertInvalidWalkability(invalid);
    }

    [Fact]
    public void Validate_MoveActorEffectInBlockedArea_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var rule = world.FindRule(ToyWorld.RuleChestDefault)!;
        var effects = (rule.Effects ?? [])
            .Concat([new MoveActor(ToyWorld.Hero, BlockedPoint)])
            .ToList();
        var invalid = ToyWorld.ReplaceRule(world, ToyWorld.RuleChestDefault, rule with { Effects = effects });

        AssertInvalidWalkability(invalid);
    }

    [Fact]
    public void Validate_SetActorActingEffectWithUnknownActor_ReturnsUnknownReference()
    {
        var world = ToyWorld.Create();
        var rule = world.FindRule(ToyWorld.RuleChestDefault)!;
        var effects = (rule.Effects ?? [])
            .Concat([new SetActorActing(new ActorId("actor.toy.missing"), true)])
            .ToList();
        var invalid = ToyWorld.ReplaceRule(world, ToyWorld.RuleChestDefault, rule with { Effects = effects });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference);
    }

    [Fact]
    public void Validate_SequenceMoveActorInBlockedArea_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var sequence = world.FindSequence(ToyWorld.IntroSequence)!;
        var steps = sequence.Steps
            .Concat([new MoveActorStep(ToyWorld.Hero, BlockedPoint)])
            .ToList();
        var sequences = world.Sequences
            .Select(candidate => candidate.Id == ToyWorld.IntroSequence
                ? candidate with { Steps = steps }
                : candidate)
            .ToList();
        var invalid = world with { Sequences = sequences };

        AssertInvalidWalkability(invalid);
    }

    [Fact]
    public void Validate_DialogueAutoAdvanceCycles_ReturnInvalidDefinition()
    {
        var conditionCycleWorld = ReplaceShopDialogue(
            ToyWorld.Create(),
            new ConditionNode("loop", new FlagSet(ToyWorld.ChapterOneStarted), "loop", "loop"));
        var effectsCycleWorld = ReplaceShopDialogue(
            ToyWorld.Create(),
            new EffectsNode("loop", [new SetFlag(ToyWorld.Secret)], "loop"));

        AssertDialogueCycle(conditionCycleWorld);
        AssertDialogueCycle(effectsCycleWorld);
    }

    [Fact]
    public void Validate_ChapterStartSceneWithoutSpawns_ReturnsInvalidDefinition()
    {
        var invalid = CreateSpawnlessChapterStartWorld();

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("spawn", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_SceneSpriteWithUnknownHotspot_ReturnsUnknownReference()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var sprite = new SceneSpriteDefinition(
            "sprite.toy.unknown-link",
            new ScenePoint(0, 0),
            10,
            10,
            LinkedHotspot: new HotspotId("hotspot.toy.missing"));
        var invalid = ToyWorld.ReplaceScene(world, hall with { Sprites = [sprite] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference);
    }

    [Fact]
    public void Validate_SceneSpriteWithInvalidDimensions_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var sprite = new SceneSpriteDefinition("sprite.toy.invalid", new ScenePoint(0, 0), 0, 10);
        var invalid = ToyWorld.ReplaceScene(world, hall with { Sprites = [sprite] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidDefinition);
    }

    [Theory]
    [InlineData(double.NaN, 10)]
    [InlineData(10, double.NaN)]
    [InlineData(double.PositiveInfinity, 10)]
    [InlineData(10, double.PositiveInfinity)]
    public void Validate_SceneSpriteWithNonFiniteDimensions_ReturnsInvalidDefinition(double width, double height)
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var sprite = new SceneSpriteDefinition("sprite.toy.non-finite", new ScenePoint(0, 0), width, height);
        var invalid = ToyWorld.ReplaceScene(world, hall with { Sprites = [sprite] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidDefinition);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_ChapterWithBlankAmbienceCue_ReturnsInvalidOrDuplicateId(string cue)
    {
        var world = ToyWorld.Create();
        var chapters = world.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterOne
                ? chapter with { AmbienceCue = new AudioCueId(cue) }
                : chapter)
            .ToList();
        var invalid = world with { Chapters = chapters };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidOrDuplicateId &&
            error.Message.Contains("audio cue", StringComparison.Ordinal) &&
            error.TargetId == ToyWorld.ChapterOne.Value);
    }

    [Fact]
    public void Validate_ChapterWithValidAmbienceCue_HasNoErrors()
    {
        var world = ToyWorld.Create();
        var chapters = world.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterOne
                ? chapter with { AmbienceCue = new AudioCueId("audio.toy.chapter.one.ambience") }
                : chapter)
            .ToList();
        var valid = world with { Chapters = chapters };

        var result = valid.Validate();

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
        result.Errors.ShouldBeEmpty();
    }

    private static readonly ScenePoint BlockedPoint = new(350, 450);

    private static QuestDefinition CreateSpawnlessChapterStartWorld()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var chapters = world.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterOne
                ? chapter with { StartSpawn = null }
                : chapter)
            .ToList();
        return ToyWorld.ReplaceScene(
            world with { Chapters = chapters },
            hall with { SpawnPoints = [] });
    }

    private static QuestDefinition ReplaceShopDialogue(QuestDefinition world, params DialogueNode[] nodes)
    {
        var dialogue = world.FindDialogue(ToyWorld.ShopDialogue)!;
        var replacement = dialogue with { EntryNodeId = "loop", Nodes = nodes };
        var dialogues = world.Dialogues
            .Select(candidate => candidate.Id == ToyWorld.ShopDialogue ? replacement : candidate)
            .ToList();
        return world with { Dialogues = dialogues };
    }

    private static void AssertInvalidWalkability(QuestDefinition world)
    {
        var result = world.Validate();
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("walkable", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DialogueSayWithEmptyContinueText_ReturnsMissingTextKey()
    {
        var world = ToyWorld.Create();
        var dialogue = world.FindDialogue(ToyWorld.ShopDialogue)!;
        var nodes = dialogue.Nodes
            .Select(node => node is SayNode say && say.Id == "start"
                ? say with { ContinueText = new TextKey("") }
                : node)
            .ToList();
        var replacement = dialogue with { Nodes = nodes };
        var dialogues = world.Dialogues
            .Select(candidate => candidate.Id == ToyWorld.ShopDialogue ? replacement : candidate)
            .ToList();
        var invalid = world with { Dialogues = dialogues };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.MissingTextKey &&
            error.Message.Contains("continue label", StringComparison.Ordinal));
    }

    private static void AssertDialogueCycle(QuestDefinition world)
    {
        var result = world.Validate();
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("cycle", StringComparison.OrdinalIgnoreCase));
    }
}
