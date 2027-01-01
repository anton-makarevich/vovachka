using Sanet.Quest.Core;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Presentation;

internal static class HeroAnimationKeyBuilder
{
    private const string IdleAnimationKey = "actor.hero.idle";
    private const string IdleFacingUpAnimationKey = "actor.hero.idle.up";

    internal static string Build(ActorState hero)
    {
        ArgumentNullException.ThrowIfNull(hero);
        if (hero.MovementTarget is not null)
        {
            return $"actor.hero.walk.{Direction(hero.Facing)}";
        }

        return hero.IsActing && hero.Facing == Facing.Up
            ? IdleFacingUpAnimationKey
            : IdleAnimationKey;
    }

    internal static IReadOnlyList<string> BuildFrames(string animationKey) =>
        animationKey switch
        {
            IdleAnimationKey => ActorAssetFrames.HeroIdle,
            IdleFacingUpAnimationKey => ActorAssetFrames.HeroIdleFacingUp,
            "actor.hero.walk.left" => ActorAssetFrames.HeroWalkLeft,
            "actor.hero.walk.right" => ActorAssetFrames.HeroWalkRight,
            "actor.hero.walk.up" => ActorAssetFrames.HeroWalkUp,
            "actor.hero.walk.down" => ActorAssetFrames.HeroWalkDown,
            _ => []
        };

    private static string Direction(Facing facing) =>
        facing switch
        {
            Facing.Left => "left",
            Facing.Right => "right",
            Facing.Up => "up",
            _ => "down"
        };
}
