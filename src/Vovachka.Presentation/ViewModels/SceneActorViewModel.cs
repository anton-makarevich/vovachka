using Sanet.Quest.Core;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of one visible non-hero actor in the current scene.</summary>
public sealed class SceneActorViewModel
{
    /// <summary>Creates an actor projection from runtime actor state and appearance metadata.</summary>
    public SceneActorViewModel(
        ActorId id,
        ScenePoint position,
        string animationKey,
        IReadOnlyList<string> frameKeys,
        double frameWidth,
        double frameHeight,
        double footAnchorRatio,
        bool isMoving)
    {
        Id = id;
        Position = new SceneCoordinate(position.X, position.Y);
        AnimationKey = animationKey;
        FrameKeys = frameKeys;
        FrameWidth = frameWidth;
        FrameHeight = frameHeight;
        FootAnchorRatio = footAnchorRatio;
        IsMoving = isMoving;
    }

    /// <summary>Actor identifier.</summary>
    public ActorId Id { get; }

    /// <summary>String form of the actor identifier for UI bindings.</summary>
    public string IdValue => Id.Value;

    /// <summary>Foot anchor position in scene-space units.</summary>
    public SceneCoordinate Position { get; }

    /// <summary>Semantic animation key.</summary>
    public string AnimationKey { get; }

    /// <summary>Ordered frame asset keys for the actor's current animation.</summary>
    public IReadOnlyList<string> FrameKeys { get; }

    /// <summary>Actor frame width in scene-space units.</summary>
    public double FrameWidth { get; }

    /// <summary>Actor frame height in scene-space units.</summary>
    public double FrameHeight { get; }

    /// <summary>Foot anchor ratio along the actor frame height.</summary>
    public double FootAnchorRatio { get; }

    /// <summary>Whether the actor is currently moving.</summary>
    public bool IsMoving { get; }
}
