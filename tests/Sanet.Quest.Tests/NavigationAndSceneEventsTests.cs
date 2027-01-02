using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.Tests.Fixtures;

namespace Sanet.Quest.Tests;

public class NavigationAndSceneEventsTests
{
    [Fact]
    public void AvailableConnectionsAndCanNavigate_RespectConditions()
    {
        var session = ToyWorld.CreateSession();

        var before = session.Navigation.AvailableConnections;
        var canBefore = session.Navigation.CanNavigate(ToyWorld.HallToCellar);
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        var after = session.Navigation.AvailableConnections;
        var canAfter = session.Navigation.CanNavigate(ToyWorld.HallToCellar);

        before.ShouldBe([ToyWorld.HallToYard]);
        canBefore.ShouldBeFalse();
        after.ShouldBe([ToyWorld.HallToYard, ToyWorld.HallToCellar]);
        canAfter.ShouldBeTrue();
        session.Navigation.CanNavigate(ToyWorld.YardToHall).ShouldBeFalse();
    }

    [Fact]
    public void Navigate_LockedConnection_IsRejectedAtomically()
    {
        var session = ToyWorld.CreateSession();
        var heroPosition = session.State.HeroState.Position;

        var rejected = session.Navigation.Navigate(ToyWorld.HallToCellar);

        rejected.Accepted.ShouldBeFalse();
        rejected.Events.ShouldBeEmpty();
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.HeroState.Position.ShouldBe(heroPosition);
        session.Navigation.CanNavigate(ToyWorld.HallToCellar).ShouldBeFalse();
    }

    [Fact]
    public void Navigate_UnlockedConnection_PlacesHeroAndEmitsMetadata()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.CellarUnlocked);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Cellar);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.CellarEntry);
        session.State.HeroState.Scene.ShouldBe(ToyWorld.Cellar);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(100, 100));
        session.State.HeroState.Facing.ShouldBe(Facing.Up);
        session.State.VisitedScenes.ShouldContain(ToyWorld.Cellar);
        session.State.Scenes[ToyWorld.Cellar].VisitCount.ShouldBe(1);
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().Single();
        sceneChanged.From.ShouldBe(ToyWorld.Hall);
        sceneChanged.To.ShouldBe(ToyWorld.Cellar);
        sceneChanged.Spawn.ShouldBe(ToyWorld.CellarEntry);
        sceneChanged.Style.ShouldBe(SceneTransitionStyle.Fade);
        sceneChanged.Cause.ShouldBe(SceneNavigationCause.PlayerExit);
    }

    [Fact]
    public void NavigateTo_ScriptedTravel_DoesNotRequireConnection()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Navigation.NavigateTo(
            ToyWorld.Yard,
            ToyWorld.YardGate,
            SceneTransitionStyle.Travel,
            SceneNavigationCause.Dialogue);

        outcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.YardGate);
        session.State.Chapter.ShouldBe(ToyWorld.ChapterOne);
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().Single();
        sceneChanged.From.ShouldBe(ToyWorld.Hall);
        sceneChanged.To.ShouldBe(ToyWorld.Yard);
        sceneChanged.Style.ShouldBe(SceneTransitionStyle.Travel);
        sceneChanged.Cause.ShouldBe(SceneNavigationCause.Dialogue);
    }

    [Fact]
    public void EnterScene_UsesInstantStyleAndScriptedCause()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.EnterScene(ToyWorld.Cellar, ToyWorld.CellarEntry);

        outcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Cellar);
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().Single();
        sceneChanged.Style.ShouldBe(SceneTransitionStyle.Instant);
        sceneChanged.Cause.ShouldBe(SceneNavigationCause.Scripted);
    }

    [Fact]
    public void Navigate_ChapterGateArrivalEffects_StartChapterAndCaptureCheckpoint()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);

        outcome.Accepted.ShouldBeTrue();
        session.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        session.State.Flags.ShouldContain(ToyWorld.ChapterTwoStarted);
        session.State.ChapterStart.ShouldNotBeNull();
        session.State.ChapterStart!.Chapter.ShouldBe(ToyWorld.ChapterTwo);
        session.State.ChapterStart.Scene.ShouldBe(ToyWorld.Yard);
        session.State.ChapterStart.Spawn.ShouldBe(ToyWorld.YardGate);
        session.State.ChapterStart.Flags.ShouldContain(ToyWorld.ChapterTwoStarted);
        outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem();
    }

    [Fact]
    public void Navigate_OneWayConnection_RemainsOneWayAfterArrival()
    {
        var session = ToyWorld.CreateSession();
        session.Navigation.Navigate(ToyWorld.HallToYard);

        var canReturnForward = session.Navigation.CanNavigate(ToyWorld.HallToYard);
        var canGoBack = session.Navigation.CanNavigate(ToyWorld.YardToHall);
        var backOutcome = session.Navigation.Navigate(ToyWorld.YardToHall);

        canReturnForward.ShouldBeFalse();
        canGoBack.ShouldBeTrue();
        backOutcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void Interact_DoorHotspot_HasImplicitConnectionRule()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Door)));
        var events = session.Update(TimeSpan.FromSeconds(5));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<MoveActorEvent>().ShouldNotBeEmpty();
        events.OfType<SceneChangedEvent>().ShouldContain(item => item.To == ToyWorld.Yard);
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.Chapter.ShouldBe(ToyWorld.ChapterTwo);
    }

    [Fact]
    public void Interact_ToolOnDoorHotspot_DoesNotUseImplicitConnectionRule()
    {
        var session = ToyWorld.CreateSession();
        session.State.Inventory.Add(ToyWorld.Coin);

        var outcome = session.Interact(new InteractionRequest(
            null,
            ToyWorld.Coin,
            new InteractionTarget.Hotspot(ToyWorld.Door)));
        var events = session.Update(TimeSpan.FromSeconds(5));

        outcome.Accepted.ShouldBeTrue();
        events.OfType<SceneChangedEvent>().ShouldBeEmpty();
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void Interact_PortalConnection_HasImplicitDefaultRule()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.CellarUnlocked);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Walk,
            null,
            new InteractionTarget.Scene(new ScenePoint(740, 240)),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<SceneChangedEvent>().ShouldContain(item => item.To == ToyWorld.Cellar);
        session.State.CurrentScene.ShouldBe(ToyWorld.Cellar);
    }

    [Fact]
    public void Validate_AllConnectionTriggerVariants_AreAccepted()
    {
        var world = ToyWorld.Create();
        var connection = world.FindConnection(ToyWorld.HallToCellar)!;
        var triggers = Enum.GetValues<SceneConnectionTrigger>();

        foreach (var trigger in triggers)
        {
            var replacement = connection with
            {
                Trigger = trigger,
                TriggerHotspot = trigger == SceneConnectionTrigger.Hotspot ? ToyWorld.Door : null,
                TriggerPoint = trigger == SceneConnectionTrigger.TravelNode ? new ScenePoint(740, 240) : null
            };
            var candidate = ToyWorld.ReplaceConnection(world, ToyWorld.Hall, ToyWorld.HallToCellar, replacement);

            candidate.Validate().IsValid.ShouldBeTrue($"{trigger} should validate: {string.Join("; ", candidate.Validate().Errors.Select(error => error.Message))}");
        }
    }

    [Fact]
    public void Navigate_SceneEvents_RunInDeclarationOrderWithConditions()
    {
        var session = ToyWorld.CreateSession();
        session.Navigation.NavigateTo(ToyWorld.Yard, ToyWorld.YardGate, SceneTransitionStyle.Fade, SceneNavigationCause.Scripted);
        session.State.Flags.Add(ToyWorld.EventsActive);

        var outcome = session.Navigation.Navigate(ToyWorld.YardToHall);

        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.Flags.ShouldContain(ToyWorld.HallEntered);
        session.State.Score.ShouldBe(1);
        var messages = outcome.Events.OfType<ShowMessageEvent>().Select(item => item.Text).ToList();
        messages.ShouldBe([ToyWorld.TextEventSequence, ToyWorld.TextWorldDefault]);
        var sceneChangedIndex = outcome.Events.ToList().FindIndex(item => item is SceneChangedEvent);
        var firstMessageIndex = outcome.Events.ToList().FindIndex(item => item is ShowMessageEvent);
        firstMessageIndex.ShouldBeGreaterThan(sceneChangedIndex);
    }

    [Fact]
    public void Navigate_ExitEventAndEnterEvent_OrderedAroundSceneChanged()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.EventsActive);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);

        var events = outcome.Events.ToList();
        var exitMessageIndex = events.FindIndex(item => item is ShowMessageEvent message && message.Text == ToyWorld.TextHallLook);
        var sceneChangedIndex = events.FindIndex(item => item is SceneChangedEvent);
        exitMessageIndex.ShouldBeGreaterThanOrEqualTo(0);
        sceneChangedIndex.ShouldBeGreaterThan(exitMessageIndex);
    }

    [Fact]
    public void Navigate_ExitEventConditionFalse_DoesNotRun()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);

        outcome.Events.OfType<ShowMessageEvent>().ShouldBeEmpty();
    }

    [Fact]
    public void Navigate_EnterEventWithSequence_RunsEffectsBeforeSequenceSteps()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.YardEvents);

        var transition = session.Navigation.Navigate(ToyWorld.HallToYard);

        session.State.Flags.ShouldContain(ToyWorld.YardEventEffectRan);
        session.State.ActiveSequences.ShouldContainKey(ToyWorld.EventSequence);
        transition.Events.OfType<ShowMessageEvent>().ShouldBeEmpty();

        var updateEvents = session.Update(TimeSpan.Zero);

        updateEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldBe([ToyWorld.TextEventSequence]);
        session.State.Flags.ShouldContain(ToyWorld.EventSequenceRan);
        session.State.ActiveSequences.ShouldBeEmpty();
    }

    [Fact]
    public void Navigate_EnterEventChangingScene_DoesNotStartEventSequence()
    {
        var world = ToyWorld.Create();
        var yard = world.FindScene(ToyWorld.Yard)!;
        var transitionEvent = yard.Events.Single(item => item.Id == ToyWorld.YardEnterSequence) with
        {
            Effects =
            [
                new SetFlag(ToyWorld.YardEventEffectRan),
                new ChangeScene(ToyWorld.Cellar, ToyWorld.CellarEntry)
            ]
        };
        world = ToyWorld.ReplaceScene(world, yard with { Events = [transitionEvent] });
        var session = new QuestSession(world, new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.YardEvents);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);
        var updateEvents = session.Update(TimeSpan.Zero);

        outcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Cellar);
        session.State.Flags.ShouldContain(ToyWorld.YardEventEffectRan);
        session.State.ActiveSequences.ShouldBeEmpty();
        updateEvents.OfType<ShowMessageEvent>().Select(item => item.Text).ShouldNotContain(ToyWorld.TextEventSequence);
    }

    [Fact]
    public void Navigate_EnterEventEndsGame_StopsRemainingEvents()
    {
        var world = ToyWorld.Create();
        var yard = world.FindScene(ToyWorld.Yard)!;
        var endingEvent = new SceneEventDefinition(
            new SceneEventId("event.test.end"),
            SceneEventKind.Enter,
            Effects: [new EndGame(ToyWorld.SuccessEnding)]);
        var afterEvent = new SceneEventDefinition(
            new SceneEventId("event.test.after"),
            SceneEventKind.Enter,
            Effects: [new SetFlag(ToyWorld.Secret), new ShowMessage(ToyWorld.TextHallDefault)]);
        world = ToyWorld.ReplaceScene(world, yard with { Events = [endingEvent, afterEvent] });
        var session = new QuestSession(world, new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);

        outcome.Accepted.ShouldBeTrue();
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
        outcome.Events.OfType<EndGameEvent>().ShouldContain(item => item.Ending == ToyWorld.SuccessEnding);
    }

    [Fact]
    public void Navigate_EnterEventStartsAnotherTransition_StopsRemainingEvents()
    {
        var world = ToyWorld.Create();
        var yard = world.FindScene(ToyWorld.Yard)!;
        var transitionEvent = new SceneEventDefinition(
            new SceneEventId("event.test.transition"),
            SceneEventKind.Enter,
            Effects: [new ChangeScene(ToyWorld.Cellar, ToyWorld.CellarEntry)]);
        var afterEvent = new SceneEventDefinition(
            new SceneEventId("event.test.after"),
            SceneEventKind.Enter,
            Effects: [new SetFlag(ToyWorld.Secret), new ShowMessage(ToyWorld.TextHallDefault)]);
        world = ToyWorld.ReplaceScene(world, yard with { Events = [transitionEvent, afterEvent] });
        var session = new QuestSession(world, new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);

        outcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(ToyWorld.Cellar);
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
        outcome.Events.OfType<SceneChangedEvent>().ShouldContain(item => item.To == ToyWorld.Cellar);
    }

    [Fact]
    public void Navigate_ExitEventInvalidatesConnectionCondition_AbortsAtomically()
    {
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.clear.cellar"),
            SceneEventKind.Exit,
            [new FlagSet(ToyWorld.CellarUnlocked)],
            [new ClearFlag(ToyWorld.CellarUnlocked), new ShowMessage(ToyWorld.TextHallLook)]);
        var world = ToyWorld.ReplaceScene(baseWorld, hall with { Events = [.. hall.Events, exitEvent] });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        var heroPosition = session.State.HeroState.Position;

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.Flags.ShouldContain(ToyWorld.CellarUnlocked);
        session.State.HeroState.Position.ShouldBe(heroPosition);
        session.State.VisitedScenes.ShouldNotContain(ToyWorld.Cellar);
        session.State.Scenes[ToyWorld.Hall].VisitCount.ShouldBe(1);
    }

    [Fact]
    public void NavigateTo_ExitEventInvalidatesSpawnCondition_AbortsAtomically()
    {
        var baseWorld = ToyWorld.Create();
        var cellar = baseWorld.FindScene(ToyWorld.Cellar)!;
        var conditionedSpawns = cellar.SpawnPoints
            .Select(spawn => spawn.Id == ToyWorld.CellarEntry
                ? spawn with { Conditions = [new FlagSet(ToyWorld.Secret)] }
                : spawn)
            .ToList();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.clear.secret"),
            SceneEventKind.Exit,
            [new FlagSet(ToyWorld.Secret)],
            [new ClearFlag(ToyWorld.Secret), new ShowMessage(ToyWorld.TextHallLook)]);
        var world = ToyWorld.ReplaceScene(
            ToyWorld.ReplaceScene(baseWorld, cellar with { SpawnPoints = conditionedSpawns }),
            hall with { Events = [.. hall.Events, exitEvent] });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.Secret);
        var heroPosition = session.State.HeroState.Position;

        var outcome = session.Navigation.NavigateTo(
            ToyWorld.Cellar,
            ToyWorld.CellarEntry,
            SceneTransitionStyle.Fade,
            SceneNavigationCause.Scripted);

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
        session.State.Flags.ShouldContain(ToyWorld.Secret);
        session.State.HeroState.Position.ShouldBe(heroPosition);
    }

    [Fact]
    public void Navigation_Properties_ExposeCurrentSceneAndSpawn()
    {
        var session = ToyWorld.CreateSession();
        var initialScene = session.Navigation.CurrentScene;
        var initialSpawn = session.Navigation.CurrentSpawn;
        session.State.Flags.Add(ToyWorld.CellarUnlocked);

        session.Navigation.Navigate(ToyWorld.HallToCellar);

        initialScene.ShouldBe(ToyWorld.Hall);
        initialSpawn.ShouldBe(ToyWorld.HallStart);
        session.Navigation.CurrentScene.ShouldBe(ToyWorld.Cellar);
        session.Navigation.CurrentSpawn.ShouldBe(ToyWorld.CellarEntry);
    }

    [Fact]
    public void Navigation_AfterGameEnded_AllEntryPointsAreRejected()
    {
        var session = ToyWorld.CreateSession();
        session.EnterScene(ToyWorld.Yard, ToyWorld.YardGate);
        session.Interact(new InteractionRequest(
            ToyWorld.Use,
            null,
            new InteractionTarget.Hotspot(ToyWorld.Tree),
            Approach: InteractionApproach.Immediate));

        var navigate = session.Navigation.Navigate(ToyWorld.YardToHall);
        var navigateTo = session.Navigation.NavigateTo(ToyWorld.Hall, ToyWorld.HallStart);
        var enter = session.EnterScene(ToyWorld.Hall, ToyWorld.HallStart);

        navigate.RejectionReason.ShouldBe("game ended");
        navigateTo.RejectionReason.ShouldBe("game ended");
        enter.RejectionReason.ShouldBe("game ended");
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
    }

    [Fact]
    public void Navigation_AfterEndingGameEffect_RemainingNavigationEffectsAreIgnored()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new EndGame(ToyWorld.SuccessEnding),
            new NavigateScene(ToyWorld.HallToYard),
            new ChangeScene(ToyWorld.Yard, ToyWorld.YardGate)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);

        var outcome = session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<SceneChangedEvent>().ShouldBeEmpty();
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void NavigateTo_UnknownSpawn_IsRejectedWithoutMutation()
    {
        var session = ToyWorld.CreateSession();

        var outcome = session.Navigation.NavigateTo(ToyWorld.Hall, new SpawnId("spawn.toy.missing"));

        outcome.Accepted.ShouldBeFalse();
        outcome.RejectionReason.ShouldBe("navigation rejected");
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
        session.State.CurrentSpawn.ShouldBe(ToyWorld.HallStart);
    }

    [Fact]
    public void Navigate_ExitEventEndsGame_StopsTransitionWithoutSceneChange()
    {
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.exit.ending"),
            SceneEventKind.Exit,
            Effects: [new EndGame(ToyWorld.SuccessEnding)]);
        var world = ToyWorld.ReplaceScene(baseWorld, hall with { Events = [.. hall.Events, exitEvent] });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<EndGameEvent>().ShouldNotBeEmpty();
        outcome.Events.OfType<SceneChangedEvent>().ShouldBeEmpty();
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);
    }

    [Fact]
    public void Navigate_ArrivalEffectEndsGame_StopsEnterEvents()
    {
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var connection = baseWorld.FindConnection(ToyWorld.HallToYard)!;
        var yard = baseWorld.FindScene(ToyWorld.Yard)!;
        var enterEvent = new SceneEventDefinition(
            new SceneEventId("event.test.enter.secret"),
            SceneEventKind.Enter,
            Effects: [new SetFlag(ToyWorld.Secret)]);
        var world = ToyWorld.ReplaceScene(
            ToyWorld.ReplaceConnection(
                baseWorld,
                ToyWorld.Hall,
                ToyWorld.HallToYard,
                connection with { Effects = [new EndGame(ToyWorld.SuccessEnding)] }),
            yard with { Events = [.. yard.Events, enterEvent] });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));

        var outcome = session.Navigation.Navigate(ToyWorld.HallToYard);

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<EndGameEvent>().ShouldNotBeEmpty();
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.CurrentScene.ShouldBe(ToyWorld.Yard);
        session.State.Flags.ShouldNotContain(ToyWorld.Secret);
    }

    [Fact]
    public void Navigate_WhenDestinationRuntimeWasOmittedFromSave_CreatesSceneRuntime()
    {
        var source = ToyWorld.CreateSession();
        var save = source.CreateSave();
        var sparseSave = save with
        {
            SceneRuntime = save.SceneRuntime
                .Where(pair => pair.Key != ToyWorld.Cellar)
                .ToDictionary(pair => pair.Key, pair => pair.Value)
        };
        var restored = ToyWorld.CreateSession();
        restored.Restore(sparseSave);
        restored.State.Flags.Add(ToyWorld.CellarUnlocked);

        var outcome = restored.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeTrue();
        restored.State.Scenes.ShouldContainKey(ToyWorld.Cellar);
        restored.State.Scenes[ToyWorld.Cellar].VisitCount.ShouldBe(1);
    }

    [Fact]
    public void Navigate_RollbackRestoresJournalAndVariables()
    {
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.clear.state"),
            SceneEventKind.Exit,
            [new FlagSet(ToyWorld.CellarUnlocked)],
            [new ClearFlag(ToyWorld.CellarUnlocked), new SetVariable(ToyWorld.Money, 0), new ShowMessage(ToyWorld.TextHallLook)]);
        var world = ToyWorld.ReplaceScene(baseWorld, hall with { Events = [.. hall.Events, exitEvent] });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        session.State.Variables[ToyWorld.Money] = 42;
        session.State.Journal.Add(new TextKey("text.toy.journal"));

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeFalse();
        outcome.Events.ShouldBeEmpty();
        session.State.Flags.ShouldContain(ToyWorld.CellarUnlocked);
        session.State.Variables[ToyWorld.Money].ShouldBe(42);
        session.State.Journal.Entries.ShouldContain(new TextKey("text.toy.journal"));
    }

    [Fact]
    public void Navigate_RollbackRestoresQuickItem()
    {
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.remove.quick"),
            SceneEventKind.Exit,
            [new FlagSet(ToyWorld.CellarUnlocked)],
            [new RemoveItem(ToyWorld.Coin), new ClearFlag(ToyWorld.CellarUnlocked)]);
        var world = ToyWorld.ReplaceScene(baseWorld, hall with { Events = [.. hall.Events, exitEvent] });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.RecordQuickItem(ToyWorld.Coin);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeFalse();
        session.State.Inventory.Contains(ToyWorld.Coin).ShouldBeTrue();
        session.State.QuickItemId.ShouldBe(ToyWorld.Coin);
    }

    [Fact]
    public void Navigate_RollbackRestoresItemVariables()
    {
        var itemVariable = new VariableId("variable.toy.item.charge");
        var baseWorld = ToyWorld.Create();
        var hall = baseWorld.FindScene(ToyWorld.Hall)!;
        var exitEvent = new SceneEventDefinition(
            new SceneEventId("event.test.remove.item-variable"),
            SceneEventKind.Exit,
            [new FlagSet(ToyWorld.CellarUnlocked)],
            [new RemoveItem(ToyWorld.Coin), new ClearFlag(ToyWorld.CellarUnlocked)]);
        var world = ToyWorld.ReplaceScene(baseWorld, hall with { Events = [.. hall.Events, exitEvent] });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        session.State.Inventory.Add(ToyWorld.Coin);
        session.State.Inventory.SetVariable(ToyWorld.Coin, itemVariable, 42);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeFalse();
        session.State.Inventory.Contains(ToyWorld.Coin).ShouldBeTrue();
        session.State.Inventory.GetVariable(ToyWorld.Coin, itemVariable).ShouldBe(42);
    }

    [Fact]
    public void Navigate_RecordsHeroTransitionWithExitPointAndEntry()
    {
        var session = ToyWorld.CreateSession();
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        var hero = session.State.HeroState;
        hero.Position = new ScenePoint(300, 200);
        var expectedEntry = new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100));

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        var expectedTransition = new SceneTransition(
            ToyWorld.Hall,
            new ScenePoint(300, 200),
            ToyWorld.Cellar,
            expectedEntry);
        hero.LastSceneTransition.ShouldBe(expectedTransition);
        hero.Entry.ShouldBe(expectedEntry);
        outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem().Entry.ShouldBe(expectedEntry);
    }

    [Fact]
    public void Navigate_WhenHeroSceneDiffersFromWorld_RecordsActorOriginTransition()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new PlaceActor(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(200, 100), Facing.Left)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));
        session.State.Flags.Add(ToyWorld.CellarUnlocked);
        var hero = session.State.HeroState;
        hero.Scene.ShouldBe(ToyWorld.Yard);
        session.State.CurrentScene.ShouldBe(ToyWorld.Hall);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        outcome.Accepted.ShouldBeTrue();
        var expectedEntry = new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100));
        hero.LastSceneTransition.ShouldBe(new SceneTransition(
            ToyWorld.Yard,
            new ScenePoint(200, 100),
            ToyWorld.Cellar,
            expectedEntry));
        outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem().From.ShouldBe(ToyWorld.Hall);
        var restored = new QuestSession(
            session.Definition,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        var restoredResult = restored.TryRestore(session.CreateSave(), out var error);
        restoredResult.ShouldBeTrue();
        error.ShouldBeNull();
    }

    [Fact]
    public void EnterScene_WhenWorldSceneUnchangedButHeroSceneDiffers_RecordsActorTransition()
    {
        var session = ToyWorld.CreateSessionWithEffects(
        [
            new PlaceActor(ToyWorld.Hero, ToyWorld.Yard, new ScenePoint(200, 100), Facing.Left)
        ]);
        session.State.Inventory.Add(ToyWorld.Letter);
        session.Interact(new InteractionRequest(
            ToyWorld.Talk,
            null,
            new InteractionTarget.InventoryItem(ToyWorld.Letter)));

        var outcome = session.EnterScene(ToyWorld.Hall, ToyWorld.HallStart);

        outcome.Accepted.ShouldBeTrue();
        var hero = session.State.HeroState;
        var expectedEntry = new SceneEntry(SceneEdge.Left, new ScenePoint(100, 100));
        hero.LastSceneTransition.ShouldBe(new SceneTransition(
            ToyWorld.Yard,
            new ScenePoint(200, 100),
            ToyWorld.Hall,
            expectedEntry));
        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem();
        sceneChanged.From.ShouldBe(ToyWorld.Hall);
        sceneChanged.To.ShouldBe(ToyWorld.Hall);
        sceneChanged.Entry.ShouldBe(expectedEntry);
    }

    [Fact]
    public void Navigate_SpawnWithExplicitEntryEdge_UsesExplicitEdge()
    {
        var world = ToyWorld.Create();
        var cellar = world.FindScene(ToyWorld.Cellar)!;
        var spawns = cellar.SpawnPoints
            .Select(spawn => spawn.Id == ToyWorld.CellarEntry
                ? spawn with { EntryEdge = SceneEdge.Right }
                : spawn)
            .ToList();
        world = ToyWorld.ReplaceScene(world, cellar with { SpawnPoints = spawns });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.CellarUnlocked);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        var expectedEntry = new SceneEntry(SceneEdge.Right, new ScenePoint(100, 100));
        outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem().Entry.ShouldBe(expectedEntry);
        session.State.HeroState.Entry.ShouldBe(expectedEntry);
        session.State.HeroState.LastSceneTransition!.Value.Entry.ShouldBe(expectedEntry);
    }

    [Fact]
    public void Navigate_SpawnWithExplicitEntryEdge_SceneChangedEventExposesEntryEdge()
    {
        var world = ToyWorld.Create();
        var cellar = world.FindScene(ToyWorld.Cellar)!;
        var spawns = cellar.SpawnPoints
            .Select(spawn => spawn.Id == ToyWorld.CellarEntry
                ? spawn with { EntryEdge = SceneEdge.Bottom }
                : spawn)
            .ToList();
        world = ToyWorld.ReplaceScene(world, cellar with { SpawnPoints = spawns });
        var session = new QuestSession(
            world,
            new QuestClock(new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero)));
        session.State.Flags.Add(ToyWorld.CellarUnlocked);

        var outcome = session.Navigation.Navigate(ToyWorld.HallToCellar);

        var sceneChanged = outcome.Events.OfType<SceneChangedEvent>().ShouldHaveSingleItem();
        sceneChanged.EntryEdge.ShouldBe(SceneEdge.Bottom);
        sceneChanged.Entry.Point.ShouldBe(new ScenePoint(100, 100));
    }

    [Fact]
    public void CreateSession_InitializesActorTransitionAndPursuitStateAsNull()
    {
        var session = ToyWorld.CreateSession();

        foreach (var actor in session.State.Actors.Values)
        {
            actor.Entry.ShouldBeNull();
            actor.LastSceneTransition.ShouldBeNull();
            actor.PursuitState.ShouldBeNull();
        }
    }
}
