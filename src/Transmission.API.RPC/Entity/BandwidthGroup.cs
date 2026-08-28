namespace Kritikos.Transmission.API.RPC.Entity;

using System.Text.Json.Serialization;

/// <summary>
/// Contains settings for a bandwidth group.
/// </summary>
public class BandwidthGroup
{
  /// <summary>
  /// Gets or sets session limits are honored.
  /// </summary>
  [JsonPropertyName("honorsSessionLimits")]
  public bool? HonorsSessionLimits { get; set; }

  /// <summary>
  /// Gets or sets name of the bandwidth group.
  /// </summary>
  [JsonPropertyName("name")]
  public string? Name { get; set; }

  /// <summary>
  /// Gets or sets max global download speed of this bandwidth group (KBps).
  /// </summary>
  [JsonPropertyName("speed-limit-down")]
  [JsonConverter(typeof(LenientLongConverter))] // Transmission 4.1.0 returned this as a fractional number.
  public long? SpeedLimitDown { get; set; }

  /// <summary>
  /// Gets or sets true means enabled.
  /// </summary>
  [JsonPropertyName("speed-limit-down-enabled")]
  public bool? SpeedLimitDownEnabled { get; set; }

  /// <summary>
  /// Gets or sets max global upload speed of this bandwidth group (KBps).
  /// </summary>
  [JsonPropertyName("speed-limit-up")]
  [JsonConverter(typeof(LenientLongConverter))] // Transmission 4.1.0 returned this as a fractional number.
  public long? SpeedLimitUp { get; set; }

  /// <summary>
  /// Gets or sets true means enabled.
  /// </summary>
  [JsonPropertyName("speed-limit-up-enabled")]
  public bool? SpeedLimitUpEnabled { get; set; }
}
