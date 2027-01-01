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

    [Fact]
    public void Validate_SceneSpriteWithInvalidAnimation_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var sprite = new SceneSpriteDefinition(
            "sprite.toy.invalid-animation",
            new ScenePoint(0, 0),
            10,
            10,
            FrameKeys: ["frame.one", " "],
            FrameDuration: TimeSpan.Zero);
        var invalid = ToyWorld.ReplaceScene(world, hall with { Sprites = [sprite] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("empty animation frame asset key", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("positive animation frame duration", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SceneSpriteWithFrameDurationButNoFrameKeys_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var sprite = new SceneSpriteDefinition(
            "sprite.toy.duration-without-frames",
            new ScenePoint(0, 0),
            10,
            10,
            FrameDuration: TimeSpan.FromSeconds(1));
        var invalid = ToyWorld.ReplaceScene(world, hall with { Sprites = [sprite] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("animation duration without frame keys", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SceneSpriteWithEmptyFrameKeys_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var sprite = new SceneSpriteDefinition(
            "sprite.toy.empty-animation",
            new ScenePoint(0, 0),
            10,
            10,
            FrameKeys: [],
            FrameDuration: TimeSpan.FromSeconds(1));
        var invalid = ToyWorld.ReplaceScene(world, hall with { Sprites = [sprite] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("has no animation frames", StringComparison.Ordinal));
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

    [Fact]
    public void Validate_ConnectionVariableBoundConflicts_ReturnConditionDeadlock()
    {
        var rangeConflict = WithCellarConditions(
            ToyWorld.Create(),
            new VariableAtLeast(ToyWorld.Money, 5),
            new VariableAtMost(ToyWorld.Money, 3));
        var equalityConflict = WithCellarConditions(
            ToyWorld.Create(),
            new VariableEquals(ToyWorld.Money, 1),
            new VariableEquals(ToyWorld.Money, 2));

        rangeConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        equalityConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
    }

    [Fact]
    public void Validate_ConnectionItemVariableBoundConflicts_ReturnConditionDeadlock()
    {
        var itemVariable = new VariableId("variable.toy.item.charge");
        var rangeConflict = WithCellarConditions(
            ToyWorld.Create(),
            new ItemVariableAtLeast(ToyWorld.Coin, itemVariable, 5),
            new ItemVariableAtMost(ToyWorld.Coin, itemVariable, 3));
        var equalityConflict = WithCellarConditions(
            ToyWorld.Create(),
            new ItemVariableEquals(ToyWorld.Coin, itemVariable, 1),
            new ItemVariableEquals(ToyWorld.Coin, itemVariable, 2));
        var differentItems = WithCellarConditions(
            ToyWorld.Create(),
            new ItemVariableEquals(ToyWorld.Coin, itemVariable, 1),
            new ItemVariableEquals(ToyWorld.Letter, itemVariable, 2));

        rangeConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        equalityConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        differentItems.Validate().Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
    }

    [Fact]
    public void Validate_ConnectionSceneChapterAndAnyOfConflicts_ReturnConditionDeadlock()
    {
        var sceneConflict = WithCellarConditions(
            ToyWorld.Create(),
            new SceneIs(ToyWorld.Hall),
            new SceneIs(ToyWorld.Yard));
        var chapterConflict = WithCellarConditions(
            ToyWorld.Create(),
            new ChapterIs(ToyWorld.ChapterOne),
            new ChapterIs(ToyWorld.ChapterTwo));
        var anyOfConflict = WithCellarConditions(
            ToyWorld.Create(),
            new AnyOf([new AllOf([new FlagSet(ToyWorld.Secret), new FlagClear(ToyWorld.Secret)])]));
        var emptyAnyOf = WithCellarConditions(ToyWorld.Create(), new AnyOf([]));

        sceneConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        chapterConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        anyOfConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        emptyAnyOf.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
    }

    [Fact]
    public void Validate_ConnectionNotConditions_ResolveNegationsAndIgnoreOpaqueNegations()
    {
        var conflicting = WithCellarConditions(
            ToyWorld.Create(),
            new NotCondition(new NotCondition(new FlagSet(ToyWorld.Secret))),
            new FlagClear(ToyWorld.Secret));
        var satisfiable = WithCellarConditions(
            ToyWorld.Create(),
            new AnyOf([new FlagSet(ToyWorld.Secret), new FlagClear(ToyWorld.Secret)]),
            new NotCondition(new VariableEquals(ToyWorld.Money, 1)),
            new AllOf([new VariableAtLeast(ToyWorld.Money, 2)]),
            new SceneIs(ToyWorld.Hall),
            new ChapterIs(ToyWorld.ChapterOne));

        conflicting.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        satisfiable.Validate().Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
    }

    [Fact]
    public void Validate_ConnectionNegatedFlagConditions_ResolveFlagNegations()
    {
        var setConflict = WithCellarConditions(
            ToyWorld.Create(),
            new NotCondition(new FlagSet(ToyWorld.Secret)),
            new FlagSet(ToyWorld.Secret));
        var clearConflict = WithCellarConditions(
            ToyWorld.Create(),
            new NotCondition(new FlagClear(ToyWorld.Power)),
            new FlagClear(ToyWorld.Power));
        var satisfiable = WithCellarConditions(
            ToyWorld.Create(),
            new NotCondition(new FlagSet(ToyWorld.Secret)),
            new FlagClear(ToyWorld.Secret));

        setConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        clearConflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        satisfiable.Validate().Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
    }

    [Fact]
    public void Validate_ConnectionWithNullAllOfConditions_ReportsInvalidDefinitionWithoutThrowing()
    {
        var world = ToyWorld.Create();
        var connection = world.FindConnection(ToyWorld.HallToCellar)!;
        var invalid = ToyWorld.ReplaceConnection(
            world,
            ToyWorld.Hall,
            ToyWorld.HallToCellar,
            connection with { Conditions = [new AllOf(null!)] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("AllOf requires conditions.", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ConnectionAnyOfWithFlagsAndVariables_ClonesBranchConstraintsIndependently()
    {
        var conflict = WithCellarConditions(
            ToyWorld.Create(),
            new FlagSet(ToyWorld.Secret),
            new FlagClear(ToyWorld.Power),
            new VariableEquals(ToyWorld.Money, 2),
            new AnyOf([
                new FlagClear(ToyWorld.Secret),
                new VariableEquals(ToyWorld.Money, 3)
            ]));
        var satisfiable = WithCellarConditions(
            ToyWorld.Create(),
            new FlagSet(ToyWorld.Secret),
            new FlagClear(ToyWorld.Power),
            new VariableEquals(ToyWorld.Money, 2),
            new AnyOf([
                new FlagClear(ToyWorld.Secret),
                new VariableEquals(ToyWorld.Money, 2)
            ]));

        conflict.Validate().Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
        satisfiable.Validate().Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.ConditionDeadlock);
    }

    [Fact]
    public void Validate_InvalidConditionReferencesAndStructures_ReturnExpectedErrors()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new Conditional(null!, []),
            new Conditional(new FlagClear(new FlagId("")), []),
            new Conditional(new VariableEquals(new VariableId(""), 0), []),
            new Conditional(new VariableAtLeast(new VariableId(""), 0), []),
            new Conditional(new VariableAtMost(new VariableId(""), 0), []),
            new Conditional(new HasItem(new ItemId("item.toy.missing"), -1), []),
            new Conditional(new SceneIs(new SceneId("scene.toy.missing")), []),
            new Conditional(new ChapterIs(new ChapterId("chapter.toy.missing")), []),
            new Conditional(new Visited(), []),
            new Conditional(
                new Visited(
                    Scene: new SceneId("scene.toy.missing"),
                    Hotspot: new HotspotId("hotspot.toy.missing")),
                []),
            new Conditional(new AllOf([]), []),
            new Conditional(new AnyOf(null!), []),
            new Conditional(new NotCondition(null!), [])
        ]));

        void AssertError(QuestValidationErrorCode code, string fragment) =>
            result.Errors.ShouldContain(error =>
                error.Code == code &&
                error.Message.Contains(fragment, StringComparison.Ordinal));

        AssertError(QuestValidationErrorCode.InvalidDefinition, "condition is null");
        AssertError(QuestValidationErrorCode.InvalidOrDuplicateId, "flag id is empty");
        AssertError(QuestValidationErrorCode.InvalidOrDuplicateId, "variable id is empty");
        AssertError(QuestValidationErrorCode.UnknownReference, "unknown item 'item.toy.missing'");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "HasItem min count cannot be negative");
        AssertError(QuestValidationErrorCode.UnknownReference, "unknown scene 'scene.toy.missing'");
        AssertError(QuestValidationErrorCode.UnknownReference, "unknown chapter 'chapter.toy.missing'");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "Visited requires a scene or hotspot");
        AssertError(QuestValidationErrorCode.UnknownReference, "unknown hotspot 'hotspot.toy.missing'");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "AllOf requires conditions");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "AnyOf requires conditions");
    }

    [Fact]
    public void Validate_ItemVariableEqualsWithUnknownItemAndEmptyVariable_ReturnsExpectedErrors()
    {
        var condition = new ItemVariableEquals(
            new ItemId("item.toy.missing"),
            new VariableId(""),
            0);
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new Conditional(condition, [])
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item 'item.toy.missing'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidOrDuplicateId &&
            error.Message.Contains("item variable id is empty", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ItemVariableAtLeastWithUnknownItemAndEmptyVariable_ReturnsExpectedErrors()
    {
        var condition = new ItemVariableAtLeast(
            new ItemId("item.toy.missing"),
            new VariableId(""),
            0);
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new Conditional(condition, [])
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item 'item.toy.missing'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidOrDuplicateId &&
            error.Message.Contains("item variable id is empty", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ItemVariableAtMostWithUnknownItemAndEmptyVariable_ReturnsExpectedErrors()
    {
        var condition = new ItemVariableAtMost(
            new ItemId("item.toy.missing"),
            new VariableId(""),
            0);
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new Conditional(condition, [])
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item 'item.toy.missing'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidOrDuplicateId &&
            error.Message.Contains("item variable id is empty", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_CustomCondition_IsAcceptedAsOpaqueExtension()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new Conditional(new UnknownCondition(), [new SetFlag(ToyWorld.Secret)])
        ]));

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
    }

    [Fact]
    public void Validate_WorldAndChapterDefinitionErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var chapters = new List<ChapterDefinition>(world.Chapters)
        {
            world.Chapters[0],
            new ChapterDefinition(
                new ChapterId(""),
                ToyWorld.Hall,
                CompletionCondition: new FlagSet(new FlagId("")),
                StartSpawn: ToyWorld.HallStart),
            new ChapterDefinition(
                new ChapterId("chapter.test.unknown-scene"),
                new SceneId("scene.toy.missing"),
                StartSpawn: ToyWorld.HallStart),
            new ChapterDefinition(
                new ChapterId("chapter.test.unknown-spawn"),
                ToyWorld.Hall,
                StartSpawn: new SpawnId("spawn.toy.missing")),
            new ChapterDefinition(
                new ChapterId("chapter.test.unknown-next"),
                ToyWorld.Hall,
                NextChapter: new ChapterId("chapter.toy.missing"),
                StartSpawn: ToyWorld.HallStart)
        };
        var invalid = world with
        {
            WorldId = " ",
            FormatVersion = 0,
            Chapters = chapters
        };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidOrDuplicateId &&
            error.Message == "World id is empty.");
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("format version", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("chapter id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate chapter", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown start scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown start spawn", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown next chapter", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("flag id is empty", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ItemAndVerbDefinitionErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var items = new List<ItemDefinition>(world.Items)
        {
            world.Items[0],
            new ItemDefinition(new ItemId(""), new TextKey("text.test.name"), new TextKey("text.test.desc")),
            new ItemDefinition(
                new ItemId("item.test.invalid"),
                new TextKey(""),
                new TextKey(""),
                IconKey: "",
                LookText: new TextKey(""),
                UseText: new TextKey(""),
                Tags: [""],
                DescriptionArguments:
                [
                    new VariableReference(new VariableId(""), ToyWorld.Coin),
                    new VariableReference(new VariableId("variable.toy.valid"), new ItemId("item.toy.missing"))
                ])
        };
        var verbs = new List<VerbDefinition>(world.Verbs)
        {
            world.Verbs[0],
            new VerbDefinition(new VerbId(""), new TextKey("text.test.verb")),
            new VerbDefinition(
                new VerbId("verb.test.invalid"),
                new TextKey(""),
                CursorKey: " ",
                DefaultApproach: (InteractionApproach)99)
        };
        var invalid = world with { Items = items, Verbs = verbs };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("item id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate item", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("item name key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("item description key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("item look key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("item use key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty item icon", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty item tag", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("item description argument variable id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("description argument references unknown item", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("verb id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate verb", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("verb name key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty verb cursor", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown default approach", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ActorAndEndingDefinitionErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var actors = new List<ActorDefinition>(world.Actors)
        {
            world.Actors[0],
            new ActorDefinition(new ActorId(""), new TextKey("text.test.actor"), ActorScope.Global),
            new ActorDefinition(
                new ActorId("actor.test.invalid"),
                new TextKey(""),
                (ActorScope)99,
                DefaultScene: ToyWorld.Hall,
                SpeedUnitsPerSecond: 0,
                InteractionRange: -1,
                AnimationCues: [new AnimationCueId("")]),
            new ActorDefinition(
                new ActorId("actor.test.no-scene"),
                new TextKey("text.test.actor.no-scene"),
                ActorScope.Scene),
            new ActorDefinition(
                new ActorId("actor.test.orphan-placement"),
                new TextKey("text.test.actor.orphan"),
                ActorScope.Global,
                DefaultSpawn: ToyWorld.HallStart,
                DefaultPosition: new ScenePoint(100, 100)),
            new ActorDefinition(
                new ActorId("actor.test.unknown-scene"),
                new TextKey("text.test.actor.unknown-scene"),
                ActorScope.Scene,
                DefaultScene: new SceneId("scene.toy.missing")),
            new ActorDefinition(
                new ActorId("actor.test.unknown-spawn"),
                new TextKey("text.test.actor.unknown-spawn"),
                ActorScope.Scene,
                DefaultScene: ToyWorld.Hall,
                DefaultSpawn: new SpawnId("spawn.toy.missing")),
            new ActorDefinition(
                new ActorId("actor.test.outside"),
                new TextKey("text.test.actor.outside"),
                ActorScope.Scene,
                DefaultScene: ToyWorld.Hall,
                DefaultPosition: new ScenePoint(-10, -10),
                InteractionPoint: new ScenePoint(900, 900))
        };
        var endings = new List<EndingDefinition>(world.Endings)
        {
            world.Endings[0],
            new EndingDefinition(new EndingId("")),
            new EndingDefinition(
                new EndingId("ending.test.invalid"),
                (EndingKind)99,
                [new TextKey("")],
                new SequenceId("sequence.toy.missing"))
        };
        var invalid = world with { Actors = actors, Endings = endings };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("actor id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate actor", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("Multiple actors are marked as hero", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("actor name key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown scope", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("requires a default scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("default spawn or position without a default scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown default scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown default spawn", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("speed must be positive", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("interaction range cannot be negative", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("animation cue id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("default position is outside scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("interaction point is outside scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("ending id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate ending", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown kind", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("ending text key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown sequence 'sequence.toy.missing'", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SceneHeaderAndSpawnErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var invalidHall = hall with
        {
            Name = new TextKey(""),
            Extent = new SceneExtent(0, 600),
            LoadHint = (SceneLoadHint)99,
            BackgroundKey = " ",
            LightingKey = "",
            AmbienceCue = new AudioCueId(""),
            SpawnPoints =
            [
                new SpawnPointDefinition(new SpawnId(""), new ScenePoint(50, 50)),
                new SpawnPointDefinition(ToyWorld.HallStart, new ScenePoint(-5, -5), (Facing)99),
                new SpawnPointDefinition(ToyWorld.HallStart, new ScenePoint(50, 50))
            ]
        };
        var invalid = ToyWorld.ReplaceScene(world, invalidHall);

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("scene name key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("extent must be positive", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown load hint", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty background key", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty lighting key", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("audio cue id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("spawn id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate spawn", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown facing", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("is outside scene", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SceneHotspotSpriteEventAndRegionErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var mismatchHotspot = new HotspotDefinition(
            new HotspotId("hotspot.test.mismatch"),
            ToyWorld.Yard,
            new ScenePolygon([new ScenePoint(0, 0), new ScenePoint(10, 10)]),
            InteractionRange: -1,
            Name: new TextKey(""),
            CursorKey: " ");
        var invalidHall = hall with
        {
            Hotspots = [.. hall.Hotspots, mismatchHotspot],
            Sprites =
            [
                new SceneSpriteDefinition(
                    "",
                    new ScenePoint(0, 0),
                    10,
                    10,
                    LinkedHotspot: ToyWorld.Tree),
                new SceneSpriteDefinition(
                    "sprite.test.condition",
                    new ScenePoint(0, 0),
                    10,
                    10,
                    VisibleWhen: [new FlagSet(new FlagId(""))])
            ],
            Events =
            [
                hall.Events[0],
                new SceneEventDefinition(
                    ToyWorld.HallEnterFirst,
                    (SceneEventKind)99,
                    Sequence: new SequenceId("sequence.toy.missing")),
                new SceneEventDefinition(new SceneEventId(""), SceneEventKind.Enter)
            ],
            Regions =
            [
                new SceneRegionDefinition(
                    new SceneRegionId("region.test.invalid"),
                    new ScenePolygon([new ScenePoint(0, 0)]),
                    new TextKey("")),
                new SceneRegionDefinition(
                    new SceneRegionId("region.test.invalid"),
                    Name: new TextKey("text.test.region"))
            ],
            InitialActors = null
        };
        var invalid = ToyWorld.ReplaceScene(world, invalidHall);

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("scene does not match its owning scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("hotspot shape needs at least three points", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("interaction range cannot be negative", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("hotspot name key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty hotspot cursor key", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty asset key", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown hotspot", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate scene event", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown kind", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown sequence 'sequence.toy.missing'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("scene event id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("region shape needs at least three points", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("region name key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate scene region", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SceneWalkAreaAndPlacementErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var invalidHall = hall with
        {
            WalkAreas =
            [
                new WalkAreaDefinition(
                    new ScenePolygon([new ScenePoint(0, 0), new ScenePoint(10, 10)]),
                    [new ScenePolygon([new ScenePoint(0, 0)])])
            ],
            InitialActors =
            [
                .. hall.InitialActors ?? [],
                new ActorPlacementDefinition(new ActorId("actor.toy.missing")),
                new ActorPlacementDefinition(ToyWorld.Cat, Spawn: new SpawnId("spawn.toy.missing")),
                new ActorPlacementDefinition(ToyWorld.Hero, Position: new ScenePoint(-5, -5))
            ]
        };
        var invalid = ToyWorld.ReplaceScene(world, invalidHall);

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("walk area needs at least three points", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("blocked area needs at least three points", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown actor 'actor.toy.missing'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("placement references unknown spawn 'spawn.toy.missing'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("placement for 'actor.toy.hero' is outside scene", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_RuleDefinitionAndReferenceErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var rules = new List<QuestRule>(world.Rules)
        {
            world.Rules[0],
            new QuestRule(new RuleId(""), RuleMatch.WorldDefault()),
            new QuestRule(new RuleId("rule.test.null-match"), null!),
            new QuestRule(
                new RuleId("rule.test.multiple-targets"),
                new RuleMatch(
                    Scene: new SceneId("scene.toy.missing"),
                    Hotspot: new HotspotId("hotspot.toy.missing"),
                    Actor: new ActorId("actor.toy.missing"),
                    InventoryItem: new ItemId("item.toy.missing"),
                    Verb: new VerbId("verb.toy.missing"),
                    Tool: new ItemId("item.toy.missing.tool")),
                Approach: (InteractionApproach)99),
            new QuestRule(
                new RuleId("rule.test.mismatched-hotspot-scene"),
                new RuleMatch(Scene: ToyWorld.Yard, Hotspot: ToyWorld.Sign, Verb: ToyWorld.Look),
                Effects: [new ShowMessage(ToyWorld.TextHallLook)])
        };
        var invalid = world with { Rules = rules };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("Rule id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("Duplicate rule id", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("has no match", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("matches multiple target kinds", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown actor", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown inventory item", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown verb", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown tool", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("hotspot is not in the matched scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown approach", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_FallbackCoverage_AcceptsTargetAndSceneFallbacksWithoutWorldDefault()
    {
        var world = ToyWorld.Create() with
        {
            Rules =
            [
                new QuestRule(
                    new RuleId("rule.test.scene.default"),
                    RuleMatch.ForScene(ToyWorld.Hall),
                    Effects: [new ShowMessage(ToyWorld.TextHallDefault)]),
                new QuestRule(
                    new RuleId("rule.test.scene.verb"),
                    RuleMatch.ForScene(ToyWorld.Hall, verb: ToyWorld.Look),
                    Effects: [new ShowMessage(ToyWorld.TextHallLook)]),
                new QuestRule(
                    new RuleId("rule.test.hotspot.default"),
                    RuleMatch.ForHotspot(ToyWorld.Chest),
                    Effects: [new ShowMessage(ToyWorld.TextChestDefault)]),
                new QuestRule(
                    new RuleId("rule.test.hotspot.verb"),
                    RuleMatch.ForHotspot(ToyWorld.Chest, verb: ToyWorld.Look),
                    Effects: [new ShowMessage(ToyWorld.TextChestLook)]),
                new QuestRule(
                    new RuleId("rule.test.item.default"),
                    RuleMatch.ForInventoryItem(ToyWorld.Letter),
                    Effects: [new ShowMessage(ToyWorld.TextLetterLook)]),
                new QuestRule(
                    new RuleId("rule.test.item.verb"),
                    RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Look),
                    Effects: [new ShowMessage(ToyWorld.TextLetterLook)])
            ]
        };

        var result = world.Validate();

        result.Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.MissingFallbackRule);
    }

    [Fact]
    public void Validate_DialogueDefinitionStructureErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var shop = world.FindDialogue(ToyWorld.ShopDialogue)!;
        var emptyDialogue = new DialogueDefinition(new DialogueId(""), "", []);
        var missingEntryDialogue = shop with { EntryNodeId = "missing" };
        var invalid = world with
        {
            Dialogues = [.. world.Dialogues, emptyDialogue, missingEntryDialogue]
        };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("dialogue id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("empty entry node id", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate dialogue", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("entry node 'missing' does not exist", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DialogueNodeErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var shop = world.FindDialogue(ToyWorld.ShopDialogue)!;
        DialogueNode[] nodes =
        [
            null!,
            new UnknownDialogueNode("unknown"),
            new SayNode("", new TextKey(""), new TextKey(""), ContinueText: new TextKey("")),
            new SayNode("sayMissingNext", ToyWorld.TextShopGreeting, Next: "missing"),
            new ChoiceNode("emptyChoice", []),
            new ChoiceNode(
                "choice",
                [
                    new DialogueChoice("", ToyWorld.TextShopBuy),
                    new DialogueChoice("opt", new TextKey(""), Next: "missing"),
                    new DialogueChoice("opt", ToyWorld.TextShopLeave)
                ]),
            new ConditionNode("condition", null!, "missingThen", "missingElse"),
            new EffectsNode("effectsNull", null!),
            new EffectsNode("effects", [], Next: "missing"),
            new EndNode("end")
        ];
        var invalid = ReplaceDialogue(world, shop with { EntryNodeId = "unknown", Nodes = nodes });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("contains a null node", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("dialogue node id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown node type", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("dialogue line key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("dialogue speaker key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("dialogue continue label key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references missing node 'missing'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("has no options", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("dialogue option id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("dialogue option key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("duplicate dialogue option", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("condition is null", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("has no effects", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DialogueChoiceWithBlankQuestionOrSpeaker_ReturnsMissingTextKey()
    {
        var world = ToyWorld.Create();
        var shop = world.FindDialogue(ToyWorld.ShopDialogue)!;
        var nodes = shop.Nodes
            .Select(node => node is ChoiceNode choice
                ? choice with { Text = new TextKey(""), Speaker = new TextKey(" ") }
                : node)
            .ToList();
        var invalid = ReplaceDialogue(world, shop with { Nodes = nodes });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.MissingTextKey &&
            error.Message.Contains("dialogue choice question", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.MissingTextKey &&
            error.Message.Contains("dialogue choice speaker", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SceneLabelWithBlankTextKeyOrInvalidDimensionsOrPosition_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var invalidHall = hall with
        {
            Labels =
            [
                new SceneLabelDefinition(new TextKey(" "), new ScenePoint(10, 20), 100, 30),
                new SceneLabelDefinition(new TextKey("text.test.label.nan"), new ScenePoint(10, 20), double.NaN, 30),
                new SceneLabelDefinition(new TextKey("text.test.label.infinity"), new ScenePoint(10, 20), 100, double.PositiveInfinity),
                new SceneLabelDefinition(new TextKey("text.test.label.negative"), new ScenePoint(10, 20), -10, 30),
                new SceneLabelDefinition(new TextKey("text.test.label.zero"), new ScenePoint(10, 20), 100, 0),
                new SceneLabelDefinition(new TextKey("text.test.label.nan-position"), new ScenePoint(double.NaN, 20), 100, 30),
                new SceneLabelDefinition(new TextKey("text.test.label.infinity-position"), new ScenePoint(10, double.PositiveInfinity), 100, 30)
            ]
        };
        var invalid = ToyWorld.ReplaceScene(world, invalidHall);

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("label with an empty text key", StringComparison.Ordinal));
        result.Errors.Count(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("must have finite positive dimensions", StringComparison.Ordinal))
            .ShouldBe(4);
        result.Errors.Count(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("must have a finite position", StringComparison.Ordinal))
            .ShouldBe(2);
    }

    [Fact]
    public void Validate_DialogueAutomaticFlow_DiamondBlankAndMissingLinksDoNotReportCycle()
    {
        var world = ToyWorld.Create();
        var shop = world.FindDialogue(ToyWorld.ShopDialogue)!;
        DialogueNode[] nodes =
        [
            new ConditionNode("root", new FlagSet(ToyWorld.Secret), "left", "right"),
            new EffectsNode("left", [], "join"),
            new EffectsNode("right", [], "join"),
            new EffectsNode("join", []),
            new EffectsNode("blank", [], ""),
            new EffectsNode("missing", [], "nowhere")
        ];
        var invalid = ReplaceDialogue(world, shop with { EntryNodeId = "root", Nodes = nodes });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("references missing node 'nowhere'", StringComparison.Ordinal));
        result.Errors.ShouldNotContain(error => error.Message.Contains("cycle", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Validate_ConnectionMetadataErrors_ReturnExpectedErrors()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        SceneConnectionDefinition[] additions =
        [
            new(
                new SceneConnectionId(""),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Portal,
                (SceneTransitionStyle)99),
            new(
                new SceneConnectionId("connection.test.from-mismatch"),
                ToyWorld.Yard,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Portal),
            new(
                new SceneConnectionId("connection.test.bad-trigger"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                (SceneConnectionTrigger)99),
            new(
                new SceneConnectionId("connection.test.no-hotspot"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Hotspot),
            new(
                new SceneConnectionId("connection.test.unknown-hotspot"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Hotspot,
                TriggerHotspot: new HotspotId("hotspot.toy.missing")),
            new(
                new SceneConnectionId("connection.test.foreign-hotspot"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Hotspot,
                TriggerHotspot: ToyWorld.Tree),
            new(
                new SceneConnectionId("connection.test.bidir-no-reverse"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Portal,
                IsBidirectional: true),
            new(
                new SceneConnectionId("connection.test.oneway-with-reverse"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Portal,
                Reverse: ToyWorld.YardToHall),
            new(
                new SceneConnectionId("connection.test.missing-reverse"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Portal,
                IsBidirectional: true,
                Reverse: new SceneConnectionId("connection.toy.missing")),
            new(
                new SceneConnectionId("connection.test.inconsistent-reverse"),
                ToyWorld.Hall,
                ToyWorld.Yard,
                ToyWorld.YardGate,
                SceneConnectionTrigger.Portal,
                IsBidirectional: true,
                Reverse: ToyWorld.YardToHall)
        ];
        var invalid = ToyWorld.ReplaceScene(
            world,
            hall with { Connections = [.. hall.Connections, .. additions] });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error => error.Message.Contains("Connection id is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("From does not match", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown transition style", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("unknown trigger", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("requires a trigger hotspot", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references unknown trigger hotspot", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("trigger hotspot is not in scene", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("has no reverse link", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("has a reverse link but is not bidirectional", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("references a missing reverse connection", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("has an inconsistent reverse link", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NoChapters_ReturnsInvalidDefinitionWithoutReachabilityFailure()
    {
        var invalid = ToyWorld.Create() with { Chapters = [] };

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message == "Quest definition has no chapters.");
    }

    [Fact]
    public void Validate_CycleWithoutTerminalEffects_ReturnsCycleWithoutExit()
    {
        var world = CreateCycleWorldWithoutTerminalEffects();

        var result = world.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.CycleWithoutExit);
    }

    [Fact]
    public void Validate_CycleWithExit_DoesNotReturnCycleWithoutExit()
    {
        var world = CreateCycleWorldWithoutTerminalEffects();
        var safeId = new SceneId("scene.test.safe");
        var safeSpawnId = new SpawnId("spawn.test.safe");
        var safe = new SceneDefinition(
            safeId,
            new TextKey("text.test.safe"),
            new SceneExtent(100, 100),
            [new SpawnPointDefinition(safeSpawnId, new ScenePoint(50, 50))],
            [],
            [new WalkAreaDefinition(Rect(0, 0, 100, 100))],
            [],
            []);
        var yard = world.FindScene(ToyWorld.Yard)!;
        var exitConnection = new SceneConnectionDefinition(
            new SceneConnectionId("connection.test.yard.safe"),
            ToyWorld.Yard,
            safeId,
            safeSpawnId,
            SceneConnectionTrigger.Portal);
        var withSafe = world with { Scenes = [.. world.Scenes, safe] };
        withSafe = ToyWorld.ReplaceScene(
            withSafe,
            yard with { Connections = [.. yard.Connections, exitConnection] });

        var result = withSafe.Validate();

        result.Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.CycleWithoutExit);
    }

    [Fact]
    public void Validate_SelfLoopWithoutExit_ReturnsCycleWithoutExit()
    {
        var world = CreateCycleWorldWithoutTerminalEffects();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var selfLoop = new SceneConnectionDefinition(
            new SceneConnectionId("connection.test.hall.self"),
            ToyWorld.Hall,
            ToyWorld.Hall,
            ToyWorld.HallStart,
            SceneConnectionTrigger.Portal);
        var selfLoopHall = hall with { Connections = [selfLoop] };
        var worldWithSelfLoop = world with
        {
            Scenes = world.Scenes
                .Where(scene => scene.Id == ToyWorld.Hall)
                .Select(scene => scene.Id == selfLoopHall.Id ? selfLoopHall : scene)
                .ToList()
        };

        var result = worldWithSelfLoop.Validate();

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.CycleWithoutExit);
    }

    [Theory]
    [InlineData("chapter-start-effects")]
    [InlineData("rule-effects")]
    [InlineData("hotspot-default-rules")]
    [InlineData("scene-connection-effects")]
    [InlineData("scene-event-effects")]
    [InlineData("dialogue-option-effects")]
    [InlineData("dialogue-effects-node")]
    [InlineData("sequence-terminal-step")]
    [InlineData("sequence-applied-effects")]
    [InlineData("conditional-then")]
    [InlineData("conditional-else")]
    public void Validate_CycleWithTerminalEffectInAnySection_DoesNotReturnCycleWithoutExit(string location)
    {
        var world = AddTerminalEffect(CreateCycleWorldWithoutTerminalEffects(), location);

        var result = world.Validate();

        result.Errors.ShouldNotContain(error => error.Code == QuestValidationErrorCode.CycleWithoutExit);
    }

    [Fact]
    public void Validate_ChangeSceneUnknownSpawnAndStartSequenceUnknown_ReturnExpectedErrors()
    {
        var missingSpawn = new SpawnId("spawn.toy.missing");
        var missingSequence = new SequenceId("sequence.toy.missing");

        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new ChangeScene(ToyWorld.Hall, missingSpawn),
            new StartSequence(missingSequence)
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown spawn '{missingSpawn}' in scene '{ToyWorld.Hall}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown sequence '{missingSequence}'", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EffectWithNullRuleListAndCustomEffect_IsAccepted()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep([new RunRules(null!), new UnknownEffect()]));

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_MovementStepErrors_ReturnExpectedErrors()
    {
        var missingActor = new ActorId("actor.toy.missing");
        var missingScene = new SceneId("scene.toy.missing");

        var result = ValidateWithSequence(
            new WaitStep(TimeSpan.FromSeconds(-1)),
            new WaitUntilArrivedStep(missingActor),
            new MoveActorStep(missingActor, new ScenePoint(10, 10)),
            new PlaceActorStep(missingActor, missingScene, new ScenePoint(10, 10)),
            new PlaceActorStep(ToyWorld.Hero, ToyWorld.Hall, BlockedPoint, Facing.Left));

        result.Errors.ShouldContain(error => error.Message.Contains("negative Wait duration", StringComparison.Ordinal));
        result.Errors.Count(error => error.Message.Contains($"unknown actor '{missingActor}'", StringComparison.Ordinal))
            .ShouldBeGreaterThanOrEqualTo(3);
        result.Errors.ShouldContain(error => error.Message.Contains($"unknown scene '{missingScene}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("is not in a walkable area", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_MovementStepWithUnknownFacing_ReturnsInvalidDefinition()
    {
        var result = ValidateWithSequence(new PlaceActorStep(
            ToyWorld.Hero,
            ToyWorld.Hall,
            new ScenePoint(300, 100),
            (Facing)99));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("unknown facing", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PresentationStepErrors_ReturnExpectedErrors()
    {
        var result = ValidateWithSequence(
            new ShowMessageStep(new TextKey(""), new TextKey("")),
            new PlaySoundStep(new AudioCueId("")),
            new PlayMusicStep(new AudioCueId("")),
            new PlayAnimationStep(new ActorId("actor.toy.missing"), new AnimationCueId("")));

        result.Errors.ShouldContain(error => error.Message.Contains("sequence message key is empty", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("sequence speaker key is empty", StringComparison.Ordinal));
        result.Errors.Count(error => error.Message.Contains("audio cue id is empty", StringComparison.Ordinal))
            .ShouldBeGreaterThanOrEqualTo(2);
        result.Errors.ShouldContain(error => error.Message.Contains("unknown actor", StringComparison.Ordinal));
        result.Errors.ShouldContain(error => error.Message.Contains("animation cue id is empty", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_MoveActorForGlobalActorWithoutDefaultScene_UsesAnySceneWalkability()
    {
        var world = ToyWorld.Create();
        var globalActor = new ActorDefinition(
            new ActorId("actor.test.global"),
            new TextKey("text.test.actor.global"),
            ActorScope.Global,
            SpeedUnitsPerSecond: 100);
        var rule = world.FindRule(ToyWorld.RuleChestDefault)!;
        var effect = new MoveActor(globalActor.Id, new ScenePoint(850, 100));
        var validInAnyScene = world with
        {
            Actors = [.. world.Actors, globalActor],
            Rules = world.Rules.Select(candidate => candidate.Id == rule.Id
                ? candidate with { Effects = [.. candidate.Effects ?? [], effect] }
                : candidate).ToList()
        };
        var outsideAllScenes = world with
        {
            Actors = [.. world.Actors, globalActor],
            Rules = world.Rules.Select(candidate => candidate.Id == rule.Id
                ? candidate with { Effects = [.. candidate.Effects ?? [], new MoveActor(globalActor.Id, new ScenePoint(5000, 5000))] }
                : candidate).ToList()
        };

        validInAnyScene.Validate().Errors.ShouldNotContain(error =>
            error.Message.Contains("actor 'actor.test.global' target is not in a walkable area", StringComparison.Ordinal));
        outsideAllScenes.Validate().Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("actor 'actor.test.global' target is not in a walkable area of any scene", StringComparison.Ordinal));
    }

    private static QuestDefinition WithCellarConditions(
        QuestDefinition world,
        params IQuestCondition[] conditions)
    {
        var connection = world.FindConnection(ToyWorld.HallToCellar)!;
        return ToyWorld.ReplaceConnection(
            world,
            ToyWorld.Hall,
            ToyWorld.HallToCellar,
            connection with { Conditions = conditions });
    }

    private static QuestDefinition ReplaceDialogue(QuestDefinition world, DialogueDefinition replacement) =>
        world with
        {
            Dialogues = world.Dialogues
                .Select(dialogue => dialogue.Id == replacement.Id ? replacement : dialogue)
                .ToList()
        };

    private static QuestDefinition CreateCycleWorldWithoutTerminalEffects()
    {
        var world = ToyWorld.Create();
        var rules = world.Rules
            .Select(rule => rule.Id == ToyWorld.RuleYardTreeUse || rule.Id == ToyWorld.RuleYardRiverUse
                ? rule with { Effects = [new ShowMessage(ToyWorld.TextWorldDefault)] }
                : rule)
            .ToList();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var connections = hall.Connections
            .Select(connection => connection.Id == ToyWorld.HallToYard
                ? connection with { Effects = null }
                : connection)
            .ToList();
        return ToyWorld.ReplaceScene(world with { Rules = rules }, hall with { Connections = connections });
    }

    private static QuestDefinition AddTerminalEffect(QuestDefinition world, string location)
    {
        switch (location)
        {
            case "chapter-start-effects":
                return world with
                {
                    Chapters = world.Chapters
                        .Select((chapter, index) => index == 0
                            ? chapter with { StartEffects = [.. chapter.StartEffects ?? [], new EndChapter()] }
                            : chapter)
                        .ToList()
                };
            case "rule-effects":
            {
                var rule = world.FindRule(ToyWorld.RuleBellFirst)!;
                return ToyWorld.ReplaceRule(
                    world,
                    rule.Id,
                    rule with { Effects = [.. rule.Effects ?? [], new EndGame(ToyWorld.SuccessEnding)] });
            }
            case "hotspot-default-rules":
            {
                var hall = world.FindScene(ToyWorld.Hall)!;
                var rule = new QuestRule(
                    new RuleId("rule.test.terminal.hotspot"),
                    RuleMatch.ForHotspot(ToyWorld.Sign),
                    Effects: [new EndGame(ToyWorld.SuccessEnding)]);
                var hotspots = hall.Hotspots
                    .Select(hotspot => hotspot.Id == ToyWorld.Sign
                        ? hotspot with { DefaultRules = [.. hotspot.DefaultRules ?? [], rule] }
                        : hotspot)
                    .ToList();
                return ToyWorld.ReplaceScene(world, hall with { Hotspots = hotspots });
            }
            case "scene-connection-effects":
            {
                var connection = world.FindConnection(ToyWorld.HallToCellar)!;
                return ToyWorld.ReplaceConnection(
                    world,
                    ToyWorld.Hall,
                    ToyWorld.HallToCellar,
                    connection with { Effects = [new EndGame(ToyWorld.SuccessEnding)] });
            }
            case "scene-event-effects":
            {
                var hall = world.FindScene(ToyWorld.Hall)!;
                var events = hall.Events
                    .Select((sceneEvent, index) => index == 0
                        ? sceneEvent with { Effects = [.. sceneEvent.Effects ?? [], new EndGame(ToyWorld.SuccessEnding)] }
                        : sceneEvent)
                    .ToList();
                return ToyWorld.ReplaceScene(world, hall with { Events = events });
            }
            case "dialogue-option-effects":
            {
                var shop = world.FindDialogue(ToyWorld.ShopDialogue)!;
                var nodes = shop.Nodes
                    .Select(node => node is ChoiceNode choice
                        ? choice with
                        {
                            Options = choice.Options
                                .Select(option => option.Id == "buy"
                                    ? option with { Effects = [.. option.Effects ?? [], new EndGame(ToyWorld.SuccessEnding)] }
                                    : option)
                                .ToList()
                        }
                        : node)
                    .ToList();
                return ReplaceDialogue(world, shop with { Nodes = nodes });
            }
            case "dialogue-effects-node":
            {
                var gate = world.FindDialogue(ToyWorld.GateDialogue)!;
                var nodes = gate.Nodes
                    .Select(node => node is EffectsNode effects && effects.Id == "member"
                        ? effects with { Effects = [.. effects.Effects, new EndGame(ToyWorld.SuccessEnding)] }
                        : node)
                    .ToList();
                return ReplaceDialogue(world, gate with { Nodes = nodes });
            }
            case "sequence-terminal-step":
            {
                var sequence = world.FindSequence(ToyWorld.IntroSequence)!;
                var sequences = world.Sequences
                    .Select(candidate => candidate.Id == sequence.Id
                        ? candidate with { Steps = [.. candidate.Steps, new EndGameStep(ToyWorld.SuccessEnding)] }
                        : candidate)
                    .ToList();
                return world with { Sequences = sequences };
            }
            case "sequence-applied-effects":
            {
                var sequence = world.FindSequence(ToyWorld.IntroSequence)!;
                var sequences = world.Sequences
                    .Select(candidate => candidate.Id == sequence.Id
                        ? candidate with
                        {
                            Steps = candidate.Steps
                                .Select(step => step is ApplyEffectsStep apply
                                    ? apply with { Effects = [.. apply.Effects, new EndGame(ToyWorld.SuccessEnding)] }
                                    : step)
                                .ToList()
                        }
                        : candidate)
                    .ToList();
                return world with { Sequences = sequences };
            }
            case "conditional-then":
                return AddStartupConditional(world, new Conditional(
                    new FlagSet(ToyWorld.Secret),
                    [new EndGame(ToyWorld.SuccessEnding)],
                    []));
            case "conditional-else":
                return AddStartupConditional(world, new Conditional(
                    new FlagSet(ToyWorld.Secret),
                    [],
                    [new EndGame(ToyWorld.SuccessEnding)]));
            default:
                throw new ArgumentOutOfRangeException(nameof(location), location, "Unknown terminal effect location.");
        }
    }

    private static QuestDefinition AddStartupConditional(QuestDefinition world, Conditional conditional) =>
        world with
        {
            Chapters = world.Chapters
                .Select((chapter, index) => index == 0
                    ? chapter with { StartEffects = [.. chapter.StartEffects ?? [], conditional] }
                    : chapter)
                .ToList()
        };

    private static ScenePolygon Rect(double x, double y, double width, double height) =>
        new(
        [
            new ScenePoint(x, y),
            new ScenePoint(x + width, y),
            new ScenePoint(x + width, y + height),
            new ScenePoint(x, y + height)
        ]);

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

    [Fact]
    public void QuestValidationException_WithErrors_CarriesMessageAndErrors()
    {
        var errors = new[]
        {
            new QuestValidationError(QuestValidationErrorCode.InvalidDefinition, "invalid world", "world")
        };

        var exception = new QuestValidationException(errors);

        exception.Message.ShouldBe("Quest definition validation failed with 1 error(s).");
        exception.Errors.ShouldBe(errors);
    }

    [Fact]
    public void Validate_SequenceWithNullStepsOrInvalidScope_ReturnsInvalidDefinitionErrors()
    {
        var world = ToyWorld.Create();
        var nullSteps = new SequenceDefinition(new SequenceId("sequence.test.null-steps"), SequenceScope.Scene, null!);
        var invalidScope = new SequenceDefinition(new SequenceId("sequence.test.invalid-scope"), (SequenceScope)99, []);

        var result = (world with { Sequences = [.. world.Sequences, nullSteps, invalidScope] }).Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("has no steps", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("unknown scope", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SequenceWithNullOrUnknownStep_ReturnsInvalidDefinitionErrors()
    {
        var result = ValidateWithSequence(null!, new UnknownSequenceStep());

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("contains a null step", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("contains an unknown step type", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SequenceWithInvalidActionStepReferences_ReturnsUnknownReferenceErrors()
    {
        var missingDialogue = new DialogueId("dialogue.toy.missing");
        var missingConnection = new SceneConnectionId("connection.toy.missing");
        var missingScene = new SceneId("scene.toy.missing");
        var missingSpawn = new SpawnId("spawn.toy.missing");
        var missingChapter = new ChapterId("chapter.toy.missing");
        var missingEnding = new EndingId("ending.toy.missing");
        var missingActor = new ActorId("actor.toy.missing");

        var result = ValidateWithSequence(
            new RunDialogueStep(missingDialogue),
            new NavigateSceneStep(missingConnection),
            new ChangeSceneStep(missingScene, missingSpawn),
            new StartChapterStep(missingChapter),
            new EndGameStep(missingEnding),
            new SetActorVisibleStep(missingActor, false));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown dialogue '{missingDialogue}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown connection '{missingConnection}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown scene '{missingScene}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown chapter '{missingChapter}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown ending '{missingEnding}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown actor '{missingActor}'", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ChangeSceneStepWithUnknownStyleOrCause_ReturnsInvalidDefinitionError()
    {
        var result = ValidateWithSequence(
            new ChangeSceneStep(
                ToyWorld.Hall,
                ToyWorld.HallStart,
                (SceneTransitionStyle)99,
                SceneNavigationCause.Scripted));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("unknown transition style or cause", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SequenceWithValidActionSteps_HasNoErrors()
    {
        var result = ValidateWithSequence(
            new RunDialogueStep(ToyWorld.ShopDialogue),
            new NavigateSceneStep(ToyWorld.HallToYard),
            new ChangeSceneStep(ToyWorld.Yard, ToyWorld.YardGate),
            new StartChapterStep(ToyWorld.ChapterOne),
            new EndGameStep(ToyWorld.SuccessEnding),
            new EndChapterStep(),
            new RestartChapterStep(),
            new SetActorVisibleStep(ToyWorld.Hero, true));

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_ApplyEffectsStepWithNullEffect_ReturnsInvalidDefinitionError()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep([null!]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("effect is null", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApplyEffectsStepWithInvalidEffectReferences_ReturnsExpectedErrors()
    {
        var missingRule = new RuleId("rule.toy.missing");
        var missingConnection = new SceneConnectionId("connection.toy.missing");
        var missingHotspot = new HotspotId("hotspot.toy.missing");
        var missingScene = new SceneId("scene.toy.missing");
        var missingItem = new ItemId("item.toy.missing");

        IQuestEffect[] effects =
        [
            new NavigateScene(missingConnection),
            new ChangeScene(ToyWorld.Hall, ToyWorld.HallStart, (SceneTransitionStyle)99, (SceneNavigationCause)99),
            new Conditional(new FlagSet(ToyWorld.Secret), [null!], [new PlaySound(new AudioCueId(""))]),
            new PlayMusic(new AudioCueId("")),
            new ShakeScreen(-1),
            new SetVariable(new VariableId(""), 1),
            new GiveItem(missingItem, 0),
            new ShowHotspot(missingHotspot),
            new PlaceActor(ToyWorld.Hero, missingScene, new ScenePoint(10, 10)),
            new RunRule(missingRule),
            new RunRules([missingRule])
        ];

        var result = ValidateWithSequence(new ApplyEffectsStep(effects));

        void AssertError(QuestValidationErrorCode code, string fragment) =>
            result.Errors.ShouldContain(error =>
                error.Code == code &&
                error.Message.Contains(fragment, StringComparison.Ordinal));

        AssertError(QuestValidationErrorCode.UnknownReference, $"unknown connection '{missingConnection}'");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "unknown scene transition style");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "unknown navigation cause");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "effect is null");
        AssertError(QuestValidationErrorCode.InvalidOrDuplicateId, "audio cue id is empty");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "ShakeScreen duration cannot be negative");
        AssertError(QuestValidationErrorCode.InvalidOrDuplicateId, "variable id is empty");
        AssertError(QuestValidationErrorCode.UnknownReference, $"unknown item '{missingItem}'");
        AssertError(QuestValidationErrorCode.InvalidDefinition, "item count must be positive");
        AssertError(QuestValidationErrorCode.UnknownReference, $"unknown hotspot '{missingHotspot}'");
        AssertError(QuestValidationErrorCode.UnknownReference, $"unknown scene '{missingScene}'");
        AssertError(QuestValidationErrorCode.UnknownReference, $"unknown rule '{missingRule}'");
    }

    [Fact]
    public void Validate_ApplyEffectsStepWithValidEffects_HasNoErrors()
    {
        IQuestEffect[] effects =
        [
            new NavigateScene(ToyWorld.HallToYard),
            new ChangeScene(ToyWorld.Yard, ToyWorld.YardGate),
            new Conditional(new FlagSet(ToyWorld.Secret), [new AddScore(1)], [new StopMusic()]),
            new PlaySound(new AudioCueId("audio.toy.test")),
            new ShakeScreen(0.25),
            new RunRule(ToyWorld.RuleChestLook),
            new EndChapter(),
            new RestartChapter()
        ];

        var result = ValidateWithSequence(new ApplyEffectsStep(effects));

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
        result.Errors.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_ApplyEffectsStepWithStateAndPresentationValidationIssues_ReturnsErrors()
    {
        IQuestEffect[] effects =
        [
            new ClearFlag(new FlagId("")),
            new SetItemCount(ToyWorld.Coin, -1),
            new TransformItem(ToyWorld.Coin, ToyWorld.CookedSausage, 0, 1),
            new PlayAnimation(new AnimationCueId(""), Actor: new ActorId("actor.toy.missing")),
            new PlayAnimation(new AnimationCueId("anim.toy.valid")),
            new ShowMessage(new TextKey(""), Speaker: new TextKey("")),
            new ShowMessage(
                ToyWorld.TextWorldDefault,
                Arguments: [new VariableReference(new VariableId(""))]),
            new SetItemVariable(ToyWorld.Coin, new VariableId(""), 1)
        ];

        var result = ValidateWithSequence(new ApplyEffectsStep(effects));

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId && error.Message.Contains("flag"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidDefinition && error.Message.Contains("item count cannot be negative"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidDefinition && error.Message.Contains("item count must be positive"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId && error.Message.Contains("animation cue"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference && error.Message.Contains("unknown actor"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.MissingTextKey && error.Message.Contains("message text"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.MissingTextKey && error.Message.Contains("speaker text"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId && error.Message.Contains("message argument variable id is empty"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId && error.Message.Contains("item variable id is empty"));
    }

    [Fact]
    public void Validate_ShowMessageArgumentWithUnknownItem_ReturnsUnknownItemError()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new ShowMessage(
                ToyWorld.TextWorldDefault,
                Arguments:
                [
                    new VariableReference(
                        new VariableId("variable.toy.valid"),
                        new ItemId("item.toy.missing"))
                ])
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item 'item.toy.missing'", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SetItemCountWithUnknownItem_ReturnsUnknownItemError()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new SetItemCount(new ItemId("item.toy.missing"), 1)
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item 'item.toy.missing'", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TransformItemWithUnknownItem_ReturnsUnknownItemError()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new TransformItem(new ItemId("item.toy.missing"), ToyWorld.CookedSausage, 1, 1)
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item 'item.toy.missing'", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SetItemVariableWithUnknownItem_ReturnsUnknownItemError()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep(
        [
            new SetItemVariable(
                new ItemId("item.toy.missing"),
                new VariableId("variable.toy.valid"),
                1)
        ]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item 'item.toy.missing'", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ApplyEffectsStepWithItemVariableEffects_ValidatesItemAndVariableReferences()
    {
        var itemVariable = new VariableId("variable.toy.item.charge");
        IQuestEffect[] effects =
        [
            new SetItemVariable(ToyWorld.Coin, itemVariable, 1),
            new AddItemVariable(ToyWorld.Coin, itemVariable, -1),
            new AddItemVariable(new ItemId("item.toy.missing"), new VariableId(""), 1)
        ];

        var result = ValidateWithSequence(new ApplyEffectsStep(effects));

        result.Errors.Count(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown item", StringComparison.Ordinal)).ShouldBe(1);
        result.Errors.Count(error =>
            error.Code == QuestValidationErrorCode.InvalidOrDuplicateId &&
            error.Message.Contains("item variable id is empty", StringComparison.Ordinal)).ShouldBe(1);
    }

    [Fact]
    public void FindRule_WhenRuleIsDefinedOnHotspotDefaultRules_ReturnsRule()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var hotspotRule = new QuestRule(
            new RuleId("rule.toy.hotspot.default"),
            RuleMatch.ForHotspot(ToyWorld.Door),
            Effects: [new ShowMessage(ToyWorld.TextWorldDefault)]);
        var hotspots = hall.Hotspots
            .Select(hotspot => hotspot.Id == ToyWorld.Door
                ? hotspot with { DefaultRules = [hotspotRule] }
                : hotspot)
            .ToList();
        var updated = ToyWorld.ReplaceScene(world, hall with { Hotspots = hotspots });

        var found = updated.FindRule(new RuleId("rule.toy.hotspot.default"));

        found.ShouldNotBeNull();
        found.Id.ShouldBe(new RuleId("rule.toy.hotspot.default"));
    }

    [Fact]
    public void Validate_ApplyEffectsStepWithUnknownWorldEffectReferences_ReturnsUnknownReference()
    {
        var missingHotspot = new HotspotId("hotspot.toy.missing");
        var missingActor = new ActorId("actor.toy.missing");
        IQuestEffect[] effects =
        [
            new HideHotspot(missingHotspot),
            new EnableHotspot(missingHotspot),
            new DisableHotspot(missingHotspot),
            new SetActorVisible(missingActor, false),
            new MoveActor(missingActor, new ScenePoint(10, 10))
        ];

        var result = ValidateWithSequence(new ApplyEffectsStep(effects));

        result.Errors.Count(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown hotspot", StringComparison.Ordinal)).ShouldBe(3);
        result.Errors.Count(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains("unknown actor", StringComparison.Ordinal)).ShouldBe(2);
    }

    [Fact]
    public void Validate_PursueActorStepWithUnknownActorsInvalidDistanceAndInvalidCaptureEffects_ReturnsExpectedErrors()
    {
        var missingActor = new ActorId("actor.toy.missing");
        var missingTarget = new ActorId("actor.toy.missing.target");
        var missingRule = new RuleId("rule.toy.missing");

        var result = ValidateWithSequence(
            new PursueActorStep(missingActor, missingTarget, -1, [new RunRule(missingRule)]));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown actor '{missingActor}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown actor '{missingTarget}'", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("invalid pursue capture distance", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.UnknownReference &&
            error.Message.Contains($"unknown rule '{missingRule}'", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(-1)]
    public void Validate_PursueActorStepWithNonFiniteOrNegativeDistance_ReturnsInvalidDefinition(double distance)
    {
        var result = ValidateWithSequence(new PursueActorStep(ToyWorld.Hero, ToyWorld.Guide, distance));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("invalid pursue capture distance", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_StopAllSequencesAndStopSoundEffects_AreAccepted()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep([new StopAllSequences(), new StopSound()]));

        result.IsValid.ShouldBeTrue(string.Join("; ", result.Errors.Select(error => error.Message)));
    }

    [Fact]
    public void Validate_StopSoundWithEmptyCue_ReturnsInvalidDefinition()
    {
        var result = ValidateWithSequence(new ApplyEffectsStep([new StopSound(new AudioCueId(""))]));

        result.Errors.ShouldContain(error => error.Message.Contains("audio cue id is empty", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SpawnWithUnknownEntryEdge_ReturnsInvalidDefinition()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var spawns = hall.SpawnPoints
            .Select((spawn, index) => index == 0
                ? spawn with { EntryEdge = (SceneEdge)99 }
                : spawn)
            .ToList();
        var invalid = ToyWorld.ReplaceScene(world, hall with { SpawnPoints = spawns });

        var result = invalid.Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("unknown entry edge", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PlaceActorWithUnknownEntryEdge_ReturnsInvalidDefinition()
    {
        var result = ValidateWithSequence(
            new PlaceActorStep(
                ToyWorld.Hero,
                ToyWorld.Hall,
                new ScenePoint(300, 100),
                EntryEdge: (SceneEdge)99),
            new ApplyEffectsStep(
            [
                new PlaceActor(
                    ToyWorld.Hero,
                    ToyWorld.Hall,
                    new ScenePoint(300, 100),
                    EntryEdge: (SceneEdge)99)
            ]));

        result.Errors.Count(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("unknown entry edge", StringComparison.Ordinal)).ShouldBe(2);
    }

    [Fact]
    public void Validate_PursueActorStepPursuingSelf_ReturnsInvalidDefinition()
    {
        var result = ValidateWithSequence(new PursueActorStep(ToyWorld.Hero, ToyWorld.Hero, 10));

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidDefinition &&
            error.Message.Contains("cannot pursue itself", StringComparison.Ordinal));
    }

    private static QuestValidationResult ValidateWithSequence(params SequenceStep[] steps)
    {
        var world = ToyWorld.Create();
        var sequence = new SequenceDefinition(
            new SequenceId("sequence.test.validation"),
            SequenceScope.Scene,
            steps);

        return (world with { Sequences = [.. world.Sequences, sequence] }).Validate();
    }

    private sealed record UnknownSequenceStep : SequenceStep;

    private sealed record UnknownCondition : IQuestCondition
    {
        public bool Evaluate(QuestConditionContext context) => true;
    }

    private sealed record UnknownEffect : IQuestEffect
    {
        public void Apply(QuestEffectContext context)
        {
        }
    }

    private sealed record UnknownDialogueNode(string NodeId) : DialogueNode(NodeId);
}
