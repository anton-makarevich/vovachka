using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Persistence;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;
using Sanet.Quest.Validation;

namespace Sanet.Quest.Tests;

public class SceneSpriteMotionTests
{
    private static readonly string SpriteKey = "scene.test.moving";

    [Fact]
    public void Update_MoveSceneSprite_MovesLinearlyEmitsEventsAndPersistsPosition()
    {
        var sequenceId = new SequenceId("sequence.test.move-sprite");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(
                    SpriteKey,
                    new ScenePoint(0, 10),
                    new ScenePoint(100, 10),
                    TimeSpan.FromSeconds(2)),
                new ApplyEffectsStep([new SetFlag(ToyWorld.Secret)])
            ]);
        var session = CreateSpriteSession(sequence);

        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var first = session.Update(TimeSpan.FromSeconds(1));
        var runtime = session.State.Scenes[ToyWorld.Hall];
        runtime.SpritePositions[SpriteKey].ShouldBe(new ScenePoint(50, 10));
        first.OfType<SceneSpriteMovedEvent>().ShouldHaveSingleItem()
            .Position.ShouldBe(new ScenePoint(50, 10));
        session.State.ActiveSequences.ShouldContainKey(sequenceId);

        var save = session.CreateSave();
        var restored = new QuestSession(
            session.Definition,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        restored.Restore(save);
        restored.State.Scenes[ToyWorld.Hall].SpritePositions[SpriteKey]
            .ShouldBe(new ScenePoint(50, 10));

        var second = restored.Update(TimeSpan.FromSeconds(1));
        second.OfType<SceneSpriteMovedEvent>().ShouldContain(item =>
            item.AssetKey == SpriteKey && item.Position == new ScenePoint(100, 10));
        restored.State.Scenes[ToyWorld.Hall].SpritePositions[SpriteKey]
            .ShouldBe(new ScenePoint(100, 10));
        restored.State.Flags.ShouldContain(ToyWorld.Secret);
        restored.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Update_MoveSceneSpriteInGlobalSequenceAfterNavigation_KeepsMovementBoundToOriginScene()
    {
        var sequenceId = new SequenceId("sequence.test.move-sprite.global");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Global,
            [
                new MoveSceneSpriteStep(
                    SpriteKey,
                    new ScenePoint(0, 10),
                    new ScenePoint(100, 10),
                    TimeSpan.FromSeconds(2))
            ],
            LocksInput: false);
        var session = CreateSpriteSession(sequence);

        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        session.Update(TimeSpan.FromSeconds(1));
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        var completionEvents = session.Update(TimeSpan.FromSeconds(1));

        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        completionEvents.OfType<SceneSpriteMovedEvent>().ShouldContain(item =>
            item.AssetKey == SpriteKey && item.Position == new ScenePoint(100, 10));
        session.State.Scenes[ToyWorld.Hall].SpritePositions[SpriteKey]
            .ShouldBe(new ScenePoint(100, 10));
        if (session.State.Scenes.TryGetValue(ToyWorld.Yard, out var yardRuntime))
        {
            yardRuntime.SpritePositions.ShouldNotContainKey(SpriteKey);
        }

        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_MoveSceneSpriteStep_RejectsUnknownSpriteNonFinitePointAndNegativeDuration()
    {
        var sequenceId = new SequenceId("sequence.test.move-sprite.invalid");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(
                    "scene.test.missing",
                    new ScenePoint(double.NaN, 0),
                    new ScenePoint(10, 10),
                    TimeSpan.FromSeconds(-1))
            ]);
        var baseWorld = ToyWorld.Create();
        var result = (baseWorld with
        {
            Sequences = [.. baseWorld.Sequences, sequence]
        }).Validate();

        result.Errors.ShouldContain(error =>
            error.Message.Contains("unknown scene sprite", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Message.Contains("non-finite coordinates", StringComparison.Ordinal));
        result.Errors.ShouldContain(error =>
            error.Message.Contains("negative duration", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_MoveSceneSpriteStepWithBlankAssetKey_ReturnsInvalidOrDuplicateId()
    {
        var sequenceId = new SequenceId("sequence.test.move-sprite.blank-key");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(
                    " ",
                    new ScenePoint(0, 10),
                    new ScenePoint(100, 10),
                    TimeSpan.FromSeconds(1))
            ]);
        var baseWorld = ToyWorld.Create();

        var result = (baseWorld with { Sequences = [.. baseWorld.Sequences, sequence] }).Validate();

        result.Errors.ShouldContain(error =>
            error.Code == QuestValidationErrorCode.InvalidOrDuplicateId &&
            error.Message.Contains("scene sprite id is empty", StringComparison.Ordinal));
    }

    [Fact]
    public void Update_MoveSceneSpriteWithZeroDuration_CompletesImmediatelyAndRunsRemainingStep()
    {
        var sequenceId = new SequenceId("sequence.test.move-sprite.instant");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(SpriteKey, new ScenePoint(0, 10), new ScenePoint(100, 10), TimeSpan.Zero),
                new ApplyEffectsStep([new SetFlag(ToyWorld.Secret)])
            ]);
        var session = CreateSpriteSession(sequence);

        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        var events = session.Update(TimeSpan.Zero);

        events.OfType<SceneSpriteMovedEvent>().ShouldHaveSingleItem()
            .Position.ShouldBe(new ScenePoint(100, 10));
        session.State.Scenes[ToyWorld.Hall].SpritePositions[SpriteKey]
            .ShouldBe(new ScenePoint(100, 10));
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.ActiveSequences.ShouldNotContainKey(sequenceId);
    }

    [Fact]
    public void Update_MoveSceneSpriteToUnchangedPosition_DoesNotEmitMovementEvent()
    {
        var sequenceId = new SequenceId("sequence.test.move-sprite.unchanged");
        var sequence = new SequenceDefinition(
            sequenceId,
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(
                    SpriteKey,
                    new ScenePoint(0, 10),
                    new ScenePoint(100, 10),
                    TimeSpan.FromSeconds(1))
            ]);
        var session = CreateSpriteSession(sequence);
        session.State.Scenes[ToyWorld.Hall].SpritePositions[SpriteKey] =
            new ScenePoint(100.00005, 10);

        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        var events = session.Update(TimeSpan.FromSeconds(1));

        events.OfType<SceneSpriteMovedEvent>().ShouldBeEmpty();
        session.State.Scenes[ToyWorld.Hall].SpritePositions[SpriteKey]
            .ShouldBe(new ScenePoint(100.00005, 10));
        session.State.ActiveSequences.ShouldNotContainKey(sequenceId);
    }

    [Fact]
    public void Update_MoveSceneSpriteAfterRestoreWithoutSceneRuntime_CreatesRuntimeStateAndMovesSprite()
    {
        var sequence = new SequenceDefinition(
            new SequenceId("sequence.test.move-sprite.restored"),
            SequenceScope.Scene,
            [
                new MoveSceneSpriteStep(
                    SpriteKey,
                    new ScenePoint(0, 10),
                    new ScenePoint(100, 10),
                    TimeSpan.FromSeconds(2))
            ]);
        var session = CreateSpriteSession(sequence);
        var save = session.CreateSave() with { SceneRuntime = new Dictionary<SceneId, SaveSceneRuntime>() };
        var restored = new QuestSession(
            session.Definition,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        restored.Restore(save);
        restored.State.Scenes.ShouldNotContainKey(ToyWorld.Hall);

        restored.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        var events = restored.Update(TimeSpan.FromSeconds(1));

        events.OfType<SceneSpriteMovedEvent>().ShouldHaveSingleItem()
            .Position.ShouldBe(new ScenePoint(50, 10));
        restored.State.Scenes[ToyWorld.Hall].SpritePositions[SpriteKey]
            .ShouldBe(new ScenePoint(50, 10));
    }

    private static QuestSession CreateSpriteSession(SequenceDefinition sequence)
    {
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var scene = hall with
        {
            Sprites = [new SceneSpriteDefinition(SpriteKey, new ScenePoint(0, 10), 100, 50)]
        };
        var rule = new QuestRule(
            new RuleId("rule.test.move-sprite"),
            RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
            Effects: [new StartSequence(sequence.Id)],
            Approach: InteractionApproach.Immediate);
        var world = ToyWorld.ReplaceScene(baseWorld, scene) with
        {
            Sequences = [.. baseWorld.Sequences, sequence],
            Rules = [.. baseWorld.Rules, rule]
        };
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Inventory.Add(ToyWorld.Letter);
        return session;
    }
}
