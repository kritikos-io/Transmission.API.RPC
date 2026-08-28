namespace Kritikos.Transmission.API.RPC.Entity;

#nullable enable
using System.Text.Json.Serialization;

/// <summary>
/// Units.
/// </summary>
public class Units
{
  /// <summary>
  /// Gets or sets speed units.
  /// </summary>
  [JsonPropertyName("speed-units")]
  public string[]? SpeedUnits { get; set; }

  /// <summary>
  /// Gets or sets speed bytes.
  /// </summary>
  [JsonPropertyName("speed-bytes")]
  public long? SpeedBytes { get; set; }

  /// <summary>
  /// Gets or sets size units.
  /// </summary>
  [JsonPropertyName("size-units")]
  public string[]? SizeUnits { get; set; }

  /// <summary>
  /// Gets or sets size bytes.
  /// </summary>
  [JsonPropertyName("size-bytes")]
  public long? SizeBytes { get; set; }

  /// <summary>
  /// Gets or sets memory units.
  /// </summary>
  [JsonPropertyName("memory-units")]
  public string[]? MemoryUnits { get; set; }

  /// <summary>
  /// Gets or sets memory bytes.
  /// </summary>
  [JsonPropertyName("memory-bytes")]
  public long? MemoryBytes { get; set; }
}
