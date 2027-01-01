using Microsoft.Xna.Framework.Graphics;
using RenderingLibrary.Content;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Monogame;

internal sealed class GameAssetProvider : IContentLoader, IDisposable
{
    private static readonly string[] TextureExtensions = [".png", ".jpg", ".jpeg", ".bmp"];
    private readonly GraphicsDevice _graphicsDevice;
    private readonly IContentLoader? _fallback;
    private readonly Dictionary<string, Texture2D> _textures = [with(StringComparer.Ordinal)];
    private bool _disposed;

    public GameAssetProvider(GraphicsDevice graphicsDevice, string contentRoot, IContentLoader? fallback = null)
    {
        ArgumentNullException.ThrowIfNull(graphicsDevice);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        _graphicsDevice = graphicsDevice;
        _fallback = fallback;
        ContentRoot = contentRoot;
    }

    public string ContentRoot { get; }

    public T LoadContent<T>(string contentName) => TryLoadContent<T>(contentName) ?? default!;

    public T? TryLoadContent<T>(string contentName)
    {
        ThrowIfDisposed();
        if (typeof(T) == typeof(Texture2D))
        {
            if (string.IsNullOrWhiteSpace(contentName))
            {
                return default;
            }

            var assetId = NormalizeAssetId(contentName);
            if (IsGameAssetId(assetId))
            {
                return (T)(object)GetTexture(assetId);
            }
        }

        return _fallback is null ? default : _fallback.TryLoadContent<T>(contentName);
    }

    public Stream? TryOpenAudioStream(AudioCueId cue)
    {
        ThrowIfDisposed();
        var path = Path.Combine(ContentRoot, "Audio", cue.Value + ".wav");
        try
        {
            return File.Exists(path) ? File.OpenRead(path) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public void Release(IReadOnlyCollection<string> assetIds)
    {
        ArgumentNullException.ThrowIfNull(assetIds);
        ThrowIfDisposed();
        foreach (var assetId in assetIds)
        {
            if (_textures.Remove(assetId, out var texture))
            {
                DisposeTexture(texture);
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (var texture in _textures.Values)
        {
            DisposeTexture(texture);
        }

        _textures.Clear();
        GC.SuppressFinalize(this);
    }

    private Texture2D GetTexture(string assetId)
    {
        if (_textures.TryGetValue(assetId, out var cached))
        {
            return cached;
        }

        var texture = TryLoadTextureFromFile(assetId);
        if (texture is null)
        {
            throw new FileNotFoundException(
                $"Recovered texture asset '{assetId}' was not found under '{Path.Combine(ContentRoot, "Textures")}'.",
                Path.Combine(ContentRoot, "Textures", assetId + ".png"));
        }

        _textures[assetId] = texture;
        return texture;
    }

    private Texture2D? TryLoadTextureFromFile(string assetId)
    {
        foreach (var extension in TextureExtensions)
        {
            var candidates = new[]
            {
                Path.Combine(ContentRoot, "Textures", assetId + extension),
                Path.Combine(ContentRoot, assetId + extension)
            };
            foreach (var path in candidates)
            {
                if (!File.Exists(path))
                {
                    continue;
                }

                try
                {
                    using var stream = File.OpenRead(path);
                    return Texture2D.FromStream(_graphicsDevice, stream);
                }
                catch (Exception exception) when (
                    exception is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException)
                {
                    throw new InvalidDataException(
                        $"Failed to decode recovered texture asset '{assetId}' at '{path}'.",
                        exception);
                }
            }
        }

        return null;
    }

    private static bool IsGameAssetId(string assetId) =>
        assetId.StartsWith("scene.", StringComparison.Ordinal) ||
        assetId.StartsWith("actor.", StringComparison.Ordinal) ||
        assetId.StartsWith("item.", StringComparison.Ordinal) ||
        assetId.StartsWith("verb.", StringComparison.Ordinal) ||
        assetId.StartsWith("cursor.", StringComparison.Ordinal) ||
        assetId.StartsWith("ui.", StringComparison.Ordinal);

    private static string NormalizeAssetId(string contentName)
    {
        var trimmed = contentName.Trim();
        var fileName = Path.GetFileName(trimmed);
        if (!string.IsNullOrWhiteSpace(fileName))
        {
            trimmed = fileName;
        }

        foreach (var extension in TextureExtensions)
        {
            if (trimmed.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            {
                return trimmed[..^extension.Length];
            }
        }

        return trimmed;
    }

    private static void DisposeTexture(Texture2D texture)
    {
        LoaderManager.Self.RemoveWithoutDisposing(texture);
        texture.Dispose();
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
