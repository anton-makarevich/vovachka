using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Advances timed linear scene-sprite movement steps.</summary>
internal sealed class SceneSpriteAnimationRunner
{
    private const double PositionTolerance = 0.0001;
    private readonly QuestSession _session;

    internal SceneSpriteAnimationRunner(QuestSession session)
    {
        _session = session;
    }

    internal bool TryAdvance(
        ActiveSequenceState active,
        SequenceStep step,
        ref TimeSpan remaining,
        List<QuestEvent> events,
        out bool completed)
    {
        completed = false;
        if (step is not MoveSceneSpriteStep moveSprite)
        {
            return false;
        }

        if (moveSprite.Duration <= TimeSpan.Zero)
        {
            SetPosition(active, moveSprite.AssetKey, moveSprite.To, events);
            active.StepIndex++;
            active.StepElapsed = TimeSpan.Zero;
            completed = true;
            return true;
        }

        var needed = moveSprite.Duration - active.StepElapsed;
        if (remaining < needed)
        {
            active.StepElapsed += remaining;
            remaining = TimeSpan.Zero;
            SetPosition(
                active,
                moveSprite.AssetKey,
                Lerp(
                    moveSprite.From,
                    moveSprite.To,
                    active.StepElapsed.TotalSeconds / moveSprite.Duration.TotalSeconds),
                events);
            return true;
        }

        remaining -= needed;
        active.StepIndex++;
        active.StepElapsed = TimeSpan.Zero;
        SetPosition(active, moveSprite.AssetKey, moveSprite.To, events);
        completed = true;
        return true;
    }

    private void SetPosition(
        ActiveSequenceState active,
        string assetKey,
        ScenePoint position,
        List<QuestEvent> events)
    {
        var state = _session.State;
        var scene = active.OriginScene ?? state.CurrentScene;
        if (!state.Scenes.TryGetValue(scene, out var runtime))
        {
            runtime = new SceneRuntimeState();
            state.Scenes[scene] = runtime;
        }

        if (runtime.SpritePositions.TryGetValue(assetKey, out var current) &&
            current.DistanceTo(position) <= PositionTolerance)
        {
            return;
        }

        runtime.SpritePositions[assetKey] = position;
        events.Add(new SceneSpriteMovedEvent(assetKey, position));
    }

    private static ScenePoint Lerp(ScenePoint from, ScenePoint to, double progress)
    {
        var clamped = Math.Clamp(progress, 0d, 1d);
        return new ScenePoint(
            from.X + ((to.X - from.X) * clamped),
            from.Y + ((to.Y - from.Y) * clamped));
    }
}
