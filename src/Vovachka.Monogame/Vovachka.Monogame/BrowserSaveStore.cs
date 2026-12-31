using System.Text.Json;
using Microsoft.Xna.Framework.Storage;
using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Monogame;

/// <summary>Browser save store backed by MonoGame storage and browser localStorage.</summary>
public sealed class BrowserSaveStore : ISaveStore, IDisposable
{
    private const string StorageTitle = "Vovachka";
    private const string ContainerName = "Saves";
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly object _lifecycleLock = new();
    private StorageDevice? _device;
    private int _activeOperations;
    private bool _disposeRequested;
    private bool _gateDisposed;
    private bool _storageDisposed;

    /// <inheritdoc />
    public async Task<IReadOnlyList<SaveSlotMetadata>> ListAsync(CancellationToken cancellationToken = default)
    {
        EnterOperation();
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                using var container = OpenContainer();
                var metadata = new List<SaveSlotMetadata>();
                foreach (var fileName in container.GetFileNames("*" + StoredSaveFormat.FileExtension))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var envelope = await TryReadEnvelopeAsync(container, fileName, cancellationToken)
                        .ConfigureAwait(false);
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
            var fileName = StoredSaveFormat.GetSlotFileName(slotId);

            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                using var container = OpenContainer();
                if (!container.FileExists(fileName))
                {
                    return null;
                }

                var envelope = await ReadEnvelopeAsync(container, fileName, cancellationToken).ConfigureAwait(false);
                return string.Equals(envelope.Metadata.SlotId, slotId, StringComparison.Ordinal)
                    ? envelope.Snapshot
                    : null;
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
            StoredSaveFormat.ValidateMetadataAndSnapshot(metadata, snapshot);
            cancellationToken.ThrowIfCancellationRequested();
            var fileName = StoredSaveFormat.GetSlotFileName(metadata.SlotId);

            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                var bytes = StoredSaveFormat.SerializeEnvelope(metadata, snapshot);
                using (var container = OpenContainer())
                {
                    WriteFile(container, fileName, bytes);
                }

                VerifyWrittenFile(fileName, bytes);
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
            StoredSaveFormat.ValidateMetadataAndSnapshot(metadata, snapshot);
            cancellationToken.ThrowIfCancellationRequested();
            var fileName = StoredSaveFormat.GetSlotFileName(metadata.SlotId);

            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                var bytes = StoredSaveFormat.SerializeEnvelope(metadata, snapshot);
                using (var container = OpenContainer())
                {
                    if (container.FileExists(fileName))
                    {
                        return false;
                    }

                    WriteFile(container, fileName, bytes);
                }

                VerifyWrittenFile(fileName, bytes);
                return true;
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
            var fileName = StoredSaveFormat.GetSlotFileName(slotId);

            await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                using (var container = OpenContainer())
                {
                    if (!container.FileExists(fileName))
                    {
                        return false;
                    }

                    var envelope = await ReadEnvelopeAsync(container, fileName, cancellationToken).ConfigureAwait(false);
                    if (!string.Equals(envelope.Metadata.SlotId, slotId, StringComparison.Ordinal) ||
                        !string.Equals(envelope.Metadata.SaveId, expectedSaveId, StringComparison.Ordinal))
                    {
                        return false;
                    }

                    container.DeleteFile(fileName);
                    container.Commit();
                }

                VerifyDeletedFile(fileName);
                return true;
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
        var disposeStorage = false;
        lock (_lifecycleLock)
        {
            if (_disposeRequested)
            {
                return;
            }

            _disposeRequested = true;
            if (_activeOperations == 0)
            {
                if (!_gateDisposed)
                {
                    _gateDisposed = true;
                    disposeGate = true;
                }

                if (!_storageDisposed)
                {
                    _storageDisposed = true;
                    disposeStorage = true;
                }
            }
        }

        if (disposeGate)
        {
            _gate.Dispose();
        }

        if (disposeStorage)
        {
            DisposeStorage();
        }

        GC.SuppressFinalize(this);
    }

    private static async Task<StoredSaveEnvelope?> TryReadEnvelopeAsync(
        StorageContainer container,
        string fileName,
        CancellationToken cancellationToken)
    {
        try
        {
            return await ReadEnvelopeAsync(container, fileName, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or InvalidDataException or
                ArgumentException or JsonException)
        {
            return null;
        }
    }

    private static async Task<StoredSaveEnvelope> ReadEnvelopeAsync(
        StorageContainer container,
        string fileName,
        CancellationToken cancellationToken)
    {
        using var stream = container.OpenFile(fileName, FileMode.Open);
        if (stream is null)
        {
            throw new FileNotFoundException($"Save slot '{fileName}' was not found.", fileName);
        }

        return await StoredSaveFormat.ReadEnvelopeAsync(stream, fileName, cancellationToken).ConfigureAwait(false);
    }

    private static void WriteFile(StorageContainer container, string fileName, byte[] bytes)
    {
        using (var stream = container.CreateFile(fileName, true))
        {
            if (stream is null)
            {
                throw new IOException($"Save slot '{fileName}' could not be created.");
            }

            stream.Write(bytes, 0, bytes.Length);
        }

        container.Commit();
    }

    private void VerifyWrittenFile(string fileName, byte[] bytes)
    {
        using var container = OpenContainer();
        if (!container.FileExists(fileName))
        {
            throw new IOException($"Save slot '{fileName}' was not stored.");
        }

        using var stream = container.OpenFile(fileName, FileMode.Open);
        if (stream is null)
        {
            throw new IOException($"Save slot '{fileName}' was not stored.");
        }

        using var persisted = new MemoryStream();
        stream.CopyTo(persisted);
        if (!persisted.ToArray().AsSpan().SequenceEqual(bytes))
        {
            throw new IOException($"Save slot '{fileName}' was not stored.");
        }
    }

    private void VerifyDeletedFile(string fileName)
    {
        using var container = OpenContainer();
        if (container.FileExists(fileName))
        {
            throw new IOException($"Save slot '{fileName}' could not be deleted.");
        }
    }

    private StorageContainer OpenContainer()
    {
        _device ??= new StorageDevice(StorageTitle, null);
        // MonoGame's browser native storage rejects a zero byte requirement; one byte still creates/opens the container.
        return _device.OpenContainer(ContainerName, 1)
            ?? throw new InvalidOperationException("Browser save storage could not open its save container.");
    }

    private void DisposeStorage()
    {
        _device?.Dispose();
        _device = null;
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
        var disposeStorage = false;
        lock (_lifecycleLock)
        {
            _activeOperations--;
            if (_disposeRequested && _activeOperations == 0)
            {
                if (!_gateDisposed)
                {
                    _gateDisposed = true;
                    disposeGate = true;
                }

                if (!_storageDisposed)
                {
                    _storageDisposed = true;
                    disposeStorage = true;
                }
            }
        }

        if (disposeGate)
        {
            _gate.Dispose();
        }

        if (disposeStorage)
        {
            DisposeStorage();
        }
    }
}
