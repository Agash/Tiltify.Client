using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tiltify.Client.Serialization;

/// <summary>Reads a day, also from a time that has one.</summary>
internal sealed class DateConverter : JsonConverter<DateOnly>
{
    private const string Format = "yyyy-MM-dd";

    /// <inheritdoc/>
    public override DateOnly Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    ) =>
        reader.TokenType == JsonTokenType.String
        && reader.GetString() is { Length: >= 10 } text
        && DateOnly.TryParseExact(
            text.AsSpan(0, Format.Length),
            Format,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateOnly day
        )
            ? day
            : throw new JsonException("It is not a date.");

    /// <inheritdoc/>
    public override void Write(
        Utf8JsonWriter writer,
        DateOnly value,
        JsonSerializerOptions options
    ) => writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
}
