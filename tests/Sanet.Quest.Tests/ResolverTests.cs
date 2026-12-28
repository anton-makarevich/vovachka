using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class ResolverTests
{
    [Fact]
    public void Interact_Level1TargetTool_BeatsOtherRules()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Key);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            ToyWorld.Key,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextChestUnlock);
        session.State.Flags.ShouldContain(ToyWorld.CellarUnlocked);
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
    }

    [Fact]
    public void Interact_Level2TargetVerb_BeatsTargetDefault()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest)));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextChestLook]);
    }

    [Fact]
    public void Interact_Level3TargetDefault_BeatsSceneDefault()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.Immediate));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextChestDefault]);
    }

    [Fact]
    public void Interact_Level4SceneTool_BeatsSceneVerbAndDefault()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            ToyWorld.Coin,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            Approach: InteractionApproach.Immediate));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextHallCoin]);
    }

    [Fact]
    public void Interact_Level5SceneVerb_BeatsSceneDefault()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign)));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextHallLook]);
    }

    [Fact]
    public void Interact_Level6SceneDefault_BeatsWorldDefault()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign)));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextHallDefault]);
    }

    [Fact]
    public void Interact_Level7WorldDefault_UsedWhenNoSceneRuleMatches()
    {
        var session = ToyWorld.CreateSession();
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        session.State.Inventory.Add(ToyWorld.Coin);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Coin)));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextWorldDefault]);
    }

    [Fact]
    public void Interact_WithToolOnVerbSpecificTargetRule_SkipsVerbOnlyRule()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            ToyWorld.Coin,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextChestDefault]);
    }

    [Fact]
    public void Interact_WithToolOnVerbSpecificSceneRule_SkipsVerbOnlyRule()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            ToyWorld.Coin,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextHallCoin]);
    }

    [Fact]
    public void Interact_InventoryItemWithTool_ResolvesCombinationRule()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            null,
            ToyWorld.Coin,
            new InteractionTarget.InventoryItem(ToyWorld.Letter),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextLetterCoin]);
        session.State.Inventory.Contains(ToyWorld.Coin).ShouldBeTrue();
        session.State.Inventory.Contains(ToyWorld.Letter).ShouldBeTrue();
    }

    [Fact]
    public void Interact_HigherPriorityRule_WinsAtSameSpecificity()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Lever),
            Approach: InteractionApproach.Immediate));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextLeverHigh]);
    }

    [Fact]
    public void Interact_SamePriority_UsesDeclarationOrder()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Bell),
            Approach: InteractionApproach.Immediate));

        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextBellFirst]);
    }

    [Fact]
    public void Interact_PairedRulesWithExclusiveConditions_FirstTrueRuleWins()
    {
        var session = ToyWorld.CreateSession();

        var first = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Box),
            Approach: InteractionApproach.Immediate));
        var second = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Box),
            Approach: InteractionApproach.Immediate));

        first.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextBoxClosed]);
        second.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextBoxOpen]);
        session.State.Flags.ShouldContain(ToyWorld.BoxOpen);
    }

    [Fact]
    public void Conditions_FlagAndVariableConditions_EvaluateAgainstState()
    {
        var session = ToyWorld.CreateSession();
        var context = new QuestConditionContext(session.Definition, session.State);
        session.State.Flags.Add(ToyWorld.Secret);
        session.State.Variables[ToyWorld.Money] = 12;

        new FlagSet(ToyWorld.Secret).Evaluate(context).ShouldBeTrue();
        new FlagClear(ToyWorld.Secret).Evaluate(context).ShouldBeFalse();
        new FlagClear(ToyWorld.Power).Evaluate(context).ShouldBeTrue();
        new VariableEquals(ToyWorld.Money, 12).Evaluate(context).ShouldBeTrue();
        new VariableEquals(ToyWorld.Money, 11).Evaluate(context).ShouldBeFalse();
        new VariableAtLeast(ToyWorld.Money, 12).Evaluate(context).ShouldBeTrue();
        new VariableAtLeast(ToyWorld.Money, 13).Evaluate(context).ShouldBeFalse();
        new VariableAtMost(ToyWorld.Money, 12).Evaluate(context).ShouldBeTrue();
        new VariableAtMost(ToyWorld.Money, 11).Evaluate(context).ShouldBeFalse();
    }

    [Fact]
    public void QuestConditionEvaluator_EvaluateAll_HandlesMissingEmptyAndConditions()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.Secret);

        QuestConditionEvaluator.Evaluate(session.Definition, session.State, null).ShouldBeFalse();
        QuestConditionEvaluator.EvaluateAll(session.Definition, session.State, null).ShouldBeTrue();
        QuestConditionEvaluator.EvaluateAll(session.Definition, session.State, []).ShouldBeTrue();
        QuestConditionEvaluator.EvaluateAll(
            session.Definition,
            session.State,
            [new FlagSet(ToyWorld.Secret), new FlagClear(ToyWorld.Power)]).ShouldBeTrue();
        QuestConditionEvaluator.EvaluateAll(
            session.Definition,
            session.State,
            [new FlagSet(ToyWorld.Secret), new FlagSet(ToyWorld.Power)]).ShouldBeFalse();
    }

    [Fact]
    public void Conditions_ItemSceneChapterAndVisitedConditions_EvaluateAgainstState()
    {
        var session = ToyWorld.CreateSession();
        var context = new QuestConditionContext(session.Definition, session.State);
        context.Definition.ShouldBe(session.Definition);
        session.State.Inventory.Add(ToyWorld.Key, 2);

        new HasItem(ToyWorld.Key, 2).Evaluate(context).ShouldBeTrue();
        new HasItem(ToyWorld.Key, 3).Evaluate(context).ShouldBeFalse();
        new HasItem(ToyWorld.Coin).Evaluate(context).ShouldBeFalse();
        new SceneIs(ToyWorld.Hall).Evaluate(context).ShouldBeTrue();
        new SceneIs(ToyWorld.Yard).Evaluate(context).ShouldBeFalse();
        new ChapterIs(ToyWorld.ChapterOne).Evaluate(context).ShouldBeTrue();
        new ChapterIs(ToyWorld.ChapterTwo).Evaluate(context).ShouldBeFalse();
        Visited.ForScene(ToyWorld.Hall).Evaluate(context).ShouldBeTrue();
        Visited.ForScene(ToyWorld.Yard).Evaluate(context).ShouldBeFalse();
        Visited.ForHotspot(ToyWorld.Sign).Evaluate(context).ShouldBeFalse();
        session.State.VisitedHotspots.Add(ToyWorld.Sign);
        Visited.ForHotspot(ToyWorld.Sign).Evaluate(context).ShouldBeTrue();
        new Visited().Evaluate(context).ShouldBeFalse();
    }

    [Fact]
    public void Conditions_CompositeConditions_EvaluateAllBranches()
    {
        var session = ToyWorld.CreateSession();
        var context = new QuestConditionContext(session.Definition, session.State);
        var trueCondition = new SceneIs(ToyWorld.Hall);
        var falseCondition = new SceneIs(ToyWorld.Yard);

        new AllOf([trueCondition, new FlagSet(ToyWorld.ChapterOneStarted)]).Evaluate(context).ShouldBeTrue();
        new AllOf([trueCondition, falseCondition]).Evaluate(context).ShouldBeFalse();
        new AnyOf([falseCondition, trueCondition]).Evaluate(context).ShouldBeTrue();
        new AnyOf([falseCondition, new FlagClear(ToyWorld.ChapterOneStarted)]).Evaluate(context).ShouldBeFalse();
        new NotCondition(falseCondition).Evaluate(context).ShouldBeTrue();
        new NotCondition(trueCondition).Evaluate(context).ShouldBeFalse();
    }

    [Fact]
    public void Interact_UnknownHotspot_IsRejected()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(new HotspotId("hotspot.toy.missing"))));

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        outcome.RejectionReason.ShouldBe("unknown hotspot");
    }

    [Fact]
    public void Interact_UnknownVerb_IsRejected()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            new VerbId("verb.toy.missing"),
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign)));

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        outcome.RejectionReason.ShouldBe("unknown verb");
    }

    [Fact]
    public void Interact_UnheldTool_IsRejected()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            ToyWorld.Coin,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        outcome.RejectionReason.ShouldBe("tool item is not owned");
    }

    [Fact]
    public void Interact_UnheldInventoryItem_IsRejected()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        outcome.RejectionReason.ShouldBe("inventory item is not owned");
    }

    [Fact]
    public void Interact_HiddenHotspot_IsRejectedUntilVisible()
    {
        var session = ToyWorld.CreateSession();

        var hiddenOutcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Hidden)));
        hiddenOutcome.Accepted.ShouldBeFalse();
        hiddenOutcome.RejectionReason.ShouldBe("hotspot is hidden");
        session.State.VisitedHotspots.ShouldBeEmpty();
        session.State.Flags.Add(ToyWorld.Secret);
        var visibleOutcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Hidden)));

        visibleOutcome.Accepted.ShouldBeTrue();
        session.State.VisitedHotspots.ShouldContain(ToyWorld.Hidden);
    }

    [Fact]
    public void Interact_DisabledHotspot_IsRejectedUntilEnabled()
    {
        var session = ToyWorld.CreateSession();

        var disabledOutcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Disabled)));
        session.State.Flags.Add(ToyWorld.Power);
        var enabledOutcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Disabled)));

        disabledOutcome.Accepted.ShouldBeFalse();
        disabledOutcome.RejectionReason.ShouldBe("hotspot is disabled");
        enabledOutcome.Accepted.ShouldBeTrue();
    }

    [Fact]
    public void Interact_WalkThenApply_MovesBeforeApplyingEffects()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest)));

        outcome.Accepted.ShouldBeTrue();
        outcome.InputLocked.ShouldBeTrue();
        session.IsBusy.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
        session.State.Variables.GetValueOrDefault(ToyWorld.Money).ShouldBe(0);

        var midwayEvents = session.Update(TimeSpan.FromSeconds(1));
        midwayEvents.ShouldBeEmpty();
        session.InputLocked.ShouldBeTrue();
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(1));
        arrivalEvents.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        arrivalEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextChestDefault);
        session.State.Inventory.Count(ToyWorld.Key).ShouldBe(1);
        session.State.Variables[ToyWorld.Money].ShouldBe(15);
        session.InputLocked.ShouldBeFalse();
        session.IsBusy.ShouldBeFalse();
    }

    [Fact]
    public void Interact_ImmediateApproachOverride_AppliesWithoutWalking()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.Inventory.Count(ToyWorld.Key).ShouldBe(1);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(100, 100));
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Interact_WalkThenApplyOverride_AppliesOnlyAfterArrival()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            Approach: InteractionApproach.WalkThenApply));

        var events = session.Update(TimeSpan.FromSeconds(2));

        outcome.Events.OfType<MoveActorEvent>().ShouldNotBeEmpty();
        events.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextHallLook);
    }

    [Fact]
    public void WalkTo_ScenePoint_WalksAndClearsInputLockOnArrival()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.WalkTo(new ScenePoint(300, 100));
        var events = session.Update(TimeSpan.FromSeconds(1));

        outcome.Accepted.ShouldBeTrue();
        outcome.InputLocked.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldNotBeEmpty();
        events.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(300, 100));
        session.State.HeroState.Facing.ShouldBe(Facing.Right);
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Interact_WithWalkVerbOnScenePoint_UsesMovementWithoutRule()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Walk,
            null,
            new InteractionTarget.Scene(new ScenePoint(300, 100))));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
    }

    [Fact]
    public void Interact_PureWalkOnScenePoint_SkipsDefaultRulesAndMoves()
    {
        var session = ToyWorld.CreateSession();
        var target = new ScenePoint(300, 100);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Walk,
            null,
            new InteractionTarget.Scene(target)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>()
            .ShouldContain(item => item.Actor == ToyWorld.Hero && item.Target == target);
        outcome.Events.OfType<ShowMessageEvent>().ShouldBeEmpty();
        session.State.VisitedHotspots.ShouldBeEmpty();
    }

    [Fact]
    public void Interact_PureWalkOnHotspotWithPosition_WalksToPositionWithoutApplyingDefaultRule()
    {
        var session = ToyWorld.CreateSession();
        var position = new ScenePoint(340, 120);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Walk,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            position));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>()
            .ShouldContain(item => item.Actor == ToyWorld.Hero && item.Target == position);
        outcome.Events.OfType<ShowMessageEvent>().ShouldBeEmpty();
        session.State.VisitedHotspots.ShouldBeEmpty();
    }

    [Fact]
    public void Interact_WhileInputLocked_IsRejectedWithoutChangingState()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(300, 100));

        var rejected = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.Immediate));

        rejected.Accepted.ShouldBeFalse();
        rejected.Events.ShouldBeEmpty();
        rejected.RejectionReason.ShouldBe("input locked");
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
        session.State.VisitedHotspots.ShouldNotContain(ToyWorld.Chest);
    }

    [Fact]
    public void Interact_NoMatchingRule_DoesNotMarkHotspotVisited()
    {
        var world = ToyWorld.Create() with { Rules = [] };
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign)));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("no matching rule");
        session.State.VisitedHotspots.ShouldBeEmpty();
    }

    [Fact]
    public void Interact_WalkThenApplyWhenHeroCannotMove_IsRejectedWithoutEffectsOrVisit()
    {
        var session = new QuestSession(
            WithBlockedStart(),
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest)));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("cannot move to target");
        outcome.Events.ShouldBeEmpty();
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
        session.State.Variables.GetValueOrDefault(ToyWorld.Money).ShouldBe(0);
        session.State.VisitedHotspots.ShouldBeEmpty();
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void WalkTo_WhenHeroCannotMove_IsRejectedWithoutStateChange()
    {
        var session = new QuestSession(
            WithBlockedStart(),
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        var position = session.State.HeroState.Position;

        var outcome = session.WalkTo(new ScenePoint(300, 100));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("cannot move to target");
        outcome.Events.ShouldBeEmpty();
        session.State.HeroState.Position.ShouldBe(position);
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void WalkTo_OutOfBoundsPoint_IsRejectedWithoutMovingHero()
    {
        var session = ToyWorld.CreateSession();
        var startPosition = session.State.HeroState.Position;

        var outcome = session.WalkTo(new ScenePoint(900, 100));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("scene point is out of bounds");
        outcome.Events.ShouldBeEmpty();
        session.State.HeroState.Position.ShouldBe(startPosition);
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void Interact_WithNullRequest_IsRejected()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(null!);

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("request is null");
    }

    [Fact]
    public void Interact_AfterGameEnded_IsRejected()
    {
        var session = EndGame();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign)));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("game ended");
    }

    [Fact]
    public void WalkTo_AfterGameEnded_IsRejected()
    {
        var session = EndGame();

        var outcome = session.WalkTo(new ScenePoint(300, 100));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("game ended");
    }

    [Fact]
    public void WalkTo_WhileInputLocked_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        session.WalkTo(new ScenePoint(300, 100));

        var outcome = session.WalkTo(new ScenePoint(400, 100));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("input locked");
    }

    [Fact]
    public void Interact_WithUnknownToolOrInventoryItem_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        var unknownItem = new ItemId("item.toy.missing");

        var unknownTool = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            unknownItem,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            Approach: InteractionApproach.Immediate));
        var unknownInventoryItem = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.InventoryItem(unknownItem)));

        unknownTool.RejectionReason.ShouldBe("unknown tool item");
        unknownInventoryItem.RejectionReason.ShouldBe("unknown inventory item");
    }

    [Fact]
    public void Interact_WithTargetOutsideCurrentSceneOrUnknownActor_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        var unknownActor = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Actor(new ActorId("actor.toy.missing"))));
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);

        var foreignHotspot = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign)));
        var absentActor = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Actor(ToyWorld.Merchant)));

        unknownActor.RejectionReason.ShouldBe("unknown actor");
        foreignHotspot.RejectionReason.ShouldBe("hotspot is not in the current scene");
        absentActor.RejectionReason.ShouldBe("actor is not present or visible");
    }

    [Fact]
    public void Interact_WithActorTargetWalkThenApply_WalksToActorThenStartsDialogue()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.Actor(ToyWorld.Merchant),
            Approach: InteractionApproach.WalkThenApply));
        var events = session.Update(TimeSpan.FromSeconds(5));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        events.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        session.State.ActiveDialogue.ShouldNotBeNull();
        session.State.ActiveDialogue!.Dialogue.ShouldBe(ToyWorld.ShopDialogue);
    }

    [Fact]
    public void Interact_WalkThenApplyOnScenePoint_WalksThenAppliesSceneRule()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Scene(new ScenePoint(300, 100)),
            Approach: InteractionApproach.WalkThenApply));
        var events = session.Update(TimeSpan.FromSeconds(2));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        events.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextHallLook);
    }

    [Fact]
    public void Interact_WalkOnlyOnInventoryItem_IsRejected()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter),
            Approach: InteractionApproach.WalkOnly));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("cannot walk to an inventory item");
    }

    [Fact]
    public void Interact_WalkThenApplyOnInventoryItem_AppliesEffectsWithoutWalking()
    {
        var world = ToyWorld.Create() with
        {
            Rules =
            [
                new QuestRule(
                    new RuleId("rule.test.letter.walk-then-apply"),
                    RuleMatch.ForInventoryItem(ToyWorld.Letter, ToyWorld.Use),
                    Effects: [new ShowMessage(ToyWorld.TextHallDefault)],
                    Approach: InteractionApproach.WalkThenApply)
            ]
        };
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Inventory.Add(ToyWorld.Letter);
        var heroPosition = session.State.HeroState.Position;

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter),
            Approach: InteractionApproach.WalkThenApply));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextHallDefault]);
        outcome.Events.OfType<MoveActorEvent>().ShouldBeEmpty();
        session.State.HeroState.Position.ShouldBe(heroPosition);
    }

    [Fact]
    public void Interact_WalkOnlyOnHotspotWithoutApproachPoint_IsRejected()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var hotspot = new HotspotDefinition(
            new HotspotId("hotspot.test.no-approach"),
            ToyWorld.Hall,
            new ScenePolygon(
            [
                new ScenePoint(0, 0),
                new ScenePoint(10, 0),
                new ScenePoint(10, 10),
                new ScenePoint(0, 10)
            ]));
        var session = new QuestSession(
            ToyWorld.ReplaceScene(world, hall with { Hotspots = [.. hall.Hotspots, hotspot] }),
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(hotspot.Id),
            Approach: InteractionApproach.WalkOnly));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("target has no approach point");
    }

    [Fact]
    public void Interact_WalkOnlyOnHotspotWithApproach_MovesAndMarksVisitedWithoutEffects()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Chest),
            Approach: InteractionApproach.WalkOnly));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldNotBeEmpty();
        outcome.Events.OfType<ShowMessageEvent>().ShouldBeEmpty();
        session.State.VisitedHotspots.ShouldContain(ToyWorld.Chest);
    }

    [Fact]
    public void Interact_WithToolOnHotspotAndAutoApproach_WalksThenAppliesToolRule()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Key);

        var outcome = session.Interact(new InteractionRequest(
            null,
            ToyWorld.Key,
            new InteractionTarget.Hotspot(ToyWorld.Chest)));
        var events = session.Update(TimeSpan.FromSeconds(5));

        outcome.Accepted.ShouldBeTrue();
        outcome.InputLocked.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        events.OfType<ActorArrivedEvent>().ShouldContain(item => item.Actor == ToyWorld.Hero);
        session.State.Flags.ShouldContain(ToyWorld.CellarUnlocked);
        session.State.Inventory.Contains(ToyWorld.Key).ShouldBeFalse();
    }

    [Fact]
    public void Interact_HotspotDefaultRule_TakesPrecedenceOverSceneRule()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var defaultRule = new QuestRule(
            new RuleId("rule.test.hotspot.default"),
            RuleMatch.ForHotspot(ToyWorld.Sign),
            Effects: [new ShowMessage(ToyWorld.TextBellFirst)]);
        var hotspots = hall.Hotspots
            .Select(hotspot => hotspot.Id == ToyWorld.Sign
                ? hotspot with { DefaultRules = [defaultRule] }
                : hotspot)
            .ToList();
        var session = new QuestSession(
            ToyWorld.ReplaceScene(world, hall with { Hotspots = hotspots }),
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Sign),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextBellFirst]);
    }

    [Fact]
    public void Interact_WithNonPositionVerbInsidePortalArea_DoesNotUsePortalConnection()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.CellarUnlocked);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Look,
            null,
            new InteractionTarget.Scene(new ScenePoint(740, 240)),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<SceneChangedEvent>().ShouldBeEmpty();
        outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldContain(ToyWorld.TextHallLook);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    private static QuestSession EndGame()
    {
        var session = ToyWorld.CreateSession();
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Tree),
            Approach: InteractionApproach.Immediate));
        outcome.Accepted.ShouldBeTrue();
        session.Status.ShouldBe(QuestStatus.Ended);
        return session;
    }

    private static QuestDefinition WithBlockedStart()
    {
        var world = ToyWorld.Create();
        var hall = world.FindScene(ToyWorld.Hall)!;
        var startBlocker = new ScenePolygon(
        [
            new ScenePoint(0, 0),
            new ScenePoint(200, 0),
            new ScenePoint(200, 200),
            new ScenePoint(0, 200)
        ]);
        var walkAreas = hall.WalkAreas
            .Select(area => area with { BlockedAreas = [.. area.BlockedAreas ?? [], startBlocker] })
            .ToList();
        return ToyWorld.ReplaceScene(world, hall with { WalkAreas = walkAreas });
    }
}
