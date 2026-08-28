namespace Kritikos.Transmission.API.RPC.Common;

using System.Text.Json;
using System.Text.Json.Serialization;

using Kritikos.Transmission.API.RPC.Entity;

/// <summary>
/// Base class for request/response.
/// </summary>
public abstract class CommunicateBase
{
  /// <summary>
  /// Options used to deserialize entities out of <see cref="Arguments"/>.
  /// Transmission encodes some boolean fields as 0/1 numbers instead of
  /// true/false, so <see cref="LenientBoolConverter"/> is required here.
  /// </summary>
  public static readonly JsonSerializerOptions EntityOptions = new()
  {
    Converters = { new LenientBoolConverter() },
  };

  private static readonly JsonSerializerOptions IndentedOptions = new()
  {
    WriteIndented = true,
  };

  /// <summary>
  /// Gets or sets data.
  /// </summary>
  [JsonPropertyName("arguments")]
  public Dictionary<string, object>? Arguments { get; set; }

  /// <summary>
  /// Gets or sets number (id).
  /// </summary>
  [JsonPropertyName("tag")]
  public long Tag { get; set; }

  /// <summary>
  /// Convert to JSON string.
  /// </summary>
  /// <returns>The indented JSON representation of this instance.</returns>
  public virtual string ToJson()
  {
    return JsonSerializer.Serialize(this, GetType(), IndentedOptions);
  }

  /// <summary>
  /// Deserialize <see cref="Arguments"/> to a class.
  /// </summary>
  /// <typeparam name="T">The type <see cref="Arguments"/> is deserialized into.</typeparam>
  /// <returns>The deserialized instance, or <see langword="null"/> when <see cref="Arguments"/> is empty.</returns>
  public T? Deserialize<T>()
  {
    var argumentsString = JsonSerializer.Serialize(Arguments);
    return JsonSerializer.Deserialize<T>(argumentsString, EntityOptions);
  }
}
