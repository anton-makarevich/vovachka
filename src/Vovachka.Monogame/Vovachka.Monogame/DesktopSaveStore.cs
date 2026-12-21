using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Monogame;

/// <summary>Desktop file-system save store rooted under a user application-data folder.</summary>
public sealed class DesktopSaveStore : ISaveStore, IDisposable
{
    private const string SaveFileExtension = ".json";
    private static readonly JsonSerializerOptions SerializerOptions = CreateSerializerOptions();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private bool _disposed;

    /// <summary>Creates a save store in the default user application-data directory.</summary>
    public DesktopSaveStore()
        : this(GetDefaultSaveDirectory())
    {
    }

    /// <summary>Creates a save store rooted at an explicit directory.</summary>
    public DesktopSaveStore(string saveDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(saveDirectory);
        SaveDirectory = saveDirectory;
    }

    /// <summary>Directory containing slot files.</summary>
    public string SaveDirectory { get; }

    /// <summary>Resolves the default desktop save directory without registry or working-directory access.</summary>
    public static string GetDefaultSaveDirectory()
    {
        var root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(root))
        {
            root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        }

        if (string.IsNullOrWhiteSpace(root))
        {
            root = Path.GetTempPath();
        }

        return Path.Combine(root, "Vovachka", "Saves");
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        cancellationToken.ThrowIfCancellationRequested();
        if (!Directory.Exists(SaveDirectory))
        {
            return [];
        }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var metadata = new List<SaveSlotMetadata>();
            foreach (var path in Directory.EnumerateFiles(SaveDirectory, "*" + SaveFileExtension))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var envelope = await TryReadEnvelopeAsync(path, cancellationToken).ConfigureAwait(false);
                if (envelope is not null)
                {
                    metadata.Add(envelope.Metadata);
                }
            }

            metadata.Sort((left, right) => string.CompareOrdinal(left.SlotId, right.SlotId));
            return metadata;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public async Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        cancellationToken.ThrowIfCancellationRequested();
        var path = GetSlotPath(slotId);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!File.Exists(path))
            {
                return null;
            }

            var envelope = await ReadEnvelopeAsync(path, cancellationToken).ConfigureAwait(false);
            return string.Equals(envelope.Metadata.SlotId, slotId, StringComparison.Ordinal)
                ? envelope.Snapshot
                : null;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public async Task SaveAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(metadata.SlotId);
        cancellationToken.ThrowIfCancellationRequested();
        var path = GetSlotPath(metadata.SlotId);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            Directory.CreateDirectory(SaveDirectory);
            var envelope = new StoredSaveEnvelope(metadata, snapshot);
            var bytes = JsonSerializer.SerializeToUtf8Bytes(envelope, SerializerOptions);
            var temporaryPath = Path.Combine(
                SaveDirectory,
                $"{Path.GetFileNameWithoutExtension(path)}.{Guid.NewGuid():N}.tmp");

            try
            {
                await using (var stream = new FileStream(
                    temporaryPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    4096,
                    FileOptions.Asynchronous | FileOptions.WriteThrough))
                {
                    await stream.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
                    await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
                }

                cancellationToken.ThrowIfCancellationRequested();
                File.Move(temporaryPath, path, overwrite: true);
            }
            catch
            {
                TryDelete(temporaryPath);
                throw;
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken = default)
    {
        ThrowIfDisposed();
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedSaveId);
        cancellationToken.ThrowIfCancellationRequested();
        var path = GetSlotPath(slotId);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!File.Exists(path))
            {
                return false;
            }

            var envelope = await ReadEnvelopeAsync(path, cancellationToken).ConfigureAwait(false);
            if (!string.Equals(envelope.Metadata.SlotId, slotId, StringComparison.Ordinal) ||
                !string.Equals(envelope.Metadata.SaveId, expectedSaveId, StringComparison.Ordinal))
            {
                return false;
            }

            cancellationToken.ThrowIfCancellationRequested();
            File.Delete(path);
            return true;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _gate.Dispose();
        GC.SuppressFinalize(this);
    }

    private string GetSlotPath(string slotId)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(slotId)));
        return Path.Combine(SaveDirectory, hash + SaveFileExtension);
    }

    private static async Task<StoredSaveEnvelope> ReadEnvelopeAsync(
        string path,
        CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            4096,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        var envelope = await JsonSerializer
            .DeserializeAsync<StoredSaveEnvelope>(stream, SerializerOptions, cancellationToken)
            .ConfigureAwait(false);
        return envelope ?? throw new InvalidDataException($"Save slot '{path}' does not contain a save envelope.");
    }

    private static async Task<StoredSaveEnvelope?> TryReadEnvelopeAsync(
        string path,
        CancellationToken cancellationToken)
    {
        try
        {
            return await ReadEnvelopeAsync(path, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            return null;
        }
    }

    private static JsonSerializerOptions CreateSerializerOptions()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = false
        };
        options.Converters.Add(new StringIdJsonConverterFactory());
        return options;
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Best-effort cleanup of an uncommitted temporary file.
        }
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, this);
}
