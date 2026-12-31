using System.Text.Json;
using System.Text.Json.Serialization;
using Sanet.Quest.Core;

namespace Sanet.Vovachka.Monogame;

internal sealed class StringIdJsonConverterFactory : JsonConverterFactory
{
    private static readonly Dictionary<Type, JsonConverter> Converters = new()
    {
        [typeof(ActorId)] = Create<ActorId>(value => value.Value, value => new ActorId(value)),
        [typeof(AnimationCueId)] = Create<AnimationCueId>(value => value.Value, value => new AnimationCueId(value)),
        [typeof(AudioCueId)] = Create<AudioCueId>(value => value.Value, value => new AudioCueId(value)),
        [typeof(ChapterId)] = Create<ChapterId>(value => value.Value, value => new ChapterId(value)),
        [typeof(DialogueId)] = Create<DialogueId>(value => value.Value, value => new DialogueId(value)),
        [typeof(EndingId)] = Create<EndingId>(value => value.Value, value => new EndingId(value)),
        [typeof(FlagId)] = Create<FlagId>(value => value.Value, value => new FlagId(value)),
        [typeof(HotspotId)] = Create<HotspotId>(value => value.Value, value => new HotspotId(value)),
        [typeof(ItemId)] = Create<ItemId>(value => value.Value, value => new ItemId(value)),
        [typeof(RuleId)] = Create<RuleId>(value => value.Value, value => new RuleId(value)),
        [typeof(SceneConnectionId)] = Create<SceneConnectionId>(value => value.Value, value => new SceneConnectionId(value)),
        [typeof(SceneEventId)] = Create<SceneEventId>(value => value.Value, value => new SceneEventId(value)),
        [typeof(SceneId)] = Create<SceneId>(value => value.Value, value => new SceneId(value)),
        [typeof(SceneRegionId)] = Create<SceneRegionId>(value => value.Value, value => new SceneRegionId(value)),
        [typeof(SequenceId)] = Create<SequenceId>(value => value.Value, value => new SequenceId(value)),
        [typeof(SpawnId)] = Create<SpawnId>(value => value.Value, value => new SpawnId(value)),
        [typeof(TextKey)] = Create<TextKey>(value => value.Value, value => new TextKey(value)),
        [typeof(VariableId)] = Create<VariableId>(value => value.Value, value => new VariableId(value)),
        [typeof(VerbId)] = Create<VerbId>(value => value.Value, value => new VerbId(value))
    };

    public override bool CanConvert(Type typeToConvert) => Converters.ContainsKey(typeToConvert);

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
        Converters.TryGetValue(typeToConvert, out var converter)
            ? converter
            : throw new NotSupportedException($"No string id converter is registered for '{typeToConvert.Name}'.");

    private static StringIdJsonConverter<T> Create<T>(
        Func<T, string> getValue,
        Func<string, T> create)
        where T : struct =>
        new(getValue, create);

    private sealed class StringIdJsonConverter<T> : JsonConverter<T>
        where T : struct
    {
        private readonly Func<T, string> _getValue;
        private readonly Func<string, T> _create;

        public StringIdJsonConverter(Func<T, string> getValue, Func<string, T> create)
        {
            ArgumentNullException.ThrowIfNull(getValue);
            ArgumentNullException.ThrowIfNull(create);
            _getValue = getValue;
            _create = create;
        }

        public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException(
                    $"Expected a string value for '{typeof(T).Name}' but found {reader.TokenType}.");
            }

            return _create(reader.GetString() ?? string.Empty);
        }

        public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WriteStringValue(_getValue(value));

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

            return _create(reader.GetString() ?? string.Empty);
        }

        public override void WriteAsPropertyName(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
            writer.WritePropertyName(_getValue(value));
    }
}
