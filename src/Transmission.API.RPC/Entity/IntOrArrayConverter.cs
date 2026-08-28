#nullable enable
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kritikos.Transmission.API.RPC.Entity
{
    /// <summary>
    /// JSON type converter for a field that is either a single long or a long[].
    /// This is needed because the Availability field was introduced in Transmission 4.0.0
    /// On earlier versions, the field defaults to "0" and decoding to an array fails.
    /// </summary>
    public class IntOrArrayConverter : JsonConverter<long[]>
    {
        /// <summary>
        /// Read long[] or a single long (not array) from json
        /// </summary>
        public override long[]? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Number)
                return new long[] { reader.GetInt64() };

            if (reader.TokenType == JsonTokenType.StartArray)
            {
                var values = new List<long>();
                while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                    values.Add(reader.GetInt64());

                return values.ToArray();
            }

            throw new JsonException("Unexpected token type");
        }

        /// <summary>
        /// Write long[] to json
        /// </summary>
        public override void Write(Utf8JsonWriter writer, long[]? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
            }
            else if (value.Length == 1)
            {
                writer.WriteNumberValue(value[0]);
            }
            else
            {
                writer.WriteStartArray();
                foreach (var item in value)
                    writer.WriteNumberValue(item);
                writer.WriteEndArray();
            }
        }
    }
}

