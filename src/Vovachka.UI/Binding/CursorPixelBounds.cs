namespace Sanet.Vovachka.UI.Binding;

/// <summary>Opaque artwork bounds in source cursor texture pixel coordinates.</summary>
/// <param name="Left">Inclusive left edge.</param>
/// <param name="Top">Inclusive top edge.</param>
/// <param name="Right">Exclusive right edge.</param>
/// <param name="Bottom">Exclusive bottom edge.</param>
public readonly record struct CursorPixelBounds(int Left, int Top, int Right, int Bottom)
{
    /// <summary>Width of the opaque artwork bounds in source pixels.</summary>
    public int Width => Right - Left;

    /// <summary>Height of the opaque artwork bounds in source pixels.</summary>
    public int Height => Bottom - Top;

    /// <summary>Center of the opaque artwork used as the pointer hotspot.</summary>
    public CursorHotspot Center => new((Left + Right) / 2d, (Top + Bottom) / 2d);

    /// <summary>Returns whether a source pixel lies within the opaque artwork bounds.</summary>
    public bool ContainsPixel(int x, int y) =>
        x >= Left && x < Right && y >= Top && y < Bottom;
}
