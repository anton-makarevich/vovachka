using Sanet.Quest.Core;

namespace Sanet.Vovachka.Game.Ids;

/// <summary>Groups actor animation frame asset keys shared by presentation and asset indexing.</summary>
public static class ActorAssetFrames
{
    private static readonly string[] HeroIdleFrames = [Assets.HeroIdleFrame];
    private static readonly string[] HeroIdleFacingUpFrames = [Assets.HeroWalkUpFrame3];

    private static readonly string[] HeroWalkLeftFrames =
    [
        Assets.HeroWalkLeftFrame1,
        Assets.HeroWalkLeftFrame2,
        Assets.HeroWalkLeftFrame3,
        Assets.HeroWalkLeftFrame4,
        Assets.HeroWalkLeftFrame5
    ];

    private static readonly string[] HeroWalkRightFrames =
    [
        Assets.HeroWalkRightFrame1,
        Assets.HeroWalkRightFrame2,
        Assets.HeroWalkRightFrame3,
        Assets.HeroWalkRightFrame4,
        Assets.HeroWalkRightFrame5
    ];

    private static readonly string[] HeroWalkUpFrames =
    [
        Assets.HeroWalkUpFrame1,
        Assets.HeroWalkUpFrame2,
        Assets.HeroWalkUpFrame3,
        Assets.HeroWalkUpFrame4,
        Assets.HeroWalkUpFrame5
    ];

    private static readonly string[] HeroWalkDownFrames =
    [
        Assets.HeroWalkDownFrame1,
        Assets.HeroWalkDownFrame2,
        Assets.HeroWalkDownFrame3,
        Assets.HeroWalkDownFrame4,
        Assets.HeroWalkDownFrame5
    ];

    private static readonly string[] PolicemanWalkFrames =
    [
        Assets.PolicemanFrame1,
        Assets.PolicemanFrame2,
        Assets.PolicemanFrame3,
        Assets.PolicemanFrame4,
        Assets.PolicemanFrame5
    ];

    private static readonly string[] DogIdleFrames = [Assets.DogIdleFrame];
    private static readonly string[] DogBarkFrames = [Assets.DogBarkFrame];

    private static readonly string[] DogApproachFrames =
    [
        Assets.DogApproachFrame1,
        Assets.DogApproachFrame2,
        Assets.DogApproachFrame3
    ];

    private static readonly string[] DogRunFrames =
    [
        Assets.DogRunFrame1,
        Assets.DogRunFrame2,
        Assets.DogRunFrame3
    ];

    private static readonly string[] AllHeroFrames =
    [
        .. HeroIdleFrames,
        .. HeroWalkLeftFrames,
        .. HeroWalkRightFrames,
        .. HeroWalkUpFrames,
        .. HeroWalkDownFrames
    ];

    private static readonly string[] AllDogFrames =
    [
        .. DogIdleFrames,
        .. DogBarkFrames,
        .. DogApproachFrames,
        .. DogRunFrames
    ];

    /// <summary>Idle hero animation frames.</summary>
    public static IReadOnlyList<string> HeroIdle => HeroIdleFrames;

    /// <summary>Hero frames used while idle and facing up.</summary>
    public static IReadOnlyList<string> HeroIdleFacingUp => HeroIdleFacingUpFrames;

    /// <summary>Hero left-walk animation frames.</summary>
    public static IReadOnlyList<string> HeroWalkLeft => HeroWalkLeftFrames;

    /// <summary>Hero right-walk animation frames.</summary>
    public static IReadOnlyList<string> HeroWalkRight => HeroWalkRightFrames;

    /// <summary>Hero up-walk animation frames.</summary>
    public static IReadOnlyList<string> HeroWalkUp => HeroWalkUpFrames;

    /// <summary>Hero down-walk animation frames.</summary>
    public static IReadOnlyList<string> HeroWalkDown => HeroWalkDownFrames;

    /// <summary>All hero animation frames.</summary>
    public static IReadOnlyList<string> Hero => AllHeroFrames;

    /// <summary>Policeman walk animation frames.</summary>
    public static IReadOnlyList<string> PolicemanWalk => PolicemanWalkFrames;

    /// <summary>All policeman animation frames.</summary>
    public static IReadOnlyList<string> Policeman => PolicemanWalkFrames;

    /// <summary>Dog idle animation frames.</summary>
    public static IReadOnlyList<string> DogIdle => DogIdleFrames;

    /// <summary>Dog bark animation frames.</summary>
    public static IReadOnlyList<string> DogBark => DogBarkFrames;

    /// <summary>Dog approach animation frames.</summary>
    public static IReadOnlyList<string> DogApproach => DogApproachFrames;

    /// <summary>Dog run animation frames.</summary>
    public static IReadOnlyList<string> DogRun => DogRunFrames;

    /// <summary>All dog animation frames.</summary>
    public static IReadOnlyList<string> Dog => AllDogFrames;

    /// <summary>Returns every frame asset key used by the supplied actor.</summary>
    public static IReadOnlyList<string> GetFramesFor(ActorId actorId)
    {
        if (actorId == Actors.Hero)
        {
            return AllHeroFrames;
        }

        if (actorId == Actors.Policeman)
        {
            return PolicemanWalkFrames;
        }

        if (actorId == Actors.Dog)
        {
            return AllDogFrames;
        }

        return [];
    }
}
