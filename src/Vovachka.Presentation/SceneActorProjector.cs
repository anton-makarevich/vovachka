using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class SceneActorProjector
{
    internal static ActorId? HitTestVisibleActor(QuestSession session, ScenePoint point)
    {
        var state = session.State;
        var target = new SceneCoordinate(point.X, point.Y);
        foreach (var entry in state.Actors.OrderBy(pair => pair.Key.Value, StringComparer.Ordinal))
        {
            if (entry.Key == state.Hero)
            {
                continue;
            }

            var actor = entry.Value;
            if (!actor.Visible || actor.Scene != state.CurrentScene)
            {
                continue;
            }

            var appearance = ActorVisualCatalog.Resolve(
                entry.Key,
                actor.Facing,
                actor.MovementTarget is not null);
            if (appearance is null)
            {
                continue;
            }

            var anchor = new SceneCoordinate(actor.Position.X, actor.Position.Y);
            if (SceneActorGeometry.Contains(
                    anchor,
                    target,
                    appearance.FrameWidth,
                    appearance.FrameHeight,
                    appearance.FootAnchorRatio))
            {
                return entry.Key;
            }
        }

        return null;
    }

    internal static List<SceneActorViewModel> BuildActors(QuestSession session, SceneDefinition scene)
    {
        var state = session.State;
        var views = new List<SceneActorViewModel>();
        foreach (var entry in state.Actors.OrderBy(pair => pair.Key.Value, StringComparer.Ordinal))
        {
            if (entry.Key == state.Hero)
            {
                continue;
            }

            var actor = entry.Value;
            if (!actor.Visible || actor.Scene != scene.Id)
            {
                continue;
            }

            var moving = actor.MovementTarget is not null;
            var appearance = ActorVisualCatalog.Resolve(entry.Key, actor.Facing, moving);
            if (appearance is null)
            {
                continue;
            }

            var frames = moving
                ? appearance.Frames
                : [appearance.Frames[0]];
            views.Add(new SceneActorViewModel(
                entry.Key,
                actor.Position,
                moving ? $"{appearance.AnimationKey}.{Direction(actor.Facing)}" : appearance.AnimationKey,
                frames,
                appearance.FrameWidth,
                appearance.FrameHeight,
                appearance.FootAnchorRatio,
                moving));
        }

        return views;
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
