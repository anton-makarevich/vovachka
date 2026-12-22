using Sanet.Quest;

namespace Sanet.Vovachka.Presentation;

internal static class HeroAnimationKeyBuilder
{
    internal static string Build(ActorState hero)
    {
        ArgumentNullException.ThrowIfNull(hero);
        var direction = hero.Facing switch
        {
            Facing.Left => "left",
            Facing.Right => "right",
            Facing.Up => "up",
            _ => "down"
        };
        var motion = hero.MovementTarget is null ? "idle" : "walk";
        return $"actor.hero.{motion}.{direction}";
    }
}
