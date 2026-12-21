using Sanet.Localization;
using Sanet.Quest;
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
}
