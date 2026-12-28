using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class Act1WalkthroughTests
{
    [Fact]
    public void Walkthrough_NormalAct1Path_ReadsLetterGetsItemsUsesToiletAndReachesStreetAct2()
    {
        var session = Act1TestDriver.NewSession();
        var events = new List<QuestEvent>();

        session.State.Chapter.ShouldBe(Chapters.Act1);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        Act1TestDriver.Act(session, Verbs.Look, new InteractionTarget.Hotspot(Hotspots.HallWardrobe), events: events);
        session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);

        var openOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobe),
            events: events);
        openOutcome.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
        session.State.Scenes[Scenes.HomeHall].Hotspots[Hotspots.HallWardrobeInterior]
            .EnabledOverride.ShouldBe(true);

        var bagOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobeInterior),
            events: events);
        bagOutcome.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldContain(Flags.BagAcquired);
        session.State.Inventory.Contains(Items.Letter).ShouldBeFalse();

        Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobeDoor),
            events: events);
        session.State.Flags.ShouldNotContain(Flags.HallWardrobeOpen);
        session.State.Scenes[Scenes.HomeHall].Hotspots[Hotspots.HallWardrobeInterior]
            .EnabledOverride.ShouldBe(false);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallLetter), events: events);
        session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
        session.State.Scenes[Scenes.HomeHall].Hotspots[Hotspots.HallLetter]
            .VisibleOverride.ShouldBe(false);
        events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Item);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.HallLetterTaken);

        var readOutcome = session.Interact(new InteractionRequest(
            Verbs.Look,
            null,
            new InteractionTarget.InventoryItem(Items.Letter),
            Approach: InteractionApproach.Immediate));
        readOutcome.Accepted.ShouldBeTrue();
        readOutcome.Events.OfType<StartDialogueEvent>()
            .ShouldContain(item => item.Dialogue == Dialogues.GrandfatherLetter);
        readOutcome.Events.OfType<ShowMessageEvent>()
            .ShouldContain(item => item.Text == Texts.DocumentGrandfatherLetter &&
                                   item.ContinueText == Texts.DocumentGrandfatherLetterClose);
        session.State.ActiveDialogue.ShouldNotBeNull();
        session.State.ActiveDialogue!.NodeId.ShouldBe("page");

        var closeOutcome = session.ContinueDialogue();
        closeOutcome.Accepted.ShouldBeTrue();
        closeOutcome.Events.OfType<DialogueEndedEvent>()
            .ShouldContain(item => item.Dialogue == Dialogues.GrandfatherLetter);
        session.State.ActiveDialogue.ShouldBeNull();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeBedroom);
        session.State.CurrentSpawn.ShouldBe(Spawns.HomeBedroomFromHall);
        events.OfType<SceneChangedEvent>().ShouldContain(item =>
            item.From == Scenes.HomeHall && item.To == Scenes.HomeBedroom);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomHammer), events: events);
        session.State.Inventory.Contains(Items.Hammer).ShouldBeTrue();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomLampSwitch), events: events);
        session.State.Flags.ShouldContain(Flags.BedroomLampOn);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.BedroomLampOn);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomLampSwitch), events: events);
        session.State.Flags.ShouldContain(Flags.BedroomLampOn);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.BedroomLampAlreadyOn);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomExitHall), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitLiving), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeLiving);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingCabinet), events: events);
        session.State.Flags.ShouldContain(Flags.LivingCabinetOpen);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingKey), events: events);
        session.State.Inventory.Contains(Items.Key).ShouldBeTrue();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingWallet), events: events);
        session.State.Inventory.Contains(Items.Wallet).ShouldBeTrue();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(150);

        var walletLook = session.Interact(new InteractionRequest(
            Verbs.Look,
            null,
            new InteractionTarget.InventoryItem(Items.Wallet)));
        walletLook.Accepted.ShouldBeTrue();
        var walletLookMessage = walletLook.Events.OfType<ShowMessageEvent>().ShouldHaveSingleItem();
        walletLookMessage.Text.ShouldBe(Texts.ItemWalletLook);
        walletLookMessage.Arguments.ShouldBe([150]);

        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 90);
        var updatedWalletLook = session.Interact(new InteractionRequest(
            Verbs.Look,
            null,
            new InteractionTarget.InventoryItem(Items.Wallet)));
        updatedWalletLook.Events.OfType<ShowMessageEvent>().ShouldHaveSingleItem()
            .Arguments.ShouldBe([90]);
        session.State.Inventory.SetVariable(Items.Wallet, ItemVariables.WalletMoney, 150);

        var repeatWallet = session.Interact(new InteractionRequest(
            Verbs.Use,
            null,
            new InteractionTarget.Hotspot(Hotspots.LivingWallet)));
        repeatWallet.Accepted.ShouldBeFalse();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(150);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingCabinetClose), events: events);
        session.State.Flags.ShouldNotContain(Flags.LivingCabinetOpen);

        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.LivingExitHall), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeCorridor);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToilet), events: events);
        session.State.Flags.ShouldContain(Flags.CorridorToiletOpen);
        session.State.Flags.ShouldNotContain(Flags.ToiletDone);
        events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Door);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToiletSeat), events: events);
        session.State.Flags.ShouldContain(Flags.ToiletDone);
        session.State.Flags.ShouldNotContain(Flags.CorridorToiletOpen);
        events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Toilet);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.CorridorToiletDone);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(267, 627));
        session.State.HeroState.IsActing.ShouldBeFalse();

        var repeatToilet = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.CorridorToilet));
        repeatToilet.Events.OfType<ShowMessageEvent>()
            .ShouldContain(item => item.Text == Texts.CorridorToiletAlreadyDone);

        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.CorridorExitHall), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        var lockedOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallExitStreet),
            events: events);
        lockedOutcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        var streetOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallExitStreet),
            tool: Items.Key,
            events: events);
        streetOutcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(Scenes.Street);
        session.State.CurrentSpawn.ShouldBe(Spawns.StreetFromHall);
        session.State.Chapter.ShouldBe(Chapters.Act2);
        session.State.Inventory.Contains(Items.Key).ShouldBeFalse();
        session.Status.ShouldBe(QuestStatus.Running);
        events.OfType<SceneChangedEvent>().ShouldContain(item =>
            item.From == Scenes.HomeHall && item.To == Scenes.Street);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.StreetForgotKey);
    }

    [Fact]
    public void Walkthrough_ActionScores_UsePerActionValuesAndAwardOnlyOnce()
    {
        var session = Act1TestDriver.NewSession();
        session.State.Score.ShouldBe(0);

        var look = Act1TestDriver.Act(
            session,
            Verbs.Look,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        look.Accepted.ShouldBeTrue();
        session.State.Score.ShouldBe(0);

        var open = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        open.Accepted.ShouldBeTrue();
        session.State.Score.ShouldBe(1);

        var rejected = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        rejected.Accepted.ShouldBeFalse();
        session.State.Score.ShouldBe(1);

        Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobeInterior));
        session.State.Score.ShouldBe(11);

        Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobeDoor));
        session.State.Score.ShouldBe(11);

        Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        session.State.Score.ShouldBe(11);

        var lookFloor = Act1TestDriver.Act(
            session,
            Verbs.Look,
            new InteractionTarget.Hotspot(Hotspots.HallFloor));
        lookFloor.Accepted.ShouldBeTrue();
        session.State.Score.ShouldBe(11);

        Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobeDoor));
        Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallLetter));
        session.State.Score.ShouldBe(16);
    }

    [Fact]
    public void Walkthrough_SelfHammerThreeHits_EndsWithSuicideEnding()
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.AcquireHammer(session);

        var hit1 = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Hero)));
        hit1.Accepted.ShouldBeTrue();
        hit1.Events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.HammerHit);
        hit1.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SelfHammerHit1);
        session.State.Variables[Variables.HammerHits].ShouldBe(1);
        session.Status.ShouldBe(QuestStatus.Running);

        var hit2 = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Hero)));
        hit2.Accepted.ShouldBeTrue();
        hit2.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SelfHammerHit2);
        session.State.Variables[Variables.HammerHits].ShouldBe(2);

        var hit3 = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Hammer,
            new InteractionTarget.Actor(Actors.Hero)));
        hit3.Accepted.ShouldBeTrue();
        hit3.Events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.SelfHammerDeath);
        hit3.Events.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == AudioCues.MusicFailure);
        hit3.Events.OfType<EndGameEvent>().ShouldContain(item =>
            item.Ending == Endings.Suicide && item.Kind == EndingKind.Failure);
        session.State.Variables[Variables.HammerHits].ShouldBe(3);
        session.State.Ending.ShouldBe(Endings.Suicide);
        session.Status.ShouldBe(QuestStatus.Ended);

        var afterEnd = session.Interact(new InteractionRequest(
            Verbs.Look,
            null,
            new InteractionTarget.Actor(Actors.Hero)));
        afterEnd.Accepted.ShouldBeFalse();
    }

    [Fact]
    public void Walkthrough_StreetEntryWithoutToilet_EndsWithToiletAccident()
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.AcquireKey(session);
        Act1TestDriver.ReturnFromLivingToHall(session);
        session.State.Flags.ShouldNotContain(Flags.ToiletDone);
        var events = new List<QuestEvent>();

        var outcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallExitStreet),
            tool: Items.Key,
            events: events);

        outcome.Accepted.ShouldBeTrue();
        session.State.CurrentScene.ShouldBe(Scenes.Street);
        session.State.Chapter.ShouldBe(Chapters.Act2);
        session.State.Ending.ShouldBe(Endings.ToiletAccident);
        session.Status.ShouldBe(QuestStatus.Ended);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.StreetToiletAccident);
        events.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == AudioCues.MusicFailure);
        events.OfType<EndGameEvent>().ShouldContain(item =>
            item.Ending == Endings.ToiletAccident && item.Kind == EndingKind.Failure);
    }

    [Fact]
    public void Walkthrough_MirrorHammerThreeHits_EndsWithSuicideAndFailureMusic()
    {
        var session = Act1TestDriver.NewSession();
        session.State.Inventory.Add(Items.Hammer);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe));

        for (var hit = 0; hit < 2; hit++)
        {
            var outcome = Act1TestDriver.Act(
                session,
                Verbs.Use,
                new InteractionTarget.Hotspot(Hotspots.HallWardrobeMirror),
                tool: Items.Hammer);
            outcome.Accepted.ShouldBeTrue();
        }

        var finalEvents = new List<QuestEvent>();
        var finalOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobeMirror),
            tool: Items.Hammer,
            events: finalEvents);

        finalOutcome.Accepted.ShouldBeTrue();
        finalEvents.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == AudioCues.MusicFailure);
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.Ending.ShouldBe(Endings.Suicide);
    }

    [Fact]
    public void Wardrobe_BagPickup_PlaysItemSound()
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        var events = new List<QuestEvent>();

        var outcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobeInterior),
            events: events);

        outcome.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldContain(Flags.BagAcquired);
        events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Item);
    }

    [Fact]
    public void RoomExits_DoorTransitions_PlayDoorSound()
    {
        var routes = new (HotspotId Exit, SceneId From, SpawnId Spawn, SceneId To, VerbId Verb, ItemId? Tool)[]
        {
            (Hotspots.HallExitBedroom, Scenes.HomeHall, Spawns.HomeHallStart, Scenes.HomeBedroom, Verbs.Use, null),
            (Hotspots.BedroomExitHall, Scenes.HomeBedroom, Spawns.HomeBedroomFromHall, Scenes.HomeHall, Verbs.Use, null),
            (Hotspots.HallExitStreet, Scenes.HomeHall, Spawns.HomeHallStart, Scenes.Street, Verbs.Use, Items.Key)
        };

        foreach (var route in routes)
        {
            var session = Act1TestDriver.NewSession();
            session.EnterScene(route.From, route.Spawn).Accepted.ShouldBeTrue();
            if (route.Tool is { } tool)
            {
                session.State.Inventory.Add(tool);
            }

            var events = new List<QuestEvent>();
            var outcome = Act1TestDriver.Act(
                session,
                route.Verb,
                new InteractionTarget.Hotspot(route.Exit),
                tool: route.Tool,
                events: events);

            outcome.Accepted.ShouldBeTrue();
            session.State.CurrentScene.ShouldBe(route.To);
            events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Door);
        }
    }

    [Fact]
    public void Fallbacks_MissingBag_RefusesPickupsWithoutChangingInventory()
    {
        var session = Act1TestDriver.NewSession();
        var events = new List<QuestEvent>();

        var letter = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallLetter),
            events: events);
        letter.Accepted.ShouldBeTrue();
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.HallLetterNeedBag);
        session.State.Inventory.Contains(Items.Letter).ShouldBeFalse();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomHammer), events: events);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.BedroomHammerNeedBag);
        session.State.Inventory.Contains(Items.Hammer).ShouldBeFalse();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomExitHall), events: events);
        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitLiving), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingCabinet), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingKey), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingWallet), events: events);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.LivingKeyNeedBag);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.LivingWalletNeedBag);
        session.State.Inventory.Contains(Items.Key).ShouldBeFalse();
        session.State.Inventory.Contains(Items.Wallet).ShouldBeFalse();
        session.State.Inventory.GetVariable(Items.Wallet, ItemVariables.WalletMoney).ShouldBe(0);
    }

    [Fact]
    public void Fallbacks_WardrobeOpen_BlocksLetterAndExits()
    {
        var session = Act1TestDriver.NewSession();
        var events = new List<QuestEvent>();
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe), events: events);

        var letter = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallLetter),
            events: events);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.HallCloseWardrobeFirst);
        session.State.Inventory.Contains(Items.Letter).ShouldBeFalse();
        letter.Accepted.ShouldBeTrue();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom), events: events);
        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitLiving), events: events);
        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor), events: events);
        events.OfType<ShowMessageEvent>().Count(item => item.Text == Texts.HallCloseWardrobeFirst)
            .ShouldBeGreaterThanOrEqualTo(4);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        var openAgain = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobe),
            events: events);
        openAgain.Accepted.ShouldBeFalse();
        openAgain.RejectionReason.ShouldBe("hotspot is hidden");
    }

    [Fact]
    public void Fallbacks_StreetDoorAndCorridorFlavor_ReturnExpectedMessages()
    {
        var session = Act1TestDriver.NewSession();
        var events = new List<QuestEvent>();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitStreet), events: events);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.HallExitStreetLocked);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeCorridor);

        Act1TestDriver.Act(session, Verbs.Look, new InteractionTarget.Hotspot(Hotspots.CorridorBath), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorBath), events: events);
        Act1TestDriver.Act(session, Verbs.Look, new InteractionTarget.Hotspot(Hotspots.CorridorKitchen), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorKitchen), events: events);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.CorridorBathLook);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.CorridorBathUse);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.CorridorKitchenLook);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.CorridorKitchenUse);
    }

    [Fact]
    public void Rules_KeyOnLetter_ShowsJokeWithoutChangingState()
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.AcquireKey(session);
        Act1TestDriver.ReturnFromLivingToHall(session);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallLetter));

        var outcome = session.Interact(new InteractionRequest(
            Verbs.Use,
            Items.Key,
            new InteractionTarget.InventoryItem(Items.Letter)));

        outcome.Accepted.ShouldBeTrue();
        outcome.Events.OfType<ShowMessageEvent>()
            .ShouldContain(item => item.Text == Texts.InventoryLetterKeyJoke);
        session.State.Inventory.Contains(Items.Key).ShouldBeTrue();
        session.State.Inventory.Contains(Items.Letter).ShouldBeTrue();
    }

    [Fact]
    public void NewGame_StartsWithGrandfatherLetterDialogueAndSingleCloseResumesInput()
    {
        var session = new QuestSession(
            VovachkaWorld.Create(),
            new QuestClock(Act1TestDriver.FixedNow));

        session.State.ActiveDialogue.ShouldNotBeNull();
        session.State.ActiveDialogue!.Dialogue.ShouldBe(Dialogues.GrandfatherLetter);
        session.State.ActiveDialogue.NodeId.ShouldBe("page");
        session.InputLocked.ShouldBeTrue();
        session.StartupEvents.OfType<StartDialogueEvent>()
            .ShouldContain(item => item.Dialogue == Dialogues.GrandfatherLetter);
        session.StartupEvents.OfType<ShowMessageEvent>()
            .ShouldContain(item => item.Text == Texts.DocumentGrandfatherLetter &&
                                   item.ContinueText == Texts.DocumentGrandfatherLetterClose);

        var closeOutcome = session.ContinueDialogue();
        closeOutcome.Accepted.ShouldBeTrue();
        closeOutcome.Events.OfType<DialogueEndedEvent>()
            .ShouldContain(item => item.Dialogue == Dialogues.GrandfatherLetter);
        session.State.ActiveDialogue.ShouldBeNull();
        session.InputLocked.ShouldBeFalse();
    }

    [Fact]
    public void NewHotspots_BookPortraitAndLegacyToolResponses_ReturnExpectedTexts()
    {
        var session = Act1TestDriver.NewSession();
        session.State.Inventory.Add(Items.Hammer);
        session.State.Inventory.Add(Items.Key);

        void ExpectHotspot(VerbId verb, HotspotId hotspot, TextKey text, ItemId? tool = null)
        {
            var local = new List<QuestEvent>();
            var outcome = Act1TestDriver.Act(
                session,
                verb,
                new InteractionTarget.Hotspot(hotspot),
                tool,
                local);
            outcome.Accepted.ShouldBeTrue($"Interaction {hotspot}/{verb} should be accepted.");
            local.OfType<ShowMessageEvent>().ShouldContain(
                item => item.Text == text,
                $"Interaction {hotspot}/{verb} should show {text}.");
        }

        ExpectHotspot(Verbs.Look, Hotspots.HallWardrobePanel, Texts.HallWardrobePanelLook);
        ExpectHotspot(Verbs.Use, Hotspots.HallWardrobePanel, Texts.HallWardrobePanelUse);
        ExpectHotspot(Verbs.Use, Hotspots.HallWardrobePanel, Texts.WardrobeHammer, Items.Hammer);
        ExpectHotspot(Verbs.Look, Hotspots.HallShelf, Texts.HallShelfLook);
        ExpectHotspot(Verbs.Use, Hotspots.HallShelf, Texts.HallShelfUse);
        ExpectHotspot(Verbs.Look, Hotspots.HallFloor, Texts.FloorLook);
        ExpectHotspot(Verbs.Use, Hotspots.HallFloor, Texts.FloorUse);
        ExpectHotspot(Verbs.Use, Hotspots.HallExitBedroom, Texts.DoorWithoutLock, Items.Key);
        ExpectHotspot(Verbs.Use, Hotspots.HallExitStreet, Texts.HallExitStreetHammer, Items.Hammer);
        ExpectHotspot(Verbs.Use, Hotspots.HallWardrobe, Texts.WardrobeHammer, Items.Hammer);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobe));
        session.State.Flags.ShouldContain(Flags.HallWardrobeOpen);
        ExpectHotspot(Verbs.Look, Hotspots.HallWardrobeHanger, Texts.HallHangerLook);
        ExpectHotspot(Verbs.Use, Hotspots.HallWardrobeHanger, Texts.HallHangerUse);
        ExpectHotspot(Verbs.Look, Hotspots.HallWardrobeMirror, Texts.SelfLook);
        ExpectHotspot(Verbs.Use, Hotspots.HallWardrobeMirror, Texts.SelfUse);
        ExpectHotspot(Verbs.Use, Hotspots.HallWardrobeMirror, Texts.SelfKeyJoke, Items.Key);
        ExpectHotspot(Verbs.Use, Hotspots.HallWardrobeMirror, Texts.SelfHammerHit1, Items.Hammer);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallWardrobeDoor));

        session.EnterScene(Scenes.HomeBedroom, Spawns.HomeBedroomFromHall);
        ExpectHotspot(Verbs.Look, Hotspots.BedroomBook, Texts.BedroomBookLook);
        ExpectHotspot(Verbs.Use, Hotspots.BedroomBook, Texts.BedroomBookUse);
        ExpectHotspot(Verbs.Look, Hotspots.BedroomLamp, Texts.BedroomLampLook);
        ExpectHotspot(Verbs.Use, Hotspots.BedroomLamp, Texts.BedroomLampHammer, Items.Hammer);
        ExpectHotspot(Verbs.Look, Hotspots.BedroomWardrobe, Texts.BedroomWardrobeLook);
        ExpectHotspot(Verbs.Use, Hotspots.BedroomWardrobe, Texts.BedroomWardrobeUse);
        ExpectHotspot(Verbs.Use, Hotspots.BedroomWardrobe, Texts.WardrobeHammer, Items.Hammer);
        ExpectHotspot(Verbs.Look, Hotspots.BedroomTable, Texts.BedroomTableLook);
        ExpectHotspot(Verbs.Use, Hotspots.BedroomTable, Texts.BedroomTableUse);
        ExpectHotspot(Verbs.Use, Hotspots.BedroomTable, Texts.BedroomTableHammer, Items.Hammer);
        ExpectHotspot(Verbs.Look, Hotspots.BedroomFloor, Texts.FloorLook);
        ExpectHotspot(Verbs.Use, Hotspots.BedroomFloor, Texts.FloorUse);

        session.EnterScene(Scenes.HomeLiving, Spawns.HomeLivingFromHall);
        ExpectHotspot(Verbs.Look, Hotspots.LivingPortrait, Texts.LivingPortraitLook);
        ExpectHotspot(Verbs.Use, Hotspots.LivingPortrait, Texts.LivingPortraitUse);
        ExpectHotspot(Verbs.Use, Hotspots.LivingPortrait, Texts.LivingPortraitHammer, Items.Hammer);
        ExpectHotspot(Verbs.Look, Hotspots.LivingClock, Texts.LivingClockLook);
        ExpectHotspot(Verbs.Look, Hotspots.LivingTv, Texts.LivingTvLook);
        ExpectHotspot(Verbs.Use, Hotspots.LivingTv, Texts.LivingTvUse);
        ExpectHotspot(Verbs.Use, Hotspots.LivingTv, Texts.LivingTvHammer, Items.Hammer);
        ExpectHotspot(Verbs.Look, Hotspots.LivingTable, Texts.LivingTableLook);
        ExpectHotspot(Verbs.Use, Hotspots.LivingTable, Texts.LivingTableUse);
        ExpectHotspot(Verbs.Look, Hotspots.LivingTableBook, Texts.LivingTableBookLook);
        ExpectHotspot(Verbs.Use, Hotspots.LivingTableBook, Texts.LivingTableBookUse);
        ExpectHotspot(Verbs.Look, Hotspots.LivingFloor, Texts.FloorLook);
        ExpectHotspot(Verbs.Use, Hotspots.LivingFloor, Texts.FloorUse);
        ExpectHotspot(Verbs.Look, Hotspots.LivingForegroundLeft, Texts.FloorLook);
        ExpectHotspot(Verbs.Use, Hotspots.LivingForegroundLeft, Texts.FloorUse);
        ExpectHotspot(Verbs.Walk, Hotspots.LivingForegroundLeft, Texts.LivingForegroundWalk);
        ExpectHotspot(Verbs.Walk, Hotspots.LivingForegroundRight, Texts.LivingForegroundWalk);

        session.EnterScene(Scenes.HomeCorridor, Spawns.HomeCorridorFromHall);
        ExpectHotspot(Verbs.Look, Hotspots.CorridorLightSwitch, Texts.CorridorLightSwitchLook);
        ExpectHotspot(Verbs.Look, Hotspots.CorridorFloor, Texts.FloorLook);
        ExpectHotspot(Verbs.Use, Hotspots.CorridorFloor, Texts.FloorUse);
        ExpectHotspot(Verbs.Use, Hotspots.CorridorToilet, Texts.CorridorToiletKeyJoke, Items.Key);
        ExpectHotspot(Verbs.Use, Hotspots.CorridorBath, Texts.CorridorBathKeyJoke, Items.Key);
        ExpectHotspot(Verbs.Use, Hotspots.CorridorKitchen, Texts.CorridorKitchenKeyJoke, Items.Key);
    }

    [Fact]
    public void RoomExits_OnlyLegacyVerb_TriggersTransition()
    {
        var routes = new (HotspotId Exit, SceneId From, SpawnId Spawn, SceneId To, VerbId Allowed, VerbId Disallowed)[]
        {
            (Hotspots.HallExitBedroom, Scenes.HomeHall, Spawns.HomeHallStart, Scenes.HomeBedroom, Verbs.Use, Verbs.Walk),
            (Hotspots.BedroomExitHall, Scenes.HomeBedroom, Spawns.HomeBedroomFromHall, Scenes.HomeHall, Verbs.Use, Verbs.Walk),
            (Hotspots.HallExitLiving, Scenes.HomeHall, Spawns.HomeHallStart, Scenes.HomeLiving, Verbs.Walk, Verbs.Use),
            (Hotspots.LivingExitHall, Scenes.HomeLiving, Spawns.HomeLivingFromHall, Scenes.HomeHall, Verbs.Walk, Verbs.Use),
            (Hotspots.HallExitCorridor, Scenes.HomeHall, Spawns.HomeHallStart, Scenes.HomeCorridor, Verbs.Walk, Verbs.Use),
            (Hotspots.CorridorExitHall, Scenes.HomeCorridor, Spawns.HomeCorridorFromHall, Scenes.HomeHall, Verbs.Walk, Verbs.Use)
        };

        foreach (var route in routes)
        {
            var session = Act1TestDriver.NewSession();
            session.EnterScene(route.From, route.Spawn).Accepted.ShouldBeTrue();

            Act1TestDriver.Act(session, route.Disallowed, new InteractionTarget.Hotspot(route.Exit));
            session.State.CurrentScene.ShouldBe(route.From, route.Exit + " should ignore " + route.Disallowed + ".");

            Act1TestDriver.Act(session, route.Allowed, new InteractionTarget.Hotspot(route.Exit));
            session.State.CurrentScene.ShouldBe(route.To, route.Exit + " should accept " + route.Allowed + ".");
        }
    }

    [Fact]
    public void RoomExits_InventoryItems_DoNotTriggerTransition()
    {
        var exits = new (HotspotId Exit, SceneId From, SpawnId Spawn)[]
        {
            (Hotspots.HallExitBedroom, Scenes.HomeHall, Spawns.HomeHallStart),
            (Hotspots.BedroomExitHall, Scenes.HomeBedroom, Spawns.HomeBedroomFromHall),
            (Hotspots.HallExitLiving, Scenes.HomeHall, Spawns.HomeHallStart),
            (Hotspots.LivingExitHall, Scenes.HomeLiving, Spawns.HomeLivingFromHall),
            (Hotspots.HallExitCorridor, Scenes.HomeHall, Spawns.HomeHallStart),
            (Hotspots.CorridorExitHall, Scenes.HomeCorridor, Spawns.HomeCorridorFromHall),
            (Hotspots.HallExitStreet, Scenes.HomeHall, Spawns.HomeHallStart)
        };
        var tools = new[] { Items.Wallet, Items.Hammer };

        foreach (var exit in exits)
        {
            var session = Act1TestDriver.NewSession();
            session.EnterScene(exit.From, exit.Spawn).Accepted.ShouldBeTrue();
            foreach (var tool in tools)
            {
                session.State.Inventory.Add(tool);
                session.Interact(new InteractionRequest(null, tool, new InteractionTarget.Hotspot(exit.Exit)));
                Act1TestDriver.Drive(session);
                session.State.CurrentScene.ShouldBe(exit.From, exit.Exit + " should ignore tool-only " + tool + ".");

                Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(exit.Exit), tool: tool);
                session.State.CurrentScene.ShouldBe(exit.From, exit.Exit + " should ignore verb+tool " + tool + ".");
            }
        }

        var street = Act1TestDriver.NewSession();
        street.State.Inventory.Add(Items.Key);
        street.State.Inventory.Add(Items.Wallet);
        Act1TestDriver.Act(street, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitStreet), tool: Items.Wallet);
        street.State.CurrentScene.ShouldBe(Scenes.HomeHall);
        street.State.Inventory.Contains(Items.Key).ShouldBeTrue();
    }
}
