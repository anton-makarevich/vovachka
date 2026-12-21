using Sanet.Quest;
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
            .ShouldContain(item => item.Text == Texts.DocumentGrandfatherLetter);
        session.State.ActiveDialogue.ShouldNotBeNull();
        session.State.ActiveDialogue!.NodeId.ShouldBe("page");

        var continueOutcome = session.ContinueDialogue();
        continueOutcome.Accepted.ShouldBeTrue();
        var choices = continueOutcome.Events.OfType<ShowChoicesEvent>().ShouldHaveSingleItem();
        choices.Options.ShouldHaveSingleItem().Id.ShouldBe("close");

        var closeOutcome = session.ChooseDialogueOption("close");
        closeOutcome.Accepted.ShouldBeTrue();
        closeOutcome.Events.OfType<DialogueEndedEvent>()
            .ShouldContain(item => item.Dialogue == Dialogues.GrandfatherLetter);
        session.State.ActiveDialogue.ShouldBeNull();

        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeBedroom);
        session.State.CurrentSpawn.ShouldBe(Spawns.HomeBedroomFromHall);
        events.OfType<SceneChangedEvent>().ShouldContain(item =>
            item.From == Scenes.HomeHall && item.To == Scenes.HomeBedroom);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomHammer), events: events);
        session.State.Inventory.Contains(Items.Hammer).ShouldBeTrue();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomLamp), events: events);
        session.State.Flags.ShouldContain(Flags.BedroomLampOn);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.BedroomLampOn);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomLamp), events: events);
        session.State.Flags.ShouldNotContain(Flags.BedroomLampOn);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.BedroomLampOff);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomExitHall), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitLiving), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeLiving);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingCabinet), events: events);
        session.State.Flags.ShouldContain(Flags.LivingCabinetOpen);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingKey), events: events);
        session.State.Inventory.Contains(Items.Key).ShouldBeTrue();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingWallet), events: events);
        session.State.Inventory.Contains(Items.Wallet).ShouldBeTrue();
        session.State.Variables[Variables.Money].ShouldBe(150);

        var repeatWallet = session.Interact(new InteractionRequest(
            Verbs.Use,
            null,
            new InteractionTarget.Hotspot(Hotspots.LivingWallet)));
        repeatWallet.Accepted.ShouldBeFalse();
        session.State.Variables[Variables.Money].ShouldBe(150);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingCabinetClose), events: events);
        session.State.Flags.ShouldNotContain(Flags.LivingCabinetOpen);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingExitHall), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor), events: events);
        session.State.CurrentScene.ShouldBe(Scenes.HomeCorridor);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorToilet), events: events);
        session.State.Flags.ShouldContain(Flags.ToiletDone);
        events.OfType<PlaySoundEvent>().ShouldContain(item => item.Cue == AudioCues.Toilet);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.CorridorToiletDone);

        var repeatToilet = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.CorridorToilet));
        repeatToilet.Events.OfType<ShowMessageEvent>()
            .ShouldContain(item => item.Text == Texts.CorridorToiletAlreadyDone);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.CorridorExitHall), events: events);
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
        events.OfType<EndGameEvent>().ShouldContain(item =>
            item.Ending == Endings.ToiletAccident && item.Kind == EndingKind.Failure);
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
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitLiving), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingCabinet), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingKey), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.LivingWallet), events: events);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.LivingKeyNeedBag);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.LivingWalletNeedBag);
        session.State.Inventory.Contains(Items.Key).ShouldBeFalse();
        session.State.Inventory.Contains(Items.Wallet).ShouldBeFalse();
        session.State.Variables.GetValueOrDefault(Variables.Money).ShouldBe(0);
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

        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom), events: events);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitLiving), events: events);
        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor), events: events);
        events.OfType<ShowMessageEvent>().Count(item => item.Text == Texts.HallCloseWardrobeFirst)
            .ShouldBeGreaterThanOrEqualTo(4);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        var openAgain = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.HallWardrobe),
            events: events);
        openAgain.Events.OfType<ShowMessageEvent>()
            .ShouldContain(item => item.Text == Texts.HallWardrobeAlreadyOpen);
    }

    [Fact]
    public void Fallbacks_StreetDoorAndCorridorFlavor_ReturnExpectedMessages()
    {
        var session = Act1TestDriver.NewSession();
        var events = new List<QuestEvent>();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitStreet), events: events);
        events.OfType<ShowMessageEvent>().ShouldContain(item => item.Text == Texts.HallExitStreetLocked);
        session.State.CurrentScene.ShouldBe(Scenes.HomeHall);

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitCorridor), events: events);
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
}
