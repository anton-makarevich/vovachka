using Sanet.Quest;
using Sanet.Vovachka.Game.Persistence;

namespace Sanet.Vovachka.Monogame;

internal sealed record StoredSaveEnvelope(SaveSlotMetadata Metadata, SaveGame Snapshot);
