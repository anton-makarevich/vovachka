using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class Act2WalkthroughTests
{
    [Fact]
    public void Walkthrough_Act2ShopsPharmacyAlarmAndBus_ReachesAct3OrFailureAsExpected()
    {
        var events = new List<QuestEvent>();
        var session = PrepareAct2(events);

        session.State.Chapter.ShouldBe(Chapters.Act2);
        session.State.CurrentScene.ShouldBe(Scenes.Street);
        session.State.Inventory.Contains(Items.Hammer).ShouldBeTrue();
        session.State.Inventory.Contains(Items.Wallet).ShouldBeTrue();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(150);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.StreetForgotKey);
        var scoreAtAct2Start = session.State.Score;

        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitShop), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.ShopExterior);
        session.State.CurrentSpawn.ShouldBe(Spawns.ShopExteriorFromStreet);

        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.ShopExteriorEntrance), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.ShopInterior);
        session.State.CurrentSpawn.ShouldBe(Spawns.ShopInteriorFromStreet);

        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.ShopInteriorCashier), events: events);
        session.State.ActiveDialogue.ShouldNotBeNull();
        session.ContinueDialogue();
        session.Dialogues.GetAvailableChoices().Select(choice => choice.Id)
            .ShouldContain("shop.bread");

        var bread = session.ChooseDialogueOption("shop.bread");
        bread.Accepted.ShouldBeTrue();
        session.State.Inventory.Contains(Items.Bread).ShouldBeTrue();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(131);
        session.State.Score.ShouldBe(scoreAtAct2Start + 1);

        var moonshine = session.ChooseDialogueOption("shop.moonshine");
        moonshine.Accepted.ShouldBeTrue();
        session.State.Inventory.Contains(Items.Moonshine).ShouldBeTrue();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(101);
        session.State.Score.ShouldBe(scoreAtAct2Start + 6);
        moonshine.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.ShopMoonshineOffer);
        session.ContinueDialogue();

        var sausage = session.ChooseDialogueOption("shop.sausage");
        sausage.Accepted.ShouldBeTrue();
        session.State.Inventory.Contains(Items.Sausage).ShouldBeTrue();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(56);
        session.State.Score.ShouldBe(scoreAtAct2Start + 11);

        var leave = session.ChooseDialogueOption("shop.leave");
        leave.Accepted.ShouldBeTrue();
        leave.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.ShopThanks);
        session.ContinueDialogue();
        session.State.ActiveDialogue.ShouldBeNull();

        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.ShopInteriorExit), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.ShopExterior);

        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.ShopExteriorExitPharmacy), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.PharmacyExterior);

        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.PharmacyExteriorEntrance), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.PharmacyInterior);

        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.PharmacyInteriorCashier), events: events);
        session.ContinueDialogue();
        var vitamins = session.ChooseDialogueOption("pharmacy.vitamins");
        vitamins.Accepted.ShouldBeTrue();
        session.State.Inventory.Contains(Items.Vitamins).ShouldBeTrue();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(18);
        session.State.Score.ShouldBe(scoreAtAct2Start + 11);
        var poorAspirin = session.ChooseDialogueOption("pharmacy.aspirin");
        poorAspirin.Accepted.ShouldBeTrue();
        poorAspirin.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.ShopNoMoney);
        session.ContinueDialogue();
        var prescription = session.ChooseDialogueOption("pharmacy.sleeping-pills");
        prescription.Accepted.ShouldBeTrue();
        prescription.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.PharmacyPrescription);
        session.ContinueDialogue();
        session.ChooseDialogueOption("pharmacy.leave");
        session.ContinueDialogue();
        session.State.ActiveDialogue.ShouldBeNull();

        var glassEvents = new List<QuestEvent>();
        Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.PharmacyInteriorCabinet),
            tool: Items.Hammer,
            events: glassEvents);
        session.State.Flags.ShouldContain(Flags.PharmacyGlassBroken);
        session.State.Inventory.Contains(Items.Hammer).ShouldBeFalse();
        session.State.Score.ShouldBe(scoreAtAct2Start + 21);
        glassEvents.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Glass);
        glassEvents.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Alarm && item.Loop);

        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.PharmacyInteriorPills), events: events);
        session.State.Inventory.Contains(Items.SleepingPills).ShouldBeTrue();
        session.State.Flags.ShouldContain(Flags.PharmacyPillsTaken);
        session.State.Score.ShouldBe(scoreAtAct2Start + 26);

        session.Update(VovachkaChaseValues.PharmacyAlarmDelay);
        session.State.Flags.ShouldContain(Flags.AlarmActive);
        session.Update(TimeSpan.Zero);
        session.State.Actors[Actors.Policeman].Scene.ShouldBe(Scenes.PharmacyInterior);

        var disarm = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Moonshine,
            new InteractionTarget.Actor(Actors.Policeman)));
        disarm.Accepted.ShouldBeTrue();
        disarm.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.PolicemanMoonshine);
        session.State.Flags.ShouldNotContain(Flags.AlarmActive);
        session.State.Actors[Actors.Policeman].Visible.ShouldBeTrue();
        session.State.Actors[Actors.Policeman].MovementTarget.ShouldBeNull();
        session.State.Inventory.Contains(Items.Moonshine).ShouldBeFalse();
        session.State.Score.ShouldBe(scoreAtAct2Start + 36);
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void BusTicket_Varoni_PurchasesTicketRidesBusAndStartsAct3()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 150);
        var scoreBeforeTicket = session.State.Score;
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        session.State.CurrentScene.ShouldBe(Scenes.BusStop);

        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BusStopTicketWindow));
        session.State.ActiveDialogue.ShouldNotBeNull();
        session.ContinueDialogue();
        session.Dialogues.GetAvailableChoices().Select(choice => choice.Id)
            .ShouldContain("bus.varoni");
        var ticket = session.ChooseDialogueOption("bus.varoni");
        ticket.Accepted.ShouldBeTrue();
        ticket.Events.OfType<StartDialogueEvent>().ShouldBeEmpty();
        ticket.Events.OfType<DialogueEndedEvent>().ShouldNotBeEmpty();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(96);
        session.State.Score.ShouldBe(scoreBeforeTicket + 10);
        session.State.Flags.ShouldContain(Flags.BusCorrectDestination);
        session.State.Flags.Add(Flags.AlarmActive);
        session.State.ActiveSequences.ShouldContainKey(Sequences.BusRide);

        Drive(session, TimeSpan.FromSeconds(5), 10);
        session.State.Chapter.ShouldBe(Chapters.Act3);
        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.CurrentSpawn.ShouldBe(Spawns.VillageFromBus);
        session.State.HeroState.Visible.ShouldBeTrue();
        session.State.Flags.ShouldNotContain(Flags.AlarmActive);
        session.State.Flags.ShouldNotContain(Flags.BusCorrectDestination);
        session.Status.ShouldBe(QuestStatus.Running);
    }

    [Fact]
    public void BusTicket_DuringActiveChase_CancelsChaseAndResolvesDeparture()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 150);
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.BusStop, Spawns.BusStopFromStreet);
        session.Update(TimeSpan.Zero);
        session.State.ActiveSequences.ShouldContainKey(Sequences.PolicemanChase);
        var ticketWindow = session.Interact(new InteractionRequest(
            Verbs.Use,
            null,
            new InteractionTarget.Hotspot(Hotspots.BusStopTicketWindow),
            Approach: InteractionApproach.Immediate));
        ticketWindow.Accepted.ShouldBeTrue();
        session.ContinueDialogue();

        var ticketEvents = new List<QuestEvent>();
        var ticket = session.ChooseDialogueOption("bus.varoni");
        ticketEvents.AddRange(ticket.Events);

        session.State.ActiveSequences.ShouldContainKey(Sequences.BusRide);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.PolicemanChase);
        ticketEvents.OfType<StopSoundEvent>().ShouldContain(stop => stop.Cue == null);
        ticketEvents.AddRange(Drive(session, TimeSpan.FromSeconds(5), 10));
        ticketEvents.OfType<StopSoundEvent>().ShouldContain(stop => stop.Cue == AudioCues.Alarm);
        ticketEvents.OfType<StopSoundEvent>().ShouldContain(stop => stop.Cue == AudioCues.PolicemanStep);
        session.Status.ShouldBe(QuestStatus.Running);
        session.State.Chapter.ShouldBe(Chapters.Act3);
        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.Flags.ShouldNotContain(Flags.AlarmActive);
        session.State.ActiveSequences.ShouldNotContainKey(Sequences.PolicemanChase);
        session.State.Actors[Actors.Policeman].PursuitState.ShouldBeNull();
        ticketEvents.OfType<PlaySoundEvent>().ShouldNotContain(sound =>
            sound.Cue == AudioCues.PolicemanStep && sound.Loop);
    }

    [Fact]
    public void BusTicket_Varoni_AnimatesBusFromRightHidesHeroAndDepartsLeft()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 150);
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BusStopTicketWindow));
        session.ChooseDialogueOption("bus.varoni");

        var stop = new ScenePoint(66, 352);
        var rightEntry = new ScenePoint(1100, 352);
        var leftExit = new ScenePoint(-990, 352);
        var arrival = session.Update(TimeSpan.FromSeconds(1));
        arrival.OfType<SceneSpriteMovedEvent>().ShouldContain(item =>
            item.AssetKey == Assets.BusStopBus &&
            item.Position.X > stop.X &&
            item.Position.X < rightEntry.X);
        session.State.Flags.ShouldContain(Flags.BusVisible);
        session.State.HeroState.Visible.ShouldBeTrue();

        session.Update(TimeSpan.FromSeconds(3));
        session.State.Scenes[Scenes.BusStop].SpritePositions[Assets.BusStopBus]
            .ShouldBe(stop);
        session.State.HeroState.Visible.ShouldBeFalse();

        session.Update(TimeSpan.FromSeconds(5));
        session.State.Scenes[Scenes.BusStop].SpritePositions[Assets.BusStopBus]
            .ShouldBe(stop);
        session.Update(TimeSpan.FromSeconds(1));
        var departure = session.State.Scenes[Scenes.BusStop].SpritePositions[Assets.BusStopBus];
        departure.X.ShouldBeLessThan(stop.X);
        departure.X.ShouldBeGreaterThan(leftExit.X);
        session.State.HeroState.Visible.ShouldBeFalse();
        session.State.CurrentScene.ShouldBe(Scenes.BusStop);

        session.Update(TimeSpan.FromSeconds(4));

        session.State.CurrentScene.ShouldBe(Scenes.Village);
        session.State.HeroState.Visible.ShouldBeTrue();
        session.State.Flags.ShouldNotContain(Flags.BusVisible);
    }

    [Fact]
    public void BusTicket_Savichi_EndsWithWrongVillageEnding()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 150);
        var scoreBeforeTicket = session.State.Score;
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BusStopTicketWindow));
        session.ContinueDialogue();
        var endEvents = new List<QuestEvent>();
        var ticket = session.ChooseDialogueOption("bus.savichi");
        endEvents.AddRange(ticket.Events);
        endEvents.AddRange(Drive(session, TimeSpan.FromSeconds(5), 10));

        session.State.Score.ShouldBe(scoreBeforeTicket);
        session.State.Ending.ShouldBe(Endings.WrongVillage);
        session.Status.ShouldBe(QuestStatus.Ended);
        endEvents.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == AudioCues.MusicFailure);
        endEvents.OfType<EndGameEvent>().ShouldContain(item =>
            item.Ending == Endings.WrongVillage && item.Kind == EndingKind.Failure);
    }

    [Fact]
    public void BusTicket_Savichi_ClearsStaleCorrectDestinationFlag()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 150);
        session.State.Flags.Add(Flags.BusCorrectDestination);
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BusStopTicketWindow));
        session.ContinueDialogue();

        session.ChooseDialogueOption("bus.savichi");

        session.State.Flags.ShouldNotContain(Flags.BusCorrectDestination);
    }

    [Fact]
    public void StreetWindowBreak_AfterDelaySpawnsPursuingPolicemanAndCatchingEndsWithArrested()
    {
        var session = PrepareAct2();
        Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitShop));
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.ShopExteriorEntrance));
        session.State.CurrentScene.ShouldBe(Scenes.ShopInterior);
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromInterior);

        var breakEvents = new List<QuestEvent>();
        Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.ShopExteriorShopWindow),
            tool: Items.Hammer,
            events: breakEvents);

        session.State.Flags.ShouldContain(Flags.ShopWindowBroken);
        session.State.Inventory.Contains(Items.Hammer).ShouldBeFalse();
        session.InputLocked.ShouldBeFalse();
        breakEvents.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Glass);
        session.State.HeroState.Position = new ScenePoint(300, 700);

        session.Update(VovachkaChaseValues.AlarmDelay);
        session.State.Flags.ShouldContain(Flags.AlarmActive);
        var chaseEvents = session.Update(TimeSpan.Zero);
        chaseEvents.OfType<PlaySoundEvent>()
            .ShouldContain(item => item.Cue == AudioCues.PolicemanStep && item.Loop);
        chaseEvents.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == Actors.Policeman &&
            item.Scene == Scenes.ShopExterior &&
            item.Point == VovachkaChaseValues.PolicemanLeftAnchor &&
            item.Facing == Facing.Right);
        session.State.Actors[Actors.Policeman].Scene.ShouldBe(Scenes.ShopExterior);
        session.State.Actors[Actors.Policeman].Visible.ShouldBeTrue();
        session.State.Actors[Actors.Policeman].Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);

        var endEvents = new List<QuestEvent>();
        for (var index = 0; index < 20 && session.Status == QuestStatus.Running; index++)
        {
            endEvents.AddRange(session.Update(TimeSpan.FromSeconds(1)));
        }

        session.State.Ending.ShouldBe(Endings.Arrested);
        session.Status.ShouldBe(QuestStatus.Ended);
        endEvents.OfType<EndGameEvent>().ShouldContain(item =>
            item.Ending == Endings.Arrested && item.Kind == EndingKind.Failure);
    }

    [Fact]
    public void StreetWindowBreak_OnAct2StartStreet_PlacesPolicemanAtDefaultPosition()
    {
        var session = PrepareAct2();
        session.State.HeroState.Entry.ShouldBe(
            new SceneEntry(SceneEdge.Top, new ScenePoint(796, 534)));

        Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.StreetWindowLeft),
            tool: Items.Hammer);
        session.State.Flags.ShouldContain(Flags.StreetWindowLeftBroken);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(796, 534));

        session.Update(VovachkaChaseValues.AlarmDelay);
        session.State.Flags.ShouldContain(Flags.AlarmActive);
        var chaseEvents = session.Update(TimeSpan.Zero);

        chaseEvents.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == Actors.Policeman &&
            item.Scene == Scenes.Street &&
            item.Point == VovachkaChaseValues.PolicemanLeftAnchor &&
            item.Facing == Facing.Right);
        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.Street);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        policeman.Facing.ShouldBe(Facing.Right);
    }

    [Fact]
    public void WindowBreak_WhileAlarmActive_WalkingToOtherSceneTransfersPolicemanPursuit()
    {
        var session = PrepareAct2();
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromInterior);
        Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.ShopExteriorWindow),
            tool: Items.Hammer);
        session.State.HeroState.Position = new ScenePoint(600, 698);
        session.Update(VovachkaChaseValues.AlarmDelay);
        session.State.Flags.ShouldContain(Flags.AlarmActive);
        session.Update(TimeSpan.Zero);
        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);

        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromShop);
        session.State.CurrentScene.ShouldBe(Scenes.PharmacyExterior);
        session.Update(TimeSpan.Zero);
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.PursuitState.ShouldNotBeNull();
        policeman.PursuitState!.ExitPoint.ShouldBe(new ScenePoint(600, 698));
        policeman.PursuitState.RemainingDistance.ShouldBe(
            VovachkaChaseValues.PolicemanLeftAnchor.DistanceTo(new ScenePoint(600, 698)),
            0.01);
        session.Update(TimeSpan.FromSeconds(1));
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        session.State.Flags.ShouldContain(Flags.RightNeighborWindowBroken);
    }

    [Fact]
    public void Inventory_Combinations_ProduceVariantsAndPreserveLegacyMessages()
    {
        var session = Act1TestDriver.NewSession();
        session.State.Inventory.Add(Items.Sausage);
        session.State.Inventory.Add(Items.SleepingPills);
        session.State.Inventory.Add(Items.Vitamins);
        session.State.Inventory.Add(Items.Aspirin);
        session.State.Inventory.Add(Items.Hammer);

        var scoreBeforeSleeping = session.State.Score;
        var sleeping = Combine(session, Items.SleepingPills, Items.Sausage);
        sleeping.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SausageSleepingMade);
        session.State.Inventory.Contains(Items.Sausage).ShouldBeFalse();
        session.State.Inventory.Contains(Items.SausageSleeping).ShouldBeTrue();
        session.State.Inventory.Contains(Items.SleepingPills).ShouldBeFalse();
        session.State.Score.ShouldBe(scoreBeforeSleeping + 10);

        var doctors = Combine(session, Items.Vitamins, Items.SausageSleeping);
        doctors.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SausageDoctorsVitaminsMade);
        session.State.Inventory.Contains(Items.SausageSleepingDoctors).ShouldBeTrue();
        session.State.Inventory.Contains(Items.Vitamins).ShouldBeFalse();

        var molotov = Combine(session, Items.Aspirin, Items.SausageSleepingDoctors);
        molotov.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SausageMolotov);
        session.State.Inventory.Contains(Items.Aspirin).ShouldBeFalse();
        session.State.Inventory.Contains(Items.SausageSleepingDoctors).ShouldBeTrue();

        session.State.Inventory.Add(Items.Milk);
        var milkHammer = Combine(session, Items.Hammer, Items.Milk);
        milkHammer.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.HammerOnMilk);
        milkHammer.Events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Glass);
        session.State.Inventory.Contains(Items.Milk).ShouldBeFalse();

        session.State.Inventory.Add(Items.Bread);
        session.State.Inventory.Add(Items.SleepingPills);
        var pillsOnBread = Combine(session, Items.SleepingPills, Items.Bread);
        pillsOnBread.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SleepingPillsOnBread);
        session.State.Inventory.Contains(Items.Bread).ShouldBeTrue();
        session.State.Inventory.Contains(Items.SleepingPills).ShouldBeFalse();

        session.State.Inventory.Add(Items.Baton);
        var breadOnBaton = Combine(session, Items.Bread, Items.Baton);
        breadOnBaton.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.BreadHitRefusal);
        session.State.Inventory.Contains(Items.Bread).ShouldBeTrue();
        session.State.Inventory.Contains(Items.Baton).ShouldBeTrue();
    }

    [Fact]
    public void SelfItemUse_ConsumesMilkAndColaButNotMoonshine()
    {
        var session = PrepareAct2();
        session.State.Inventory.Add(Items.Milk);
        session.State.Inventory.Add(Items.Cola);
        session.State.Inventory.Add(Items.Moonshine);

        var milk = session.Interact(new InteractionRequest(Verbs.Use, Items.Milk, new InteractionTarget.Actor(Actors.Hero)));
        milk.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SelfMilk);
        session.State.Inventory.Contains(Items.Milk).ShouldBeFalse();

        var cola = session.Interact(new InteractionRequest(Verbs.Use, Items.Cola, new InteractionTarget.Actor(Actors.Hero)));
        cola.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SelfCola);
        session.State.Inventory.Contains(Items.Cola).ShouldBeFalse();

        var moonshine = session.Interact(new InteractionRequest(Verbs.Use, Items.Moonshine, new InteractionTarget.Actor(Actors.Hero)));
        moonshine.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SelfMoonshine);
        session.State.Inventory.Contains(Items.Moonshine).ShouldBeTrue();
    }

    [Fact]
    public void Shop_Dialogue_HidesPurchasedItemsAndRejectsUnaffordablePurchase()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 20);
        session.EnterScene(Scenes.ShopInterior, Spawns.ShopInteriorFromStreet);
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.ShopInteriorCashier));
        session.ContinueDialogue();

        var before = session.Dialogues.GetAvailableChoices().Select(choice => choice.Id).ToList();
        before.ShouldContain("shop.bread");
        before.ShouldContain("shop.moonshine");
        before.ShouldContain("shop.baton");

        var scoreBefore = session.State.Score;
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(20);
        var moonshineDenied = session.ChooseDialogueOption("shop.moonshine");
        moonshineDenied.Accepted.ShouldBeTrue();
        moonshineDenied.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.ShopMoonshineDenied);
        session.State.Score.ShouldBe(scoreBefore);
        session.ContinueDialogue();

        session.ChooseDialogueOption("shop.bread");
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(1);
        session.State.Score.ShouldBe(scoreBefore + 1);
        var after = session.Dialogues.GetAvailableChoices().Select(choice => choice.Id).ToList();
        after.ShouldNotContain("shop.bread");
        after.ShouldContain("shop.moonshine");

        var poorBaton = session.ChooseDialogueOption("shop.baton");
        poorBaton.Accepted.ShouldBeTrue();
        poorBaton.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.ShopNoMoney);
        session.ContinueDialogue();
        session.ChooseDialogueOption("shop.leave");
        session.ContinueDialogue();
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void ShopDialogue_OptionalItems_DoNotAwardScores()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 500);
        session.EnterScene(Scenes.ShopInterior, Spawns.ShopInteriorFromStreet);
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.ShopInteriorCashier));
        session.ContinueDialogue();
        var scoreBefore = session.State.Score;

        session.ChooseDialogueOption("shop.baton");
        session.ChooseDialogueOption("shop.milk");
        session.ChooseDialogueOption("shop.cola");

        session.State.Score.ShouldBe(scoreBefore);
        session.State.Inventory.Contains(Items.Baton).ShouldBeTrue();
        session.State.Inventory.Contains(Items.Milk).ShouldBeTrue();
        session.State.Inventory.Contains(Items.Cola).ShouldBeTrue();
    }

    [Fact]
    public void PharmacyDialogue_OptionalItems_DoNotAwardScores()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 500);
        session.EnterScene(Scenes.PharmacyInterior, Spawns.PharmacyInteriorFromStreet);
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.PharmacyInteriorCashier));
        session.ContinueDialogue();
        var scoreBefore = session.State.Score;

        session.ChooseDialogueOption("pharmacy.vitamins");
        session.ChooseDialogueOption("pharmacy.aspirin");

        session.State.Score.ShouldBe(scoreBefore);
        session.State.Inventory.Contains(Items.Vitamins).ShouldBeTrue();
        session.State.Inventory.Contains(Items.Aspirin).ShouldBeTrue();
    }

    [Fact]
    public void ShopDialogue_StartsWithPromptAndKeepsChoicesWhileReportingSellerFeedback()
    {
        var session = PrepareAct2();
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 20);
        session.EnterScene(Scenes.ShopInterior, Spawns.ShopInteriorFromStreet);
        Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.ShopInteriorCashier));

        session.State.ActiveDialogue.ShouldNotBeNull();
        session.Dialogues.GetAvailableChoices().Select(choice => choice.Id)
            .ShouldContain("shop.bread");
        var shopDialogue = session.Definition.FindDialogue(Dialogues.Shop).ShouldNotBeNull();
        var shopChoice = shopDialogue.Nodes.OfType<ChoiceNode>()
            .Single(node => node.Id == shopDialogue.EntryNodeId);
        shopChoice.Text.ShouldBe(Texts.ShopGreeting);
        shopChoice.Speaker.ShouldBe(Texts.SpeakerShopkeeper);

        var denied = session.ChooseDialogueOption("shop.moonshine");

        denied.Accepted.ShouldBeTrue();
        denied.Events.OfType<ShowMessageEvent>().ShouldContain(item =>
            item.Text == Texts.ShopMoonshineDenied &&
            item.Speaker == Texts.SpeakerShopkeeper &&
            item.FeedOnly);
        session.State.ActiveDialogue.ShouldNotBeNull();
        session.Dialogues.GetAvailableChoices().Select(choice => choice.Id)
            .ShouldContain("shop.bread");

        var leave = session.ChooseDialogueOption("shop.leave");

        leave.Accepted.ShouldBeTrue();
        leave.Events.OfType<ShowMessageEvent>().ShouldContain(item =>
            item.Text == Texts.ShopThanks && item.FeedOnly);
        session.State.ActiveDialogue.ShouldBeNull();
    }

    [Fact]
    public void PolicemanChase_WhenTravelingBetweenScenes_EntersFromHeroSide()
    {
        var session = PrepareAct2();
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        session.Update(TimeSpan.Zero);

        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
        session.State.HeroState.Position = new ScenePoint(600, 698);

        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromShop);
        var handoffEvents = session.Update(TimeSpan.Zero);

        handoffEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.PursuitState.ShouldNotBeNull();
        policeman.PursuitState!.RemainingDistance.ShouldBe(500, 0.01);
        policeman.PursuitState.TargetScene.ShouldBe(Scenes.PharmacyExterior);
        policeman.PursuitState.TargetEntry.ShouldBe(
            new SceneEntry(SceneEdge.Left, new ScenePoint(59, 677)));
        session.Status.ShouldBe(QuestStatus.Running);

        session.State.HeroState.Position = new ScenePoint(1000, 700);
        var delay = 500 / VovachkaChaseValues.PolicemanSpeed;
        var midEvents = session.Update(TimeSpan.FromSeconds(delay - 0.1));

        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.PursuitState!.RemainingDistance.ShouldBe(20, 0.01);

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.1));

        var placed = arrivalEvents.OfType<PlaceActorEvent>()
            .Single(item => item.Actor == Actors.Policeman);
        placed.Scene.ShouldBe(Scenes.PharmacyExterior);
        placed.Point.ShouldBe(new ScenePoint(59, 677));
        policeman.Scene.ShouldBe(Scenes.PharmacyExterior);
        policeman.Position.ShouldBe(new ScenePoint(59, 677));
        policeman.Entry.ShouldBe(new SceneEntry(SceneEdge.Left, new ScenePoint(59, 677)));
        policeman.PursuitState.ShouldBeNull();
        session.Status.ShouldBe(QuestStatus.Running);
    }

    [Fact]
    public void PolicemanChase_WhenRespondingToAlarmOnRightEntry_StartsAtRightAnchorAndEntersFromRight()
    {
        var session = PrepareAct2();
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromPharmacy);
        session.Update(TimeSpan.Zero);

        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanRightAnchor);
        session.State.HeroState.Position = new ScenePoint(300, 698);

        session.EnterScene(Scenes.Street, Spawns.StreetFromShop);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(100, 700);
        var midEvents = session.Update(TimeSpan.FromSeconds(3.4));

        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        policeman.Scene.ShouldBe(Scenes.ShopExterior);

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.1));

        arrivalEvents.OfType<PlaceActorEvent>()
            .ShouldContain(item =>
                item.Actor == Actors.Policeman &&
                item.Scene == Scenes.Street &&
                item.Point == new ScenePoint(1067, 667));
        policeman.Scene.ShouldBe(Scenes.Street);
        policeman.Position.ShouldBe(new ScenePoint(1067, 667));
        policeman.Entry.ShouldBe(new SceneEntry(SceneEdge.Right, new ScenePoint(1067, 667)));
    }

    [Fact]
    public void PolicemanChase_CrossScene_CapturesOnlyAfterHandoffCompletes()
    {
        var session = PrepareAct2();
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        var startEvents = session.Update(TimeSpan.Zero);
        startEvents.OfType<PlaySoundEvent>().Count(sound => sound.Cue == AudioCues.Policeman)
            .ShouldBe(1);
        startEvents.OfType<PlaySoundEvent>()
            .Count(sound => sound.Cue == AudioCues.PolicemanStep && sound.Loop)
            .ShouldBe(1);

        var policeman = session.State.Actors[Actors.Policeman];
        session.State.HeroState.Position = new ScenePoint(600, 698);
        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromShop);
        var handoffEvents = session.Update(TimeSpan.Zero);
        handoffEvents.OfType<PlaySoundEvent>().ShouldBeEmpty();
        session.State.HeroState.Position = new ScenePoint(59, 677);

        var midEvents = session.Update(TimeSpan.FromSeconds(2.4));

        midEvents.OfType<EndGameEvent>().ShouldBeEmpty();
        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        session.Status.ShouldBe(QuestStatus.Running);
        session.State.Ending.ShouldBeNull();
        policeman.Scene.ShouldBe(Scenes.ShopExterior);

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.1));

        arrivalEvents.OfType<EndGameEvent>().ShouldContain(item =>
            item.Ending == Endings.Arrested && item.Kind == EndingKind.Failure);
        arrivalEvents.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == AudioCues.MusicFailure);
        arrivalEvents.OfType<StopSoundEvent>().ShouldContain(item => item.Cue == AudioCues.Alarm);
        arrivalEvents.OfType<StopSoundEvent>().ShouldContain(item => item.Cue == AudioCues.PolicemanStep);
        arrivalEvents.OfType<PlaySoundEvent>().ShouldBeEmpty();
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.Ending.ShouldBe(Endings.Arrested);
    }

    [Fact]
    public void PolicemanChase_WhenEnteringSupportedSceneWhileAlarmActive_StartsSharedChaseOnce()
    {
        var session = PrepareAct2();
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromShop);
        var startEvents = new List<QuestEvent>(session.Update(TimeSpan.Zero));

        session.State.ActiveSequences.ShouldContainKey(Sequences.PolicemanChase);
        session.State.ActiveSequences[Sequences.PolicemanChase].Scope.ShouldBe(SequenceScope.Chapter);
        var startOrder = session.State.ActiveSequences[Sequences.PolicemanChase].StartOrder;
        startEvents.OfType<PlaySoundEvent>()
            .ShouldContain(item => item.Cue == AudioCues.PolicemanStep && item.Loop);
        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.PharmacyExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);

        session.State.HeroState.Position = new ScenePoint(600, 698);
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        var reentryEvents = new List<QuestEvent>(session.Update(TimeSpan.Zero));

        session.State.ActiveSequences[Sequences.PolicemanChase].StartOrder.ShouldBe(startOrder);
        session.State.ActiveSequences[Sequences.PolicemanChase].StepIndex.ShouldBe(1);
        reentryEvents.OfType<PlaySoundEvent>().ShouldBeEmpty();
        reentryEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        policeman.Scene.ShouldBe(Scenes.PharmacyExterior);
        policeman.PursuitState.ShouldNotBeNull();
    }

    [Fact]
    public void PolicemanChase_AtPharmacyInteriorDoor_UsesPolicemanDefaultPositionEvenWhenHeroMoved()
    {
        var session = PrepareAct2();
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromInterior);
        session.State.HeroState.Position = new ScenePoint(900, 700);
        var startEvents = session.Update(TimeSpan.Zero);

        startEvents.OfType<PlaceActorEvent>().ShouldContain(item =>
            item.Actor == Actors.Policeman &&
            item.Scene == Scenes.PharmacyExterior &&
            item.Point == VovachkaChaseValues.PolicemanLeftAnchor &&
            item.Facing == Facing.Right);
        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.PharmacyExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
    }

    [Fact]
    public void PolicemanChase_WhenHeroStaysAtDoorEntry_DoesNotCaptureImmediately()
    {
        var session = PrepareAct2();
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromInterior);

        var startEvents = session.Update(TimeSpan.Zero);

        session.State.HeroState.Position.ShouldBe(new ScenePoint(200, 533));
        session.Status.ShouldBe(QuestStatus.Running);
        session.State.Ending.ShouldBeNull();
        startEvents.OfType<EndGameEvent>().ShouldBeEmpty();
        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.PharmacyExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
    }

    [Fact]
    public void PolicemanChase_MidHandoffSaveRestore_PreservesPursuitAndRemainingDelay()
    {
        var session = PrepareAct2();
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(600, 698);
        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromShop);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(1000, 700);
        session.Update(TimeSpan.FromSeconds(2.4));
        var save = session.CreateSave();

        var restored = Act1TestDriver.NewSession();
        restored.Restore(save);

        restored.State.ActiveSequences.ShouldContainKey(Sequences.PolicemanChase);
        var policeman = restored.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.PursuitState.ShouldNotBeNull();
        policeman.PursuitState!.RemainingDistance.ShouldBe(20, 0.01);
        policeman.PursuitState.TargetEntry.ShouldBe(
            new SceneEntry(SceneEdge.Left, new ScenePoint(59, 677)));

        restored.Update(TimeSpan.FromSeconds(0.1));

        policeman.Scene.ShouldBe(Scenes.PharmacyExterior);
        policeman.Position.ShouldBe(new ScenePoint(59, 677));
        policeman.PursuitState.ShouldBeNull();
    }

    [Fact]
    public void PolicemanChase_InShopInterior_SpawnsAtDoorEvenWhenHeroMovedToOppositeSide()
    {
        var session = PrepareAct2();
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        var windowBreak = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Hotspot(Hotspots.ShopExteriorWindow),
            Approach: InteractionApproach.Immediate));
        windowBreak.Accepted.ShouldBeTrue();
        session.EnterScene(Scenes.ShopInterior, Spawns.ShopInteriorFromStreet);
        session.State.HeroState.Position = new ScenePoint(900, 700);

        session.Update(VovachkaChaseValues.AlarmDelay);
        session.Update(TimeSpan.Zero);

        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopInterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
    }

    [Fact]
    public void PolicemanChase_InPharmacyInterior_SpawnsAtDoorEvenWhenHeroMovedToOppositeSide()
    {
        var session = PrepareAct2();
        session.EnterScene(Scenes.PharmacyInterior, Spawns.PharmacyInteriorFromStreet);
        var cabinet = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Hotspot(Hotspots.PharmacyInteriorCabinet),
            Approach: InteractionApproach.Immediate));
        cabinet.Accepted.ShouldBeTrue();
        session.State.HeroState.Position = new ScenePoint(100, 700);

        session.Update(VovachkaChaseValues.PharmacyAlarmDelay);
        session.Update(TimeSpan.Zero);

        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.PharmacyInterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanRightAnchor);
    }

    [Fact]
    public void PolicemanChase_InExteriorScene_SpawnsOnSideHeroEnteredEvenAfterHeroMoves()
    {
        var session = PrepareAct2();
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        var windowBreak = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Hotspot(Hotspots.ShopExteriorWindow),
            Approach: InteractionApproach.Immediate));
        windowBreak.Accepted.ShouldBeTrue();
        session.State.HeroState.Position = new ScenePoint(900, 700);

        session.Update(VovachkaChaseValues.AlarmDelay);
        session.Update(TimeSpan.Zero);

        var policeman = session.State.Actors[Actors.Policeman];
        policeman.Scene.ShouldBe(Scenes.ShopExterior);
        policeman.Position.ShouldBe(VovachkaChaseValues.PolicemanLeftAnchor);
    }

    private static QuestSession PrepareAct2(List<QuestEvent>? streetEvents = null)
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
            tool: Items.Key,
            events: streetEvents);
        session.State.Chapter.ShouldBe(Chapters.Act2);
        session.State.CurrentScene.ShouldBe(Scenes.Street);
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
        var driven = Drive(session, TimeSpan.FromSeconds(5), 32);
        events?.AddRange(driven);
        return outcome;
    }

    private static InteractionOutcome Combine(QuestSession session, ItemId tool, ItemId target) =>
        session.Interact(new InteractionRequest(
            null,
            tool,
            new InteractionTarget.InventoryItem(target),
            Approach: InteractionApproach.Immediate));

    private static List<QuestEvent> Drive(QuestSession session, TimeSpan step, int maxSteps)
    {
        var events = new List<QuestEvent>();
        for (var index = 0;
             index < maxSteps && session.Status == QuestStatus.Running && (session.IsBusy || session.InputLocked);
             index++)
        {
            events.AddRange(session.Update(step));
        }

        return events;
    }
}
