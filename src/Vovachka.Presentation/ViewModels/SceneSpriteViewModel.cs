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
}
