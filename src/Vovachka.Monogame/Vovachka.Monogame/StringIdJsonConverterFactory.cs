using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Monogame;

internal sealed class StringIdJsonConverterFactory : JsonConverterFactory
{
    private static readonly HashSet<Type> IdTypes =
    [
        typeof(ActorId),
        typeof(AnimationCueId),
        typeof(AudioCueId),
        typeof(ChapterId),
        typeof(DialogueId),
        typeof(EndingId),
        typeof(FlagId),
        typeof(HotspotId),
        typeof(ItemId),
        typeof(RuleId),
        typeof(SceneConnectionId),
        typeof(SceneEventId),
        typeof(SceneId),
        typeof(SceneRegionId),
        typeof(SequenceId),
        typeof(SpawnId),
        typeof(TextKey),
        typeof(VariableId),
        typeof(VerbId)
    ];

    public override bool CanConvert(Type typeToConvert) => IdTypes.Contains(typeToConvert);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(typeof(StringIdJsonConverter<>).MakeGenericType(typeToConvert))!;

    private sealed class StringIdJsonConverter<T> : JsonConverter<T>
        where T : struct
    {
        private static readonly PropertyInfo ValueProperty =
            typeof(T).GetProperty(nameof(TextKey.Value))
            ?? throw new InvalidOperationException($"Type '{typeof(T).Name}' does not expose a Value property.");

        private static readonly ConstructorInfo Constructor =
            typeof(T).GetConstructor([typeof(string)])
            ?? throw new InvalidOperationException($"Type '{typeof(T).Name}' does not expose a string constructor.");

        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException(
                    $"Expected a string value for '{typeof(T).Name}' but found {reader.TokenType}.");
            }

            return Create(reader.GetString() ?? string.Empty);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WriteStringValue(GetValue(value));

        public override T ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                throw new JsonException(
                    $"Expected a property name for '{typeof(T).Name}' but found {reader.TokenType}.");
            }

            return Create(reader.GetString() ?? string.Empty);
        }

        public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WritePropertyName(GetValue(value));

        private static T Create(string value) => (T)Constructor.Invoke([value]);

        private static string GetValue(T value) => (string)ValueProperty.GetValue(value)!;
    }
}
