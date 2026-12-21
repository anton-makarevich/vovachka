using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Sanet.Vovachka.Monogame;

internal static class PlaceholderTextureFactory
{
    private const int SceneHeight = 600;
    private const int DefaultSceneWidth = 800;
    private const int StreetSceneWidth = 1000;

    internal static Texture2D Create(GraphicsDevice graphicsDevice, string assetId)
    {
        ArgumentNullException.ThrowIfNull(graphicsDevice);
        if (assetId.StartsWith("scene.", StringComparison.Ordinal))
        {
            return CreateScene(graphicsDevice, assetId);
        }

        if (assetId.StartsWith("actor.", StringComparison.Ordinal))
        {
            return CreateHero(graphicsDevice, assetId);
        }

        if (assetId.StartsWith("item.", StringComparison.Ordinal))
        {
            return CreateItemIcon(graphicsDevice, assetId);
        }

        if (assetId.StartsWith("verb.", StringComparison.Ordinal))
        {
            return CreateCursor(graphicsDevice, assetId);
        }

        return CreateDefault(graphicsDevice, assetId);
    }

    private static Texture2D CreateScene(GraphicsDevice graphicsDevice, string assetId)
    {
        var width = assetId.Contains("street", StringComparison.Ordinal) ? StreetSceneWidth : DefaultSceneWidth;
        var pixels = new Color[width * SceneHeight];
        var hash = Hash(assetId);
        var wallTop = ColorFromHash(hash, 36, 60);
        var wallBottom = ColorFromHash(hash >> 7, 72, 56);
        var floorTop = ColorFromHash(hash >> 13, 58, 48);
        var floorBottom = ColorFromHash(hash >> 19, 28, 40);
        const int floorLine = 382;

        for (var y = 0; y < SceneHeight; y++)
        {
            var isFloor = y >= floorLine;
            var start = isFloor ? floorTop : wallTop;
            var end = isFloor ? floorBottom : wallBottom;
            var span = isFloor ? SceneHeight - floorLine : floorLine;
            var progress = span <= 0 ? 0f : Math.Clamp((y - (isFloor ? floorLine : 0)) / (float)span, 0f, 1f);
            var rowColor = Lerp(start, end, progress);
            for (var x = 0; x < width; x++)
            {
                var stripe = isFloor && ((y - floorLine) % 28 == 0 || x % 120 == 0) ? -18 : 0;
                pixels[(y * width) + x] = Shift(rowColor, stripe);
            }
        }

        FillRect(pixels, width, 0, floorLine - 6, width, 6, Shift(floorTop, -30));
        var doorX = 60 + (int)(hash % (uint)(width - 280));
        FillRect(pixels, width, doorX, 170, 120, 212, Shift(wallTop, -42));
        FillRect(pixels, width, doorX + 12, 184, 96, 184, Shift(wallTop, 14));
        FillRect(pixels, width, doorX + 92, 276, 8, 8, Color.FromNonPremultiplied(214, 164, 62, 255));
        var windowX = 60 + (int)((hash >> 11) % (uint)(width - 220));
        FillRect(pixels, width, windowX, 90, 120, 96, Shift(wallTop, 44));
        FillRect(pixels, width, windowX + 8, 98, 48, 36, Color.FromNonPremultiplied(120, 160, 190, 255));
        FillRect(pixels, width, windowX + 64, 98, 48, 36, Color.FromNonPremultiplied(120, 160, 190, 255));
        FillRect(pixels, width, windowX + 8, 142, 48, 36, Color.FromNonPremultiplied(120, 160, 190, 255));
        FillRect(pixels, width, windowX + 64, 142, 48, 36, Color.FromNonPremultiplied(120, 160, 190, 255));
        var rugX = 40 + (int)((hash >> 23) % (uint)Math.Max(1, width - 320));
        FillRect(pixels, width, rugX, 470, 240, 80, Shift(floorTop, 24));
        FillRect(pixels, width, rugX + 12, 482, 216, 56, Shift(floorTop, -10));

        return CreateTexture(graphicsDevice, width, SceneHeight, pixels);
    }

    private static Texture2D CreateHero(GraphicsDevice graphicsDevice, string assetId)
    {
        const int width = 48;
        const int height = 64;
        var pixels = new Color[width * height];
        var hash = Hash(assetId);
        var shirt = ColorFromHash(hash, 90, 90);
        var trousers = ColorFromHash(hash >> 9, 45, 60);
        var skin = Color.FromNonPremultiplied(224, 188, 150, 255);
        var outline = Color.FromNonPremultiplied(24, 20, 18, 255);
        var isWalking = assetId.Contains("walk", StringComparison.Ordinal);
        var stride = isWalking ? 4 : 0;

        FillRect(pixels, width, 14, 4, 20, 22, outline);
        FillRect(pixels, width, 16, 6, 16, 18, shirt);
        FillRect(pixels, width, 12, 24, 24, 6, outline);
        FillRect(pixels, width, 14, 26, 20, 4, shirt);
        FillRect(pixels, width, 16, 2, 16, 14, outline);
        FillRect(pixels, width, 18, 4, 12, 10, skin);
        FillRect(pixels, width, 18, 44, 6, 18 - stride, outline);
        FillRect(pixels, width, 26, 44, 6, 18 + stride, outline);
        FillRect(pixels, width, 19, 46, 4, 14 - stride, trousers);
        FillRect(pixels, width, 27, 46, 4, 14 + stride, trousers);
        if (assetId.Contains(".left", StringComparison.Ordinal))
        {
            FillRect(pixels, width, 18, 8, 3, 3, outline);
            FillRect(pixels, width, 12, 28, 5, 18, outline);
        }
        else if (assetId.Contains(".right", StringComparison.Ordinal))
        {
            FillRect(pixels, width, 26, 8, 3, 3, outline);
            FillRect(pixels, width, 31, 28, 5, 18, outline);
        }
        else if (assetId.Contains(".up", StringComparison.Ordinal))
        {
            FillRect(pixels, width, 16, 8, 16, 4, outline);
        }
        else
        {
            FillRect(pixels, width, 21, 8, 3, 3, outline);
            FillRect(pixels, width, 27, 8, 3, 3, outline);
        }

        return CreateTexture(graphicsDevice, width, height, pixels);
    }

    private static Texture2D CreateItemIcon(GraphicsDevice graphicsDevice, string assetId)
    {
        const int size = 32;
        var pixels = new Color[size * size];
        var hash = Hash(assetId);
        var background = ColorFromHash(hash, 64, 100);
        var border = ColorFromHash(hash >> 5, 150, 80);
        var symbol = ColorFromHash(hash >> 11, 180, 70);
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var edge = x < 2 || y < 2 || x >= size - 2 || y >= size - 2;
                pixels[(y * size) + x] = edge ? border : background;
            }
        }

        FillRect(pixels, size, 8, 8, 16, 16, symbol);
        FillRect(pixels, size, 11, 11, 10, 10, background);
        FillRect(pixels, size, 14, 14, 4, 4, symbol);
        return CreateTexture(graphicsDevice, size, size, pixels);
    }

    private static Texture2D CreateCursor(GraphicsDevice graphicsDevice, string assetId)
    {
        const int size = 32;
        var pixels = new Color[size * size];
        var hash = Hash(assetId);
        var fill = ColorFromHash(hash, 150, 90);
        var outline = Color.FromNonPremultiplied(20, 16, 14, 255);
        for (var y = 4; y < 24; y++)
        {
            var rowWidth = Math.Max(2, (y - 4) / 2 + 2);
            FillRect(pixels, size, 6, y, rowWidth, 1, fill);
            FillRect(pixels, size, 5, y, 1, 1, outline);
        }

        FillRect(pixels, size, 6, 24, 6, 4, fill);
        return CreateTexture(graphicsDevice, size, size, pixels);
    }

    private static Texture2D CreateDefault(GraphicsDevice graphicsDevice, string assetId)
    {
        const int size = 32;
        var pixels = new Color[size * size];
        var hash = Hash(assetId);
        var first = ColorFromHash(hash, 80, 80);
        var second = ColorFromHash(hash >> 7, 40, 60);
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                pixels[(y * size) + x] = ((x / 8) + (y / 8)) % 2 == 0 ? first : second;
            }
        }

        return CreateTexture(graphicsDevice, size, size, pixels);
    }

    private static Texture2D CreateTexture(GraphicsDevice graphicsDevice, int width, int height, Color[] pixels)
    {
        var texture = new Texture2D(graphicsDevice, width, height);
        texture.SetData(pixels);
        return texture;
    }

    private static void FillRect(Color[] pixels, int width, int x, int y, int rectWidth, int rectHeight, Color color)
    {
        var height = pixels.Length / width;
        var startX = Math.Clamp(x, 0, width);
        var startY = Math.Clamp(y, 0, height);
        var endX = Math.Clamp(x + rectWidth, 0, width);
        var endY = Math.Clamp(y + rectHeight, 0, height);
        for (var row = startY; row < endY; row++)
        {
            for (var column = startX; column < endX; column++)
            {
                pixels[(row * width) + column] = color;
            }
        }
    }

    private static Color ColorFromHash(uint hash, int minimum, int span) =>
        Color.FromNonPremultiplied(
            (byte)(minimum + (hash & 0xFF) % span),
            (byte)(minimum + ((hash >> 8) & 0xFF) % span),
            (byte)(minimum + ((hash >> 16) & 0xFF) % span),
            255);

    private static Color Lerp(Color start, Color end, float progress) =>
        Color.FromNonPremultiplied(
            (byte)(start.R + ((end.R - start.R) * progress)),
            (byte)(start.G + ((end.G - start.G) * progress)),
            (byte)(start.B + ((end.B - start.B) * progress)),
            255);

    private static Color Shift(Color color, int delta) =>
        Color.FromNonPremultiplied(
            (byte)Math.Clamp(color.R + delta, 0, 255),
            (byte)Math.Clamp(color.G + delta, 0, 255),
            (byte)Math.Clamp(color.B + delta, 0, 255),
            255);

    private static uint Hash(string value)
    {
        var hash = 2166136261u;
        foreach (var character in value)
        {
            hash = unchecked((hash ^ character) * 16777619u);
        }

        return hash;
    }
}
