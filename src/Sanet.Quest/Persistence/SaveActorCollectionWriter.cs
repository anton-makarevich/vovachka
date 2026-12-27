using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps non-hero actor states into snapshot records.</summary>
internal static class SaveActorCollectionWriter
{
    internal static Dictionary<ActorId, SaveActor> ToSave(QuestState state)
    {
        var actors = new Dictionary<ActorId, SaveActor>();
        foreach (var entry in state.Actors)
        {
            if (entry.Key != state.Hero)
            {
                actors[entry.Key] = SaveActorMapper.ToSave(entry.Key, entry.Value);
            }
        }

        return actors;
    }
}
