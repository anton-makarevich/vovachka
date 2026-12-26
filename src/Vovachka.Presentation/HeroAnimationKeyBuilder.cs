using Sanet.Quest;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Presentation;

internal static class HeroAnimationKeyBuilder
{
    private const string IdleAnimationKey = "actor.hero.idle";
    private const string IdleFacingUpAnimationKey = "actor.hero.idle.up";
    private static readonly string[] IdleFrames = [Assets.HeroIdleFrame];
    private static readonly string[] IdleFacingUpFrames = [Assets.HeroWalkUpFrame3];
    private static readonly string[] WalkLeftFrames =
    [
        Assets.HeroWalkLeftFrame1,
        Assets.HeroWalkLeftFrame2,
        Assets.HeroWalkLeftFrame3,
        Assets.HeroWalkLeftFrame4,
        Assets.HeroWalkLeftFrame5
    ];
    private static readonly string[] WalkRightFrames =
    [
        Assets.HeroWalkRightFrame1,
        Assets.HeroWalkRightFrame2,
        Assets.HeroWalkRightFrame3,
        Assets.HeroWalkRightFrame4,
        Assets.HeroWalkRightFrame5
    ];
    private static readonly string[] WalkUpFrames =
    [
        Assets.HeroWalkUpFrame1,
        Assets.HeroWalkUpFrame2,
        Assets.HeroWalkUpFrame3,
        Assets.HeroWalkUpFrame4,
        Assets.HeroWalkUpFrame5
    ];
    private static readonly string[] WalkDownFrames =
    [
        Assets.HeroWalkDownFrame1,
        Assets.HeroWalkDownFrame2,
        Assets.HeroWalkDownFrame3,
        Assets.HeroWalkDownFrame4,
        Assets.HeroWalkDownFrame5
    ];

    internal static string Build(ActorState hero, QuestSession session)
    {
        ArgumentNullException.ThrowIfNull(hero);
        ArgumentNullException.ThrowIfNull(session);
        if (hero.MovementTarget is not null)
        {
            return $"actor.hero.walk.{Direction(hero.Facing)}";
        }

        return IsHeroActing(session) && hero.Facing == Facing.Up
            ? IdleFacingUpAnimationKey
            : IdleAnimationKey;
    }

    internal static IReadOnlyList<string> BuildFrames(string animationKey) =>
        animationKey switch
        {
            IdleAnimationKey => IdleFrames,
            IdleFacingUpAnimationKey => IdleFacingUpFrames,
            "actor.hero.walk.left" => WalkLeftFrames,
            "actor.hero.walk.right" => WalkRightFrames,
            "actor.hero.walk.up" => WalkUpFrames,
            "actor.hero.walk.down" => WalkDownFrames,
            _ => []
        };

    private static bool IsHeroActing(QuestSession session)
    {
        foreach (var active in session.State.ActiveSequences.Values)
        {
            var sequence = session.Definition.FindSequence(active.Id);
            if (sequence is null ||
                active.StepIndex < 0 ||
                active.StepIndex >= sequence.Steps.Count)
            {
                continue;
            }

            if (sequence.Steps[active.StepIndex] is WaitStep)
            {
                return true;
            }
        }

        return false;
    }

    private static string Direction(Facing facing) =>
        facing switch
        {
            Facing.Left => "left",
            Facing.Right => "right",
            Facing.Up => "up",
            _ => "down"
        };
}
