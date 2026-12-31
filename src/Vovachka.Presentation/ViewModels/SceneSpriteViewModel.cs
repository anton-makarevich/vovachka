using Sanet.Quest.Core;
using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of one visible scene sprite or overlay.</summary>
public sealed class SceneSpriteViewModel
{
    /// <summary>Creates a sprite view model from its content definition and optional runtime position override.</summary>
    public SceneSpriteViewModel(SceneSpriteDefinition definition, ScenePoint? positionOverride = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        AssetKey = definition.AssetKey;
        var position = positionOverride ?? definition.Position;
        Position = new SceneCoordinate(position.X, position.Y);
        Width = definition.Width;
        Height = definition.Height;
        AboveActors = definition.AboveActors;
        FrameKeys = definition.FrameKeys;
        FrameDuration = definition.FrameDuration;
    }

    /// <summary>Renderer-neutral asset key for the sprite image.</summary>
    public string AssetKey { get; }

    /// <summary>Top-left sprite position in scene-space content units.</summary>
    public SceneCoordinate Position { get; }

    /// <summary>Sprite width in scene-space content units.</summary>
    public double Width { get; }

    /// <summary>Sprite height in scene-space content units.</summary>
    public double Height { get; }

    /// <summary>Whether the sprite renders above actors and the hero.</summary>
    public bool AboveActors { get; }

    /// <summary>Optional animation frame asset keys; <see langword="null"/> entries hide the sprite.</summary>
    public IReadOnlyList<string?>? FrameKeys { get; }

    /// <summary>Duration of each animation frame when <see cref="FrameKeys"/> is set.</summary>
    public TimeSpan? FrameDuration { get; }

    internal bool Matches(SceneSpriteViewModel other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return AssetKey == other.AssetKey &&
               Position == other.Position &&
               Width == other.Width &&
               Height == other.Height &&
               AboveActors == other.AboveActors &&
               FrameDuration == other.FrameDuration &&
               FrameKeysMatch(FrameKeys, other.FrameKeys);
    }

    private static bool FrameKeysMatch(IReadOnlyList<string?>? left, IReadOnlyList<string?>? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is null || right is null || left.Count != right.Count)
        {
            return false;
        }

        for (var index = 0; index < left.Count; index++)
        {
            if (!string.Equals(left[index], right[index], StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }
}
