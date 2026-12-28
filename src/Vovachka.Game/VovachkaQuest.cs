using System.Globalization;
using Sanet.Quest.Definitions;
using Sanet.Quest.Runtime;
using Sanet.Vovachka.Game.Ids;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Game;

/// <summary>Game facade coordinating content loading, new games and save-slot orchestration.</summary>
public sealed class VovachkaQuest
{
    private readonly ISaveStore _saveStore;
    private readonly DateTimeOffset? _startTime;
    private readonly TimeProvider _timeProvider;
    private readonly Lock _sessionGate = new();
    private readonly Lock _writeStampGate = new();
    private QuestDefinition _definition;
    private QuestSession _session;
    private long _sessionRevision;
    private DateTimeOffset _lastWrittenAtUtc = DateTimeOffset.MinValue;

    /// <summary>Creates a facade for the code-authored Vovachka world.</summary>
    /// <param name="saveStore">Host storage implementation for save slots.</param>
    /// <param name="startTime">
    /// Optional deterministic session start time. When omitted, sessions start at the current
    /// <paramref name="timeProvider"/> time.
    /// </param>
    /// <param name="timeProvider">Clock used for session start and save-write timestamps.</param>
    public VovachkaQuest(
        ISaveStore saveStore,
        DateTimeOffset? startTime = null,
        TimeProvider? timeProvider = null)
        : this(VovachkaWorld.CreateValidated(), saveStore, startTime, timeProvider)
    {
    }

    /// <summary>Creates a facade for an explicit quest definition and save store.</summary>
    /// <param name="definition">Quest definition to run.</param>
    /// <param name="saveStore">Host storage implementation for save slots.</param>
    /// <param name="startTime">
    /// Optional deterministic session start time. When omitted, sessions start at the current
    /// <paramref name="timeProvider"/> time.
    /// </param>
    /// <param name="timeProvider">Clock used for session start and save-write timestamps.</param>
    public VovachkaQuest(
        QuestDefinition definition,
        ISaveStore saveStore,
        DateTimeOffset? startTime = null,
        TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(saveStore);
        _definition = definition;
        _saveStore = saveStore;
        _startTime = startTime;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _session = CreateSession(definition);
    }

    /// <summary>Quest definition used by this facade.</summary>
    public QuestDefinition Definition
    {
        get
        {
            lock (_sessionGate)
            {
                return _definition;
            }
        }
    }

    /// <summary>Active quest session.</summary>
    public QuestSession Session
    {
        get
        {
            lock (_sessionGate)
            {
                return _session;
            }
        }
    }

    /// <summary>Whether the active session has acquired the bag that unlocks inventory access.</summary>
    public bool HasInventory => Session.State.Flags.Contains(Flags.BagAcquired);

    /// <summary>Loads and validates the default Vovachka content, starting a new game.</summary>
    public QuestDefinition LoadContent()
    {
        var definition = VovachkaWorld.CreateValidated();
        var session = CreateSession(definition);
        lock (_sessionGate)
        {
            _definition = definition;
            _session = session;
            _sessionRevision++;
        }

        return definition;
    }

    /// <summary>Starts a new game session at the Act I start.</summary>
    public QuestSession NewGame()
    {
        QuestSession session;
        lock (_sessionGate)
        {
            session = CreateSession(_definition);
            _session = session;
            _sessionRevision++;
        }

        return session;
    }

    /// <summary>Saves the active session to a slot and returns derived display info.</summary>
    public async Task<SaveSlotInfo> SaveAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        QuestDefinition definition;
        QuestSession session;
        lock (_sessionGate)
        {
            definition = _definition;
            session = _session;
        }

        var save = session.CreateSave();
        var writtenAtUtc = NextWrittenAtUtc();
        var saveId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
        var metadata = SaveSlotMetadata.FromSaveGame(slotId, save, writtenAtUtc, saveId);
        await _saveStore.SaveAsync(metadata, save, cancellationToken).ConfigureAwait(false);
        return SaveSlotInfo.FromMetadata(metadata, definition);
    }

    /// <summary>
    /// Saves the active session to a newly allocated slot without replacing an existing slot.
    /// Slot identifiers are allocated from the raw store metadata, and creation is enforced by
    /// the store so collisions are retried with the next identifier.
    /// </summary>
    public async Task<SaveSlotInfo> SaveNewAsync(CancellationToken cancellationToken = default)
    {
        QuestDefinition definition;
        QuestSession session;
        lock (_sessionGate)
        {
            definition = _definition;
            session = _session;
        }

        var metadata = await _saveStore.ListAsync(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        var save = session.CreateSave();
        var writtenAtUtc = NextWrittenAtUtc();
        var saveId = Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
        var slotNumber = FindNextSlotNumber(metadata);
        while (true)
        {
            var slotId = string.Create(CultureInfo.InvariantCulture, $"slot-{slotNumber}");
            var candidate = SaveSlotMetadata.FromSaveGame(slotId, save, writtenAtUtc, saveId);
            if (await _saveStore.SaveNewAsync(candidate, save, cancellationToken).ConfigureAwait(false))
            {
                return SaveSlotInfo.FromMetadata(candidate, definition);
            }

            slotNumber++;
            cancellationToken.ThrowIfCancellationRequested();
        }
    }

    /// <summary>
    /// Loads a slot into a fresh session and reports whether it loaded, was missing, failed
    /// validation, or was superseded by a newer session replacement.
    /// </summary>
    public async Task<QuestLoadResult> LoadGameAsync(
        string slotId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        QuestDefinition definition;
        long expectedRevision;
        lock (_sessionGate)
        {
            definition = _definition;
            expectedRevision = _sessionRevision;
        }

        var save = await _saveStore.LoadAsync(slotId, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sessionGate)
        {
            if (_sessionRevision != expectedRevision)
            {
                return QuestLoadResult.Superseded;
            }
        }

        if (save is null)
        {
            return QuestLoadResult.Missing;
        }

        var restored = new QuestSession(definition, new QuestClock(StartTime()));
        if (!restored.TryRestore(save, out _))
        {
            return QuestLoadResult.Failed;
        }

        lock (_sessionGate)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_sessionRevision != expectedRevision)
            {
                return QuestLoadResult.Superseded;
            }

            _session = restored;
            _sessionRevision++;
        }

        return QuestLoadResult.Loaded;
    }

    /// <summary>
    /// Loads a slot into a new session, returning true only when it loaded successfully.
    /// Prefer <see cref="LoadGameAsync"/> when missing and failed slots must be distinguished.
    /// </summary>
    public async Task<bool> LoadAsync(string slotId, CancellationToken cancellationToken = default) =>
        await LoadGameAsync(slotId, cancellationToken).ConfigureAwait(false) == QuestLoadResult.Loaded;

    /// <summary>Lists compatible save slots as presentation-neutral info with derived title keys.</summary>
    public async Task<IReadOnlyList<SaveSlotInfo>> ListSavesAsync(CancellationToken cancellationToken = default)
    {
        var definition = Definition;
        var metadata = await _saveStore.ListAsync(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        var infos = new List<SaveSlotInfo>(metadata.Count);
        for (var index = 0; index < metadata.Count; index++)
        {
            var info = SaveSlotInfo.FromMetadata(metadata[index], definition);
            if (info.IsCompatible)
            {
                infos.Add(info);
            }
        }

        return infos;
    }

    /// <summary>Deletes a save slot when its current identity still matches <paramref name="expectedSaveId"/>.</summary>
    public async Task<bool> DeleteSaveAsync(
        string slotId,
        string expectedSaveId,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedSaveId);
        return await _saveStore.DeleteAsync(slotId, expectedSaveId, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Deletes the current contents of a slot using its current save identity. Prefer the
    /// conditional overload when confirming a previously listed slot.
    /// </summary>
    public async Task<bool> DeleteSaveAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        var metadata = await _saveStore.ListAsync(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        string? expectedSaveId = null;
        for (var index = 0; index < metadata.Count; index++)
        {
            if (metadata[index].SlotId == slotId)
            {
                expectedSaveId = metadata[index].SaveId;
                break;
            }
        }

        if (string.IsNullOrWhiteSpace(expectedSaveId))
        {
            return false;
        }

        return await _saveStore.DeleteAsync(slotId, expectedSaveId, cancellationToken).ConfigureAwait(false);
    }

    private static int FindNextSlotNumber(IReadOnlyList<SaveSlotMetadata> metadata)
    {
        const string prefix = "slot-";
        var maximum = 0;
        for (var index = 0; index < metadata.Count; index++)
        {
            var slotId = metadata[index].SlotId;
            if (slotId.StartsWith(prefix, StringComparison.Ordinal) &&
                int.TryParse(
                    slotId.AsSpan(prefix.Length),
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out var number) &&
                number > maximum)
            {
                maximum = number;
            }
        }

        return maximum + 1;
    }

    private QuestSession CreateSession(QuestDefinition definition) =>
        new(definition, new QuestClock(StartTime()));

    private DateTimeOffset StartTime() => _startTime ?? _timeProvider.GetUtcNow();

    private DateTimeOffset NextWrittenAtUtc()
    {
        var now = _timeProvider.GetUtcNow();
        lock (_writeStampGate)
        {
            if (now <= _lastWrittenAtUtc)
            {
                now = _lastWrittenAtUtc.AddTicks(1);
            }

            _lastWrittenAtUtc = now;
            return now;
        }
    }
}
