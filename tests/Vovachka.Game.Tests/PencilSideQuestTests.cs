using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class PencilSideQuestTests
{
    [Fact]
    public void PencilLookNeedBagAndPickup_FollowLegacyBedroomBehavior()
    {
        var session = Act1TestDriver.NewSession();
        session.EnterScene(Scenes.HomeBedroom, Spawns.HomeBedroomFromHall);

        var look = new List<QuestEvent>();
        var lookOutcome = Act1TestDriver.Act(
            session,
            Verbs.Look,
            new InteractionTarget.Hotspot(Hotspots.BedroomPencil),
            events: look);
        lookOutcome.Accepted.ShouldBeTrue();
        look.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BedroomPencilLook);

        var withoutBag = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BedroomPencil));
        withoutBag.Accepted.ShouldBeTrue();
        withoutBag.Events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.BedroomPencilNeedBag);
        session.State.Inventory.Contains(Items.Pencil).ShouldBeFalse();

        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.BedroomExitHall));
        Act1TestDriver.AcquireBagAndCloseWardrobe(session);
        Act1TestDriver.Act(session, Verbs.Use, new InteractionTarget.Hotspot(Hotspots.HallExitBedroom));
        var pickup = new List<QuestEvent>();
        var pickupOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BedroomPencil),
            events: pickup);

        pickupOutcome.Accepted.ShouldBeTrue();
        session.State.Inventory.Contains(Items.Pencil).ShouldBeTrue();
        session.State.Scenes[Scenes.HomeBedroom].Hotspots[Hotspots.BedroomPencil]
            .VisibleOverride.ShouldBe(false);
        pickup.OfType<PlaySoundEvent>().ShouldContain(sound => sound.Cue == AudioCues.Item);
        pickup.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BedroomPencilTaken);
        session.State.HeroState.Position.ShouldBe(new ScenePoint(160, 576));
    }

    [Fact]
    public void PencilOnBook_DrawsOnceAndUsesPersistentBedroomFlag()
    {
        var session = Act1TestDriver.NewSession();
        session.EnterScene(Scenes.HomeBedroom, Spawns.HomeBedroomFromHall);
        session.State.Inventory.Add(Items.Pencil);
        var scoreBefore = session.State.Score;

        var first = new List<QuestEvent>();
        var firstOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BedroomBook),
            tool: Items.Pencil,
            events: first);

        firstOutcome.Accepted.ShouldBeTrue();
        first.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BedroomBookDrawn);
        session.State.Flags.ShouldContain(Flags.BedroomBookDrawn);
        session.State.Score.ShouldBe(scoreBefore + 5);

        var second = new List<QuestEvent>();
        var secondOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BedroomBook),
            tool: Items.Pencil,
            events: second);

        secondOutcome.Accepted.ShouldBeTrue();
        second.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BedroomBookDrawAlready);
        session.State.Flags.ShouldContain(Flags.BedroomBookDrawn);
        session.State.Score.ShouldBe(scoreBefore + 5);
    }

    [Fact]
    public void PencilOnBusStopFence_RightThenLeft_AwardsFiveThenTenAndIsOptional()
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.AcquirePencil(session);
        Act1TestDriver.CompleteAct1ToStreet(session);
        session.State.CurrentScene.ShouldBe(Scenes.Street);
        session.State.Inventory.Contains(Items.Pencil).ShouldBeTrue();
        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        session.State.CurrentScene.ShouldBe(Scenes.BusStop);
        var scoreBefore = session.State.Score;

        var drawRight = new List<QuestEvent>();
        var drawRightOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFencePanel),
            tool: Items.Pencil,
            events: drawRight);

        drawRightOutcome.Accepted.ShouldBeTrue();
        drawRight.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BusStopFenceDrawn);
        session.State.Flags.ShouldContain(Flags.BusStopFenceRightDrawn);
        session.State.Flags.ShouldNotContain(Flags.BusStopFenceLeftDrawn);
        session.State.Score.ShouldBe(scoreBefore + 5);
        session.State.Inventory.Contains(Items.Pencil).ShouldBeTrue();

        var repeatRight = new List<QuestEvent>();
        var repeatRightOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFencePanel),
            tool: Items.Pencil,
            events: repeatRight);

        repeatRightOutcome.Accepted.ShouldBeTrue();
        repeatRight.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BusStopFenceDrawAlready);
        session.State.Score.ShouldBe(scoreBefore + 5);

        var drawLeft = new List<QuestEvent>();
        var drawLeftOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFenceSection),
            tool: Items.Pencil,
            events: drawLeft);

        drawLeftOutcome.Accepted.ShouldBeTrue();
        drawLeft.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BusStopFenceDrawn);
        session.State.Flags.ShouldContain(Flags.BusStopFenceLeftDrawn);
        session.State.Score.ShouldBe(scoreBefore + 15);

        var repeatLeft = new List<QuestEvent>();
        var repeatLeftOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFenceSection),
            tool: Items.Pencil,
            events: repeatLeft);

        repeatLeftOutcome.Accepted.ShouldBeTrue();
        repeatLeft.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BusStopFenceDrawAlready);
        session.State.Score.ShouldBe(scoreBefore + 15);
    }

    [Fact]
    public void PencilOnBusStopFence_LeftThenRight_AwardsFiveThenTenRegardlessOfSides()
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.AcquirePencil(session);
        Act1TestDriver.CompleteAct1ToStreet(session);
        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        session.State.CurrentScene.ShouldBe(Scenes.BusStop);
        var scoreBefore = session.State.Score;

        var drawLeft = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFenceSection),
            tool: Items.Pencil);

        drawLeft.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldContain(Flags.BusStopFenceLeftDrawn);
        session.State.Flags.ShouldNotContain(Flags.BusStopFenceRightDrawn);
        session.State.Score.ShouldBe(scoreBefore + 5);

        var repeatSameSide = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFenceSection),
            tool: Items.Pencil);

        repeatSameSide.Accepted.ShouldBeTrue();
        repeatSameSide.Events.OfType<ShowMessageEvent>()
            .ShouldContain(message => message.Text == Texts.BusStopFenceDrawAlready);
        session.State.Score.ShouldBe(scoreBefore + 5);

        var drawRight = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFencePanel),
            tool: Items.Pencil);

        drawRight.Accepted.ShouldBeTrue();
        session.State.Flags.ShouldContain(Flags.BusStopFenceRightDrawn);
        session.State.Score.ShouldBe(scoreBefore + 15);
    }
}
