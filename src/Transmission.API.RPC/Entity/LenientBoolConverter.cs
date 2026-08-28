#nullable enable
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kritikos.Transmission.API.RPC.Entity
{
    /// <summary>
    /// JSON type converter for a field that is a JSON boolean OR a 0/1 number.
    /// Transmission encodes some boolean fields (e.g. torrent-get's "wanted") as
    /// plain 0/1 integers rather than true/false; System.Text.Json rejects that
    /// by default, so this converter accepts both encodings.
    /// </summary>
    public class LenientBoolConverter : JsonConverter<bool>
    {
        /// <summary>
        /// Read a bool from either a JSON boolean or a 0/1 number
        /// </summary>
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.True => true,
                JsonTokenType.False => false,
                JsonTokenType.Number => reader.GetInt64() != 0,
                _ => throw new JsonException("Expected a boolean or a 0/1 number")
            };
        }

        /// <summary>
        /// Write a bool as a JSON boolean
        /// </summary>
        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteBooleanValue(value);
        }
    }
}
