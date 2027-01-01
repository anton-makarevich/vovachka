using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Tests;

public class ActorAssetFramesTests
{
    [Fact]
    public void GetFramesFor_UnknownActor_ReturnsEmpty()
    {
        var frames = ActorAssetFrames.GetFramesFor(new ActorId("unknown.actor"));

        frames.ShouldBeEmpty();
    }

    [Fact]
    public void HeroProperties_ExposeExpectedFrameSets()
    {
        ActorAssetFrames.HeroIdle.ShouldBe([Assets.HeroIdleFrame]);
        ActorAssetFrames.HeroIdleFacingUp.ShouldBe([Assets.HeroWalkUpFrame3]);
        ActorAssetFrames.HeroWalkLeft.ShouldBe([
            Assets.HeroWalkLeftFrame1,
            Assets.HeroWalkLeftFrame2,
            Assets.HeroWalkLeftFrame3,
            Assets.HeroWalkLeftFrame4,
            Assets.HeroWalkLeftFrame5
        ]);
        ActorAssetFrames.HeroWalkRight.ShouldBe([
            Assets.HeroWalkRightFrame1,
            Assets.HeroWalkRightFrame2,
            Assets.HeroWalkRightFrame3,
            Assets.HeroWalkRightFrame4,
            Assets.HeroWalkRightFrame5
        ]);
        ActorAssetFrames.HeroWalkUp.ShouldBe([
            Assets.HeroWalkUpFrame1,
            Assets.HeroWalkUpFrame2,
            Assets.HeroWalkUpFrame3,
            Assets.HeroWalkUpFrame4,
            Assets.HeroWalkUpFrame5
        ]);
        ActorAssetFrames.HeroWalkDown.ShouldBe([
            Assets.HeroWalkDownFrame1,
            Assets.HeroWalkDownFrame2,
            Assets.HeroWalkDownFrame3,
            Assets.HeroWalkDownFrame4,
            Assets.HeroWalkDownFrame5
        ]);
        ActorAssetFrames.Hero.ShouldContain(Assets.HeroIdleFrame);
        ActorAssetFrames.Hero.ShouldContain(Assets.HeroWalkLeftFrame1);
        ActorAssetFrames.Hero.ShouldContain(Assets.HeroWalkRightFrame5);
        ActorAssetFrames.Hero.ShouldContain(Assets.HeroWalkUpFrame1);
        ActorAssetFrames.Hero.ShouldContain(Assets.HeroWalkDownFrame5);
        ActorAssetFrames.Hero.Count.ShouldBe(21);
    }

    [Fact]
    public void PolicemanAndDogProperties_ExposeExpectedFrameSets()
    {
        ActorAssetFrames.PolicemanWalk.ShouldBe([
            Assets.PolicemanFrame1,
            Assets.PolicemanFrame2,
            Assets.PolicemanFrame3,
            Assets.PolicemanFrame4,
            Assets.PolicemanFrame5
        ]);
        ActorAssetFrames.Policeman.ShouldBe(ActorAssetFrames.PolicemanWalk);
        ActorAssetFrames.DogIdle.ShouldBe([Assets.DogIdleFrame]);
        ActorAssetFrames.DogBark.ShouldBe([Assets.DogBarkFrame]);
        ActorAssetFrames.DogApproach.ShouldBe([
            Assets.DogApproachFrame1,
            Assets.DogApproachFrame2,
            Assets.DogApproachFrame3
        ]);
        ActorAssetFrames.DogRun.ShouldBe([
            Assets.DogRunFrame1,
            Assets.DogRunFrame2,
            Assets.DogRunFrame3
        ]);
        ActorAssetFrames.Dog.ShouldContain(Assets.DogIdleFrame);
        ActorAssetFrames.Dog.ShouldContain(Assets.DogBarkFrame);
        ActorAssetFrames.Dog.ShouldContain(Assets.DogApproachFrame1);
        ActorAssetFrames.Dog.ShouldContain(Assets.DogRunFrame3);
        ActorAssetFrames.Dog.Count.ShouldBe(8);
    }

    [Fact]
    public void FrameProperties_ExposeReadOnlyCollections()
    {
        (ActorAssetFrames.HeroIdle is string[]).ShouldBeFalse();
        (ActorAssetFrames.Hero is string[]).ShouldBeFalse();
    }

    [Fact]
    public void GetFramesFor_KnownActors_ReturnsActorFrames()
    {
        ActorAssetFrames.GetFramesFor(Actors.Hero).ShouldBe(ActorAssetFrames.Hero);
        ActorAssetFrames.GetFramesFor(Actors.Policeman).ShouldBe(ActorAssetFrames.PolicemanWalk);
        ActorAssetFrames.GetFramesFor(Actors.Dog).ShouldBe(ActorAssetFrames.Dog);
    }
}
