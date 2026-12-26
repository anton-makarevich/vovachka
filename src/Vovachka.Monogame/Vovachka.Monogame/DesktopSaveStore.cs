using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Monogame;

/// <summary>Desktop file-system save store rooted under a user application-data folder.</summary>
public sealed class DesktopSaveStore : ISaveStore, IDisposable
{
    private const string SaveFileExtension = ".json";
    private const string LockFileName = ".save.lock";
    private static readonly TimeSpan LockAcquisitionTimeout = TimeSpan.FromSeconds(5);
    private static readonly JsonSerializerOptions SerializerOptions = CreateSerializerOptions();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly object _lifecycleLock = new();
    private int _activeOperations;
    private bool _disposeRequested;
    private bool _gateDisposed;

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
            throw new InvalidOperationException(
                "Unable to resolve a per-user application data directory for desktop saves.");
        }

        return Path.Combine(root, "Vovachka", "Saves");
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default)
    {
        EnterOperation();
        try
        {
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
        finally
        {
            ExitOperation();
        }
    }

    /// <inheritdoc />
    public async Task<SaveGame?> LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        EnterOperation();
        try
        {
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

                try
                {
                    var envelope = await ReadEnvelopeAsync(path, cancellationToken).ConfigureAwait(false);
                    return string.Equals(envelope.Metadata.SlotId, slotId, StringComparison.Ordinal)
                        ? envelope.Snapshot
                        : null;
                }
                catch (FileNotFoundException)
                {
                    return null;
                }
                catch (DirectoryNotFoundException)
                {
                    return null;
                }
            }
            finally
            {
                _gate.Release();
            }
        }
        finally
        {
            ExitOperation();
        }
    }

    /// <inheritdoc />
    public async Task SaveAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default)
    {
        EnterOperation();
        try
        {
            ValidateMetadataAndSnapshot(metadata, snapshot);
            cancellationToken.ThrowIfCancellationRequested();
            var path = GetSlotPath(metadata.SlotId);

            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                Directory.CreateDirectory(SaveDirectory);
                var bytes = SerializeEnvelope(metadata, snapshot);
                var temporaryPath = CreateTemporaryPath(path);
                try
                {
                    await WriteTemporaryFileAsync(temporaryPath, bytes, cancellationToken).ConfigureAwait(false);
                    using (await AcquireFileLockAsync(cancellationToken).ConfigureAwait(false))
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        File.Move(temporaryPath, path, overwrite: true);
                    }
                }
                finally
                {
                    TryDelete(temporaryPath);
                }
            }
            finally
            {
                _gate.Release();
            }
        }
        finally
        {
            ExitOperation();
        }
    }

    /// <inheritdoc />
    public async Task<bool> SaveNewAsync(
        SaveSlotMetadata metadata,
        SaveGame snapshot,
        CancellationToken cancellationToken = default)
    {
        EnterOperation();
        try
        {
            ValidateMetadataAndSnapshot(metadata, snapshot);
            cancellationToken.ThrowIfCancellationRequested();
            var path = GetSlotPath(metadata.SlotId);

            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                Directory.CreateDirectory(SaveDirectory);
                var bytes = SerializeEnvelope(metadata, snapshot);
                var temporaryPath = CreateTemporaryPath(path);
                try
                {
                    await WriteTemporaryFileAsync(temporaryPath, bytes, cancellationToken).ConfigureAwait(false);
                    using (await AcquireFileLockAsync(cancellationToken).ConfigureAwait(false))
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        if (File.Exists(path))
                        {
                            return false;
                        }

                        cancellationToken.ThrowIfCancellationRequested();
                        try
                        {
                            File.Move(temporaryPath, path, overwrite: false);
                            return true;
                        }
                        catch (IOException) when (File.Exists(path))
                        {
                            return false;
                        }
                    }
                }
                finally
                {
                    TryDelete(temporaryPath);
                }
            }
            finally
            {
                _gate.Release();
            }
        }
        finally
        {
            ExitOperation();
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken = default)
    {
        EnterOperation();
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
            ArgumentException.ThrowIfNullOrWhiteSpace(expectedSaveId);
            cancellationToken.ThrowIfCancellationRequested();
            var path = GetSlotPath(slotId);

            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!Directory.Exists(SaveDirectory))
                {
                    return false;
                }

                using (await AcquireFileLockAsync(cancellationToken).ConfigureAwait(false))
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
            }
            finally
            {
                _gate.Release();
            }
        }
        finally
        {
            ExitOperation();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        var disposeGate = false;
        lock (_lifecycleLock)
        {
            if (_disposeRequested)
            {
                return;
            }

            _disposeRequested = true;
            if (_activeOperations == 0 && !_gateDisposed)
            {
                _gateDisposed = true;
                disposeGate = true;
            }
        }

        if (disposeGate)
        {
            _gate.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    private string GetSlotPath(string slotId)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(slotId)));
        return Path.Combine(SaveDirectory, hash + SaveFileExtension);
    }

    private async Task<FileStream> AcquireFileLockAsync(CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(SaveDirectory);
        var lockPath = Path.Combine(SaveDirectory, LockFileName);
        var startedAt = Environment.TickCount64;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                return new FileStream(lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (DirectoryNotFoundException)
            {
                throw;
            }
            catch (IOException exception)
            {
                if (Environment.TickCount64 - startedAt >= LockAcquisitionTimeout.TotalMilliseconds)
                {
                    throw new IOException(
                        $"Timed out after {LockAcquisitionTimeout.TotalSeconds:0} seconds acquiring the save lock '{lockPath}'.",
                        exception);
                }

                await Task.Delay(15, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static async Task<StoredSaveEnvelope> ReadEnvelopeAsync(
        string path,
        CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite | FileShare.Delete,
            4096,
            FileOptions.Asynchronous | FileOptions.SequentialScan);
        var envelope = await JsonSerializer
            .DeserializeAsync<StoredSaveEnvelope>(stream, SerializerOptions, cancellationToken)
            .ConfigureAwait(false);
        if (envelope is null ||
            envelope.Metadata is null ||
            envelope.Snapshot is null ||
            string.IsNullOrWhiteSpace(envelope.Metadata.SlotId))
        {
            throw new InvalidDataException($"Save slot '{path}' does not contain a valid save envelope.");
        }

        return envelope;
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

    private static void ValidateMetadataAndSnapshot(SaveSlotMetadata metadata, SaveGame snapshot)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(metadata.SlotId);
    }

    private static byte[] SerializeEnvelope(SaveSlotMetadata metadata, SaveGame snapshot) =>
        JsonSerializer.SerializeToUtf8Bytes(new StoredSaveEnvelope(metadata, snapshot), SerializerOptions);

    private static string CreateTemporaryPath(string slotPath) =>
        Path.Combine(
            Path.GetDirectoryName(slotPath) ?? throw new InvalidOperationException("Save slot path has no directory."),
            $"{Path.GetFileNameWithoutExtension(slotPath)}.{Guid.NewGuid():N}.tmp");

    private static async Task WriteTemporaryFileAsync(
        string path,
        byte[] bytes,
        CancellationToken cancellationToken)
    {
        await using var stream = new FileStream(
            path,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            4096,
            FileOptions.Asynchronous | FileOptions.WriteThrough);
        await stream.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
        await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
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

    private void EnterOperation()
    {
        lock (_lifecycleLock)
        {
            ObjectDisposedException.ThrowIf(_disposeRequested, this);
            _activeOperations++;
        }
    }

    private void ExitOperation()
    {
        var disposeGate = false;
        lock (_lifecycleLock)
        {
            _activeOperations--;
            if (_disposeRequested && _activeOperations == 0 && !_gateDisposed)
            {
                _gateDisposed = true;
                disposeGate = true;
            }
        }

        if (disposeGate)
        {
            _gate.Dispose();
        }
    }
}
