using Sanet.Quest.Definitions;

namespace Sanet.Vovachka.Presentation.ViewModels;

/// <summary>Presentation projection of one visible scene sprite or overlay.</summary>
public sealed class SceneSpriteViewModel
{
    /// <summary>Creates a sprite view model from its content definition.</summary>
    public SceneSpriteViewModel(SceneSpriteDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        AssetKey = definition.AssetKey;
        Position = new SceneCoordinate(definition.Position.X, definition.Position.Y);
        Width = definition.Width;
        Height = definition.Height;
    }

    /// <summary>Renderer-neutral asset key for the sprite image.</summary>
    public string AssetKey { get; }

    /// <summary>Top-left sprite position in scene-space content units.</summary>
    public SceneCoordinate Position { get; }

    /// <summary>Sprite width in scene-space content units.</summary>
    public double Width { get; }

    /// <summary>Sprite height in scene-space content units.</summary>
    public double Height { get; }
}
