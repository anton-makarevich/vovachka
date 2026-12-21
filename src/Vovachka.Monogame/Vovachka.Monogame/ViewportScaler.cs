using Microsoft.Xna.Framework;

namespace Sanet.Vovachka.Monogame;

internal static class ViewportScaler
{
    public static LetterboxViewport Calculate(
        int backBufferWidth,
        int backBufferHeight,
        int designWidth,
        int designHeight)
    {
        if (backBufferWidth <= 0 || backBufferHeight <= 0 || designWidth <= 0 || designHeight <= 0)
        {
            return new LetterboxViewport(
                new Rectangle(0, 0, Math.Max(1, backBufferWidth), Math.Max(1, backBufferHeight)),
                1f,
                1f);
        }

        var scale = MathF.Min(backBufferWidth / (float)designWidth, backBufferHeight / (float)designHeight);
        var width = Math.Max(1, (int)MathF.Round(designWidth * scale));
        var height = Math.Max(1, (int)MathF.Round(designHeight * scale));
        var destination = new Rectangle(
            (backBufferWidth - width) / 2,
            (backBufferHeight - height) / 2,
            width,
            height);
        return new LetterboxViewport(
            destination,
            designWidth / (float)width,
            designHeight / (float)height);
    }
}
