using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Builds shared Act III interactions with the dog across village scenes.</summary>
internal static class DogRules
{
    internal static IReadOnlyList<QuestRule> Create() =>
    [
        new(
            Act3Rules.Id("dog.look.far"),
            RuleMatch.ForActor(Actors.Dog, Verbs.Look),
            Conditions:
            [
                new SceneIs(Scenes.BekishYard),
                new FlagClear(Flags.DogChasing),
                new FlagClear(Flags.DogAsleep)
            ],
            Effects: [new ShowMessage(Texts.DogLookFar)],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("dog.look"),
            RuleMatch.ForActor(Actors.Dog, Verbs.Look),
            Effects: [new ShowMessage(Texts.DogLook)],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("dog.use"),
            RuleMatch.ForActor(Actors.Dog, Verbs.Use),
            Effects: [new ShowMessage(Texts.DogUse)],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("dog.walk.village"),
            RuleMatch.ForActor(Actors.Dog, Verbs.Walk),
            Conditions: [new SceneIs(Scenes.Village)],
            Effects: [new ShowMessage(Texts.DogWalkVillage)],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("dog.walk.bekish"),
            RuleMatch.ForActor(Actors.Dog, Verbs.Walk),
            Conditions: [new SceneIs(Scenes.BekishYard)],
            Effects: [new ShowMessage(Texts.DogWalkBekish)],
            Approach: InteractionApproach.Immediate),
        SausageSleepingRule("dog.sausage.sleeping", Items.SausageSleeping),
        SausageSleepingRule("dog.sausage.sleeping-doctors", Items.SausageSleepingDoctors),
        SausageRule("dog.sausage", Items.Sausage),
        SausageRule("dog.sausage.doctors", Items.SausageDoctors),
        new(
            Act3Rules.Id("dog.hammer.far"),
            RuleMatch.ForActor(Actors.Dog, tool: Items.Hammer),
            Conditions:
            [
                new SceneIs(Scenes.BekishYard),
                new FlagClear(Flags.DogChasing),
                new FlagClear(Flags.DogAsleep)
            ],
            Effects: [new ShowMessage(Texts.DogTooFar)],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("dog.hammer"),
            RuleMatch.ForActor(Actors.Dog, tool: Items.Hammer),
            Conditions: [new AnyOf([new FlagSet(Flags.DogChasing), new FlagSet(Flags.DogAsleep)])],
            Effects:
            [
                new StopAllSequences(),
                new RemoveItem(Items.Hammer),
                new ShowMessage(Texts.DogHammer),
                new StartSequence(Sequences.DogRetreat)
            ],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("dog.stick.kill"),
            RuleMatch.ForActor(Actors.Dog, tool: Items.StickNails),
            Conditions: [new FlagSet(Flags.DogAsleep)],
            Effects:
            [
                new Conditional(
                    new FlagSet(Flags.DogAsleep),
                    [
                        new StopAllSequences(),
                        new SetFlag(Flags.DogDead),
                        new ClearFlag(Flags.DogAsleep),
                        new ClearFlag(Flags.DogChasing),
                        new SetActorVisible(Actors.Dog, false),
                        new PlaySound(AudioCues.DogHit),
                        new ShowMessage(Texts.DogDead),
                        RuleScoring.DogStickKillScore()
                    ],
                    [new ShowMessage(Texts.DogStickTooFast)])
            ],
            Approach: InteractionApproach.WalkThenApply),
        new(
            Act3Rules.Id("dog.stick.too-far"),
            RuleMatch.ForActor(Actors.Dog, tool: Items.StickNails),
            Conditions:
            [
                new SceneIs(Scenes.BekishYard),
                new FlagClear(Flags.DogChasing),
                new FlagClear(Flags.DogAsleep)
            ],
            Effects: [new ShowMessage(Texts.DogTooFar)],
            Approach: InteractionApproach.Immediate),
        new(
            Act3Rules.Id("dog.stick.miss"),
            RuleMatch.ForActor(Actors.Dog, tool: Items.StickNails),
            Conditions: [new FlagClear(Flags.DogAsleep)],
            Effects: [new ShowMessage(Texts.DogStickTooFast)],
            Approach: InteractionApproach.Immediate)
    ];

    private static QuestRule SausageSleepingRule(string id, ItemId tool) =>
        new(
            Act3Rules.Id(id),
            RuleMatch.ForActor(Actors.Dog, tool: tool),
            Effects:
            [
                new StopAllSequences(),
                new ClearFlag(Flags.DogChasing),
                new SetFlag(Flags.DogAsleep),
                new RemoveItem(tool),
                new ShowMessage(Texts.DogSleepingSausage),
                new Conditional(
                    new SceneIs(Scenes.Village),
                    [new StartSequence(Sequences.DogSleepVillage)],
                    [
                        new Conditional(
                            new SceneIs(Scenes.BekishYard),
                            [new StartSequence(Sequences.DogSleepBekishYard)])
                    ])
            ],
            Approach: InteractionApproach.Immediate);

    private static QuestRule SausageRule(string id, ItemId tool) =>
        new(
            Act3Rules.Id(id),
            RuleMatch.ForActor(Actors.Dog, tool: tool),
            Effects: [new ShowMessage(Texts.DogAteSausage)],
            Approach: InteractionApproach.Immediate);
}
