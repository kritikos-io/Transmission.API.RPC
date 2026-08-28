namespace Kritikos.Transmission.API.RPC.Entity;

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// JSON type converter for a field that is a JSON string OR a number.
/// Used for legacy fields whose documented type is string but which some
/// Transmission versions encode as a plain number.
/// </summary>
public class LenientStringConverter : JsonConverter<string>
{
  /// <summary>
  /// Read a string from either a JSON string or a number.
  /// </summary>
  /// <param name="reader">The reader positioned on the value to convert.</param>
  /// <param name="typeToConvert">The type being converted.</param>
  /// <param name="options">The serializer options in effect.</param>
  /// <returns>The decoded string, or <see langword="null"/> for a JSON null.</returns>
  public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    if (reader.TokenType == JsonTokenType.String)
    {
      return reader.GetString();
    }

    if (reader.TokenType == JsonTokenType.Number)
    {
      return reader.GetDouble().ToString(CultureInfo.InvariantCulture);
    }

    if (reader.TokenType == JsonTokenType.Null)
    {
      return null;
    }

    throw new JsonException("Expected a string or a number");
  }

  /// <summary>
  /// Write a string as a JSON string.
  /// </summary>
  /// <param name="writer">The writer to emit the value to.</param>
  /// <param name="value">The value to write.</param>
  /// <param name="options">The serializer options in effect.</param>
  public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
  {
    writer.WriteStringValue(value);
  }
}
