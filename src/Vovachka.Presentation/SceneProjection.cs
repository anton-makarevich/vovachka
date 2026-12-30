using Sanet.Localization;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class SceneProjection
{
    internal static SceneProjectionSnapshot Project(
        QuestSession session,
        QuestDefinition definition,
        ILocalizationService localization)
    {
        var scene = definition.FindScene(session.State.CurrentScene);
        if (scene is null)
        {
            return SceneProjectionSnapshot.Empty with { CurrentSceneId = session.State.CurrentScene };
        }

        var hotspots = SceneContentProjector.Build(session, scene, localization);
        return new SceneProjectionSnapshot(
            scene.Id,
            LocalizationHelper.Resolve(localization, scene.Name),
            scene.BackgroundKey,
            scene.Extent.Width,
            scene.Extent.Height,
            hotspots,
            SceneContentProjector.BuildSprites(session, scene, hotspots),
            SceneActorProjector.BuildActors(session, scene),
            SceneContentProjector.BuildLabels(scene, localization));
    }

    internal static IReadOnlyList<SceneActorViewModel> ProjectActors(
        QuestSession session,
        QuestDefinition definition)
    {
        var scene = definition.FindScene(session.State.CurrentScene);
        return scene is null ? [] : SceneActorProjector.BuildActors(session, scene);
    }

    internal static HotspotViewModel? FindHotspotAt(IReadOnlyList<HotspotViewModel> hotspots, ScenePoint point)
    {
        HotspotViewModel? best = null;
        foreach (var candidate in hotspots)
        {
            if (!candidate.IsClickable || !candidate.Contains(point))
            {
                continue;
            }

            if (best is null || candidate.Priority >= best.Priority)
            {
                best = candidate;
            }
        }

        return best;
    }

    internal static InteractionTarget ResolveTarget(
        QuestSession session,
        ToolbarViewModel toolbar,
        bool heroVisible,
        IReadOnlyList<HotspotViewModel> hotspots,
        ScenePoint point)
    {
        if (SceneContentProjector.HitTestHero(session, toolbar, heroVisible, point) is { } hero)
        {
            return hero;
        }

        if (SceneActorProjector.HitTestVisibleActor(session, point) is { } actor)
        {
            return new InteractionTarget.Actor(actor);
        }

        var hotspot = FindHotspotAt(hotspots, point);
        return hotspot is null
            ? new InteractionTarget.Scene(point)
            : new InteractionTarget.Hotspot(hotspot.Id);
    }

    internal static string? ResolveHotspotCursorKey(
        QuestSession session,
        ToolbarViewModel toolbar,
        bool heroVisible,
        IReadOnlyList<HotspotViewModel> hotspots,
        double x,
        double y)
    {
        var point = new ScenePoint(x, y);
        return SceneContentProjector.HitTestHero(session, toolbar, heroVisible, point) is null &&
               SceneActorProjector.HitTestVisibleActor(session, point) is null
            ? FindHotspotAt(hotspots, point)?.CursorKey
            : null;
    }
}

internal sealed record SceneProjectionSnapshot(
    SceneId CurrentSceneId,
    string SceneName,
    string? BackgroundKey,
    double Width,
    double Height,
    IReadOnlyList<HotspotViewModel> Hotspots,
    IReadOnlyList<SceneSpriteViewModel> Sprites,
    IReadOnlyList<SceneActorViewModel> Actors,
    IReadOnlyList<SceneLabelViewModel> Labels)
{
    internal static SceneProjectionSnapshot Empty { get; } =
        new(default, string.Empty, null, 0, 0, [], [], [], []);
}
