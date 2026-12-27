using Sanet.Localization;
using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Presentation.ViewModels;

namespace Sanet.Vovachka.Presentation;

internal static class SceneHotspotBuilder
{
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

    internal static List<SceneSpriteViewModel> BuildSprites(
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

            views.Add(new SceneSpriteViewModel(sprite));
        }

        return views;
    }
}
