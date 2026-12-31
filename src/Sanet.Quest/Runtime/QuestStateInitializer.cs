using Sanet.Quest.Core;
using Sanet.Quest.Definitions;
using Sanet.Quest.Rules.Conditions;
using Sanet.Quest.State;

namespace Sanet.Quest.Runtime;

/// <summary>Builds the initial mutable state for a new quest session.</summary>
internal static class QuestStateInitializer
{
    internal static QuestState Create(QuestDefinition definition)
    {
        if (definition.Chapters.Count == 0)
        {
            throw new InvalidOperationException("Quest definition has no chapters.");
        }

        if (definition.Actors.Count == 0)
        {
            throw new InvalidOperationException("Quest definition has no actors.");
        }

        var chapter = definition.Chapters[0];
        var startScene = definition.FindScene(chapter.StartScene)
            ?? throw new InvalidOperationException($"Chapter '{chapter.Id}' start scene '{chapter.StartScene}' does not exist.");
        var spawn = ResolveStartSpawn(definition, chapter, startScene)
            ?? throw new InvalidOperationException(
                $"Chapter '{chapter.Id}' start scene '{startScene.Id}' has no valid start spawn.");
        var hero = FindHero(definition);
        var state = new QuestState
        {
            WorldId = definition.WorldId,
            WorldVersion = definition.FormatVersion,
            Chapter = chapter.Id,
            CurrentScene = startScene.Id,
            CurrentSpawn = spawn.Id,
            Hero = hero.Id
        };

        foreach (var scene in definition.Scenes)
        {
            state.Scenes[scene.Id] = new SceneRuntimeState();
        }

        AddActors(definition, state, startScene);
        ApplyPlacements(definition, state);
        PlaceHero(state, spawn);
        state.VisitedScenes.Add(startScene.Id);
        state.Scenes[startScene.Id].VisitCount = 1;
        return state;
    }

    internal static SpawnPointDefinition? ResolveStartSpawn(
        QuestDefinition definition,
        ChapterDefinition chapter,
        SceneDefinition scene)
    {
        if (chapter.StartSpawn is not null)
        {
            return definition.FindSpawn(scene.Id, chapter.StartSpawn.Value);
        }

        foreach (var spawn in scene.SpawnPoints)
        {
            return spawn;
        }

        return null;
    }

    private static ActorDefinition FindHero(QuestDefinition definition)
    {
        foreach (var actor in definition.Actors)
        {
            if (actor.IsHero)
            {
                return actor;
            }
        }

        return definition.Actors[0];
    }

    internal static void AddMissingActors(QuestDefinition definition, QuestState state)
    {
        var fallbackScene = definition.FindScene(state.CurrentScene)
            ?? definition.FindScene(definition.Chapters[0].StartScene)
            ?? throw new InvalidOperationException("Quest definition has no valid fallback scene.");
        var added = new HashSet<ActorId>();
        foreach (var actor in definition.Actors)
        {
            if (state.Actors.ContainsKey(actor.Id))
            {
                continue;
            }

            AddActor(definition, state, actor, fallbackScene);
            added.Add(actor.Id);
        }

        if (added.Count == 0)
        {
            return;
        }

        foreach (var scene in definition.Scenes)
        {
            if (scene.InitialActors is null)
            {
                continue;
            }

            foreach (var placement in scene.InitialActors)
            {
                if (added.Contains(placement.Actor))
                {
                    ApplyPlacement(definition, state, scene, placement);
                }
            }
        }
    }

    private static void AddActors(QuestDefinition definition, QuestState state, SceneDefinition startScene)
    {
        foreach (var actor in definition.Actors)
        {
            AddActor(definition, state, actor, startScene);
        }
    }

    private static void AddActor(
        QuestDefinition definition,
        QuestState state,
        ActorDefinition actor,
        SceneDefinition fallbackScene)
    {
        var scene = actor.DefaultScene is null
            ? fallbackScene
            : definition.FindScene(actor.DefaultScene.Value) ?? fallbackScene;
        state.Actors[actor.Id] = new ActorState
        {
            Scene = scene.Id,
            Position = ResolveActorPosition(definition, actor, scene),
            Facing = actor.DefaultFacing,
            Visible = actor.IsHero || (actor.DefaultScene is not null && EvaluateVisible(definition, state, actor.VisibleWhen))
        };
    }

    private static ScenePoint ResolveActorPosition(
        QuestDefinition definition,
        ActorDefinition actor,
        SceneDefinition scene)
    {
        if (actor.DefaultSpawn is not null)
        {
            var spawn = definition.FindSpawn(scene.Id, actor.DefaultSpawn.Value);
            if (spawn is not null)
            {
                return spawn.Position;
            }
        }

        if (actor.DefaultPosition is not null)
        {
            return actor.DefaultPosition.Value;
        }

        foreach (var spawn in scene.SpawnPoints)
        {
            return spawn.Position;
        }

        return ScenePoint.Zero;
    }

    private static void ApplyPlacements(QuestDefinition definition, QuestState state)
    {
        foreach (var scene in definition.Scenes)
        {
            if (scene.InitialActors is null)
            {
                continue;
            }

            foreach (var placement in scene.InitialActors)
            {
                ApplyPlacement(definition, state, scene, placement);
            }
        }
    }

    private static void ApplyPlacement(
        QuestDefinition definition,
        QuestState state,
        SceneDefinition scene,
        ActorPlacementDefinition placement)
    {
        if (!state.Actors.TryGetValue(placement.Actor, out var actorState))
        {
            return;
        }

        actorState.Scene = scene.Id;
        var position = ResolvePlacementPosition(definition, scene, placement);
        if (position is not null)
        {
            actorState.Position = position.Value;
        }

        actorState.Facing = placement.Facing;
        actorState.Visible = placement.Visible;
        actorState.MovementTarget = null;
    }

    private static ScenePoint? ResolvePlacementPosition(
        QuestDefinition definition,
        SceneDefinition scene,
        ActorPlacementDefinition placement)
    {
        if (placement.Spawn is not null)
        {
            return definition.FindSpawn(scene.Id, placement.Spawn.Value)?.Position;
        }

        return placement.Position;
    }

    private static void PlaceHero(QuestState state, SpawnPointDefinition spawn)
    {
        var hero = state.HeroState;
        hero.Scene = state.CurrentScene;
        hero.Position = spawn.Position;
        hero.Facing = spawn.Facing;
        hero.Visible = true;
        hero.MovementTarget = null;
    }

    private static bool EvaluateVisible(
        QuestDefinition definition,
        QuestState state,
        IReadOnlyList<IQuestCondition>? conditions)
    {
        if (conditions is null)
        {
            return true;
        }

        var context = new QuestConditionContext(definition, state);
        foreach (var condition in conditions)
        {
            if (!condition.Evaluate(context))
            {
                return false;
            }
        }

        return true;
    }
}
