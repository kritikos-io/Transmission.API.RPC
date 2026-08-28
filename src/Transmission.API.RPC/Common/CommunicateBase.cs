namespace Kritikos.Transmission.API.RPC.Common;

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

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

  /// <summary>
  /// Options used to deserialize entities out of a JSON-RPC 2.0 response, where every
  /// member name is snake_case. The DTOs keep their legacy annotations and the modern
  /// spelling is derived from them by a contract modifier.
  /// </summary>
  public static readonly JsonSerializerOptions ModernEntityOptions = new()
  {
    Converters = { new LenientBoolConverter() },
    TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
      Modifiers = { RpcNames.ApplyModernNames },
    },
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
  /// Gets or sets the protocol this envelope is serialized for, or was parsed from.
  /// </summary>
  [JsonIgnore]
  internal TransmissionProtocol Protocol { get; set; } = TransmissionProtocol.Bespoke;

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
    return JsonSerializer.Deserialize<T>(argumentsString, OptionsFor(Protocol));
  }

  /// <summary>
  /// Picks the entity serializer options matching a protocol.
  /// </summary>
  /// <param name="protocol">The protocol the payload was produced by.</param>
  /// <returns>The matching options instance.</returns>
  internal static JsonSerializerOptions OptionsFor(TransmissionProtocol protocol)
    => protocol == TransmissionProtocol.JsonRpc ? ModernEntityOptions : EntityOptions;
}
