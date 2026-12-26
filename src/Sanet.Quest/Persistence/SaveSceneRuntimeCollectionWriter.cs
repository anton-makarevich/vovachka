using Sanet.Quest.Core;
using Sanet.Quest.State;

namespace Sanet.Quest.Persistence;

/// <summary>Maps scene runtime states into snapshot records.</summary>
internal static class SaveSceneRuntimeCollectionWriter
{
    internal static Dictionary<SceneId, SaveSceneRuntime> ToSave(QuestState state)
    {
        var scenes = new Dictionary<SceneId, SaveSceneRuntime>();
        foreach (var entry in state.Scenes)
        {
            scenes[entry.Key] = SaveSceneRuntimeMapper.ToSave(entry.Value);
        }

        return scenes;
    }
}
