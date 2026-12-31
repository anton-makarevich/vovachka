namespace Sanet.Vovachka.UI.Binding;

/// <summary>Recovered cursor texture metadata and pointer hotspot geometry.</summary>
public static class CursorLayout
{
    /// <summary>Width and height of recovered cursor source textures in pixels.</summary>
    public const int SourcePixelSize = 32;

    /// <summary>Logical cursor footprint in scene/UI units before renderer scale.</summary>
    public const double LogicalSize = 64;

    /// <summary>Opaque artwork bounds and hotspot metadata for every recovered cursor texture.</summary>
    public static IReadOnlyList<CursorAssetLayout> Assets { get; } =
    [
        new("item.bag.icon", new CursorPixelBounds(1, 2, 29, 29)),
        new("item.letter.icon", new CursorPixelBounds(0, 0, 32, 32)),
        new("item.hammer.icon", new CursorPixelBounds(0, 0, 31, 31)),
        new("item.wallet.icon", new CursorPixelBounds(4, 4, 29, 29)),
        new("item.key.icon", new CursorPixelBounds(7, 1, 31, 24)),
        new("item.pencil.icon", new CursorPixelBounds(0, 0, 32, 32)),
        new("item.bread.icon", new CursorPixelBounds(4, 13, 27, 25)),
        new("item.baton.icon", new CursorPixelBounds(4, 10, 28, 25)),
        new("item.milk.icon", new CursorPixelBounds(7, 0, 26, 32)),
        new("item.cola.icon", new CursorPixelBounds(9, 0, 25, 32)),
        new("item.sausage.icon", new CursorPixelBounds(0, 10, 32, 30)),
        new("item.moonshine.icon", new CursorPixelBounds(7, 0, 26, 32)),
        new("item.vitamins.icon", new CursorPixelBounds(0, 4, 30, 29)),
        new("item.aspirin.icon", new CursorPixelBounds(0, 4, 30, 29)),
        new("item.sleeping-pills.icon", new CursorPixelBounds(0, 4, 30, 29)),
        new("item.stick-nails.icon", new CursorPixelBounds(0, 0, 32, 32)),
        new("verb.walk.cursor", new CursorPixelBounds(1, 0, 32, 30)),
        new("verb.use.cursor", new CursorPixelBounds(0, 3, 32, 32)),
        new("verb.look.cursor", new CursorPixelBounds(0, 4, 32, 27)),
        new("cursor.pipe", new CursorPixelBounds(2, 0, 32, 32))
    ];

    /// <summary>Fallback centered layout for a cursor key without dedicated metadata.</summary>
    public static CursorAssetLayout Fallback { get; } =
        new(string.Empty, new CursorPixelBounds(0, 0, SourcePixelSize, SourcePixelSize));

    private static readonly Dictionary<string, CursorAssetLayout> AssetsByKey =
        Assets.ToDictionary(asset => asset.Key, StringComparer.Ordinal);

    /// <summary>Resolves cursor geometry for a cursor asset key, or a centered fallback.</summary>
    public static CursorAssetLayout Resolve(string? key) =>
        key is not null && AssetsByKey.TryGetValue(key, out var asset) ? asset : Fallback;

    /// <summary>Attempts to resolve cursor geometry for a recovered cursor asset key.</summary>
    public static bool TryGet(string? key, out CursorAssetLayout layout)
    {
        if (key is not null && AssetsByKey.TryGetValue(key, out var asset))
        {
            layout = asset;
            return true;
        }

        layout = Fallback;
        return false;
    }
}
