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
    public void PencilOnBusStopFence_IsOptionalAndAwardsScoreOnlyOnce()
    {
        var session = Act1TestDriver.NewSession();
        Act1TestDriver.AcquirePencil(session);
        Act1TestDriver.CompleteAct1ToStreet(session);
        session.State.CurrentScene.ShouldBe(Scenes.Street);
        session.State.Inventory.Contains(Items.Pencil).ShouldBeTrue();
        Act1TestDriver.Act(session, Verbs.Walk, new InteractionTarget.Hotspot(Hotspots.StreetExitBusStop));
        session.State.CurrentScene.ShouldBe(Scenes.BusStop);
        var scoreBefore = session.State.Score;

        var draw = new List<QuestEvent>();
        var drawOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFencePanel),
            tool: Items.Pencil,
            events: draw);

        drawOutcome.Accepted.ShouldBeTrue();
        draw.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BusStopFenceDrawn);
        session.State.Flags.ShouldContain(Flags.BusStopFenceDrawn);
        session.State.Score.ShouldBe(scoreBefore + 10);
        session.State.Inventory.Contains(Items.Pencil).ShouldBeTrue();

        var repeat = new List<QuestEvent>();
        var repeatOutcome = Act1TestDriver.Act(
            session,
            Verbs.Use,
            new InteractionTarget.Hotspot(Hotspots.BusStopFencePanel),
            tool: Items.Pencil,
            events: repeat);

        repeatOutcome.Accepted.ShouldBeTrue();
        repeat.OfType<ShowMessageEvent>().ShouldContain(message => message.Text == Texts.BusStopFenceDrawAlready);
        session.State.Flags.ShouldContain(Flags.BusStopFenceDrawn);
        session.State.Score.ShouldBe(scoreBefore + 10);
    }
}
