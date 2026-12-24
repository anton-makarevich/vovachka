namespace Sanet.Vovachka.UI.Binding;

/// <summary>Opaque artwork bounds, hotspot, and draw geometry for a cursor texture.</summary>
public sealed record CursorAssetLayout(string Key, CursorPixelBounds OpaqueBounds)
{
    /// <summary>Pointer hotspot in source cursor texture pixel coordinates.</summary>
    public CursorHotspot Hotspot => OpaqueBounds.Center;

    /// <summary>
    /// Calculates the pixel-aligned destination rectangle for drawing the cursor texture so
    /// the hotspot sits under the pointer for the current scene and shell scales.
    /// </summary>
    public LayoutRect CalculateDrawBounds(
        int pointerX,
        int pointerY,
        double sceneScale,
        double shellScale)
    {
        var renderScale = NormalizeScale(sceneScale) * NormalizeScale(shellScale);
        var size = Math.Max(
            1,
            (int)MathF.Round((float)(CursorLayout.LogicalSize * renderScale)));
        var pixelScale = size / (double)CursorLayout.SourcePixelSize;
        var hotspot = Hotspot;
        var x = Math.Round(pointerX - (hotspot.X * pixelScale));
        var y = Math.Round(pointerY - (hotspot.Y * pixelScale));
        return new LayoutRect(x, y, size, size);
    }

    private static double NormalizeScale(double scale) =>
        double.IsFinite(scale) && scale > 0 ? scale : 1d;
}
