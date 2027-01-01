using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class Act3WalkthroughTests
{
    [Fact]
    public void Arrival_BusStopsThenHeroAppearsAndStandingOnRoadAfterItLeaves()
    {
        var events = new List<QuestEvent>();
        var session = PrepareAct3(completeArrival: false, events);

        session.State.Chapter.ShouldBe(Chapters.Act3);
        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.CurrentSpawn.ShouldBe(Spawns.VillageFromBus);
        session.State.ActiveSequences.ShouldContainKey(Sequences.Act3Arrival);

        var rightEntry = new ScenePoint(1100, 352);
        var stop = new ScenePoint(66, 352);
        var leftExit = new ScenePoint(-990, 352);
        var arrivalEvents = new List<QuestEvent>();

        arrivalEvents.AddRange(session.Update(TimeSpan.Zero));
        session.State.HeroState.Visible.ShouldBeFalse();
        session.State.Flags.ShouldContain(Flags.BusVisible);
        session.State.Scenes[Scenes.Village].SpritePositions[Assets.BusStopBus]
            .ShouldBe(rightEntry);

        arrivalEvents.AddRange(session.Update(TimeSpan.FromSeconds(4)));
        session.State.Scenes[Scenes.Village].SpritePositions[Assets.BusStopBus]
            .ShouldBe(stop);
        session.State.HeroState.Visible.ShouldBeFalse();
        arrivalEvents.OfType<PlaySoundEvent>().ShouldContain(sound => sound.Cue == AudioCues.BusStop && sound.Loop);

        arrivalEvents.AddRange(session.Update(TimeSpan.FromSeconds(5)));
        session.State.HeroState.Visible.ShouldBeTrue();
        session.State.HeroState.Position.ShouldBe(new ScenePoint(603, 725));
        session.State.Scenes[Scenes.Village].SpritePositions[Assets.BusStopBus]
            .ShouldBe(stop);
        arrivalEvents.OfType<PlaySoundEvent>().ShouldContain(sound => sound.Cue == AudioCues.BusEngine && sound.Loop);

        arrivalEvents.AddRange(session.Update(TimeSpan.FromSeconds(4)));
        session.State.Scenes[Scenes.Village].SpritePositions[Assets.BusStopBus]
            .ShouldBe(leftExit);
        session.State.Flags.ShouldNotContain(Flags.BusVisible);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.Act3Arrival);
        session.State.HeroState.Visible.ShouldBeTrue();
        session.InputLocked.ShouldBeFalse();
        arrivalEvents.OfType<StopSoundEvent>().ShouldContain(stopSound => stopSound.Cue == AudioCues.BusEngine);
    }

    [Fact]
    public void Village_PickUpStickAndWalkToBekishYard_StartsDogEncounter()
    {
        var session = PrepareAct3();
        var events = new List<QuestEvent>();
        var scoreBefore = session.State.Score;

        Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.VillageStick),
            events: events);

        session.State.Score.ShouldBe(scoreBefore + 5);
        session.State.Inventory.Contains(Items.StickNails).ShouldBeTrue();
        session.State.Scenes[Scenes.Village].Hotspots[Hotspots.VillageStick]
            .VisibleOverride.ShouldBe(false);
        events.OfType<PlaySoundEvent>().ShouldContain(sound => sound.Cue == AudioCues.Item);
        events.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.VillageStickTaken);

        Act(
            session,
            Verbs.Walk,
            new InteractionTarget.Hotspot(Hotspots.VillageExitBekish),
            events: events);

        session.State.CurrentScene.ShouldBe(Scenes.BekishYard);
        session.State.CurrentSpawn.ShouldBe(Spawns.BekishYardFromVillage);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogChaseBekishYard);
        session.State.Actors[Actors.Dog].Visible.ShouldBeTrue();
        session.State.Actors[Actors.Dog].Position.ShouldBe(VovachkaChaseValues.DogBekishStart);
        session.State.Flags.ShouldNotContain(Flags.DogChasing);
    }

    [Fact]
    public void Dog_SleepingSausageStopsChaseThenWakesAfterTwentySecondsInBekishYard()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.SausageSleeping);
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);

        session.Update(VovachkaChaseValues.DogBekishDelay - TimeSpan.FromSeconds(1));
        session.State.Flags.ShouldNotContain(Flags.DogChasing);
        session.Update(TimeSpan.FromSeconds(1));
        session.State.Flags.ShouldContain(Flags.DogChasing);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
        session.Update(TimeSpan.Zero);
        session.Update(TimeSpan.FromSeconds(1));
        var dogPositionAfterChase = session.State.Actors[Actors.Dog].Position;
        dogPositionAfterChase.X.ShouldBeLessThan(VovachkaChaseValues.DogBekishStart.X);

        var sleep = session.Interact(new InteractionRequest(
            null,
            Items.SausageSleeping,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));

        sleep.Accepted.ShouldBeTrue();
        sleep.Events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.DogSleepingSausage);
        session.State.Flags.ShouldContain(Flags.DogAsleep);
        session.State.Flags.ShouldNotContain(Flags.DogChasing);
        session.State.Inventory.Contains(Items.SausageSleeping).ShouldBeFalse();
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogSleepBekishYard);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        session.State.Actors[Actors.Dog].PursuitState.ShouldBeNull();

        session.Update(VovachkaChaseValues.DogBekishSleepDuration - TimeSpan.FromSeconds(1));
        session.State.Flags.ShouldContain(Flags.DogAsleep);
        var wakeEvents = session.Update(TimeSpan.FromSeconds(1));

        wakeEvents.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.DogWakes);
        session.State.Flags.ShouldNotContain(Flags.DogAsleep);
        session.State.Flags.ShouldContain(Flags.DogChasing);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
    }

    [Fact]
    public void Dog_RegularSausageIsEatenWithoutSleeping()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.Sausage);
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);

        var outcome = session.Interact(new InteractionRequest(
            null,
            Items.Sausage,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.DogAteSausage);
        session.State.Flags.ShouldNotContain(Flags.DogAsleep);
        session.State.Flags.ShouldContain(Flags.DogChasing);
        session.State.Inventory.Contains(Items.Sausage).ShouldBeTrue();
    }

    [Fact]
    public void Dog_SleepingThenStickKillSetsDeadAndHidesActor()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.SausageSleeping);
        session.State.Inventory.Add(Items.StickNails);
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);

        session.Interact(new InteractionRequest(
            null,
            Items.SausageSleeping,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));
        var scoreBeforeKill = session.State.Score;
        var killOutcome = session.Interact(new InteractionRequest(
            null,
            Items.StickNails,
            new InteractionTarget.Actor(Actors.Dog)));
        var events = new List<QuestEvent>(killOutcome.Events);
        killOutcome.Accepted.ShouldBeTrue();
        session.State.PendingInteraction.ShouldNotBeNull();
        events.AddRange(Drive(session));

        session.State.Score.ShouldBe(scoreBeforeKill + 20);
        session.State.Flags.ShouldContain(Flags.DogDead);
        session.State.Flags.ShouldNotContain(Flags.DogAsleep);
        session.State.Flags.ShouldNotContain(Flags.DogChasing);
        session.State.Actors[Actors.Dog].Visible.ShouldBeFalse();
        session.State.Actors[Actors.Dog].PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
        events.OfType<PlaySoundEvent>().ShouldContain(sound => sound.Cue == AudioCues.DogHit);
        events.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.DogDead);
        session.State.Inventory.Contains(Items.StickNails).ShouldBeTrue();
        session.EnterScene(Scenes.Village, Spawns.VillageFromBekishYard);
        session.Update(VovachkaChaseValues.DogBekishDelay);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        session.State.Actors[Actors.Dog].Visible.ShouldBeFalse();
    }

    [Fact]
    public void Dog_StickFailsWhenDogIsAwake()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.StickNails);
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);

        var outcome = session.Interact(new InteractionRequest(
            null,
            Items.StickNails,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.DogStickTooFast);
        session.State.Flags.ShouldNotContain(Flags.DogDead);
    }

    [Fact]
    public void Dog_HammerScaresDogAwayAndConsumesHammer()
    {
        var session = PrepareAct3();
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);

        var outcome = session.Interact(new InteractionRequest(
            null,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.DogHammer);
        session.State.Inventory.Contains(Items.Hammer).ShouldBeFalse();
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        session.Update(TimeSpan.Zero);
        session.State.Flags.ShouldNotContain(Flags.DogChasing);
        session.State.Actors[Actors.Dog].Visible.ShouldBeFalse();
        session.State.Actors[Actors.Dog].PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldBeEmpty();
        session.EnterScene(Scenes.Village, Spawns.VillageFromBekishYard);
        session.Update(VovachkaChaseValues.DogBekishDelay);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        session.State.Actors[Actors.Dog].Visible.ShouldBeFalse();
    }

    [Fact]
    public void Dog_SleepingSausageInVillage_WakesAfterTenSecondsAndResumesChase()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.SausageSleeping);

        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);
        session.EnterScene(Scenes.Village, Spawns.VillageFromBekishYard);

        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.Flags.ShouldContain(Flags.DogChasing);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
        session.State.Actors[Actors.Dog].Visible.ShouldBeTrue();
        session.State.HeroState.Position = new ScenePoint(300, 700);
        session.Update(TimeSpan.Zero);
        var dog = session.State.Actors[Actors.Dog];
        dog.Scene.ShouldBe(Scenes.BekishYard);
        dog.PursuitState.ShouldNotBeNull();
        dog.PursuitState!.TargetEntry.ShouldBe(
            new SceneEntry(SceneEdge.Right, new ScenePoint(1067, 667)));
        dog.PursuitState.ExitPoint.ShouldBe(new ScenePoint(43, 693));
        var remaining = VovachkaChaseValues.DogBekishStart
            .DistanceTo(new ScenePoint(43, 693));
        session.Update(TimeSpan.FromSeconds((remaining / VovachkaChaseValues.DogSpeed) + 0.05));
        dog.Scene.ShouldBe(Scenes.Village);

        var sleep = session.Interact(new InteractionRequest(
            null,
            Items.SausageSleeping,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));

        sleep.Accepted.ShouldBeTrue();
        sleep.Events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.DogSleepingSausage);
        session.State.Flags.ShouldContain(Flags.DogAsleep);
        session.State.Actors[Actors.Dog].PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogSleepVillage);

        session.Update(VovachkaChaseValues.DogVillageSleepDuration - TimeSpan.FromSeconds(1));
        session.State.Flags.ShouldContain(Flags.DogAsleep);

        var wakeEvents = session.Update(TimeSpan.FromSeconds(1));

        wakeEvents.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.DogWakes);
        session.State.Flags.ShouldNotContain(Flags.DogAsleep);
        session.State.Flags.ShouldContain(Flags.DogChasing);
        session.State.Actors[Actors.Dog].Visible.ShouldBeTrue();
        session.State.Actors[Actors.Dog].Position.ShouldBe(VovachkaChaseValues.DogVillageStart);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
    }

    [Fact]
    public void Dog_WakeOutsideAct3DogScene_PendsChaseUntilReturningToSupportedScene()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.SausageSleeping);

        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);
        session.EnterScene(Scenes.Village, Spawns.VillageFromBekishYard);
        session.State.HeroState.Position = new ScenePoint(300, 700);
        session.Update(TimeSpan.Zero);
        var remaining = VovachkaChaseValues.DogBekishStart
            .DistanceTo(new ScenePoint(43, 693));
        session.Update(TimeSpan.FromSeconds((remaining / VovachkaChaseValues.DogSpeed) + 0.05));
        session.State.Actors[Actors.Dog].Scene.ShouldBe(Scenes.Village);

        session.Interact(new InteractionRequest(
            null,
            Items.SausageSleeping,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));

        session.State.ActiveSequences.ShouldContainKey(Sequences.DogSleepVillage);
        session.State.Flags.ShouldContain(Flags.DogAsleep);

        session.EnterScene(Scenes.GrandfatherYard, Spawns.GrandfatherYardFromVillage);
        session.State.CurrentScene.ShouldBe(Scenes.GrandfatherYard);

        var wakeEvents = session.Update(VovachkaChaseValues.DogVillageSleepDuration);

        wakeEvents.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.DogWakes);
        session.State.Flags.ShouldNotContain(Flags.DogAsleep);
        session.State.Flags.ShouldContain(Flags.DogChasing);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.DogPursuit);
        session.State.Actors[Actors.Dog].Scene.ShouldNotBe(Scenes.GrandfatherYard);
        session.State.Ending.ShouldBeNull();

        session.EnterScene(Scenes.Village, Spawns.VillageFromGrandfatherYard);
        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.Actors[Actors.Dog].Visible.ShouldBeTrue();
        session.State.Actors[Actors.Dog].Position.ShouldBe(VovachkaChaseValues.DogVillageStart);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
    }

    [Fact]
    public void Dog_CrossingToVillageDuringChase_PlacesDogAwayFromSpawnAndContinuesPursuit()
    {
        var session = PrepareAct3();
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);
        var startEvents = session.Update(TimeSpan.Zero);
        startEvents.OfType<PlaySoundEvent>().ShouldContain(sound => sound.Cue == AudioCues.Dog);

        var dog = session.State.Actors[Actors.Dog];
        dog.Position.ShouldBe(VovachkaChaseValues.DogBekishStart);
        session.State.HeroState.Position = new ScenePoint(43, 693);
        session.EnterScene(Scenes.Village, Spawns.VillageFromBekishYard);
        var transitionEvents = new List<QuestEvent>();

        var handoffEvents = session.Update(TimeSpan.Zero);
        transitionEvents.AddRange(handoffEvents);

        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.CurrentSpawn.ShouldBe(Spawns.VillageFromBekishYard);
        session.State.Chapter.ShouldBe(Chapters.Act3);
        session.State.Flags.ShouldContain(Flags.DogChasing);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.Act3Arrival);
        handoffEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        handoffEvents.OfType<PlaySoundEvent>().ShouldBeEmpty();
        dog.Scene.ShouldBe(Scenes.BekishYard);
        dog.Visible.ShouldBeTrue();
        dog.Position.ShouldBe(VovachkaChaseValues.DogBekishStart);
        dog.PursuitState.ShouldNotBeNull();
        var expectedRemaining = VovachkaChaseValues.DogBekishStart
            .DistanceTo(new ScenePoint(43, 693));
        dog.PursuitState!.RemainingDistance.ShouldBe(expectedRemaining, 0.01);
        dog.PursuitState.ExitPoint.ShouldBe(new ScenePoint(43, 693));
        dog.PursuitState.TargetEntry.ShouldBe(
            new SceneEntry(SceneEdge.Right, new ScenePoint(1067, 667)));

        session.State.HeroState.Position = new ScenePoint(300, 700);
        var delay = expectedRemaining / VovachkaChaseValues.DogSpeed;
        var midEvents = session.Update(TimeSpan.FromSeconds(delay - 0.1));

        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        transitionEvents.AddRange(midEvents);
        dog.Scene.ShouldBe(Scenes.BekishYard);
        dog.PursuitState!.RemainingDistance.ShouldBe(30, 0.01);

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.1));
        transitionEvents.AddRange(arrivalEvents);

        var placed = arrivalEvents.OfType<PlaceActorEvent>()
            .Single(item => item.Actor == Actors.Dog);
        placed.Scene.ShouldBe(Scenes.Village);
        placed.Point.ShouldBe(new ScenePoint(1067, 667));
        dog.Scene.ShouldBe(Scenes.Village);
        dog.Position.ShouldBe(new ScenePoint(1067, 667));
        dog.Entry.ShouldBe(new SceneEntry(SceneEdge.Right, new ScenePoint(1067, 667)));
        dog.PursuitState.ShouldBeNull();
        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.Act3Arrival);
        transitionEvents.OfType<PlaySoundEvent>().ShouldBeEmpty();
    }

    [Fact]
    public void Dog_CrossingToBekishDuringChase_WaitsRemainingDistanceThenEntersFromLeft()
    {
        var session = PrepareAct3();
        session.State.Flags.Add(Flags.DogChasing);
        session.EnterScene(Scenes.Village, Spawns.VillageFromGrandfatherYard);
        session.Update(TimeSpan.Zero);
        var dog = session.State.Actors[Actors.Dog];
        dog.Scene.ShouldBe(Scenes.Village);
        dog.Position.ShouldBe(VovachkaChaseValues.DogVillageStart);
        session.State.HeroState.Position = new ScenePoint(900, 700);

        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(900, 600);

        var expectedRemaining = VovachkaChaseValues.DogVillageStart
            .DistanceTo(new ScenePoint(900, 700));
        dog.Scene.ShouldBe(Scenes.Village);
        dog.PursuitState.ShouldNotBeNull();
        dog.PursuitState!.RemainingDistance.ShouldBe(expectedRemaining, 0.01);
        dog.PursuitState.TargetEntry.ShouldBe(
            new SceneEntry(SceneEdge.Left, new ScenePoint(43, 693)));

        var delay = expectedRemaining / VovachkaChaseValues.DogSpeed;
        var midEvents = session.Update(TimeSpan.FromSeconds(delay - 0.1));

        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        dog.Scene.ShouldBe(Scenes.Village);

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.1));

        arrivalEvents.OfType<PlaceActorEvent>()
            .ShouldContain(item =>
                item.Actor == Actors.Dog &&
                item.Scene == Scenes.BekishYard &&
                item.Point == new ScenePoint(43, 693));
        dog.Scene.ShouldBe(Scenes.BekishYard);
        dog.Position.ShouldBe(new ScenePoint(43, 693));
        dog.Entry.ShouldBe(new SceneEntry(SceneEdge.Left, new ScenePoint(43, 693)));
        dog.PursuitState.ShouldBeNull();
    }

    [Fact]
    public void Dog_MidHandoffSaveRestore_PreservesPursuitAndRemainingDelay()
    {
        var session = PrepareAct3();
        session.State.Flags.Add(Flags.DogChasing);
        session.EnterScene(Scenes.Village, Spawns.VillageFromGrandfatherYard);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(900, 700);
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(900, 600);
        var expectedRemaining = VovachkaChaseValues.DogVillageStart
            .DistanceTo(new ScenePoint(900, 700));
        var delay = expectedRemaining / VovachkaChaseValues.DogSpeed;
        session.Update(TimeSpan.FromSeconds(delay - 0.1));
        var save = session.CreateSave();

        var restored = Act1TestDriver.NewSession();
        restored.Restore(save);

        restored.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
        var dog = restored.State.Actors[Actors.Dog];
        dog.Scene.ShouldBe(Scenes.Village);
        dog.PursuitState.ShouldNotBeNull();
        dog.PursuitState!.RemainingDistance.ShouldBe(30, 0.01);
        dog.PursuitState.TargetEntry.ShouldBe(
            new SceneEntry(SceneEdge.Left, new ScenePoint(43, 693)));

        restored.Update(TimeSpan.FromSeconds(0.1));

        dog.Scene.ShouldBe(Scenes.BekishYard);
        dog.Position.ShouldBe(new ScenePoint(43, 693));
        dog.PursuitState.ShouldBeNull();
    }

    [Fact]
    public void Dog_StickMissesIfDogWakesBeforeApproachCompletes()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.SausageSleeping);
        session.State.Inventory.Add(Items.StickNails);
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);

        session.Interact(new InteractionRequest(
            null,
            Items.SausageSleeping,
            new InteractionTarget.Actor(Actors.Dog),
            Approach: InteractionApproach.Immediate));
        var scoreBeforeKill = session.State.Score;
        var kill = session.Interact(new InteractionRequest(
            null,
            Items.StickNails,
            new InteractionTarget.Actor(Actors.Dog)));
        kill.Accepted.ShouldBeTrue();
        session.State.PendingInteraction.ShouldNotBeNull();

        session.State.Flags.Remove(Flags.DogAsleep);
        var events = Drive(session);

        session.State.Score.ShouldBe(scoreBeforeKill);
        events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.DogStickTooFast);
        events.OfType<PlaySoundEvent>()
            .ShouldNotContain(sound => sound.Cue == AudioCues.DogHit);
        session.State.Flags.ShouldNotContain(Flags.DogDead);
        session.State.Actors[Actors.Dog].Visible.ShouldBeTrue();
    }

    [Fact]
    public void Dog_CatchingHero_EndsWithDogCatchFailureAndGameOverReason()
    {
        var session = PrepareAct3();
        session.State.Inventory.Add(Items.StickNails);
        session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
        session.Update(VovachkaChaseValues.DogBekishDelay);
        var events = new List<QuestEvent>();
        for (var index = 0; index < 10 && session.Status == QuestStatus.Running; index++)
        {
            events.AddRange(session.Update(TimeSpan.FromSeconds(1)));
        }

        session.State.Ending.ShouldBe(Endings.DogCatch);
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.Chapter.ShouldBe(Chapters.Act3);
        session.State.CurrentScene.ShouldBe(Scenes.BekishYard);
        session.State.ActiveSequences.ShouldBeEmpty();
        session.State.Inventory.Contains(Items.StickNails).ShouldBeTrue();
        events.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.DogCatch);
        events.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == AudioCues.MusicFailure);
        events.OfType<EndGameEvent>().ShouldContain(end =>
            end.Ending == Endings.DogCatch && end.Kind == EndingKind.Failure);
    }

    [Fact]
    public void Restore_SaveWithoutDogActor_PlacesDogWhenEnteringBekishYardAndStartsChase()
    {
        var source = PrepareAct3();
        var save = source.CreateSave();
        var checkpoint = save.ChapterCheckpoint!;
        var actorsWithoutDog = save.Actors
            .Where(entry => entry.Key != Actors.Dog)
            .ToDictionary(entry => entry.Key, entry => entry.Value);
        var checkpointActorsWithoutDog = checkpoint.Actors
            .Where(entry => entry.Key != Actors.Dog)
            .ToDictionary(entry => entry.Key, entry => entry.Value);
        var legacySave = save with
        {
            Actors = actorsWithoutDog,
            ChapterCheckpoint = checkpoint with { Actors = checkpointActorsWithoutDog }
        };
        var restored = Act1TestDriver.NewSession();

        restored.Restore(legacySave);
        restored.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);

        restored.State.Actors.ShouldContainKey(Actors.Dog);
        var dog = restored.State.Actors[Actors.Dog];
        dog.Visible.ShouldBeTrue();
        dog.Scene.ShouldBe(Scenes.BekishYard);
        dog.Position.ShouldBe(VovachkaChaseValues.DogBekishStart);
        restored.State.ActiveSequences.ShouldContainKey(Sequences.DogChaseBekishYard);

        restored.Update(VovachkaChaseValues.DogBekishDelay);
        restored.Update(TimeSpan.Zero);

        restored.State.Flags.ShouldContain(Flags.DogChasing);
        restored.State.ActiveSequences.ShouldContainKey(Sequences.DogPursuit);
    }

    [Fact]
    public void GrandfatherYard_WithDogDeadAndBread_ShowsWinEndingMessages()
    {
        var session = PrepareAct3();
        session.State.Flags.Add(Flags.DogDead);
        session.State.Inventory.Add(Items.Bread);
        var events = new List<QuestEvent>();
        var scoreBefore = session.State.Score;

        var enter = session.EnterScene(Scenes.GrandfatherYard, Spawns.GrandfatherYardFromVillage);
        events.AddRange(enter.Events);
        events.AddRange(session.Update(TimeSpan.Zero));

        session.State.Score.ShouldBe(scoreBefore + 5);
        session.State.Flags.ShouldContain(Flags.EndingWin);
        session.State.Ending.ShouldBe(Endings.Win);
        session.Status.ShouldBe(QuestStatus.Ended);
        events.OfType<ShowMessageEvent>().ShouldContain(message =>
            message.Text == Texts.WinGrandfatherThanks && message.Speaker == Texts.SpeakerGrandfather);
        events.OfType<ShowMessageEvent>().ShouldContain(message =>
            message.Text == Texts.WinBreadLine && message.Speaker == Texts.SpeakerGrandmother);
        events.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.WinCongratulations);
        events.OfType<EndGameEvent>().ShouldContain(end =>
            end.Ending == Endings.Win && end.Kind == EndingKind.Success);
    }

    [Fact]
    public void GrandfatherYard_WithDogDeadButNoBread_SkipsBreadLine()
    {
        var session = PrepareAct3();
        session.State.Flags.Add(Flags.DogDead);
        var events = new List<QuestEvent>();
        var scoreBefore = session.State.Score;

        var enter = session.EnterScene(Scenes.GrandfatherYard, Spawns.GrandfatherYardFromVillage);
        events.AddRange(enter.Events);
        events.AddRange(session.Update(TimeSpan.Zero));

        session.State.Score.ShouldBe(scoreBefore);
        session.State.Ending.ShouldBe(Endings.Win);
        events.OfType<ShowMessageEvent>().ShouldNotContain(message => message.Text == Texts.WinBreadLine);
    }

    [Fact]
    public void GrandfatherYard_WithoutDogDead_DoesNotEndGame()
    {
        var session = PrepareAct3();

        session.EnterScene(Scenes.GrandfatherYard, Spawns.GrandfatherYardFromVillage);
        session.Update(TimeSpan.Zero);

        session.Status.ShouldBe(QuestStatus.Running);
        session.State.Ending.ShouldBeNull();
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.GrandfatherEnding);
    }

    private static QuestSession PrepareAct3(bool completeArrival = true, List<QuestEvent>? events = null)
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.AcquireBagAndCloseWardrobe(session);
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomHammer));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomExitHall));
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitLiving));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingDoor));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingKey));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingWallet));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingDoorClose));
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.LivingExitHall));
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToilet));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToiletSeat));
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.CorridorExitHall));
        Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallExitStreet),
            tool: Items.Key);
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BusStopTicketWindow));
        session.ContinueDialogue();
        var ticket = session.ChooseDialogueOption("bus.varoni");
        events?.AddRange(ticket.Events);

        for (var index = 0; index < 100; index++)
        {
            var updateEvents = session.Update(TimeSpan.FromSeconds(1));
            events?.AddRange(updateEvents);
            if (!completeArrival && session.State.CurrentScene == Scenes.Village)
            {
                break;
            }

            if (completeArrival &&
                session.State.Chapter == Chapters.Act3 &&
                session.State.CurrentScene == Scenes.Village &&
                !session.State.ActiveSequences.ContainsKey(Sequences.Act3Arrival) &&
                !session.IsBusy &&
                !session.InputLocked)
            {
                break;
            }
        }

        return session;
    }

    private static InteractionOutcome Act(
        QuestSession session,
        VerbId verb,
        InteractionTarget target,
        ItemId? tool = null,
        List<QuestEvent>? events = null)
    {
        var outcome = session.Interact(new InteractionRequest(verb, tool, target));
        events?.AddRange(outcome.Events);
        var driven = Drive(session);
        events?.AddRange(driven);
        return outcome;
    }

    private static List<QuestEvent> Drive(QuestSession session, int maxSteps = 32)
    {
        var events = new List<QuestEvent>();
        for (var index = 0;
             index < maxSteps && session.Status == QuestStatus.Running && (session.IsBusy || session.InputLocked);
             index++)
        {
            events.AddRange(session.Update(TimeSpan.FromSeconds(5)));
        }

        return events;
    }

}
