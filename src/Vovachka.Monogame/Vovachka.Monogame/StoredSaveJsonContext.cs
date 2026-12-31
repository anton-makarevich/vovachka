using System.Text.Json.Serialization;

namespace Sanet.Vovachka.Monogame;

[JsonSourceGenerationOptions(Converters = [typeof(StringIdJsonConverterFactory)])]
[JsonSerializable(typeof(StoredSaveEnvelope))]
internal sealed partial class StoredSaveJsonContext : JsonSerializerContext
{
}
