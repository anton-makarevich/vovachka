using Sanet.Quest.Persistence;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Monogame;

internal sealed record StoredSaveEnvelope(SaveSlotMetadata Metadata, SaveGame Snapshot);
