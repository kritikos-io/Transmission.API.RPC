namespace Kritikos.Transmission.API.RPC.Common;

using System.Text.Json.Serialization;

/// <summary>
/// Transmission response.
/// </summary>
public class TransmissionResponse : CommunicateBase
{
  /// <summary>
  /// Gets or sets contains "success" on success, or an error string on failure.
  /// </summary>
  [JsonPropertyName("result")]
  public string? Result { get; set; }
}
