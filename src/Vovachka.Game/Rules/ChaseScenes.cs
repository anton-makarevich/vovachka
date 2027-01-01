using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules;

/// <summary>Shared supported-scene and start-guard helpers for game actor chases.</summary>
internal static class ChaseScenes
{
    internal static readonly IReadOnlySet<SceneId> PolicemanScenes = new HashSet<SceneId>
    {
        Scenes.Street,
        Scenes.ShopExterior,
        Scenes.PharmacyExterior,
        Scenes.ShopInterior,
        Scenes.PharmacyInterior,
        Scenes.BusStop
    };

    internal static readonly IReadOnlySet<SceneId> DogScenes = new HashSet<SceneId>
    {
        Scenes.Village,
        Scenes.BekishYard
    };

    internal static readonly IReadOnlyDictionary<SceneId, ScenePoint> DogStarts =
        new Dictionary<SceneId, ScenePoint>
        {
            [Scenes.Village] = VovachkaChaseValues.DogVillageStart,
            [Scenes.BekishYard] = VovachkaChaseValues.DogBekishStart
        };

    internal static bool IsSupportedScene(SceneId sceneId, IReadOnlySet<SceneId> scenes) =>
        scenes.Contains(sceneId);

    internal static bool TryStartChase(
        QuestEffectContext context,
        SequenceId sequenceId,
        IReadOnlySet<SceneId> scenes)
    {
        if (!IsSupportedScene(context.State.CurrentScene, scenes) ||
            context.State.ActiveSequences.ContainsKey(sequenceId))
        {
            return false;
        }

        context.Apply(new StartSequence(sequenceId));
        return true;
    }

    internal static bool TryStartChaseAtSceneStart(
        QuestEffectContext context,
        ActorId actor,
        SequenceId sequenceId,
        IReadOnlyDictionary<SceneId, ScenePoint> starts,
        Facing facing)
    {
        var state = context.State;
        if (state.ActiveSequences.ContainsKey(sequenceId) ||
            !starts.TryGetValue(state.CurrentScene, out var point) ||
            !state.Actors.ContainsKey(actor))
        {
            return false;
        }

        context.Apply(new PlaceActor(actor, state.CurrentScene, point, facing));
        context.Apply(new SetActorVisible(actor, true));
        context.Apply(new StartSequence(sequenceId));
        return true;
    }
}
