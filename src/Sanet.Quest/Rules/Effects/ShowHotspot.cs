using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Rules.Effects;

/// <summary>Overrides a hotspot to be visible.</summary>
public sealed record ShowHotspot(HotspotId Hotspot) : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var definition = context.Definition.FindHotspot(Hotspot);
        if (definition is null)
        {
            return;
        }

        if (!context.State.Scenes.TryGetValue(definition.Scene, out var runtime))
        {
            runtime = new SceneRuntimeState();
            context.State.Scenes[definition.Scene] = runtime;
        }

        runtime.GetHotspot(Hotspot).VisibleOverride = true;
    }
}
