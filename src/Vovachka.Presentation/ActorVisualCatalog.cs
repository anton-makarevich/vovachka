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

    internal static ActorVisualAppearance? Resolve(ActorId actorId, Facing facing, bool moving)
    {
        if (actorId == Actors.Policeman)
        {
            return new ActorVisualAppearance(
                "actor.policeman.walk",
                ActorAssetFrames.Policeman,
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
                    ActorAssetFrames.DogIdle,
                    DogFrameWidth,
                    DogFrameHeight,
                    HeroFrameGeometry.FootAnchorRatio);
            }

            if (facing is Facing.Left or Facing.Right)
            {
                return new ActorVisualAppearance(
                    "actor.dog.run",
                    ActorAssetFrames.DogRun,
                    DogRunFrameWidth,
                    DogRunFrameHeight,
                    HeroFrameGeometry.FootAnchorRatio);
            }

            return new ActorVisualAppearance(
                "actor.dog.approach",
                ActorAssetFrames.DogApproach,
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
