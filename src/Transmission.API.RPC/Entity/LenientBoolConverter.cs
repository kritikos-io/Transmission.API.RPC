namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// JSON type converter for a field that is a JSON boolean OR a 0/1 number.
/// Transmission encodes some boolean fields (e.g. torrent-get's "wanted") as
/// plain 0/1 integers rather than true/false; System.Text.Json rejects that
/// by default, so this converter accepts both encodings.
/// </summary>
public class LenientBoolConverter : JsonConverter<bool>
{
  /// <summary>
  /// Read a bool from either a JSON boolean or a 0/1 number.
  /// </summary>
  /// <param name="reader">The reader positioned on the value to convert.</param>
  /// <param name="typeToConvert">The type being converted.</param>
  /// <param name="options">The serializer options in effect.</param>
  /// <returns>The decoded boolean.</returns>
  public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    if (reader.TokenType == JsonTokenType.True)
    {
      return true;
    }

    if (reader.TokenType == JsonTokenType.False)
    {
      return false;
    }

    if (reader.TokenType == JsonTokenType.Number)
    {
      return reader.GetInt64() != 0;
    }

    throw new JsonException("Expected a boolean or a 0/1 number");
  }

  /// <summary>
  /// Write a bool as a JSON boolean.
  /// </summary>
  /// <param name="writer">The writer to emit the value to.</param>
  /// <param name="value">The value to write.</param>
  /// <param name="options">The serializer options in effect.</param>
  public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
  {
    writer.WriteBooleanValue(value);
  }
}
