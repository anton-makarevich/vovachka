using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class ChapterStartTests
{
    private static readonly SequenceId ChapterSequenceId = new("sequence.test.chapter_scope");

    [Fact]
    public void StartChapter_MissingStartSpawn_AbortsWithoutMutation()
    {
        var baseWorld = ToyWorld.Create();
        var chapters = baseWorld.Chapters
            .Select(chapter => chapter.Id == ToyWorld.ChapterTwo
                ? chapter with { StartSpawn = new SpawnId("spawn.toy.missing") }
                : chapter)
            .ToList();
        var session = CreateSession(baseWorld with { Chapters = chapters });
        var checkpoint = session.State.ChapterStart;

        var outcome = TriggerStartChapter(session);

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.ShouldBeEmpty();
        AssertAborted(session, checkpoint);
    }

    [Fact]
    public void StartChapter_ConditionallyUnavailableSpawn_AbortsWithoutMutation()
    {
        var baseWorld = ToyWorld.Create();
        var yard = baseWorld.FindScene(ToyWorld.Yard)!;
        var conditionedSpawns = yard.SpawnPoints
            .Select(spawn => spawn.Id == ToyWorld.YardGate
                ? spawn with { Conditions = [new FlagSet(ToyWorld.Secret)] }
                : spawn)
            .ToList();
        var world = ToyWorld.ReplaceScene(baseWorld, yard with { SpawnPoints = conditionedSpawns });
        var session = CreateSession(world);
        var checkpoint = session.State.ChapterStart;

        var outcome = TriggerStartChapter(session);

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.ShouldBeEmpty();
        AssertAborted(session, checkpoint);
    }

    [Fact]
    public void StartChapter_NavigationFailsAfterExitEvent_RestoresChapterAndSequences()
    {
        var baseWorld = ToyWorld.Create();
        var yard = baseWorld.FindScene(ToyWorld.Yard)!;
        var conditionedSpawns = yard.SpawnPoints
            .Select(spawn => spawn.Id == ToyWorld.YardGate
                ? spawn with { Conditions = [new FlagSet(ToyWorld.Secret)] }
                : spawn)
            .ToList();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.clear.secret"),
            SceneEventKind.Exit,
            [new FlagSet(ToyWorld.Secret)],
            [new ClearFlag(ToyWorld.Secret)]);
        var world = ToyWorld.ReplaceScene(
            ToyWorld.ReplaceScene(baseWorld, yard with { SpawnPoints = conditionedSpawns }),
            hall with { Events = [.. hall.Events, exitEvent] });
        var session = CreateSession(world);
        session.State.Flags.Add(ToyWorld.Secret);
        var checkpoint = session.State.ChapterStart;

        var outcome = TriggerStartChapter(session);

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.ShouldBeEmpty();
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        AssertAborted(session, checkpoint);
    }

    private static QuestSession CreateSession(QuestDefinition baseWorld)
    {
        var sequence = new SequenceDefinition(
            ChapterSequenceId,
            SequenceScope.Chapter,
            [new WaitStep(TimeSpan.FromSeconds(1))]);
        var startChapterRule = new QuestRule(
            new RuleId("rule.test.start.chapter"),
            RuleMatch.ForInventoryItem(ToyWorld.Letter, verb: ToyWorld.Talk),
            Effects:
            [
                new StartSequence(ChapterSequenceId),
                new StartChapter(ToyWorld.ChapterTwo)
            ],
            Approach: InteractionApproach.Immediate);
        var world = baseWorld with
        {
            Sequences = [.. baseWorld.Sequences, sequence],
            Rules = [.. baseWorld.Rules, startChapterRule]
        };
        return new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
    }

    private static InteractionOutcome TriggerStartChapter(QuestSession session)
    {
        session.State.Inventory.Add(ToyWorld.Letter);
        return session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
    }

    private static void AssertAborted(QuestSession session, ChapterCheckpoint? checkpoint)
    {
        session.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.ActiveSequences.ShouldContainKey(ChapterSequenceId);
        session.State.Flags.ShouldNotContain(ToyWorld.ChapterTwoStarted);
        session.State.ChapterStart.ShouldBeSameAs(checkpoint);
    }
}
