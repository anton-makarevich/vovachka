using Microsoft.Xna.Framework;

namespace Sanet.Vovachka.Monogame;

internal readonly record struct LetterboxViewport(Rectangle Destination, float ScaleX, float ScaleY)
{
    public Matrix CreateCursorTransform() =>
        Matrix.CreateTranslation(-Destination.X, -Destination.Y, 0f) *
        Matrix.CreateScale(ScaleX, ScaleY, 1f);
}
