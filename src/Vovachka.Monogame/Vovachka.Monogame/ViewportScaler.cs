using Microsoft.Xna.Framework;
using Sanet.Vovachka.UI.Binding;
using Sanet.Vovachka.UI.Styles;

namespace Sanet.Vovachka.Monogame;

internal static class ViewportScaler
{
    public static LetterboxViewport Calculate(int backBufferWidth, int backBufferHeight)
    {
        if (backBufferWidth <= 0 || backBufferHeight <= 0)
        {
            return new LetterboxViewport(
                new Rectangle(0, 0, Math.Max(1, backBufferWidth), Math.Max(1, backBufferHeight)),
                1f,
                1f);
        }

        var layout = ShellLayoutProjection.Calculate(
            backBufferWidth,
            backBufferHeight,
            UiStyles.SceneWidth,
            UiStyles.SceneHeight);
        var destination = new Rectangle(
            (int)MathF.Round((float)layout.Shell.X),
            (int)MathF.Round((float)layout.Shell.Y),
            Math.Max(1, (int)MathF.Round((float)layout.Shell.Width)),
            Math.Max(1, (int)MathF.Round((float)layout.Shell.Height)));
        var pointer = layout.PointerMapping;
        var scaleX = pointer.ScaleX > 0 ? (float)(1d / pointer.ScaleX) : 1f;
        var scaleY = pointer.ScaleY > 0 ? (float)(1d / pointer.ScaleY) : 1f;
        return new LetterboxViewport(destination, scaleX, scaleY);
    }
}
