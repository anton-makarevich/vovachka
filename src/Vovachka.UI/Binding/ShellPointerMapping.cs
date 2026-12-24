using Sanet.Vovachka.Presentation;

namespace Sanet.Vovachka.UI.Binding;

/// <summary>Maps shell surface pointer coordinates into scene-space content units.</summary>
public sealed record ShellPointerMapping(double OffsetX, double OffsetY, double ScaleX, double ScaleY)
{
    /// <summary>Maps a pointer point in surface coordinates to clamped scene coordinates.</summary>
    public SceneCoordinate MapToScene(double surfaceX, double surfaceY, double sceneWidth, double sceneHeight)
    {
        if (ScaleX <= 0 || ScaleY <= 0 || sceneWidth <= 0 || sceneHeight <= 0)
        {
            return new SceneCoordinate(0, 0);
        }

        var sceneX = Math.Clamp((surfaceX - OffsetX) / ScaleX, 0, sceneWidth);
        var sceneY = Math.Clamp((surfaceY - OffsetY) / ScaleY, 0, sceneHeight);
        return new SceneCoordinate(sceneX, sceneY);
    }
}
