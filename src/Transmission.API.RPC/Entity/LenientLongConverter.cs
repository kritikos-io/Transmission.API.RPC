namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// JSON type converter for a field that is a JSON integer OR a fractional number.
/// Transmission 4.1.0 briefly returned the session and bandwidth-group speed limits
/// as fractional numbers; 4.1.1 reverted them to integers. System.Text.Json rejects
/// a fractional number for an integer property by default, so this converter accepts
/// both encodings and truncates towards zero.
/// </summary>
public class LenientLongConverter : JsonConverter<long>
{
  /// <summary>
  /// Read a long from either an integer or a fractional JSON number.
  /// </summary>
  /// <param name="reader">The reader positioned on the value to convert.</param>
  /// <param name="typeToConvert">The type being converted.</param>
  /// <param name="options">The serializer options in effect.</param>
  /// <returns>The decoded value.</returns>
  public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    if (reader.TokenType == JsonTokenType.Number)
    {
      return reader.TryGetInt64(out var exact)
        ? exact
        : (long)reader.GetDouble();
    }

    throw new JsonException("Expected an integer or a fractional number");
  }

  /// <summary>
  /// Write a long as a JSON number.
  /// </summary>
  /// <param name="writer">The writer to emit the value to.</param>
  /// <param name="value">The value to write.</param>
  /// <param name="options">The serializer options in effect.</param>
  public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options)
  {
    writer.WriteNumberValue(value);
  }
}
