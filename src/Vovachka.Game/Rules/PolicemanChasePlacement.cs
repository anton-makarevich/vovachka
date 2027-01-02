using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Effects;
using Sanet.Quest.Runtime;
using Sanet.Quest.State;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Places the pursuing policeman using shared engine scene entry data.</summary>
internal static class PolicemanChasePlacement
{
    internal static void PlaceAtHeroEntry(QuestEffectContext context)
    {
        var state = context.State;
        if (!state.Actors.TryGetValue(state.Hero, out var hero) ||
            !state.Actors.ContainsKey(Actors.Policeman))
        {
            return;
        }

        var scene = context.Definition.FindScene(state.CurrentScene);
        if (scene is null)
        {
            return;
        }

        var entry = ResolveHeroEntry(context, scene, hero);
        var (point, facing) = ResolvePlacement(entry);
        context.Apply(new PlaceActor(Actors.Policeman, scene.Id, point, facing, EntryEdge: entry.Edge));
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

    private static (ScenePoint Point, Facing Facing) ResolvePlacement(SceneEntry entry)
    {
        return entry.Edge switch
        {
            SceneEdge.Left => (VovachkaChaseValues.PolicemanLeftAnchor, Facing.Right),
            SceneEdge.Right => (VovachkaChaseValues.PolicemanRightAnchor, Facing.Left),
            SceneEdge.Top => (
                new ScenePoint(entry.Point.X, entry.Point.Y + VovachkaChaseValues.PolicemanDoorOffset),
                Facing.Down),
            SceneEdge.Bottom => (
                new ScenePoint(entry.Point.X, entry.Point.Y - VovachkaChaseValues.PolicemanDoorOffset),
                Facing.Up),
            _ => (VovachkaChaseValues.PolicemanLeftAnchor, Facing.Right)
        };
    }
}
