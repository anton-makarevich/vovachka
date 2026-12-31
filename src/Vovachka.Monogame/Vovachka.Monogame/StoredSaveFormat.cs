using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Monogame;

/// <summary>Serialization contract shared by the host save store adapters.</summary>
internal static class StoredSaveFormat
{
    /// <summary>File extension used for stored save slot envelopes.</summary>
    public const string FileExtension = ".json";

    public static void ValidateMetadataAndSnapshot(SaveSlotMetadata metadata, SaveGame snapshot)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(metadata.SlotId);
    }

    public static string GetSlotFileName(string slotId)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(slotId)));
        return hash + FileExtension;
    }

    public static byte[] SerializeEnvelope(SaveSlotMetadata metadata, SaveGame snapshot) =>
        JsonSerializer.SerializeToUtf8Bytes(
            new StoredSaveEnvelope(metadata, snapshot),
            StoredSaveJsonContext.Default.StoredSaveEnvelope);

    public static async Task<StoredSaveEnvelope> ReadEnvelopeAsync(
        Stream stream,
        string description,
        CancellationToken cancellationToken)
    {
        var envelope = await JsonSerializer
            .DeserializeAsync(
                stream,
                StoredSaveJsonContext.Default.StoredSaveEnvelope,
                cancellationToken)
            .ConfigureAwait(false);
        return ValidateEnvelope(envelope, description);
    }

    public static StoredSaveEnvelope DeserializeEnvelope(byte[] bytes, string description)
    {
        var envelope = JsonSerializer.Deserialize(
            bytes,
            StoredSaveJsonContext.Default.StoredSaveEnvelope);
        return ValidateEnvelope(envelope, description);
    }

    private static StoredSaveEnvelope ValidateEnvelope(StoredSaveEnvelope? envelope, string description)
    {
        if (envelope is null ||
            envelope.Metadata is null ||
            envelope.Snapshot is null ||
            string.IsNullOrWhiteSpace(envelope.Metadata.SlotId))
        {
            throw new InvalidDataException(
                $"Save slot '{description}' does not contain a valid save envelope.");
        }

        return envelope;
    }
}
