using Sanet.Quest.Core;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Presentation;

/// <summary>Maps non-hero actor ids to recovered frame keys and logical frame geometry.</summary>
internal static class ActorVisualCatalog
{
    internal const double MentorFrameWidth = 140;
    internal const double MentorFrameHeight = 348;
    internal const double MentorFootAnchorRatio = 0.9;

    private static readonly string[] MentorFrames =
    [
        Assets.MentorFrame1,
        Assets.MentorFrame2,
        Assets.MentorFrame3,
        Assets.MentorFrame4,
        Assets.MentorFrame5
    ];

    internal static ActorVisualAppearance? Resolve(ActorId actorId)
    {
        if (actorId == Actors.Mentor)
        {
            return new ActorVisualAppearance(
                "actor.mentor.walk",
                MentorFrames,
                MentorFrameWidth,
                MentorFrameHeight,
                MentorFootAnchorRatio);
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
