using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Presentation;

/// <summary>Maps non-hero actor ids to recovered frame keys and logical frame geometry.</summary>
internal static class ActorVisualCatalog
{
    internal const double PolicemanFrameWidth = 140;
    internal const double PolicemanFrameHeight = 348;

    private static readonly string[] PolicemanFrames =
    [
        Assets.PolicemanFrame1,
        Assets.PolicemanFrame2,
        Assets.PolicemanFrame3,
        Assets.PolicemanFrame4,
        Assets.PolicemanFrame5
    ];

    internal static ActorVisualAppearance? Resolve(ActorId actorId)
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

        return null;
    }
}

internal sealed record ActorVisualAppearance(
    string AnimationKey,
    IReadOnlyList<string> Frames,
    double FrameWidth,
    double FrameHeight,
    double FootAnchorRatio);
