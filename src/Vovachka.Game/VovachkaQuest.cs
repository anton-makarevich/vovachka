using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Game;

/// <summary>Game facade coordinating content loading, new games and save-slot orchestration.</summary>
public sealed class VovachkaQuest
{
    private readonly ISaveStore _saveStore;
    private readonly DateTimeOffset _startTime;

    /// <summary>Creates a facade for the code-authored Vovachka world.</summary>
    public VovachkaQuest(ISaveStore saveStore, DateTimeOffset? startTime = null)
        : this(VovachkaWorld.CreateValidated(), saveStore, startTime)
    {
    }

    /// <summary>Creates a facade for an explicit quest definition and save store.</summary>
    public VovachkaQuest(QuestDefinition definition, ISaveStore saveStore, DateTimeOffset? startTime = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(saveStore);
        Definition = definition;
        _saveStore = saveStore;
        _startTime = startTime ?? DateTimeOffset.UnixEpoch;
        Session = CreateSession();
    }

    /// <summary>Quest definition used by this facade.</summary>
    public QuestDefinition Definition { get; private set; }

    /// <summary>Active quest session.</summary>
    public QuestSession Session { get; private set; }

    /// <summary>Loads and validates the default Vovachka content, starting a new game.</summary>
    public QuestDefinition LoadContent()
    {
        var definition = VovachkaWorld.CreateValidated();
        Definition = definition;
        Session = CreateSession();
        return definition;
    }

    /// <summary>Starts a new game session at the Act I start.</summary>
    public QuestSession NewGame()
    {
        Session = CreateSession();
        return Session;
    }

    /// <summary>Saves the active session to a slot and returns derived display info.</summary>
    public async Task<SaveSlotInfo> SaveAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        var save = Session.CreateSave();
        await _saveStore.SaveAsync(slotId, save, cancellationToken).ConfigureAwait(false);
        return SaveSlotInfo.FromSaveGame(slotId, save, Definition);
    }

    /// <summary>Loads a slot into a new session, leaving the current session untouched on failure.</summary>
    public async Task<bool> LoadAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        var save = await _saveStore.LoadAsync(slotId, cancellationToken).ConfigureAwait(false);
        if (save is null)
        {
            return false;
        }

        var restored = new QuestSession(Definition, new QuestClock(_startTime));
        if (!restored.TryRestore(save, out _))
        {
            return false;
        }

        Session = restored;
        return true;
    }

    /// <summary>Lists save slots as presentation-neutral info with derived title keys.</summary>
    public async Task<IReadOnlyList<SaveSlotInfo>> ListSavesAsync(CancellationToken cancellationToken = default)
    {
        var metadata = await _saveStore.ListAsync(cancellationToken).ConfigureAwait(false);
        var infos = new List<SaveSlotInfo>(metadata.Count);
        for (var index = 0; index < metadata.Count; index++)
        {
            infos.Add(SaveSlotInfo.FromMetadata(metadata[index], Definition));
        }

        return infos;
    }

    /// <summary>Deletes a save slot and returns whether it existed.</summary>
    public async Task<bool> DeleteSaveAsync(string slotId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(slotId);
        return await _saveStore.DeleteAsync(slotId, cancellationToken).ConfigureAwait(false);
    }

    private QuestSession CreateSession() => new(Definition, new QuestClock(_startTime));
}
