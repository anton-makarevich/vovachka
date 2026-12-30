using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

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
