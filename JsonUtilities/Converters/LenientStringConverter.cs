using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HyRest;

/// <summary>
/// Reads a JSON string, number or boolean into a <see cref="string"/>, and writes it back as a string.
/// </summary>
/// <remarks>
/// Some identifiers are strings in one Hyland API and numbers in another. The Document Management API sends a document
/// type's <c>documentTypeGroupId</c> as a string, while the Administration API declares it as a number. Models that both
/// APIs share use this converter so they can read either form.
/// </remarks>
public sealed class LenientStringConverter : JsonConverter<string?>
{
    /// <inheritdoc />
    public override bool HandleNull => true;

    /// <inheritdoc />
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => reader.TokenType switch
        {
            JsonTokenType.Null => null,
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => reader.TryGetInt64(out var whole)
                ? whole.ToString(CultureInfo.InvariantCulture)
                : reader.GetDouble().ToString(CultureInfo.InvariantCulture),
            JsonTokenType.True => "true",
            JsonTokenType.False => "false",
            _ => throw new JsonException($"Expected a string, number or boolean, not {reader.TokenType}.")
        };

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue(value);
    }
}
