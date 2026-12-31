using Sanet.Quest.Core;
using Sanet.Quest.Rules.Effects;
using Sanet.Vovachka.Game.Content;
using Sanet.Vovachka.Game.Ids;

namespace Sanet.Vovachka.Game.Rules.Effects;

/// <summary>Places the dog in the current Act III scene and starts its pursuit sequence.</summary>
internal sealed record BeginDogChase : IQuestEffect
{
    /// <inheritdoc />
    public void Apply(QuestEffectContext context)
    {
        var state = context.State;
        context.Apply(new SetFlag(Flags.DogChasing));

        var sceneId = state.CurrentScene;
        ScenePoint start;
        if (sceneId == Scenes.Village)
        {
            start = Act3DogChaseSequences.VillageStart;
        }
        else if (sceneId == Scenes.BekishYard)
        {
            start = Act3DogChaseSequences.BekishStart;
        }
        else
        {
            return;
        }

        context.Apply(new PlaceActor(Actors.Dog, sceneId, start, Facing.Left));
        context.Apply(new SetActorVisible(Actors.Dog, true));
        context.Apply(new StartSequence(Sequences.DogPursuit));
    }
}
