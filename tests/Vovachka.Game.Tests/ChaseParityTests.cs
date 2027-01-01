using Sanet.Quest.Core;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Tests.Fixtures;

namespace Sanet.Vovachka.Game.Tests;

public class ChaseParityTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CrossScenePursuit_DelaysEntryAtHeroEntrySideAndCleansUpOnCapture(bool dog)
    {
        var scenario = PrepareHandoff(dog);
        var session = scenario.Session;
        var pursuer = scenario.Pursuer;

        pursuer.Scene.ShouldBe(scenario.FromScene);
        pursuer.Position.ShouldBe(scenario.PursuerStart);
        pursuer.PursuitState.ShouldNotBeNull();
        pursuer.PursuitState!.RemainingDistance.ShouldBe(scenario.ExpectedRemaining, 0.01);
        pursuer.PursuitState.TargetEntry.ShouldBe(
            new SceneEntry(scenario.ExpectedEdge, scenario.ExpectedEntryPoint));

        var delay = scenario.ExpectedRemaining / scenario.Speed;
        var midEvents = session.Update(TimeSpan.FromSeconds(delay - 0.1));

        midEvents.OfType<PlaceActorEvent>().ShouldBeEmpty();
        pursuer.Scene.ShouldBe(scenario.FromScene);
        pursuer.PursuitState!.RemainingDistance.ShouldBe(scenario.Speed * 0.1, 0.01);

        var arrivalEvents = session.Update(TimeSpan.FromSeconds(0.1));

        var placed = arrivalEvents.OfType<PlaceActorEvent>()
            .Single(item => item.Actor == scenario.PursuerId);
        placed.Scene.ShouldBe(scenario.ToScene);
        placed.Point.ShouldBe(scenario.ExpectedEntryPoint);
        pursuer.Scene.ShouldBe(scenario.ToScene);
        pursuer.Position.ShouldBe(scenario.ExpectedEntryPoint);
        pursuer.Entry.ShouldBe(new SceneEntry(scenario.ExpectedEdge, scenario.ExpectedEntryPoint));
        pursuer.PursuitState.ShouldBeNull();
        session.State.ActiveSequences.ShouldContainKey(scenario.Sequence);

        session.State.HeroState.Position = scenario.ExpectedEntryPoint;
        var captureEvents = session.Update(TimeSpan.Zero);

        captureEvents.OfType<PlayMusicEvent>().ShouldContain(item => item.Cue == AudioCues.MusicFailure);
        captureEvents.OfType<EndGameEvent>().ShouldContain(item =>
            item.Ending == scenario.CaptureEnding && item.Kind == EndingKind.Failure);
        if (!dog)
        {
            captureEvents.OfType<StopSoundEvent>().ShouldContain(item => item.Cue == AudioCues.Alarm);
            captureEvents.OfType<StopSoundEvent>().ShouldContain(item => item.Cue == AudioCues.PolicemanStep);
        }

        session.State.ActiveSequences.ShouldBeEmpty();
        pursuer.PursuitState.ShouldBeNull();
        session.Status.ShouldBe(QuestStatus.Ended);
        session.State.Ending.ShouldBe(scenario.CaptureEnding);
    }

    private static ChaseScenario PrepareHandoff(bool dog)
    {
        var session = Act1TestDriver.NewSession();
        if (dog)
        {
            session.State.Chapter = Chapters.Act3;
            session.State.Flags.Add(Flags.DogChasing);
            session.EnterScene(Scenes.Village, Spawns.VillageFromGrandfatherYard);
            session.Update(TimeSpan.Zero);
            session.State.HeroState.Position = new ScenePoint(900, 700);
            session.EnterScene(Scenes.BekishYard, Spawns.BekishYardFromVillage);
            session.State.HeroState.Position = new ScenePoint(900, 600);
            session.Update(TimeSpan.Zero);
            return new ChaseScenario(
                session,
                Actors.Dog,
                session.State.Actors[Actors.Dog],
                Scenes.Village,
                Scenes.BekishYard,
                VovachkaChaseValues.DogVillageStart,
                new ScenePoint(43, 693),
                SceneEdge.Left,
                VovachkaChaseValues.DogVillageStart.DistanceTo(new ScenePoint(900, 700)),
                VovachkaChaseValues.DogSpeed,
                Sequences.DogPursuit,
                Endings.DogCatch);
        }

        session.State.Chapter = Chapters.Act2;
        session.State.Flags.Add(Flags.AlarmActive);
        session.EnterScene(Scenes.ShopExterior, Spawns.ShopExteriorFromStreet);
        session.Update(TimeSpan.Zero);
        session.State.HeroState.Position = new ScenePoint(600, 698);
        session.EnterScene(Scenes.PharmacyExterior, Spawns.PharmacyExteriorFromShop);
        session.State.HeroState.Position = new ScenePoint(1000, 700);
        session.Update(TimeSpan.Zero);
        return new ChaseScenario(
            session,
            Actors.Policeman,
            session.State.Actors[Actors.Policeman],
            Scenes.ShopExterior,
            Scenes.PharmacyExterior,
            VovachkaChaseValues.PolicemanLeftAnchor,
            new ScenePoint(59, 677),
            SceneEdge.Left,
            VovachkaChaseValues.PolicemanLeftAnchor.DistanceTo(new ScenePoint(600, 698)),
            VovachkaChaseValues.PolicemanSpeed,
            Sequences.PolicemanChase,
            Endings.Arrested);
    }

    private sealed record ChaseScenario(
        QuestSession Session,
        ActorId PursuerId,
        ActorState Pursuer,
        SceneId FromScene,
        SceneId ToScene,
        ScenePoint PursuerStart,
        ScenePoint ExpectedEntryPoint,
        SceneEdge ExpectedEdge,
        double ExpectedRemaining,
        double Speed,
        SequenceId Sequence,
        EndingId CaptureEnding);
}
