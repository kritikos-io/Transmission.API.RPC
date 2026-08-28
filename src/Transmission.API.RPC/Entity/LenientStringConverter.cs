#nullable enable
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kritikos.Transmission.API.RPC.Entity
{
    /// <summary>
    /// JSON type converter for a field that is a JSON string OR a number.
    /// Used for legacy fields whose documented type is string but which some
    /// Transmission versions encode as a plain number.
    /// </summary>
    public class LenientStringConverter : JsonConverter<string>
    {
        /// <summary>
        /// Read a string from either a JSON string or a number
        /// </summary>
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.String => reader.GetString(),
                JsonTokenType.Number => reader.GetDouble().ToString(System.Globalization.CultureInfo.InvariantCulture),
                JsonTokenType.Null => null,
                _ => throw new JsonException("Expected a string or a number")
            };
        }

        /// <summary>
        /// Write a string as a JSON string
        /// </summary>
        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}
