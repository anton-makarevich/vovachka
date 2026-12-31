using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Presentation;

/// <summary>Maps non-hero actor ids to recovered frame keys and logical frame geometry.</summary>
internal static class ActorVisualCatalog
{
    internal const double PolicemanFrameWidth = 140;
    internal const double PolicemanFrameHeight = 348;
    internal const double DogFrameWidth = 66;
    internal const double DogFrameHeight = 106;
    internal const double DogRunFrameWidth = 218;
    internal const double DogRunFrameHeight = 92;

    private static readonly string[] PolicemanFrames =
    [
        Assets.PolicemanFrame1,
        Assets.PolicemanFrame2,
        Assets.PolicemanFrame3,
        Assets.PolicemanFrame4,
        Assets.PolicemanFrame5
    ];

    private static readonly string[] DogIdleFrames = [Assets.DogIdleFrame];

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

    internal static ActorVisualAppearance? Resolve(ActorId actorId, Facing facing, bool moving)
    {
        if (actorId == Actors.Policeman)
        {
            return new ActorVisualAppearance(
                "actor.policeman.walk",
                PolicemanFrames,
                PolicemanFrameWidth,
                PolicemanFrameHeight,
                HeroFrameGeometry.FootAnchorRatio);
        }

        if (actorId == Actors.Dog)
        {
            if (!moving)
            {
                return new ActorVisualAppearance(
                    "actor.dog.idle",
                    DogIdleFrames,
                    DogFrameWidth,
                    DogFrameHeight,
                    HeroFrameGeometry.FootAnchorRatio);
            }

            if (facing is Facing.Left or Facing.Right)
            {
                return new ActorVisualAppearance(
                    "actor.dog.run",
                    DogRunFrames,
                    DogRunFrameWidth,
                    DogRunFrameHeight,
                    HeroFrameGeometry.FootAnchorRatio);
            }

            return new ActorVisualAppearance(
                "actor.dog.approach",
                DogApproachFrames,
                DogFrameWidth,
                DogFrameHeight,
                HeroFrameGeometry.FootAnchorRatio);
        }

        return null;
    }
}

internal sealed record ActorVisualAppearance(
    string AnimationKey,
    IReadOnlyList<string> Frames,
    double FrameWidth,
    double FrameHeight,
    double FootAnchorRatio);
