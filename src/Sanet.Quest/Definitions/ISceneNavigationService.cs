using Sanet.Quest.Core;
using Sanet.Quest.Runtime;

namespace Sanet.Quest.Definitions;

/// <summary>Navigation operations for the current scene graph.</summary>
public interface ISceneNavigationService
{
    /// <summary>Current scene id.</summary>
    SceneId CurrentScene { get; }

    /// <summary>Current spawn id.</summary>
    SpawnId CurrentSpawn { get; }

    /// <summary>Connections from the current scene whose conditions currently pass.</summary>
    IReadOnlyList<SceneConnectionId> AvailableConnections { get; }

    /// <summary>Returns whether a connection can currently be navigated.</summary>
    bool CanNavigate(SceneConnectionId connection);

    /// <summary>Navigates through a declared connection.</summary>
    InteractionOutcome Navigate(SceneConnectionId connection);

    /// <summary>Performs scripted travel to a scene and spawn without a connection.</summary>
    InteractionOutcome NavigateTo(
        SceneId scene,
        SpawnId spawn,
        SceneTransitionStyle style = SceneTransitionStyle.Fade,
        SceneNavigationCause cause = SceneNavigationCause.Scripted);

    /// <summary>Enters a scene and spawn directly.</summary>
    InteractionOutcome EnterScene(SceneId scene, SpawnId spawn, SceneNavigationCause cause);
}
