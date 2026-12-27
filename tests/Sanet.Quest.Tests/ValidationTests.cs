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
            new SetItemCount(new ItemId("item.toy.missing"), 1),
            new TransformItem(new ItemId("item.toy.missing"), ToyWorld.CookedSausage, 0, 1),
            new PlayAnimation(new AnimationCueId(""), Actor: new ActorId("actor.toy.missing")),
            new PlayAnimation(new AnimationCueId("anim.toy.valid")),
            new ShowMessage(new TextKey(""), Speaker: new TextKey(""))
        ];

        var result = ValidateWithSequence(new ApplyEffectsStep(effects));

        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId && error.Message.Contains("flag"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidDefinition && error.Message.Contains("item count cannot be negative"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference && error.Message.Contains("unknown item"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidDefinition && error.Message.Contains("item count must be positive"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.InvalidOrDuplicateId && error.Message.Contains("animation cue"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.UnknownReference && error.Message.Contains("unknown actor"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.MissingTextKey && error.Message.Contains("message text"));
        result.Errors.ShouldContain(error => error.Code == QuestValidationErrorCode.MissingTextKey && error.Message.Contains("speaker text"));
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
}
