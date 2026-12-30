using Sanet.Localization;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class SceneContentProjector
{
    internal static InteractionTarget? HitTestHero(
        QuestSession session,
        ToolbarViewModel toolbar,
        bool heroVisible,
        ScenePoint point)
    {
        if (!heroVisible || IsSceneWalkSelection(toolbar))
        {
            return null;
        }

        var state = session.State;
        if (!state.Actors.TryGetValue(state.Hero, out var hero) ||
            !hero.Visible ||
            hero.Scene != state.CurrentScene)
        {
            return null;
        }

        var anchor = new SceneCoordinate(hero.Position.X, hero.Position.Y);
        var target = new SceneCoordinate(point.X, point.Y);
        return HeroFrameGeometry.Contains(anchor, target)
            ? new InteractionTarget.Actor(state.Hero)
            : null;
    }

    private static bool IsSceneWalkSelection(ToolbarViewModel toolbar) =>
        toolbar.ActiveToolId is null &&
        (toolbar.ActiveVerb is null || toolbar.ActiveVerb.AcceptsScenePosition);

    internal static List<HotspotViewModel> Build(
        QuestSession session,
        SceneDefinition scene,
        ILocalizationService localization)
    {
        var state = session.State;
        state.Scenes.TryGetValue(scene.Id, out var runtime);
        var views = new List<HotspotViewModel>(scene.Hotspots.Count);
        foreach (var hotspot in scene.Hotspots)
        {
            bool? visibleOverride = null;
            bool? enabledOverride = null;
            if (runtime is not null &&
                runtime.Hotspots.TryGetValue(hotspot.Id, out var hotspotRuntime))
            {
                visibleOverride = hotspotRuntime.VisibleOverride;
                enabledOverride = hotspotRuntime.EnabledOverride;
            }

            var isVisible = visibleOverride ??
                            QuestConditionEvaluator.EvaluateAll(session.Definition, state, hotspot.VisibleWhen);
            var isEnabled = enabledOverride ??
                            QuestConditionEvaluator.EvaluateAll(session.Definition, state, hotspot.EnabledWhen);
            var name = LocalizationHelper.ResolveNullable(localization, hotspot.Name);
            views.Add(new HotspotViewModel(hotspot, isVisible, isEnabled, name));
        }

        return views;
    }

    internal static IReadOnlyList<SceneSpriteViewModel> BuildSprites(
        QuestSession session,
        SceneDefinition scene,
        IReadOnlyList<HotspotViewModel> hotspots)
    {
        var views = new List<SceneSpriteViewModel>();
        if (scene.Sprites is null || scene.Sprites.Count == 0)
        {
            return views;
        }

        var hotspotsById = new Dictionary<HotspotId, HotspotViewModel>();
        foreach (var hotspot in hotspots)
        {
            hotspotsById[hotspot.Id] = hotspot;
        }

        session.State.Scenes.TryGetValue(scene.Id, out var runtime);
        foreach (var sprite in scene.Sprites)
        {
            if (!QuestConditionEvaluator.EvaluateAll(session.Definition, session.State, sprite.VisibleWhen))
            {
                continue;
            }

            if (sprite.LinkedHotspot is { } linkedHotspot &&
                (!hotspotsById.TryGetValue(linkedHotspot, out var hotspot) || !hotspot.IsVisible))
            {
                continue;
            }

            ScenePoint? positionOverride = null;
            if (runtime is not null &&
                runtime.SpritePositions.TryGetValue(sprite.AssetKey, out var runtimePosition))
            {
                positionOverride = runtimePosition;
            }

            views.Add(new SceneSpriteViewModel(sprite, positionOverride));
        }

        return views;
    }

    internal static List<SceneLabelViewModel> BuildLabels(
        SceneDefinition scene,
        ILocalizationService localization)
    {
        var views = new List<SceneLabelViewModel>();
        if (scene.Labels is null || scene.Labels.Count == 0)
        {
            return views;
        }

        foreach (var label in scene.Labels)
        {
            var text = LocalizationHelper.Resolve(localization, label.Text);
            views.Add(new SceneLabelViewModel(label, text));
        }

        return views;
    }
}
