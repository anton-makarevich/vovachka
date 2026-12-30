using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps scene runtime state to and from snapshot records.</summary>
internal static class SaveSceneRuntimeMapper
{
    internal static SaveSceneRuntime ToSave(SceneRuntimeState state)
    {
        var hotspots = new Dictionary<HotspotId, SaveHotspotRuntime>();
        foreach (var entry in state.Hotspots)
        {
            hotspots[entry.Key] = new SaveHotspotRuntime(
                entry.Value.VisibleOverride,
                entry.Value.EnabledOverride);
        }

        var properties = new Dictionary<string, string>();
        foreach (var entry in state.Properties)
        {
            properties[entry.Key] = entry.Value;
        }

        var spritePositions = new Dictionary<string, ScenePoint>();
        foreach (var entry in state.SpritePositions)
        {
            spritePositions[entry.Key] = entry.Value;
        }

        return new SaveSceneRuntime(hotspots, properties, state.VisitCount, spritePositions);
    }

    internal static SceneRuntimeState ToState(SaveSceneRuntime save)
    {
        var state = new SceneRuntimeState { VisitCount = save.VisitCount };
        if (save.Hotspots is not null)
        {
            foreach (var entry in save.Hotspots)
            {
                state.Hotspots[entry.Key] = new HotspotRuntimeState
                {
                    VisibleOverride = entry.Value.VisibleOverride,
                    EnabledOverride = entry.Value.EnabledOverride
                };
            }
        }

        if (save.Properties is not null)
        {
            foreach (var entry in save.Properties)
            {
                state.Properties[entry.Key] = entry.Value;
            }
        }

        if (save.SpritePositions is not null)
        {
            foreach (var entry in save.SpritePositions)
            {
                state.SpritePositions[entry.Key] = entry.Value;
            }
        }

        return state;
    }
}
