using Sanet.Quest.Core;

namespace Sanet.Quest.Rules.Conditions;

/// <summary>Succeeds when a scene or hotspot has been visited.</summary>
public sealed record Visited(SceneId? Scene = null, HotspotId? Hotspot = null) : IQuestCondition
{
    /// <summary>Creates a condition that checks a visited scene.</summary>
    public static Visited ForScene(SceneId scene) => new(Scene: scene);

    /// <summary>Creates a condition that checks a visited hotspot.</summary>
    public static Visited ForHotspot(HotspotId hotspot) => new(Hotspot: hotspot);

    /// <inheritdoc />
    public bool Evaluate(QuestConditionContext context)
    {
        if (Scene is null && Hotspot is null)
        {
            return false;
        }

        if (Scene is not null && !context.State.VisitedScenes.Contains(Scene.Value))
        {
            return false;
        }

        if (Hotspot is not null && !context.State.VisitedHotspots.Contains(Hotspot.Value))
        {
            return false;
        }

        return true;
    }
}
