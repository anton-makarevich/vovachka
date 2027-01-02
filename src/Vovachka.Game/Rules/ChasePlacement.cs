using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Places pursuing actors using shared engine scene entry data.</summary>
internal static class ChasePlacement
{
    internal static void PlaceAtHeroEntry(QuestEffectContext context, ActorId actor)
    {
        var state = context.State;
        if (!state.Actors.TryGetValue(state.Hero, out var hero) ||
            !state.Actors.ContainsKey(actor))
        {
            return;
        }

        var scene = context.Definition.FindScene(state.CurrentScene);
        if (scene is null)
        {
            return;
        }

        var entry = ResolveHeroEntry(context, scene, hero);
        var (point, facing) = ResolvePlacement(context, entry);
        context.Apply(new PlaceActor(actor, scene.Id, point, facing, EntryEdge: entry.Edge));
    }

    private static SceneEntry ResolveHeroEntry(
        QuestEffectContext context,
        SceneDefinition scene,
        ActorState hero)
    {
        if (hero.LastSceneTransition is { } transition && transition.ToScene == scene.Id)
        {
            return hero.Entry ?? transition.Entry;
        }

        if (hero.LastSceneTransition is null && hero.Entry is { } entry)
        {
            return entry;
        }

        var spawn = context.Definition.FindSpawn(scene.Id, context.State.CurrentSpawn);
        if (spawn is not null)
        {
            return SceneEntryResolver.Resolve(scene, spawn);
        }

        return SceneEntryResolver.Resolve(scene, hero.Position);
    }

    private static (ScenePoint Point, Facing Facing) ResolvePlacement(
        QuestEffectContext context,
        SceneEntry entry)
    {
        return entry.Edge switch
        {
            SceneEdge.Left => (VovachkaChaseValues.PolicemanLeftAnchor, Facing.Right),
            SceneEdge.Right => (VovachkaChaseValues.PolicemanRightAnchor, Facing.Left),
            SceneEdge.Top => (entry.Point, Facing.Down),
            SceneEdge.Bottom => (entry.Point, Facing.Up),
            _ => (context.Definition.FindActor(Actors.Policeman)?.DefaultPosition ?? entry.Point, Facing.Right)
        };
    }
}
