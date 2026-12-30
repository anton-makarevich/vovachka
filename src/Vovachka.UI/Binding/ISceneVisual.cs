namespace Sanet.Vovachka.UI.Binding;

/// <summary>Visual surface for the scene/room view.</summary>
public interface ISceneVisual
{
    /// <summary>Raised when the scene background is clicked with viewport-relative coordinates.</summary>
    event Action<ScenePointer>? SceneClicked;

    /// <summary>Raised when the pointer moves over the scene viewport with viewport-relative coordinates.</summary>
    event Action<ScenePointer>? ScenePointerMoved;

    /// <summary>Applies the current scene key, localized name, and background asset key.</summary>
    void SetSceneHeader(string sceneKey, string sceneName, string? backgroundKey);

    /// <summary>Applies the scene extent in content units.</summary>
    void SetSceneExtent(double width, double height);

    /// <summary>Applies the hotspot regions for the current scene.</summary>
    void SetHotspots(IReadOnlyList<HotspotVisualState> hotspots);

    /// <summary>Applies the visible scene sprites and overlays for the current scene.</summary>
    void SetSceneSprites(IReadOnlyList<SceneSpriteVisualState> sprites);

    /// <summary>Applies the localized scene text labels for the current scene.</summary>
    void SetSceneLabels(IReadOnlyList<SceneLabelVisualState> labels);

    /// <summary>Applies visible non-hero actors in the current scene.</summary>
    void SetActors(IReadOnlyList<SceneActorVisualState> actors);

    /// <summary>Applies the hero position, facing, animation state, frames, and visibility.</summary>
    void SetHero(HeroVisualState hero);

    /// <summary>Applies cursor and active verb/tool feedback.</summary>
    void SetCursorFeedback(CursorFeedback feedback);

    /// <summary>Applies whether gameplay input is currently accepted.</summary>
    void SetInputEnabled(bool isEnabled);
}
